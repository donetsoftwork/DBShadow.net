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
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        return await ExecuteScalarAsync<TValue?>(commandWrapped.Original, token);
    }
    #endregion
    #region QueryAsync
    /// <inheritdoc />
    public async IAsyncEnumerable<TValue> QueryAsync(ISqlSource source, [EnumeratorCancellation] CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        await foreach (var item in QueryAsync<TValue>(commandWrapped.Original, token))
            yield return item;
    }
    #endregion
}
