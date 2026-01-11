using DBShadow.Cachers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace DBShadow.Execute;

/// <summary>
/// SQL工具类
/// </summary>
/// <param name="commandText"></param>
public class SqlHelper(string commandText)
{
    #region 配置
    /// <summary>
    /// sql文本
    /// </summary>
    protected readonly string _commandText = commandText;
    /// <summary>
    /// sql文本
    /// </summary>
    public string CommandText
        => _commandText;
    #endregion
    /// <summary>
    /// 读取值
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="reader"></param>
    /// <param name="ordinal"></param>
    /// <returns></returns>
    public static TValue ReadValue<TValue>(DbDataReader reader, int ordinal = 0)
        => reader.IsDBNull(ordinal) ? default! : reader.GetFieldValue<TValue>(ordinal);
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="command"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static async Task<TValue> ExecuteScalarAsync<TValue>(DbCommand command, CancellationToken token = default)
    {
        await CheckState(command.Connection);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
#else
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
#endif
            .ConfigureAwait(false);

        if (await reader.ReadAsync(token).ConfigureAwait(false))
            return ReadValue<TValue>(reader, 0);
        return default!;
    }
    /// <summary>
    /// 检查数据库连接状态
    /// </summary>
    /// <param name="connection"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static async Task CheckState(DbConnection? connection)
    {
#if NET7_0_OR_GREATER
        ArgumentNullException.ThrowIfNull(connection, nameof(connection));
#else
        if (connection is null)
            throw new ArgumentNullException(nameof(connection));
#endif
        if (connection.State == ConnectionState.Open)
            return;
        await connection.OpenAsync()
            .ConfigureAwait(false);
    }
    #region GetFirstAsync
    /// <summary>
    /// 获取第一行
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="command"></param>
    /// <param name="readFunc"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static async Task<TEntity?> GetFirstAsync<TEntity>(DbCommand command, Func<DbDataReader, TEntity> readFunc, CancellationToken token = default)
    {
        await CheckState(command.Connection);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
#else
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, token)
#endif
         .ConfigureAwait(false);

        if (await reader.ReadAsync(token).ConfigureAwait(false))
            return readFunc(reader);
        return default!;
    }
    #endregion
    #region QueryAsync
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="command"></param>
    /// <param name="readFunc"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static async IAsyncEnumerable<TEntity> QueryAsync<TEntity>(DbCommand command, Func<DbDataReader, TEntity> readFunc, [EnumeratorCancellation] CancellationToken token = default)
    {
        await CheckState(command.Connection);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, token)
#else
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, token)
#endif
            .ConfigureAwait(false);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return readFunc(reader);
    }
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="command"></param>
    /// <param name="readResult"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static async IAsyncEnumerable<TEntity> QueryAsync<TEntity>(DbCommand command, ReadResultCacher<TEntity> readResult, [EnumeratorCancellation] CancellationToken token = default)
    {
        await CheckState(command.Connection);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, token)
#else
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, token)
#endif
            .ConfigureAwait(false);
        var readFunc = readResult.GetFunc(reader);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return readFunc(reader);
    }
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TPrimitive"></typeparam>
    /// <param name="command"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public static async IAsyncEnumerable<TPrimitive> QueryAsync<TPrimitive>(DbCommand command, [EnumeratorCancellation] CancellationToken token = default)
    {
        await CheckState(command.Connection);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, token)
#else
        using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleResult, token)
#endif
            .ConfigureAwait(false);
        while (await reader.ReadAsync(token).ConfigureAwait(false))
            yield return ReadValue<TPrimitive>(reader, 0);
    }
    #endregion
}