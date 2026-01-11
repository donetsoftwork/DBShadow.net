using Hand.Data;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 无参查询
/// </summary>
/// <typeparam name="TEntity"></typeparam>
public interface IQuery<TEntity>
{
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    Task<TEntity?> GetFirstAsync(ISqlSource source, CancellationToken token = default);
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    IAsyncEnumerable<TEntity> QueryAsync(ISqlSource source, CancellationToken token = default);
}
