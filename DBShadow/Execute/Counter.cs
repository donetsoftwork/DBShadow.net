using Hand.Data;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 计数Sql
/// </summary>
/// <param name="commandText"></param>
public class Counter(string commandText)
    : ScalarBase(commandText)
{
    #region CountAsync
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync(ISqlSource source, CancellationToken token = default)
        => ScalarCoreAsync<int>(source, token);
    #endregion
    #region CountAsync
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync(ISqlSource source, CancellationToken token = default)
        => ScalarCoreAsync<long>(source, token);
    #endregion
}
