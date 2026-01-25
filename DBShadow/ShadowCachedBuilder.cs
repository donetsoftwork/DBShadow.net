using DBShadow.Cachers;
using DBShadow.Execute;
using ShadowSql.Fragments;
using ShadowSql.Select;
using ShadowSql.Identifiers;
#if NET7_0_OR_GREATER
using System.Data.Common;
#else
using DbDataSource = Hand.Data.StringDataSource;
#endif

namespace DBShadow;

/// <summary>
/// 缓存编译器
/// </summary>
/// <param name="original"></param>
public sealed class ShadowCachedBuilder(ShadowBuilder original)
    : IShadowBuilder
{
    #region 配置
    private readonly ShadowBuilder _original = original;
    private readonly NonQueryCacher _executeNonQuery = new(original);
    private readonly NonQuery2Cacher _executeNonQuery2 = new(original);
    private readonly ScalarCacher _executeScalar = new(original);
    private readonly ParamScalarCacher _executeScalar2 = new(original);
    private readonly CounterCacher _counterCacher = new(original);
    private readonly ParamCounterCacher _paramCounterCacher = new(original);
    private readonly ExecuteQueryCacher _executeQueryCacher = new(original);
    private readonly ParamQueryCacher _executeParamQueryCacher = new(original);
    #endregion
    #region IShadowBuilder
    /// <inheritdoc />
    public DbDataSource DataSource
        => _original.DataSource;
    /// <inheritdoc />
    public NonQuery BuildQuery(IExecuteSql sql)
        => _executeNonQuery.Get(sql);
    /// <inheritdoc />
    public NonQuery<TParam> BuildQuery<TParam>(IExecuteSql sql)
        => _executeNonQuery2.GetQuery<TParam>(sql);
    /// <inheritdoc />
    public Scalar BuildScalar(ISelect sql)
        => _executeScalar.Get(sql);
    /// <inheritdoc />
    public ParamScalar<TParam> BuildScalar<TParam>(ISelect sql)
        => _executeScalar2.GetScalar<TParam>(sql);
    /// <inheritdoc />
    public Counter BuildCounter(ITableView view)
        => _counterCacher.Get(view);
    /// <inheritdoc />
    public ParamCounter<TParam> BuildCounter<TParam>(ITableView view)
        => _paramCounterCacher.GetCounter<TParam>(view);
    /// <inheritdoc />
    public IQuery<TEntity> BuildResult<TEntity>(ISelect select)
        => _executeQueryCacher.GetQuery<TEntity>(select);
    /// <inheritdoc />
    public IParamQuery<TParam, TEntity> BuildResult<TParam, TEntity>(ISelect select)
        => _executeParamQueryCacher.GetQuery<TParam, TEntity>(select);
    /// <inheritdoc />
    public ShadowExecutor ToExecutor(int? commandTimeout = null)
        => new(this, new Hand.Data.SqlSource(_original.DataSource, commandTimeout));
    #endregion
}
