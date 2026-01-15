using DBShadow.Cachers;
using Hand.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 含参查询Sql
/// </summary>
/// <typeparam name="TParam"></typeparam>
/// <typeparam name="TEntity"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
/// <param name="readResult"></param>
public class AnonymousParamQuery<TParam, TEntity>(string commandText, Action<DbCommand, TParam> prepareAction, ReadResultCacher<TEntity> readResult)
    : SqlHelper<TParam>(commandText, prepareAction)
    , IParamQuery<TParam, TEntity>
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
    public async Task<TEntity?> GetFirstAsync(ISqlSource source, TParam param, CancellationToken token = default)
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
            return _readResult.Read(reader);

        return default!;
    }
    #endregion
    #region QueryAsync
    /// <inheritdoc />
    public async IAsyncEnumerable<TEntity> QueryAsync(ISqlSource source, TParam param, [EnumeratorCancellation] CancellationToken token = default)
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
        await using var reader = await source.ExecuteReaderAsync(command, source.SingleBehavior, token)
#else
        using var reader = await source.ExecuteReaderAsync(command, source.SingleBehavior, token)
#endif
            .ConfigureAwait(false);
        var readFunc = _readResult.GetFunc(reader);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return readFunc(reader);
    }
    #endregion
}
