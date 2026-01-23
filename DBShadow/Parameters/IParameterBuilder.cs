using PocoEmit.Builders;
using System;
using System.Linq.Expressions;

namespace DBShadow.Parameters;

/// <summary>
/// 参数构造器
/// </summary>
public interface IParameterBuilder
{
    ///// <summary>
    ///// 构造参数
    ///// </summary>
    ///// <param name="name"></param>
    ///// <param name="valueType"></param>
    ///// <param name="value"></param>
    ///// <returns></returns>
    //DbParameter Create(string name, Type valueType, object value);
    /// <summary>
    /// 构造参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="name"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    Expression Create(IEmitBuilder builder, string name, Expression value);
}
