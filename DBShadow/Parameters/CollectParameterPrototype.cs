using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Linq.Expressions;

namespace DBShadow.Parameters;

/// <summary>
/// 集合参数原型
/// </summary>
/// <param name="original"></param>
/// <param name="cached"></param>
/// <param name="cloneConverter"></param>
public class CollectParameterPrototype(ParameterBuilder original, ConstantExpression cached, IEmitConverter cloneConverter)
    : ICollectParameterBuilder
{
    internal CollectParameterPrototype(ParameterBuilder original, object cached, IEmitConverter cloneConverter)
        : this(original, Expression.Constant(cached, cached.GetType()), cloneConverter)
    {
    }
    #region 配置
    private readonly ParameterBuilder _original = original;
    private readonly ConstantExpression _cached = cached;
    private readonly IEmitConverter _cloneConverter = cloneConverter;
    /// <summary>
    /// 原型缓存
    /// </summary>
    public ConstantExpression Cached
        => _cached;
    /// <summary>
    /// 复制转化器
    /// </summary>
    public IEmitConverter CloneConverter
        => _cloneConverter;
    #endregion
    #region ICollectParameterBuilder
    /// <inheritdoc />
    public Expression CreateIndex(IEmitBuilder builder, Expression prefix, Expression index, Expression value)
    {
        // var parameter = _cached.Clone();
        var parameter = builder.Temp(_cached.Type, _cloneConverter.Convert(_cached));
        // var parameterName = prefix + index;
        var parameterName = ParameterBuilder.GetParameterName(prefix, index);
        // parameter.ParameterName = parameterName;
        _original.SetParameterName(builder, parameter, parameterName);
        // parameter.Value = value;
        _original.SetValue(builder, parameter, value);
        return parameter;
    }
    #endregion
}
