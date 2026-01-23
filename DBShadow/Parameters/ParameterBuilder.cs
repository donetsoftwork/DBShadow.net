using Hand.Reflection;
using PocoEmit;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System;
using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
using System.Reflection;

namespace DBShadow.Parameters;

/// <summary>
/// 参数构造器基类
/// </summary>
/// <param name="parameterType"></param>
/// <param name="setParameterNameMethod"></param>
/// <param name="setDbTypeMethod"></param>
/// <param name="setValueMethod"></param>
public abstract class ParameterBuilder(Type parameterType, MethodInfo setParameterNameMethod, MethodInfo setDbTypeMethod, MethodInfo setValueMethod)
{
    #region 配置
    /// <summary>
    /// 参数类型
    /// </summary>
    protected readonly Type _parameterType = parameterType;
    /// <summary>
    /// 设置参数名方法
    /// </summary>
    private readonly MethodInfo _setParameterNameMethod = setParameterNameMethod;
    /// <summary>
    /// 设置参数数据库类型方法
    /// </summary>
    private readonly MethodInfo _setDbTypeMethod = setDbTypeMethod;
    /// <summary>
    /// 设置参数值方法
    /// </summary>
    private readonly MethodInfo _setValueMethod = setValueMethod;
    /// <summary>
    /// 参数类型
    /// </summary>
    public Type ParameterType 
        => _parameterType;
    #endregion
    /// <summary>
    /// 构造新参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="parameterName"></param>
    /// <returns></returns>
    public abstract Expression New(IEmitBuilder builder, Expression parameterName);
    /// <summary>
    /// 设置参数名
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="parameter"></param>
    /// <param name="parameterName"></param>
    public void SetParameterName(IEmitBuilder builder, Expression parameter, Expression parameterName)
    {
        // parameter.ParameterName = parameterName;
        builder.Add(Expression.Call(parameter, _setParameterNameMethod, parameterName));
    }
    /// <summary>
    /// 设置参数数据库类型
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="parameter"></param>
    /// <param name="dbType"></param>
    public void SetDbType(IEmitBuilder builder, Expression parameter, DbType dbType)
    {
        // parameter.DbType = dbType;
        builder.Add(Expression.Call(parameter, _setDbTypeMethod, Expression.Constant(dbType)));
    }
    /// <summary>
    /// 设置参数值
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="parameter"></param>
    /// <param name="value"></param>
    public void SetValue(IEmitBuilder builder, Expression parameter, Expression value)
    {
        var parameterValue = EmitHelper.CheckType(value, typeof(object));
        if (PairTypeKey.CheckNullCondition(value.Type))
        {
            builder.IfDefault(
                value,
                Expression.Call(parameter, _setValueMethod, Expression.Constant(DBNull.Value)),
                Expression.Call(parameter, _setValueMethod, parameterValue));
        }
        else
        {
            builder.Add(Expression.Call(parameter, _setValueMethod, parameterValue));
        }
    }
    /// <summary>
    /// 获取子参数名
    /// </summary>
    /// <param name="prefix"></param>
    /// <param name="index"></param>
    /// <returns></returns>
    public static Expression GetParameterName(Expression prefix, Expression index)
        // var parameterName = prefix + index;
        => Expression.Call(null, _concatMethod, prefix, Expression.Call(index, SelfMethodConverter.ToStringMethod));
    #region Create
    /// <summary>
    /// 查找参数构造器
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public static ParameterBuilder Create(DbCommand command)
        => Create(command, command.CreateParameter().GetType());
    /// <summary>
    /// 查找参数构造器
    /// </summary>
    /// <param name="command"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    internal static ParameterBuilder Create(DbCommand command, Type parameterType)
    {
        var setParameterNameMethod = CheckParameterNameMethod(parameterType);
        var setParameterDbTypeMethod = CheckDbTypeMethod(parameterType);
        var setParameterValueMethod = CheckValueMethod(parameterType);
        // 优先使用带名称参数的构造函数
        var namedConstructor = parameterType.GetConstructor([typeof(string)]);
        if (namedConstructor is not null)
            return new BuildByNamedConstructor(parameterType, namedConstructor, setParameterNameMethod, setParameterDbTypeMethod, setParameterValueMethod);
        // 其次使用默认构造函数
        var constructor = parameterType.GetConstructor(Type.EmptyTypes);
        if (constructor is not null)
            return new BuildByDefaultConstructor(parameterType, constructor, setParameterNameMethod, setParameterDbTypeMethod, setParameterValueMethod);
        // 最后使用工厂方法
        var commandType = command.GetType();
        var createParameterMethod = CheckCreateParameterMethod(commandType);
        return new BuildByMethod(parameterType, Expression.Constant(command, commandType), createParameterMethod, setParameterNameMethod, setParameterDbTypeMethod, setParameterValueMethod);
    }
    #endregion
    #region 反射
    private static readonly BindingFlags _bindings = BindingFlags.Instance | BindingFlags.DeclaredOnly;
    /// <summary>
    /// 获取创建参数方法
    /// </summary>
    /// <param name="commandType"></param>
    /// <returns></returns>
    public static MethodInfo CheckCreateParameterMethod(Type commandType)
       => commandType.GetMethod(nameof(DbCommand.CreateParameter), Type.EmptyTypes) ?? _createParameterMethod0;
    /// <summary>
    /// 获取参数名设置方法
    /// </summary>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    public static MethodInfo CheckParameterNameMethod(Type parameterType)
        => parameterType.GetProperty(nameof(DbParameter.ParameterName), _bindings)?.SetMethod ?? _setParameterNameMethod0;
    /// <summary>
    /// 获取参数数据库类型设置方法
    /// </summary>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    public static MethodInfo CheckDbTypeMethod(Type parameterType)
        => parameterType.GetProperty(nameof(DbParameter.DbType), _bindings)?.SetMethod ?? _setDbTypeMethod0;
    /// <summary>
    /// 获取参数值设置方法
    /// </summary>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    public static MethodInfo CheckValueMethod(Type parameterType)
        => parameterType.GetProperty(nameof(DbParameter.Value), _bindings)?.SetMethod ?? _setValueMethod0;
    /// <summary>
    /// 反射方法
    /// </summary>
    private static readonly MethodInfo
        // DbCommand.CreateParameter()
        _createParameterMethod0 = EmitHelper.GetActionMethodInfo((DbCommand command) => command.CreateParameter()),
        // DbParameter.ParameterName
        _setParameterNameMethod0 = EmitHelper.GetPropertyInfo((DbParameter parameter) => parameter.ParameterName).SetMethod!,
        // DbParameter.DbType
        _setDbTypeMethod0 = EmitHelper.GetPropertyInfo((DbParameter parameter) => parameter.DbType).SetMethod!,
        // DbParameter.Value
        _setValueMethod0 = EmitHelper.GetPropertyInfo((DbParameter parameter) => parameter.Value).SetMethod!,
        // string.Concat(prefix, index)
        _concatMethod = EmitHelper.GetActionMethodInfo((string prefix) => string.Concat(prefix, "0"));
    #endregion
}
