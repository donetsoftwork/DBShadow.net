using Hand.Cache;
using DBShadow.Execute;
using ShadowSql.Engines;
using ShadowSql.Select;

namespace DBShadow.Cachers;

/// <summary>
/// 无参执行缓存器
/// </summary>
/// <param name="engine"></param>
/// <param name="capacity"></param>
public class ScalarCacher(ISqlEngine engine, int capacity = 128)
    : CacheFactoryBase<ISelect, Scalar>()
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
    protected override Scalar CreateNew(in ISelect key)
        => _engine.BuildScalar(key, _capacity);
}
