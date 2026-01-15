using PocoEmit;
using PocoEmit.Builders;
using PocoEmit.Collections.Visitors;
using PocoEmit.Configuration;
using PocoEmit.Members;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace DBShadow.Builders;

/// <summary>
/// 参数构造器
/// </summary>
public static class ParametersBuilder
{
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
    public static ParameterExpression Build<TParam>(IEmitBuilder builder, Expression command, IMapperOptions options, IEnumerable<string> parameterNames, IDictionary<string, string> collect)
    {
        var param = builder.Declare<TParam>("param");
        var members = options.MemberCacher.Get(typeof(TParam)).EmitReaders.Values;
        var matcher = options.Recognizer.Matcher;
        var parameters = builder.Declare<DbParameterCollection>("parameters");
        // var parameters = command.Parameters;
        builder.Assign(parameters, Expression.Property(command, _parametersProperty));
        foreach (var parameterName in parameterNames)
        {
            var member = members.FirstOrDefault(m => matcher.Match(m.Name, parameterName))
                ?? throw new MissingMemberException(parameterName);
            CreateParameter(builder, command, parameters, Expression.Constant(parameterName), member.Read(param));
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
            var travel = TraveItems(builder, command, param, member, parameterName, placeHold, parameters, items);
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
    /// <param name="command"></param>
    /// <param name="param"></param>
    /// <param name="member"></param>
    /// <param name="parameterName"></param>
    /// <param name="placeHold"></param>
    /// <param name="parameters"></param>
    /// <param name="items"></param>
    /// <returns></returns>
    /// <exception cref="MissingMemberException"></exception>
    public static Expression TraveItems(IEmitBuilder builder, Expression command, Expression param, IEmitMemberReader member, string parameterName, Expression placeHold, Expression parameters, Expression items)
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
            travel = ArrayVisitor.Travel(builder, values, (index, item) => CheckIndex(itemScope, command, parameters, items, prefix, placeHold, index, item));
        }
        else if (container.DictionaryCacher.Validate(valuesType, out var dictionaryBundle))
        {
            var sourceVisitor = container.VisitorCacher.GetByDictionary(valuesType, dictionaryBundle);
            travel = sourceVisitor.Travel(builder, values, (item) => CheckEnumerable(itemScope, command, parameters, items, prefix, placeHold, item));
        }
        else if (container.ListCacher.Validate(valuesType, out var listBundle))
        {
            travel = ListVisitor.Travel(builder, values, listBundle.Count, listBundle.Items, (index, item) => CheckIndex(itemScope, command, parameters, items, prefix, placeHold, index, item));
        }
        else if (container.EnumerableCacher.Validate(valuesType, out var enumerableBundle))
        {
            travel = EnumerableVisitor.Travel(builder, values, enumerableBundle.ElementType, enumerableBundle.EnumeratorType, enumerableBundle.GetEnumeratorMethod, enumerableBundle.MoveNextMethod, enumerableBundle.CurrentProperty, (item) => CheckEnumerable(itemScope, command, parameters, items, prefix, placeHold, item));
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
    /// <param name="command"></param>
    /// <param name="parameters"></param>
    /// <param name="items"></param>
    /// <param name="prefix"></param>
    /// <param name="placeHold"></param>
    /// <param name="index"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    public static Expression CheckIndex(EmitScopeBuilder itemScope, Expression command, Expression parameters, Expression items, Expression prefix, Expression placeHold, Expression index, Expression item)
    {
        //var name = builder.Declare<string>("name");
        //builder.Assign(name, Expression.Call(null, _getItemParameterNameMethod, prefix, index));
        // var name = prefix + i;
        // var value = item;        
        CreateParameter(itemScope, command, parameters, Expression.Call(null, _getItemParameterNameMethod, prefix, index), item);
        //items.Add(placeHold).Add(index);
        itemScope.Add(Expression.Call(null, _checkItemMethod, items, placeHold, index));
        return itemScope.Create();
    }
    /// <summary>
    /// 遍历
    /// </summary>
    /// <param name="itemScope"></param>
    /// <param name="command"></param>
    /// <param name="parameters"></param>
    /// <param name="items"></param>
    /// <param name="prefix"></param>
    /// <param name="placeHold"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    public static Expression CheckEnumerable(EmitScopeBuilder itemScope, Expression command, Expression parameters, Expression items, Expression prefix, Expression placeHold, Expression item)
    {
        var builder = itemScope.Owner;
        // var index = 0;
        var index = builder.Declare<int>("index");
        builder.Assign(index, Expression.Constant(0));
        //var name = builder.Declare<string>("name");
        //builder.Assign(name, Expression.Call(null, _getItemParameterNameMethod, prefix, index));
        // var name = prefix + i;
        // var value = item;        
        CreateParameter(itemScope, command, parameters, Expression.Call(null, _getItemParameterNameMethod, prefix, index), item);
        //items.Add(placeHold).Add(index);
        itemScope.Add(Expression.Call(null, _checkItemMethod, items, placeHold, index));
        // i++;
        itemScope.Add(Expression.PostIncrementAssign(index));
        return itemScope.Create();
    }
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="command"></param>
    /// <param name="parameters"></param>
    /// <param name="name"></param>
    /// <param name="value"></param>
    public static void CreateParameter(IEmitBuilder builder, Expression command, Expression parameters, Expression name, Expression value)
    {
        // var parameter = command.CreateParameter();
        var parameter = builder.Temp<DbParameter>(Expression.Call(command, _createParameterMethod));
        var dbType = CheckDbType(value.Type);
        //  parameter.DbType = dbType;
        builder.Add(Expression.Call(parameter, _setParameterDbType, Expression.Constant(dbType)));
        // parameter.ParameterName = name;
        builder.Add(Expression.Call(parameter, _setParameterNameMethod, name));
        // parameter.Value = value;
        builder.Add(Expression.Call(parameter, _setParameterValueMethod, EmitHelper.CheckType(value, typeof(object))));
        // parameters.Add(parameter);
        builder.Add(Expression.Call(parameters, _addParameterMethod, parameter));
    }
    /// <summary>
    /// 获取子参数名
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static string GetItemParameterName(string prefix, int index)
        => prefix + index.ToString();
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
    /// 获取数据库类型
    /// </summary>
    /// <param name="valueType"></param>
    /// <returns></returns>
    public static DbType CheckDbType(Type valueType)
    {
        if (valueType.IsArray)
            return DbType.Binary;
        var typeCode = Type.GetTypeCode(valueType);
        return typeCode switch
        {
            TypeCode.Byte => DbType.Byte,
            TypeCode.SByte => DbType.SByte,
            TypeCode.Int16 => DbType.Int16,
            TypeCode.UInt16 => DbType.UInt16,
            TypeCode.Int32 => DbType.Int32,
            TypeCode.UInt32 => DbType.UInt32,
            TypeCode.Int64 => DbType.Int64,
            TypeCode.UInt64 => DbType.UInt64,
            TypeCode.Single => DbType.Single,
            TypeCode.Double => DbType.Double,
            TypeCode.Decimal => DbType.Decimal,
            TypeCode.Boolean => DbType.Boolean,
            TypeCode.String => DbType.String,
            TypeCode.Char => DbType.StringFixedLength,
            TypeCode.DateTime => DbType.DateTime,
            _ => DbType.Object,
        };
    }
    #region 反射
    private static readonly PropertyInfo
        _commandTextProperty = EmitHelper.GetPropertyInfo((DbCommand command) => command.CommandText),
        _parametersProperty = EmitHelper.GetPropertyInfo((DbCommand command) => command.Parameters);
    private static readonly MethodInfo
        _addParameterMethod = EmitHelper.GetActionMethodInfo((DbParameterCollection parameters, DbParameter parameter) => parameters.Add(parameter)),
        _createParameterMethod = EmitHelper.GetActionMethodInfo((DbCommand command) => command.CreateParameter()),
        _setParameterDbType = EmitHelper.GetPropertyInfo((DbParameter parameter) => parameter.DbType).SetMethod!,
        _setParameterNameMethod = EmitHelper.GetPropertyInfo((DbParameter parameter) => parameter.ParameterName).SetMethod!,
        _setParameterValueMethod = EmitHelper.GetPropertyInfo((DbParameter parameter) => parameter.Value).SetMethod!,
        _getItemParameterNameMethod = EmitHelper.GetActionMethodInfo(() => GetItemParameterName("Id", 1)),
        _checkItemMethod = EmitHelper.GetActionMethodInfo((StringBuilder items) => CheckItem(items, "@Id", 1)),
        _replaceItemsMethod = EmitHelper.GetActionMethodInfo((string sql, StringBuilder items) => ReplaceItems(sql, "@Id", items));
    #endregion

}
