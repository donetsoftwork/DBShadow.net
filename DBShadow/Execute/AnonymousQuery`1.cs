using DBShadow.Cachers;
using Hand.Data;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 无参匿名字段查询Sql
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <param name="commandText"></param>
/// <param name="readResult"></param>
public class AnonymousQuery<TEntity>(string commandText, ReadResultCacher<TEntity> readResult)
    : SqlHelper(commandText)
    , IQuery<TEntity>
{
    #region 配置
    private readonly ReadResultCacher<TEntity> _readResult = readResult;
    /// <summary>
    /// 读取结果
    /// </summary>
    public ReadResultCacher<TEntity> ReadResult
        => _readResult;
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
            return _readResult.Read(reader);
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
        var readFunc = _readResult.GetFunc(reader);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return readFunc(reader);
    }
    #endregion
}
