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
/// <param name="readResult"></param>
public class Query<TEntity>(string commandText, Func<DbDataReader, TEntity> readResult)
    : SqlHelper(commandText)
    , IQuery<TEntity>
{
    #region 配置
    private readonly Func<DbDataReader, TEntity> _readResult = readResult;
    /// <summary>
    /// 读取委托
    /// </summary>
    public Func<DbDataReader, TEntity> ReadResult
        => _readResult;
    #endregion
    #region GetFirstAsync
    /// <inheritdoc />
    public async Task<TEntity?> GetFirstAsync(ISqlSource source, CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);        
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        return await GetFirstAsync(commandWrapped.Original, _readResult, token);
    }
    #endregion
    #region QueryAsync
    /// <inheritdoc />
    public async IAsyncEnumerable<TEntity> QueryAsync(ISqlSource source, [EnumeratorCancellation] CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);        
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        await foreach (var item in QueryAsync(commandWrapped.Original, _readResult, token))
            yield return item;
    }
    #endregion
}
