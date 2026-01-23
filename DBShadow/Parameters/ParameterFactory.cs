using PocoEmit.Builders;
using PocoEmit.Converters;
using System;
using System.Data;
using System.Data.Common;
using System.Linq.Expressions;
#if !NET7_0_OR_GREATER
using DbDataSource = Hand.Data.StringDataSource;
#endif

namespace DBShadow.Parameters;

/// <summary>
/// 参数工厂
/// </summary>
/// <param name="parameterBuilder"></param>
/// <param name="command"></param>
public class ParameterFactory(ParameterBuilder parameterBuilder, DbCommand command)
    : IParameterFactory, ICollectParameterBuilder
{
    #region 配置
    private readonly DbCommand _command = command;
    private readonly ParameterBuilder _parameterBuilder = parameterBuilder;
    /// <summary>
    /// 参数构造器
    /// </summary>
    public ParameterBuilder ParameterBuilder
        => _parameterBuilder;
    #endregion
    #region CreateParameter
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="valueType"></param>
    /// <returns></returns>
    public DbParameter CreateParameter(Type valueType)
    {
        var parameter = New();
        parameter.DbType = CheckDbTypeCore(valueType);
        return parameter;
    }
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="name"></param>
    /// <param name="valueType"></param>
    /// <returns></returns>
    public DbParameter CreateParameter(string name, Type valueType)
    {
        var parameter = CreateParameter(valueType);
        parameter.ParameterName = name;
        return parameter;
    }
    #endregion
    #region IParameterFactory
    #region IParameterBuilder
    /// <inheritdoc />
    public Expression Create(IEmitBuilder builder, string name, Expression value)
        => Create(builder, Expression.Constant(name), value);
    #endregion
    ICollectParameterBuilder IParameterFactory.GetCollectBuilder(Type valueType)
        => this;
    #endregion
    #region CreateIndex
    #region ICollectParameterBuilder
    /// <inheritdoc />
    public Expression CreateIndex(IEmitBuilder builder, Expression prefix, Expression index, Expression value)
        => Create(builder, ParameterBuilder.GetParameterName(prefix, index), value);
    #endregion
    #endregion
    #region Parameter
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="parameterName"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    public Expression Create(IEmitBuilder builder, Expression parameterName, Expression value)
    {
        // var parameter = command.CreateParameter();
        // parameter.ParameterName = parameterName;
        var parameter = _parameterBuilder.New(builder, parameterName);
        // parameter.DbType = dbType;
        _parameterBuilder.SetDbType(builder, parameter, CheckDbTypeCore(value.Type));
        // parameter.Value = value;
        _parameterBuilder.SetValue(builder, parameter, value);
        return parameter;
    }
    #endregion
    #region Create
    /// <summary>
    /// 创建参数工厂
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public static ParameterFactory Create(DbCommand command)
        => Create(command, command.CreateParameter().GetType());
    /// <summary>
    /// 创建参数工厂
    /// </summary>
    /// <param name="command"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    internal static ParameterFactory Create(DbCommand command, Type parameterType)
        => new(ParameterBuilder.Create(command, parameterType), command);
    #endregion
    #region CloneParameter
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <param name="source"></param>
    /// <returns></returns>
    public static IParameterFactory CloneParameter(DbDataSource source)
        => CloneParameter(source.CreateConnection());
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <param name="connection"></param>
    /// <returns></returns>
    public static IParameterFactory CloneParameter(DbConnection connection)
        => CloneParameter(connection.CreateCommand());
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <param name="command"></param>
    /// <returns></returns>
    public static IParameterFactory CloneParameter(DbCommand command)
        => CloneParameter(command, command.CreateParameter().GetType());
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <param name="command"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    internal static IParameterFactory CloneParameter(DbCommand command, Type parameterType)
        => CloneParameter(Create(command, parameterType), parameterType);
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <param name="original"></param>
    /// <returns></returns>
    public static IParameterFactory CloneParameter(ParameterFactory original)
        => CloneParameter(original, original.ParameterBuilder.ParameterType);
    /// <summary>
    /// 复制参数
    /// </summary>
    /// <param name="original"></param>
    /// <param name="parameterType"></param>
    /// <returns></returns>
    internal static IParameterFactory CloneParameter(ParameterFactory original, Type parameterType)
    {
        var cloner = CloneConverter.GetCloner(parameterType);
        if (cloner is null)
            return original;
        var parameterBuilder = new CloneParameterBuilder(original, cloner);
        var collectParameterBuilder = new CloneCollectParameterBuilder(original, cloner);
        return new CloneParameterFactory(parameterBuilder, collectParameterBuilder);
    }
    #endregion
    /// <summary>
    /// 构造新对象
    /// </summary>
    /// <returns></returns>
    protected virtual DbParameter New()
        => _command.CreateParameter();
    /// <summary>
    /// 处理数据库类型(预留扩展处理特殊需求)
    /// </summary>
    /// <param name="valueType"></param>
    protected virtual DbType CheckDbTypeCore(Type valueType)
        => CheckDbType(valueType);
    /// <summary>
    /// 默认数据库类型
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
}
