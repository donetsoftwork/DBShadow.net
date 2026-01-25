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
public abstract class ParamScalarBase<TParam>(string commandText, Action<DbCommand, TParam> prepareAction)
    : SqlHelper<TParam>(commandText, prepareAction)
{
    #region ScalarCoreAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="source"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    protected async Task<TValue> ScalarCoreAsync<TValue>(ISqlSource source, TParam param, CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        var command = commandWrapped.Original;
        //Prepare(command, param);
        _prepareAction(command, param);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var reader = await source.ExecuteReaderAsync(command, source.RowBehavior, token)
#else
        using var reader = await source.ExecuteReaderAsync(command, source.RowBehavior, token)
#endif
            .ConfigureAwait(false);
        if (await reader.ReadAsync(token).ConfigureAwait(false))
            return ReadValue<TValue>(reader, 0);
        return default!;
    }
    #endregion
}
