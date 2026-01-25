using Hand.Data;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace DBShadow.Execute;

/// <summary>
/// 无参查询Sql
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <param name="commandText"></param>
/// <param name="readFunc"></param>
public class Query<TEntity>(string commandText, Func<DbDataReader, TEntity> readFunc)
    : SqlHelper(commandText)
    , IQuery<TEntity>
{
    #region 配置
    private readonly Func<DbDataReader, TEntity> _readFunc = readFunc;
    /// <summary>
    /// 读取委托
    /// </summary>
    public Func<DbDataReader, TEntity> ReadFunc
        => _readFunc;
    #endregion
    #region GetFirstAsync
    /// <inheritdoc />
    public async Task<TEntity?> GetFirstAsync(ISqlSource source, CancellationToken token = default)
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
            return _readFunc(reader);
        return default!;
    }
    #endregion
    #region QueryAsync
    /// <inheritdoc />
    public async IAsyncEnumerable<TEntity> QueryAsync(ISqlSource source, [EnumeratorCancellation] CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
        await using var reader = await source.ExecuteReaderAsync(commandWrapped.Original, source.RowBehavior, token)
#else
        using var commandWrapped = source.CreateCommand(_commandText);
        using var reader = await source.ExecuteReaderAsync(commandWrapped.Original, source.RowBehavior, token)
#endif
            .ConfigureAwait(false);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return _readFunc(reader);
    }
    #endregion
}
