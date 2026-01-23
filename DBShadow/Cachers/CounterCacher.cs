using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Identifiers;

namespace DBShadow.Cachers;

/// <summary>
/// 无参执行缓存器
/// </summary>
/// <param name="builder"></param>
public class CounterCacher(ShadowBuilder builder)
    : CacheFactoryBase<ITableView, Counter>()
{
    #region 配置
    private readonly ShadowBuilder _builder = builder;
    #endregion
    /// <inheritdoc />
    protected override Counter CreateNew(in ITableView key)
        => _builder.BuildCounter(key);
}
