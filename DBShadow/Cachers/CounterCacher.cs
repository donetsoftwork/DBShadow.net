using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Engines;
using ShadowSql.Identifiers;

namespace DBShadow.Cachers;

/// <summary>
/// 无参执行缓存器
/// </summary>
/// <param name="engine"></param>
/// <param name="capacity"></param>
public class CounterCacher(ISqlEngine engine, int capacity = 128)
    : CacheFactoryBase<ITableView, Counter>()
{
    #region 配置
    private readonly ISqlEngine _engine = engine;
    private readonly int _capacity = capacity;
    /// <summary>
    /// 数据库引擎
    /// </summary>
    public ISqlEngine Engine
        => _engine;
    /// <summary>
    /// 
    /// </summary>
    public int Capacity
        => _capacity;
    #endregion
    /// <inheritdoc />
    protected override Counter CreateNew(in ITableView key)
        => _engine.BuildCounter(key, _capacity);
}
