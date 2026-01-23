using PocoEmit.Builders;
using System;
using System.Linq.Expressions;

namespace DBShadow.Parameters;

/// <summary>
/// 参数复制工厂
/// </summary>
public sealed class CloneParameterFactory(CloneParameterBuilder parameter, CloneCollectParameterBuilder collectParameter)
    : IParameterFactory
{
    #region 配置
    private readonly CloneParameterBuilder _parameter = parameter;
    private readonly CloneCollectParameterBuilder _collectParameter = collectParameter;
    #endregion
    #region IParameterBuilder
    /// <inheritdoc />
    public Expression Create(IEmitBuilder builder, string name, Expression value)
        => _parameter.Create(builder, name, value);
    #endregion
    /// <inheritdoc />
    public ICollectParameterBuilder GetCollectBuilder(Type valueType)
        => _collectParameter.GetProtoType(valueType);
}
