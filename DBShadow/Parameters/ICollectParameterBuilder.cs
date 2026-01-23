using PocoEmit.Builders;
using System.Linq.Expressions;

namespace DBShadow.Parameters;

/// <summary>
/// 集合参数
/// </summary>
public interface ICollectParameterBuilder
{
    /// <summary>
    /// 构造子参数
    /// </summary>
    /// <param name="builder"></param>
    /// <param name="prefix"></param>
    /// <param name="index"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    Expression CreateIndex(IEmitBuilder builder, Expression prefix, Expression index, Expression value);
}
