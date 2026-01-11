using PocoEmit;
using PocoEmit.Builders;
using PocoEmit.Configuration;
using PocoEmit.Maping;
using PocoEmit.Members;
using System;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;

namespace DBShadow.Builders;

/// <summary>
/// 结果构造器
/// </summary>
public class ResultBuilder
{
    /// <summary>
    /// 构造字段名转换
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="reader"></param>
    /// <param name="options"></param>
    /// <param name="fieldNames"></param>
    /// <returns></returns>
    public static Expression Build<TEntity>(IEmitBuilder builder, Expression reader, IMapperOptions options, string[] fieldNames)
    { 
        var @new = New<TEntity>(builder, reader, options, fieldNames);
        var destMembers = options.MemberCacher.Get(typeof(TEntity)).EmitWriters.Values;
        if (destMembers.Count == 0)
            return @new;

        var matcher = options.Recognizer.Matcher;
        var provider = options.DefaultValueProvider;
        var result = builder.Declare<TEntity>("result");
        builder.Assign(result, @new);
        foreach (var member in destMembers)
        {
            var i = Match(matcher, fieldNames,  member.Name);
            var value = CheckMember(builder, provider, reader, i, member);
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
    /// <param name="reader"></param>
    /// <param name="options"></param>
    /// <param name="fieldNames"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static Expression New<TEntity>(IEmitBuilder builder, Expression reader, IMapperOptions options, string[] fieldNames)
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
        var parameters = CreateParameters(options, builder, reader, constructor.GetParameters(), fieldNames);
        return Expression.New(constructor, parameters);
    }
    /// <summary>
    /// 构造读取结果委托
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="options"></param>
    /// <param name="fieldNames"></param>
    public static Func<DbDataReader, TEntity> BuildReadResultFunc<TEntity>(IMapperOptions options, string[] fieldNames)
    {
        var reader = Expression.Parameter(typeof(DbDataReader), "reader");
        var funcBuilder = new ArgumentBuilder(reader);
        var result = Build<TEntity>(funcBuilder, reader, options, fieldNames);
        ParameterExpression[] parameters = [reader];
        var body = funcBuilder.CreateFunc(result, parameters);
        var lambda = Expression.Lambda<Func<DbDataReader, TEntity>>(body, parameters);
        return Compiler.Instance.CompileDelegate(lambda);
    }
    /// <summary>
    /// 构造属性表达式
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="provider"></param>
    /// <param name="reader"></param>
    /// <param name="i"></param>
    /// <param name="member"></param>
    /// <returns></returns>
    public static Expression? CheckMember(IEmitBuilder builder, DefaultValueProvider provider, Expression reader, int i, IEmitMemberWriter member)
    {
        var memberType = member.ValueType;
        var defaultValueBuilder = provider.Build(memberType);
        if (defaultValueBuilder is null)
        {
            if (i < 0)
                return null;
            return GetFieldValue(reader, memberType, Expression.Constant(i));
        }
        else
        {
            var defaultValue = builder.Execute(defaultValueBuilder);
            if (i < 0)
                return defaultValue;

            var index = Expression.Constant(i);
            var test = Expression.Call(reader, _isDbNullMethod, Expression.Constant(index));
            return Expression.Condition(test, defaultValue, GetFieldValue(reader, memberType, index), memberType);
        }
    }
    /// <summary>
    /// 构造参数列表
    /// </summary>
    /// <param name="options"></param>
    /// <param name="builder"></param>
    /// <param name="source"></param>
    /// <param name="parameters"></param>
    /// <param name="names"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    private static Expression[] CreateParameters(IMapperOptions options, IEmitBuilder builder, Expression source, ParameterInfo[] parameters, string[] names)
    {
        var count = parameters.Length;
        if (count == 0)
            return [];

        var matcher = options.Recognizer.Matcher;
        var arguments = new Expression[count];
        var provider = options.DefaultValueProvider;
        foreach (var parameter in parameters)
        {
            var parameterName = parameter.Name!;
            var i = Match(matcher, names,  parameterName);
            var argument = CheckParameter(builder, provider, source, i, parameterName, parameter.ParameterType);
            arguments[i++] = argument;            
        }
        return arguments;
    }
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="provider"></param>
    /// <param name="source"></param>
    /// <param name="i"></param>
    /// <param name="parameterName"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    private static Expression CheckParameter(IEmitBuilder builder, DefaultValueProvider provider, Expression source, int i, string parameterName, Type parameterType)
    {
        var defaultValueBuilder = provider.Build(parameterType);
        if (defaultValueBuilder is null)
        {
            if (i < 0)
                throw new InvalidOperationException($"Cannot map parameter '{parameterName}' of type '{parameterType.FullName}' because no matching column was found and no default value provider is configured.");

            return GetFieldValue(source, parameterType, Expression.Constant(i));
        }
        else
        {
            var defaultValue = builder.Execute(defaultValueBuilder);
            if (i < 0)
                return defaultValue;

            var index = Expression.Constant(i);
            var test = Expression.Call(source, _isDbNullMethod, Expression.Constant(index));
            return Expression.Condition(test, defaultValue, GetFieldValue(source, parameterType, index));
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
    /// <param name="reader"></param>
    /// <param name="fieldType"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static Expression GetFieldValue(Expression reader, Type fieldType, Expression index)
    {
        var method = _getFieldValueMethod.MakeGenericMethod(fieldType);
        return Expression.Call(reader, method, index);
    }
    private static readonly MethodInfo
        _getFieldValueMethod = EmitHelper.GetActionMethodInfo((DbDataReader reader)=> reader.GetFieldValue<int>(0))
            .GetGenericMethodDefinition(),
        _isDbNullMethod = EmitHelper.GetActionMethodInfo((DbDataReader reader) => reader.IsDBNull(0));
}
