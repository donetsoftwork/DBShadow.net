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
/// <typeparam name="TEntity"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
/// <param name="readResult"></param>
public class ParamQuery<TParam, TEntity>(string commandText, Action<DbCommand, TParam> prepareAction, Func<DbDataReader, TEntity> readResult)
    : SqlHelper<TParam>(commandText, prepareAction)
    , IParamQuery<TParam, TEntity>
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
    public async Task<TEntity?> GetFirstAsync(ISqlSource source, TParam param,  CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);        
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        var cmd = commandWrapped.Original;
        Prepare(cmd, param);
        return await GetFirstAsync(cmd, _readResult, token);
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
        var cmd = commandWrapped.Original;
        Prepare(cmd, param);
        await foreach (var item in QueryAsync(cmd, _readResult, token))
            yield return item;
    }
#endregion
}
