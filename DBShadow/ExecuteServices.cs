using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;
using ShadowSql.SingleSelect;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow;

/// <summary>
/// 执行扩展方法
/// </summary>
public static partial class CompileServices
{
    #region ExecuteAsync
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <param name="sql">sql</param>
    /// <param name="executor">执行器</param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> ExecuteAsync(this IExecuteSql sql, IShadowExecutor executor, CancellationToken token = default)
        => executor.ExecuteAsync(sql, token);
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <param name="sql">sql</param>
    /// <param name="executor">执行器</param>
    /// <param name="param">参数</param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> ExecuteAsync<TParam>(this IExecuteSql sql, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.ExecuteAsync(sql, param, token);
    #endregion
    #region GetScalarAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<TValue> GetScalarAsync<TValue>(this ISelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.GetScalarAsync<TValue>(select, token);
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<TValue> GetScalarAsync<TParam, TValue>(this ISelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.GetScalarAsync<TParam, TValue>(select, param, token);
    #endregion
    #region CountAsync
    #region ITableView
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="view"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> CountAsync(this ITableView view, IShadowExecutor executor, CancellationToken token = default)
        => executor.CountAsync(view, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> CountAsync<TParam>(this ITableView view, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.CountAsync(view, param, token);
    #endregion
    #region CountSelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> CountAsync(this CountSelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.CountAsync(select, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> CountAsync<TParam>(this CountSelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.CountAsync(select, param, token);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> CountAsync(this ISelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.CountAsync(select.Original, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<int> CountAsync<TParam>(this ISelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.CountAsync(select.Original, param, token);
    #endregion
    #endregion
    #region LongCountAsync
    #region ITableView
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="view"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<long> LongCountAsync(this ITableView view, IShadowExecutor executor, CancellationToken token = default)
        => executor.LongCountAsync(view, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<long> LongCountAsync<TParam>(this ITableView view, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.LongCountAsync(view, param, token);
    #endregion
    #region CountSelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<long> LongCountAsync(this CountSelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.LongCountAsync(select, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<long> LongCountAsync<TParam>(this CountSelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.LongCountAsync(select, param, token);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<long> LongCountAsync(this ISelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.LongCountAsync(select.Original, token);
    /// <summary>
    /// 计数
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<long> LongCountAsync<TParam>(this ISelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.LongCountAsync(select.Original, param, token);
    #endregion
    #endregion
    #region GetFirstAsync
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<TEntity?> GetFirstAsync<TEntity>(this ISelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.GetFirstAsync<TEntity>(select, token);
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static Task<TEntity?> GetFirstAsync<TParam, TEntity>(this ISelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.GetFirstAsync<TParam, TEntity>(select, param, token);
    #endregion
    #region QueryAsync
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static IAsyncEnumerable<TEntity> QueryAsync<TEntity>(this ISelect select, IShadowExecutor executor, CancellationToken token = default)
        => executor.QueryAsync<TEntity>(select, token);
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="executor"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static IAsyncEnumerable<TEntity> QueryAsync<TParam, TEntity>(this ISelect select, IShadowExecutor executor, TParam param, CancellationToken token = default)
        => executor.QueryAsync<TParam, TEntity>(select, param, token);
    #endregion
}
