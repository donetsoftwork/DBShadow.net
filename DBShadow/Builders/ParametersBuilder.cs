using DBShadow.Parameters;
using PocoEmit;
using PocoEmit.Builders;
using PocoEmit.Collections.Visitors;
using PocoEmit.Configuration;
using PocoEmit.Members;
using ShadowSql.Identifiers;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace DBShadow.Builders;

/// <summary>
/// 参数构造器
/// </summary>
/// <param name="commandType"></param>
/// <param name="parameterType"></param>
/// <param name="factory"></param>
/// <param name="commandTextProperty"></param>
/// <param name="parametersProperty"></param>
/// <param name="addParameterMethod"></param>
public class CommandBuilder(Type commandType, Type parameterType, IParameterFactory factory, PropertyInfo commandTextProperty, PropertyInfo parametersProperty, MethodInfo addParameterMethod)
{
    #region 配置
    private readonly Type _commandType = commandType;
    private readonly Type _parameterType = parameterType;
    private readonly IParameterFactory _factory = factory;
    private readonly PropertyInfo _commandTextProperty = commandTextProperty;
    private readonly PropertyInfo _parametersProperty = parametersProperty;
    private readonly MethodInfo _addParameterMethod = addParameterMethod;
    /// <summary>
    /// 命令类型
    /// </summary>
    public Type CommandType 
        => _commandType;
    /// <summary>
    /// 参数类型
    /// </summary>
    public Type ParameterType
        => _parameterType;
    /// <summary>
    /// CommandText
    /// </summary>
    public PropertyInfo CommandTextProperty
        => _commandTextProperty;
    #endregion
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="builder"></param>
    /// <param name="command"></param>
    /// <param name="options"></param>
    /// <param name="parameterNames"></param>
    /// <param name="collect"></param>
    /// <returns></returns>
    /// <exception cref="MissingMemberException"></exception>
    public ParameterExpression Build<TParam>(IEmitBuilder builder, Expression command, IMapperOptions options, IEnumerable<string> parameterNames, IDictionary<string, string> collect)
    {
        var param = builder.Declare<TParam>("param");
        var members = options.MemberCacher.Get(typeof(TParam)).EmitReaders.Values;
        var matcher = options.Recognizer.Matcher;
        var parameters = builder.Declare(_parametersProperty.PropertyType, "parameters");
        // var parameters = command.Parameters;
        builder.Assign(parameters, Expression.Property(EmitHelper.CheckType(command, _commandType), _parametersProperty));
        foreach (var parameterName in parameterNames)
        {
            var member = members.FirstOrDefault(m => matcher.Match(m.Name, parameterName))
                ?? throw new MissingMemberException(parameterName);
            AddParameter(builder, parameters, _factory.Create(builder, parameterName, member.Read(param)));
        }
        //BuildCollect(builder, command, param);
        if (collect.Count == 0)
            return param;
        // In查询参数,需要用子参数改写sql
        var commandText = Expression.Property(command, _commandTextProperty);
        var sql = builder.Declare<string>("sql");
        // var sql = command.CommandText;
        builder.Assign(sql, commandText);        
        // StringBuilder items;
        var items = builder.Declare<StringBuilder>("items");
        foreach (var parameterName in collect.Keys)
        {
            var member = members.FirstOrDefault(m => matcher.Match(m.Name, parameterName))
                ?? throw new MissingMemberException(parameterName);
            var placeHold = Expression.Constant(collect[parameterName]!, typeof(string));
            var travel = TraveItems(builder, param, member, parameterName, placeHold, parameters, items);
            builder.Add(travel);
            builder.Assign(sql, Expression.Call(null, _replaceItemsMethod, sql, placeHold, items));
        }
        // command.CommandText = sql;
        builder.Assign(commandText, sql);
        return param;
    }
    /// <summary>
    /// 遍历子参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="param"></param>
    /// <param name="member"></param>
    /// <param name="parameterName"></param>
    /// <param name="placeHold"></param>
    /// <param name="parameters"></param>
    /// <param name="items"></param>
    /// <returns></returns>
    /// <exception cref="MissingMemberException"></exception>
    public Expression TraveItems(IEmitBuilder builder, Expression param, IEmitMemberReader member, string parameterName, Expression placeHold, Expression parameters, Expression items)
    {
        var valuesType = member.ValueType;
        var values = builder.Declare(valuesType, "values");
        //var collect = param.Member;
        builder.Assign(values, member.Read(param));
        var prefix = Expression.Constant(parameterName, typeof(string));
        //var placeHold = Expression.Constant(collect[parameterName]!, typeof(string));

        //items = new StringBuilder();
        builder.Assign(items, Expression.New(typeof(StringBuilder)));
        var itemScope = builder.CreateScope();
        var container = CollectionContainer.Instance;
        Expression travel;
        if (valuesType.IsArray)
        {
            travel = ArrayVisitor.Travel(builder, values, (index, item) => CheckIndex(itemScope, _factory.GetCollectBuilder(item.Type), parameters, items, prefix, placeHold, index, item));
        }
        else if (container.DictionaryCacher.Validate(valuesType, out var dictionaryBundle))
        {
            var sourceVisitor = container.VisitorCacher.GetByDictionary(valuesType, dictionaryBundle);
            travel = sourceVisitor.Travel(builder, values, (item) => CheckEnumerable(itemScope, _factory.GetCollectBuilder(item.Type), parameters, items, prefix, placeHold, item));
        }
        else if (container.ListCacher.Validate(valuesType, out var listBundle))
        {
            travel = ListVisitor.Travel(builder, values, listBundle.Count, listBundle.Items, (index, item) => CheckIndex(itemScope, _factory.GetCollectBuilder(item.Type), parameters, items, prefix, placeHold, index, item));
        }
        else if (container.EnumerableCacher.Validate(valuesType, out var enumerableBundle))
        {
            travel = EnumerableVisitor.Travel(builder, values, enumerableBundle.ElementType, enumerableBundle.EnumeratorType, enumerableBundle.GetEnumeratorMethod, enumerableBundle.MoveNextMethod, enumerableBundle.CurrentProperty, (item) => CheckEnumerable(itemScope, _factory.GetCollectBuilder(item.Type), parameters, items, prefix, placeHold, item));
        }
        else
        {
            throw new MissingMemberException(parameterName);
        }
        return travel;
    }
    /// <summary>
    /// 通过索引遍历
    /// </summary>
    /// <param name="itemScope"></param>
    /// <param name="parameterBuilder"></param>
    /// <param name="parameters"></param>
    /// <param name="items"></param>
    /// <param name="prefix"></param>
    /// <param name="placeHold"></param>
    /// <param name="index"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    public Expression CheckIndex(EmitScopeBuilder itemScope, ICollectParameterBuilder parameterBuilder, Expression parameters, Expression items, Expression prefix, Expression placeHold, Expression index, Expression item)
    {
        // var parameter = parameterFactory.CreateIndex(prefix, index, item);
        // parameters.Add(parameter);     
        AddParameter(itemScope, parameters, parameterBuilder.CreateIndex(itemScope, prefix, index, item));
        //items.Add(placeHold).Add(index);
        itemScope.Add(Expression.Call(null, _checkItemMethod, items, placeHold, index));
        return itemScope.Create();
    }
    /// <summary>
    /// 遍历
    /// </summary>
    /// <param name="itemScope"></param>
    /// <param name="parameterBuilder"></param>
    /// <param name="parameters"></param>
    /// <param name="items"></param>
    /// <param name="prefix"></param>
    /// <param name="placeHold"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    public Expression CheckEnumerable(EmitScopeBuilder itemScope, ICollectParameterBuilder parameterBuilder, Expression parameters, Expression items, Expression prefix, Expression placeHold, Expression item)
    {
        var builder = itemScope.Owner;
        // var index = 0;
        var index = builder.Declare<int>("index");
        builder.Assign(index, Expression.Constant(0));
        // var parameter = parameterFactory.CreateIndex(prefix, index, item);
        // parameters.Add(parameter);     
        AddParameter(itemScope, parameters, parameterBuilder.CreateIndex(itemScope, prefix, index, item));
        //items.Add(placeHold).Add(index);
        itemScope.Add(Expression.Call(null, _checkItemMethod, items, placeHold, index));
        // i++;
        itemScope.Add(Expression.PostIncrementAssign(index));
        return itemScope.Create();
    }
    /// <summary>
    /// 添加参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="parameters"></param>
    /// <param name="parameter"></param>
    public void AddParameter(IEmitBuilder builder, Expression parameters, Expression parameter)
    {
        // parameters.Add(parameter);
        builder.Add(Expression.Call(parameters, _addParameterMethod, parameter));
    }
    /// <summary>
    /// 拼接子参数
    /// </summary>
    /// <param name="items"></param>
    /// <param name="placeHold"></param>
    /// <param name="index"></param>
    private static void CheckItem(StringBuilder items, string placeHold, int index)
    {
        if(index == 0)
            items.Append('(');
        else
            items.Append(',');
        items.Append(placeHold)
                .Append(index);
    }
    /// <summary>
    /// 替换子参数
    /// </summary>
    /// <param name="sql"></param>
    /// <param name="placeHold"></param>
    /// <param name="items"></param>
    /// <returns></returns>
    private static string ReplaceItems(string sql, string placeHold, StringBuilder items)
    {
        if(items.Length < 2)
            return sql.Replace(placeHold, "()");
        items.Append(')');
        return sql.Replace(placeHold, items.ToString());
    }
    /// <summary>
    /// 创建命令构造器
    /// </summary>
    /// <param name="commandType"></param>
    /// <param name="parameterType"></param>
    /// <param name="factory"></param>
    /// <returns></returns>
    internal static CommandBuilder Create(Type commandType, Type parameterType, IParameterFactory factory)
    {
        var bindings = BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var commandTextProperty = commandType.GetProperty("CommandText", bindings) ?? _commandTextProperty0;
        var parametersProperty = commandType.GetProperty("Parameters", bindings) ?? _parametersProperty0;
        var parametersType = parametersProperty.PropertyType;
        var addParameterMethod = parametersType.GetMethod("Add", [parameterType]) ?? _addParameterMethod0;
        return new CommandBuilder(commandType, parameterType, factory, commandTextProperty, parametersProperty, addParameterMethod);
    }
    /// <summary>
    /// 创建命令构造器
    /// </summary>
    /// <param name="command"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    internal static CommandBuilder Create(DbCommand command, Type parameterType)
         => Create(command.GetType(), parameterType, ParameterFactory.Create(command, parameterType));
    /// <summary>
    /// 创建命令构造器
    /// </summary>
    /// <param name="command"></param>
    /// <param name="parameter"></param>
    /// <returns></returns>
    internal static CommandBuilder Create(DbCommand command, DbParameter parameter)
        => Create(command, parameter.GetType());
    /// <summary>
    /// 创建命令构造器
    /// </summary>
    /// <param name="command"></param>
    /// <param name="factory"></param>
    /// <returns></returns>
    internal static CommandBuilder Create(DbCommand command, IParameterFactory factory)
        => Create(command.GetType(), command.CreateParameter().GetType(), factory);
    /// <summary>
    /// 创建命令构造器
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public static CommandBuilder Create(DbCommand command)
        => Create(command, command.CreateParameter());
    #region 反射
    private static readonly PropertyInfo
        _commandTextProperty0 = EmitHelper.GetPropertyInfo((DbCommand command) => command.CommandText),
        _parametersProperty0 = EmitHelper.GetPropertyInfo((DbCommand command) => command.Parameters);
    private static readonly MethodInfo
        _addParameterMethod0 = EmitHelper.GetActionMethodInfo((DbParameterCollection parameters, DbParameter parameter) => parameters.Add(parameter)),
        _checkItemMethod = EmitHelper.GetActionMethodInfo((StringBuilder items) => CheckItem(items, "@Id", 1)),
        _replaceItemsMethod = EmitHelper.GetActionMethodInfo((string sql, StringBuilder items) => ReplaceItems(sql, "@Id", items));
    #endregion
}
