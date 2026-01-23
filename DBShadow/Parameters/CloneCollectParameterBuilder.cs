using PocoEmit.Converters;
using System;
using System.Collections.Generic;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Parameters;

/// <summary>
/// 集合参数原型缓存构造器
/// </summary>
public class CloneCollectParameterBuilder(ParameterBuilder original, ParameterFactory factory, IEmitConverter cloneConverter)
{
    /// <summary>
    /// 集合参数原型缓存构造器
    /// </summary>
    /// <param name="factory"></param>
    /// <param name="cloneConverter"></param>
    public CloneCollectParameterBuilder(ParameterFactory factory, IEmitConverter cloneConverter)
        : this(factory.ParameterBuilder, factory, cloneConverter)
    {
    }
    #region 配置
    private readonly ParameterBuilder _original = original;
    private readonly ParameterFactory _factory = factory;
    private readonly IEmitConverter _cloneConverter = cloneConverter;
    private readonly Dictionary<Type, CollectParameterPrototype> _protoTypes = [];
#if NET9_0_OR_GREATER
    private readonly Lock _lock = new();
#endif
    /// <summary>
    /// 原始工厂
    /// </summary>
    public ParameterFactory Original
        => _factory;
    /// <summary>
    /// 复制转化器
    /// </summary>
    public IEmitConverter CloneConverter
        => _cloneConverter;
    #endregion
    /// <summary>
    /// 获取原型缓存
    /// </summary>
    /// <param name="valueType"></param>
    /// <returns></returns>
    public CollectParameterPrototype GetProtoType(Type valueType)
    {
        if (_protoTypes.TryGetValue(valueType, out var protoType))
            return protoType;
#if NET9_0_OR_GREATER
        lock (_lock)
#else
        lock (_protoTypes)
#endif
        {
            if (_protoTypes.TryGetValue(valueType, out protoType))
                return protoType;
            var parameter = _factory.CreateParameter(valueType);
            return _protoTypes[valueType] = new(_original, parameter, _cloneConverter);
        }
    }
}
