using Hand.Data;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 查询Sql
/// </summary>
/// <param name="commandText"></param>
public abstract class ScalarBase(string commandText)
    : SqlHelper(commandText)
{
    #region ExecuteScalarAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    protected async Task<TValue> ScalarCoreAsync<TValue>(ISqlSource source, CancellationToken token = default)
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
    #endregion;
}
