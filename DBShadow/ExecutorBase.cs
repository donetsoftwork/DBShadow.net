using Hand.Data;
using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;
using ShadowSql.SingleSelect;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow;

/// <summary>
/// 执行器基类
/// </summary>
/// <param name="builder"></param>
/// <param name="source"></param>
public abstract class ExecutorBase(IShadowBuilder builder, ISqlSource source)
    : IShadowExecutor
{
    #region 配置
    /// <summary>
    /// 执行器
    /// </summary>
    protected readonly IShadowBuilder _builder = builder;
    private readonly ISqlSource _source = source;
    /// <summary>
    /// 数据源
    /// </summary>
    public ISqlSource Source
        => _source;
    /// <summary>
    /// 执行器
    /// </summary>
    public IShadowBuilder Builder
        => _builder;
    #endregion
    #region ExecuteAsync
    /// <inheritdoc/>
    public Task<int> ExecuteAsync(IExecuteSql sql, CancellationToken token = default)
        => _builder.BuildQuery(sql)
        .ExecuteAsync(_source, token);
    /// <inheritdoc/>
    public Task<int> ExecuteAsync<TParam>(IExecuteSql sql, TParam param, CancellationToken token = default)
        => _builder.BuildQuery<TParam>(sql)
        .ExecuteAsync(_source, param, token);
    #endregion
    #region GetScalarAsync
    /// <inheritdoc/>
    public Task<TValue> GetScalarAsync<TValue>(ISelect select, CancellationToken token = default)
        => _builder.BuildScalar(select)
        .GetScalarAsync<TValue>(_source, token);
    /// <inheritdoc/>
    public Task<TValue> GetScalarAsync<TParam, TValue>(ISelect select, TParam param, CancellationToken token = default)
        => _builder.BuildScalar<TParam>(select)
        .GetScalarAsync<TValue>(_source, param, token);
    #endregion
    #region CountAsync
    #region ITableView
    /// <inheritdoc/>
    public Task<int> CountAsync(ITableView view, CancellationToken token = default)
        => _builder.BuildCounter(view)
        .CountAsync(_source, token);
    /// <inheritdoc/>
    public Task<int> CountAsync<TParam>(ITableView view, TParam param, CancellationToken token = default)
        => _builder.BuildCounter<TParam>(view)
        .CountAsync(_source, param, token);
    #endregion
    #region CountSelect
    /// <inheritdoc/>
    public Task<int> CountAsync(CountSelect select, CancellationToken token = default)
        => _builder.BuildScalar(select)
        .GetScalarAsync<int>(_source, token);
    /// <inheritdoc/>
    public Task<int> CountAsync<TParam>(CountSelect select, TParam param, CancellationToken token = default)
        => _builder.BuildScalar<TParam>(select)
        .GetScalarAsync<int>(_source, param, token);
    #endregion
    #region ISelect
    /// <inheritdoc/>
    public Task<int> CountAsync(ISelect select, CancellationToken token = default)
        => CountAsync(select.Original, token);
    /// <inheritdoc/>
    public Task<int> CountAsync<TParam>(ISelect select, TParam param, CancellationToken token = default)
        => CountAsync(select.Original, param, token);
    #endregion
    #endregion
    #region LongCountAsync
    #region ITableView
    /// <inheritdoc/>
    public Task<long> LongCountAsync(ITableView view, CancellationToken token = default)
        => _builder.BuildCounter(view)
        .LongCountAsync(_source, token);
    /// <inheritdoc/>
    public Task<long> LongCountAsync<TParam>(ITableView view, TParam param, CancellationToken token = default)
        => _builder.BuildCounter<TParam>(view)
        .LongCountAsync(_source, param, token);
    #endregion
    #region CountSelect
    /// <inheritdoc/>
    public Task<long> LongCountAsync(CountSelect select, CancellationToken token = default)
        => _builder.BuildScalar(select)
        .GetScalarAsync<long>(_source, token);
    /// <inheritdoc/>
    public Task<long> LongCountAsync<TParam>(CountSelect select, TParam param, CancellationToken token = default)
        => _builder.BuildScalar<TParam>(select)
        .GetScalarAsync<long>(_source, param, token);
    #endregion
    #region ISelect
    /// <inheritdoc/>
    public Task<long> LongCountAsync(ISelect select, CancellationToken token = default)
        => LongCountAsync(select.Original, token);
    /// <inheritdoc/>
    public Task<long> LongCountAsync<TParam>(ISelect select, TParam param, CancellationToken token = default)
        => LongCountAsync(select.Original, param, token);
    #endregion
    #endregion
    #region GetFirstAsync
    /// <inheritdoc/>
    public Task<TEntity?> GetFirstAsync<TEntity>(ISelect select, CancellationToken token = default)
        => _builder.BuildResult<TEntity>(select)
        .GetFirstAsync(_source, token);
    /// <inheritdoc/>
    public Task<TEntity?> GetFirstAsync<TParam, TEntity>(ISelect select, TParam param, CancellationToken token = default)
        => _builder.BuildResult<TParam, TEntity>(select)
        .GetFirstAsync(_source, param, token);
    #endregion
    #region QueryAsync
    /// <inheritdoc/>
    public IAsyncEnumerable<TEntity> QueryAsync<TEntity>(ISelect select, CancellationToken token = default)
        => _builder.BuildResult<TEntity>(select)
        .QueryAsync(_source, token);
    /// <inheritdoc/>
    public IAsyncEnumerable<TEntity> QueryAsync<TParam, TEntity>(ISelect select, TParam param, CancellationToken token = default)
        => _builder.BuildResult<TParam, TEntity>(select)
        .QueryAsync(_source, param, token);
    #endregion
}
