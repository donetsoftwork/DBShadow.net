using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Fragments;

namespace DBShadow.Cachers;

/// <summary>
/// 无参执行缓存器
/// </summary>
/// <param name="builder"></param>
public class NonQueryCacher(ShadowBuilder builder)
    : CacheFactoryBase<IExecuteSql, NonQuery>()
{
    #region 配置
    private readonly ShadowBuilder _builder = builder;
    #endregion
    /// <inheritdoc />
    protected override NonQuery CreateNew(in IExecuteSql key)
        => _builder.BuildQuery(key);
}
