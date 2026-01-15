using PocoEmit;
using PocoEmit.Builders;
using PocoEmit.Configuration;
using PocoEmit.Maping;
using PocoEmit.Members;
using System;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace DBShadow.Builders;

/// <summary>
/// 结果构造器
/// </summary>
public class ResultBuilder
{
    /// <summary>
    /// 构造字段转换
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="builder"></param>
    /// <param name="source"></param>
    /// <param name="options"></param>
    /// <param name="reader"></param>
    /// <param name="fieldNames"></param>
    /// <returns></returns>
    public static Expression Build<TEntity>(IEmitBuilder builder, IMapperOptions options, Expression source, DbDataReader reader, string[] fieldNames)
    { 
        var @new = New<TEntity>(builder, options, reader, source,  fieldNames);
        var destMembers = options.MemberCacher.Get(typeof(TEntity)).EmitWriters.Values;
        if (destMembers.Count == 0)
            return @new;

        var matcher = options.Recognizer.Matcher;
        var result = builder.Declare<TEntity>("result");
        builder.Assign(result, @new);
        foreach (var member in destMembers)
        {
            var i = Match(matcher, fieldNames,  member.Name);
            var value = CheckMember(builder, options, reader, source, i, member);
            if(value is null)
                continue;
            builder.Add(member.Write(result, value));           
        }
        return result;
    }
    /// <summary>
    /// New
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    /// <param name="reader"></param>
    /// <param name="source"></param>
    /// <param name="fieldNames"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static Expression New<TEntity>(IEmitBuilder builder, IMapperOptions options, DbDataReader reader, Expression source, string[] fieldNames)
    {
        if(options.CheckPrimitive(typeof(TEntity)))
            throw new InvalidOperationException($"Primitive type '{typeof(TEntity).FullName}' is not supported.");

        var constructor = options.GetConstructor(typeof(TEntity));
        if(constructor is null)
        {
#if (NETSTANDARD1_1 || NETSTANDARD1_3 || NETSTANDARD1_6)
            var isValueType = typeof(TEntity).GetTypeInfo().IsValueType;
#else
            var isValueType = typeof(TEntity).IsValueType;
#endif
            if (isValueType)
                return Expression.New(typeof(TEntity));
            throw new InvalidOperationException($"Type '{typeof(TEntity).FullName}' does not have a public constructor.");
        }            
        var parameters = CreateParameters(builder, options, reader, source, constructor.GetParameters(), fieldNames);
        return Expression.New(constructor, parameters);
    }
    /// <summary>
    /// 构造读取结果委托
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="options"></param>
    /// <param name="reader"></param>
    /// <param name="fieldNames"></param>
    /// <returns></returns>
    public static Func<DbDataReader, TEntity> BuildReadResultFunc<TEntity>(IMapperOptions options, DbDataReader reader, string[] fieldNames)
    {
        var source = Expression.Parameter(typeof(DbDataReader), "source");
        var funcBuilder = new ArgumentBuilder(source);
        var result = Build<TEntity>(funcBuilder, options, source,  reader, fieldNames);
        ParameterExpression[] parameters = [source];
        var body = funcBuilder.CreateFunc(false, result, parameters);
        var lambda = Expression.Lambda<Func<DbDataReader, TEntity>>(body, parameters);
        return Compiler.Instance.CompileDelegate(lambda);
    }
    /// <summary>
    /// 构造属性表达式
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    /// <param name="reader"></param>
    /// <param name="source"></param>
    /// <param name="i"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public static Expression? CheckMember(IEmitBuilder builder, IMapperOptions options, DbDataReader reader, Expression source, int i, IEmitMemberWriter member)
    {
        var memberType = member.ValueType;
        var provider = options.DefaultValueProvider;
        var defaultValueBuilder = provider.Build(memberType);
        if (defaultValueBuilder is null)
        {
            if (i < 0)
                return null;
            return GetFieldValue(builder, options, source, reader.GetFieldType(i), Expression.Constant(i), memberType);
        }
        else
        {
            var defaultValue = builder.Execute(defaultValueBuilder);
            if (i < 0)
                return defaultValue;
            return GetFieldValue(builder, options, source, reader.GetFieldType(i), Expression.Constant(i), memberType, defaultValue);
        }
    }
    /// <summary>
    /// 构造参数列表
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    /// <param name="reader"></param>
    /// <param name="source"></param>
    /// <param name="parameters"></param>
    /// <param name="names"></param>
    /// <returns></returns>
    private static Expression[] CreateParameters(IEmitBuilder builder, IMapperOptions options, DbDataReader reader, Expression source, ParameterInfo[] parameters, string[] names)
    {
        var count = parameters.Length;
        if (count == 0)
            return [];
        var matcher = options.Recognizer.Matcher;
        var arguments = new Expression[count];        
        foreach (var parameter in parameters)
        {
            var parameterName = parameter.Name!;
            var parameterType = parameter.ParameterType;
            var i = Match(matcher, names,  parameterName);
            var argument = builder.Declare(parameterType, "parameter");
            builder.Assign(argument, CheckParameter(builder, options, reader, source, i, parameterName, parameterType));
            //var argument = CheckParameter(builder, options, reader, source, i, parameterName, parameterType);
            arguments[i++] = argument;            
        }
        return arguments;
    }
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    /// <param name="reader"></param>
    /// <param name="source"></param>
    /// <param name="i"></param>
    /// <param name="parameterName"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    private static Expression CheckParameter(IEmitBuilder builder, IMapperOptions options, DbDataReader reader, Expression source, int i, string parameterName, Type parameterType)
    {
        var provider = options.DefaultValueProvider;
        var defaultValueBuilder = provider.Build(parameterType);
        if (defaultValueBuilder is null)
        {
            if (i < 0)
                throw new InvalidOperationException($"Cannot map parameter '{parameterName}' of type '{parameterType.FullName}' because no matching column was found and no default value provider is configured.");
            return GetFieldValue(builder, options, source, reader.GetFieldType(i), Expression.Constant(i), parameterType);
        }
        else
        {
            var defaultValue = builder.Execute(defaultValueBuilder);
            if (i < 0)
                return defaultValue;
            return GetFieldValue(builder, options, source, reader.GetFieldType(i), Expression.Constant(i), parameterType, defaultValue);
        }
    }
    /// <summary>
    /// 匹配字段名
    /// </summary>
    /// <param name="matcher"></param>
    /// <param name="names"></param>
    /// <param name="parameterName"></param>
    /// <returns></returns>
    public static int Match(INameMatch matcher, string[] names,  string parameterName)
    {
        int index = 0;
        foreach (var name in names)
        {
            if (matcher.Match(name, parameterName))
                return index;
            index++;
        }
        return -1;
    }
    /// <summary>
    /// 获取字段值表达式
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    /// <param name="source"></param>
    /// <param name="fieldType"></param>
    /// <param name="index"></param>
    /// <param name="destType"></param>
    /// <returns></returns>
    public static Expression GetFieldValue(IEmitBuilder builder, IMapperOptions options, Expression source, Type fieldType, Expression index, Type destType)
        => GetFieldValue(builder, options, source, fieldType, index, destType, Expression.Default(destType));
    /// <summary>
    /// 获取字段值表达式
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="options"></param>
    /// <param name="source"></param>
    /// <param name="fieldType"></param>
    /// <param name="index"></param>
    /// <param name="destType"></param>
    /// <param name="defaultValue"></param>
    /// <returns></returns>
    public static Expression GetFieldValue(IEmitBuilder builder, IMapperOptions options, Expression source, Type fieldType, Expression index, Type destType, Expression defaultValue)
    {
        var converter = options.GetEmitConverter(fieldType, destType)
            ?? throw new NotSupportedException($"Can not convert from {fieldType.FullName} to {destType.FullName}");
        var fieldValue = builder.Temp<object>(Expression.Call(source, _getValueMethod, index));
        var test = Expression.TypeIs(fieldValue, typeof(DBNull));
        return Expression.Condition(test, defaultValue, builder.Execute(converter, Expression.Convert(fieldValue, fieldType)), destType);
    }
    private static readonly MethodInfo
        _getValueMethod = EmitHelper.GetActionMethodInfo((DbDataReader reader)=> reader.GetValue(0)),
        _getItem = typeof(DbDataReader).GetProperties(BindingFlags.Instance | BindingFlags.Public)
            .Where(p => p.GetIndexParameters().Length > 0 && p.GetIndexParameters()[0].ParameterType == typeof(int))
            .Select(p => p.GetGetMethod()).First()!,
        _isDbNullMethod = EmitHelper.GetActionMethodInfo((DbDataReader reader) => reader.IsDBNull(0));
}
