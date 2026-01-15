using Hand.Data;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 无参查询Sql
/// </summary>
/// <typeparam name="TValue"></typeparam>
/// <param name="commandText"></param>
public class PrimitiveQuery<TValue>(string commandText)
    : SqlHelper(commandText)
    , IQuery<TValue>
{
    #region GetFirstAsync
    /// <inheritdoc />
    public async Task<TValue?> GetFirstAsync(ISqlSource source, CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
        await using var reader = await source.ExecuteReaderAsync(commandWrapped.Original, source.RowBehavior, token)
#else
        using var commandWrapped = source.CreateCommand(_commandText);
        using var reader = await source.ExecuteReaderAsync(commandWrapped.Original, source.RowBehavior, token)
#endif
            .ConfigureAwait(false);
        if (await reader.ReadAsync(token).ConfigureAwait(false))
            return ReadValue<TValue>(reader, 0);
        return default!;
    }
    #endregion
    #region QueryAsync
    /// <inheritdoc />
    public async IAsyncEnumerable<TValue> QueryAsync(ISqlSource source, [EnumeratorCancellation] CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
        await using var reader = await source.ExecuteReaderAsync(commandWrapped.Original, source.SingleBehavior, token)
#else
        using var commandWrapped = source.CreateCommand(_commandText);
        using var reader = await source.ExecuteReaderAsync(commandWrapped.Original, source.SingleBehavior, token)
#endif
            .ConfigureAwait(false);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return ReadValue<TValue>(reader, 0);
    }
    #endregion
}
