using Hand.Data;
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 已编译的SQL
/// </summary>
/// <typeparam name="TParam"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
public class NonQuery<TParam>(string commandText, Action<DbCommand, TParam> prepareAction)
    : SqlHelper<TParam>(commandText, prepareAction)
{
    #region ExecuteAsync
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <param name="source">参数</param>
    /// <param name="param">参数</param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<int> ExecuteAsync(ISqlSource source, TParam param, CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        var command = commandWrapped.Original;
        //Prepare(command, param);
        _prepareAction(command, param);
        return await source.ExecuteNonQueryAsync(command, token)
            .ConfigureAwait(false);
    }
    #endregion
}
