using DBShadow.Cachers;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq.Expressions;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Parameters;

/// <summary>
/// 参数原型缓存构造器
/// </summary>
public class CloneParameterBuilder(ParameterBuilder original, ParameterFactory factory, IEmitConverter cloneConverter)
    : IParameterBuilder
{
    /// <summary>
    /// 参数原型缓存构造器
    /// </summary>
    /// <param name="factory"></param>
    /// <param name="cloneConverter"></param>
    public CloneParameterBuilder(ParameterFactory factory, IEmitConverter cloneConverter)
        : this(factory.ParameterBuilder, factory, cloneConverter)
    {
    }
    #region 配置
    private readonly ParameterBuilder _original = original;
    private readonly ParameterFactory _factory = factory;
    private readonly IEmitConverter _cloneConverter = cloneConverter;
    private readonly Dictionary<NameTypedCacheKey, DbParameter> _protoTypes = [];
#if NET9_0_OR_GREATER
    private readonly Lock _lock = new();
#endif
    /// <summary>
    /// 原始工厂
    /// </summary>
    public ParameterFactory Factory
        => _factory;
    /// <summary>
    /// 复制转化器
    /// </summary>
    public IEmitConverter CloneConverter
        => _cloneConverter;
    #endregion
    #region IParameterBuilder
    /// <inheritdoc />
    public Expression Create(IEmitBuilder builder, string name, Expression value)
    {
        object cached = GetProtoType(name, value.Type);
        var parameterType = cached.GetType();
        // var parameter = protoType.Clone();
        var parameter = builder.Temp(parameterType, _cloneConverter.Convert(Expression.Constant(cached, parameterType)));
        // parameter.Value = value;
        _original.SetValue(builder, parameter, value);
        return parameter;
    }
    #endregion
    /// <summary>
    /// 获取原型缓存
    /// </summary>
    /// <param name="name"></param>
    /// <param name="valueType"></param>
    /// <returns></returns>
    public DbParameter GetProtoType(string name, Type valueType)
    {
        var key = new NameTypedCacheKey(name, valueType);
        if (_protoTypes.TryGetValue(key, out var cached))
            return cached;
#if NET9_0_OR_GREATER
        lock (_lock)
#else
        lock (_protoTypes)
#endif
        {
            if (_protoTypes.TryGetValue(key, out cached))
                return cached;
            return _protoTypes[key] = _factory.CreateParameter(name, valueType);
        }
    }
}
