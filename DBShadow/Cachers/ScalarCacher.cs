using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Select;

namespace DBShadow.Cachers;

/// <summary>
/// 无参执行缓存器
/// </summary>
/// <param name="builder"></param>
public class ScalarCacher(ShadowBuilder builder)
    : CacheFactoryBase<ISelect, Scalar>()
{
    #region 配置
    private readonly ShadowBuilder _builder = builder;
    #endregion
    /// <inheritdoc />
    protected override Scalar CreateNew(in ISelect key)
        => _builder.BuildScalar(key);
}
