using PocoEmit.Configuration;
using DBShadow.Cachers;
using DBShadow.Execute;
using ShadowSql.Engines;
using ShadowSql.Fragments;
using ShadowSql.Select;
using ShadowSql.Identifiers;

namespace DBShadow;

/// <summary>
/// 缓存执行器
/// </summary>
/// <param name="engine"></param>
/// <param name="options"></param>
/// <param name="capacity"></param>
public class ShadowCachedBuilder(ISqlEngine engine, IMapperOptions options, int capacity = 128)
    : ShadowBuilder(engine, options, capacity)
{
    #region 配置
    private readonly NonQueryCacher _executeNonQuery = new(engine, capacity);
    private readonly NonQuery2Cacher _executeNonQuery2 = new(engine, options, capacity);
    private readonly ScalarCacher _executeScalar = new(engine, capacity);
    private readonly ParamScalarCacher _executeScalar2 = new(engine, options, capacity);
    private readonly CounterCacher _counterCacher = new(engine, capacity);
    private readonly ParamCounterCacher _paramCounterCacher = new(engine, options, capacity);
    private readonly ExecuteQueryCacher _executeQueryCacher = new(engine, options, capacity);
    private readonly ParamQueryCacher _executeParamQueryCacher = new(engine, options, capacity);
    #endregion
    #region Build
    /// <inheritdoc />
    public override NonQuery BuildQuery(IExecuteSql sql)
        => _executeNonQuery.Get(sql);
    /// <inheritdoc />
    public override NonQuery<TParam> BuildQuery<TParam>(IExecuteSql sql)
        => _executeNonQuery2.GetQuery<TParam>(sql);
    /// <inheritdoc />
    public override Scalar BuildScalar(ISelect sql)
        => _executeScalar.Get(sql);
    /// <inheritdoc />
    public override ParamScalar<TParam> BuildScalar<TParam>(ISelect sql)
        => _executeScalar2.GetScalar<TParam>(sql);
    /// <inheritdoc />
    public override Counter BuildCounter(ITableView view)
        => _counterCacher.Get(view);
    /// <inheritdoc />
    public override ParamCounter<TParam> BuildCounter<TParam>(ITableView view)
        => _paramCounterCacher.GetCounter<TParam>(view);
    /// <inheritdoc />
    public override IQuery<TEntity> BuildResult<TEntity>(ISelect select)
        => _executeQueryCacher.GetQuery<TEntity>(select);
    /// <inheritdoc />
    public override IParamQuery<TParam, TEntity> BuildResult<TParam, TEntity>(ISelect select)
        => _executeParamQueryCacher.GetQuery<TParam, TEntity>(select);
    #endregion
}
