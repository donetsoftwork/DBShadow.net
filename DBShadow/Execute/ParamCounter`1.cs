using Hand.Data;
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 含参查询SQL
/// </summary>
/// <typeparam name="TParam"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
public class ParamCounter<TParam>(string commandText, Action<DbCommand, TParam> prepareAction)
    : ParamScalarBase<TParam>(commandText, prepareAction)
{
    #region CountAsync
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="source"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<int> CountAsync(ISqlSource source, TParam param, CancellationToken token = default)
        => ScalarCoreAsync<int>(source, param, token);
    #endregion
    #region CountAsync
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="source"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<long> LongCountAsync(ISqlSource source, TParam param, CancellationToken token = default)
        => ScalarCoreAsync<long>(source, param, token);
    #endregion
}
