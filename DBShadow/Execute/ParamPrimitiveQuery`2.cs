using Hand.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 含参查询Sql
/// </summary>
/// <typeparam name="TParam"></typeparam>
/// <typeparam name="TValue"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
public class ParamPrimitiveQuery<TParam, TValue>(string commandText, Action<DbCommand, TParam> prepareAction)
    : SqlHelper<TParam>(commandText, prepareAction)
    , IParamQuery<TParam, TValue>
{
    #region GetFirstAsync
    /// <inheritdoc />
    public async Task<TValue?> GetFirstAsync(ISqlSource source, TParam param, CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        var cmd = commandWrapped.Original;
        Prepare(cmd, param);
        return await ExecuteScalarAsync<TValue?>(commandWrapped.Original, token);
    }
    #endregion
    #region QueryAsync
    /// <inheritdoc />
    public async IAsyncEnumerable<TValue> QueryAsync(ISqlSource source, TParam param, [EnumeratorCancellation] CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        var cmd = commandWrapped.Original;
        Prepare(cmd, param);
        await foreach (var item in QueryAsync<TValue>(cmd, token))
            yield return item;
    }
    #endregion
}
