using System;

namespace DBShadow.Parameters;

/// <summary>
/// 参数工厂
/// </summary>
public interface IParameterFactory
    : IParameterBuilder
{
    /// <summary>
    /// 获取结合构造器
    /// </summary>
    /// <param name="valueType"></param>
    /// <returns></returns>
    ICollectParameterBuilder GetCollectBuilder(Type valueType);
}
