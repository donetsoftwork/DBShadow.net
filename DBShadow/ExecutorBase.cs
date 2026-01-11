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
public abstract class ExecutorBase(ShadowBuilder builder, ISqlSource source)
{
    #region 配置
    /// <summary>
    /// 执行器
    /// </summary>
    protected readonly ShadowBuilder _builder = builder;
    private readonly ISqlSource _source = source;
    /// <summary>
    /// 数据源
    /// </summary>
    public ISqlSource Source
        => _source;
    /// <summary>
    /// 执行器
    /// </summary>
    public ShadowBuilder Builder
        => _builder;
    #endregion
    #region ExecuteAsync
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <param name="sql"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> ExecuteAsync(IExecuteSql sql, CancellationToken token = default)
        => _builder.BuildQuery(sql)
        .ExecuteAsync(_source, token);
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="sql"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> ExecuteAsync<TParam>(IExecuteSql sql, TParam param, CancellationToken token = default)
        => _builder.BuildQuery<TParam>(sql)
        .ExecuteAsync(_source, param, token);
    #endregion
    #region GetScalarAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<TValue> GetScalarAsync<TValue>(ISelect select, CancellationToken token = default)
        => _builder.BuildScalar(select)
        .GetScalarAsync<TValue>(_source, token);
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<TValue> GetScalarAsync<TParam, TValue>(ISelect select, TParam param, CancellationToken token = default)
        => _builder.BuildScalar<TParam>(select)
        .GetScalarAsync<TValue>(_source, param, token);
    #endregion
    #region CountAsync
    #region ITableView
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="view"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync(ITableView view, CancellationToken token = default)
        => _builder.BuildCounter(view)
        .CountAsync(_source, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync<TParam>(ITableView view, TParam param, CancellationToken token = default)
        => _builder.BuildCounter<TParam>(view)
        .CountAsync(_source, param, token);
    #endregion
    #region CountSelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync(CountSelect select, CancellationToken token = default)
        => _builder.BuildScalar(select)
        .GetScalarAsync<int>(_source, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync<TParam>(CountSelect select, TParam param, CancellationToken token = default)
        => _builder.BuildScalar<TParam>(select)
        .GetScalarAsync<int>(_source, param, token);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync(ISelect select, CancellationToken token = default)
        => CountAsync(select.Original, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync<TParam>(ISelect select, TParam param, CancellationToken token = default)
        => CountAsync(select.Original, param, token);
    #endregion
    #endregion
    #region LongCountAsync
    #region ITableView
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="view"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync(ITableView view, CancellationToken token = default)
        => _builder.BuildCounter(view)
        .LongCountAsync(_source, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync<TParam>(ITableView view, TParam param, CancellationToken token = default)
        => _builder.BuildCounter<TParam>(view)
        .LongCountAsync(_source, param, token);
    #endregion
    #region CountSelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync(CountSelect select, CancellationToken token = default)
        => _builder.BuildScalar(select)
        .GetScalarAsync<long>(_source, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync<TParam>(CountSelect select, TParam param, CancellationToken token = default)
        => _builder.BuildScalar<TParam>(select)
        .GetScalarAsync<long>(_source, param, token);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync(ISelect select, CancellationToken token = default)
        => LongCountAsync(select.Original, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync<TParam>(ISelect select, TParam param, CancellationToken token = default)
        => LongCountAsync(select.Original, param, token);
    #endregion
    #endregion
    #region GetFirstAsync
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<TEntity?> GetFirstAsync<TEntity>(ISelect select, CancellationToken token = default)
        => _builder.BuildResult<TEntity>(select)
        .GetFirstAsync(_source, token);
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<TEntity?> GetFirstAsync<TParam, TEntity>(ISelect select, TParam param, CancellationToken token = default)
        => _builder.BuildResult<TParam, TEntity>(select)
        .GetFirstAsync(_source, param, token);
    #endregion
    #region QueryAsync
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public IAsyncEnumerable<TEntity> QueryAsync<TEntity>(ISelect select, CancellationToken token = default)
        => _builder.BuildResult<TEntity>(select)
        .QueryAsync(_source, token);
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public IAsyncEnumerable<TEntity> QueryAsync<TParam, TEntity>(ISelect select, TParam param, CancellationToken token = default)
        => _builder.BuildResult<TParam, TEntity>(select)
        .QueryAsync(_source, param, token);
    #endregion
}
