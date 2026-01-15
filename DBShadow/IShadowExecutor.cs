using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;
using ShadowSql.SingleSelect;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow;

/// <summary>
/// 执行器
/// </summary>
public interface IShadowExecutor
{
    #region ExecuteAsync
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <param name="sql"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> ExecuteAsync(IExecuteSql sql, CancellationToken token = default);
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="sql"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> ExecuteAsync<TParam>(IExecuteSql sql, TParam param, CancellationToken token = default);
    #endregion
    #region GetScalarAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<TValue> GetScalarAsync<TValue>(ISelect select, CancellationToken token = default);
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<TValue> GetScalarAsync<TParam, TValue>(ISelect select, TParam param, CancellationToken token = default);
    #endregion
    #region CountAsync
    #region ITableView
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="view"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> CountAsync(ITableView view, CancellationToken token = default);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> CountAsync<TParam>(ITableView view, TParam param, CancellationToken token = default);
    #endregion
    #region CountSelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> CountAsync(CountSelect select, CancellationToken token = default);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> CountAsync<TParam>(CountSelect select, TParam param, CancellationToken token = default);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> CountAsync(ISelect select, CancellationToken token = default);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<int> CountAsync<TParam>(ISelect select, TParam param, CancellationToken token = default);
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
    Task<long> LongCountAsync(ITableView view, CancellationToken token = default);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<long> LongCountAsync<TParam>(ITableView view, TParam param, CancellationToken token = default);
    #endregion
    #region CountSelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<long> LongCountAsync(CountSelect select, CancellationToken token = default);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<long> LongCountAsync<TParam>(CountSelect select, TParam param, CancellationToken token = default);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<long> LongCountAsync(ISelect select, CancellationToken token = default);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<long> LongCountAsync<TParam>(ISelect select, TParam param, CancellationToken token = default);
    #endregion
    #endregion
    #region GetFirstAsync
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<TEntity?> GetFirstAsync<TEntity>(ISelect select, CancellationToken token = default);
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<TEntity?> GetFirstAsync<TParam, TEntity>(ISelect select, TParam param, CancellationToken token = default);
    #endregion
    #region QueryAsync
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <param name="select"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    IAsyncEnumerable<TEntity> QueryAsync<TEntity>(ISelect select, CancellationToken token = default);
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    IAsyncEnumerable<TEntity> QueryAsync<TParam, TEntity>(ISelect select, TParam param, CancellationToken token = default);
    #endregion
}
