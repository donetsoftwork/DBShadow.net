using DBShadow.Cachers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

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
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TValue ReadValue<TValue>(DbDataReader reader, int ordinal = 0)
        => reader.IsDBNull(ordinal) ? default! : reader.GetFieldValue<TValue>(ordinal);
    ///// <summary>
    ///// 获取第一行第一列
    ///// </summary>
    ///// <typeparam name="TValue"></typeparam>
    ///// <param name="reader"></param>
    ///// <param name="token"></param>
    ///// <returns></returns>
    //public static async Task<TValue> ExecuteScalarAsync<TValue>(DbDataReader reader, CancellationToken token = default)
    //{
    //    if (await reader.ReadAsync(token).ConfigureAwait(false))
    //    {
    //        var result = ReadValue<TValue>(reader, 0);
    //        //while (await reader.ReadAsync(token).ConfigureAwait(false)) { /* ignore rows after the first */ }
    //        return result;
    //    }
    //    return default!;
    //}
    //    /// <summary>
    //    /// 检查数据库连接状态
    //    /// </summary>
    //    /// <param name="connection"></param>
    //    /// <param name="token"></param>
    //    /// <returns></returns>
    //    /// <exception cref="ArgumentNullException"></exception>
    //    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    //    public static async Task CheckState(DbConnection? connection, CancellationToken token = default)
    //    {
    //#if NET7_0_OR_GREATER
    //        ArgumentNullException.ThrowIfNull(connection, nameof(connection));
    //#else
    //        if (connection is null)
    //            throw new ArgumentNullException(nameof(connection));
    //#endif
    //        if (connection.State == ConnectionState.Closed)
    //            await connection.OpenAsync(token).ConfigureAwait(false);
    //    }
//    #region GetFirstAsync
//    /// <summary>
//    /// 获取第一行
//    /// </summary>
//    /// <typeparam name="TEntity"></typeparam>
//    /// <param name="command"></param>
//    /// <param name="behavior"></param>
//    /// <param name="readResult"></param>
//    /// <param name="token"></param>
//    /// <returns></returns>
//    public static async Task<TEntity?> GetFirstAsync<TEntity>(DbCommand command, CommandBehavior behavior, ReadResultCacher<TEntity> readResult, CancellationToken token = default)
//    {
//        //await CheckState(command.Connection, token);
//        await command.Connection!.OpenAsync(token)
//            .ConfigureAwait(false);
//#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
//        await using var reader = await command.ExecuteReaderAsync(behavior, token)
//#else
//        using var reader = await command.ExecuteReaderAsync(behavior, token)
//#endif
//            .ConfigureAwait(false);

//        if (await reader.ReadAsync(token).ConfigureAwait(false))
//        {
//            var readFunc = readResult.GetFunc(reader);
//            var result = readFunc(reader);
//            //while (await reader.ReadAsync(token).ConfigureAwait(false)) { /* ignore rows after the first */ }
//            return result;
//        }
            
//        return default!;
//    }
//    #endregion
//    #region QueryAsync
//    /// <summary>
//    /// 获取多行
//    /// </summary>
//    /// <typeparam name="TEntity"></typeparam>
//    /// <param name="command"></param>
//    /// <param name="behavior"></param>
//    /// <param name="readResult"></param>
//    /// <param name="token"></param>
//    /// <returns></returns>
//    public static async IAsyncEnumerable<TEntity> QueryAsync<TEntity>(DbCommand command, CommandBehavior behavior, ReadResultCacher<TEntity> readResult, [EnumeratorCancellation] CancellationToken token = default)
//    {
//        //await CheckState(command.Connection, token);
//        await command.Connection!.OpenAsync(token)
//            .ConfigureAwait(false);
//#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
//        await using var reader = await command.ExecuteReaderAsync(behavior, token)
//#else
//        using var reader = await command.ExecuteReaderAsync(behavior, token)
//#endif
//            .ConfigureAwait(false);
//        var readFunc = readResult.GetFunc(reader);
//        while (await reader.ReadAsync(token).ConfigureAwait(false))
//            yield return readFunc(reader);
//    }
//    /// <summary>
//    /// 获取多行
//    /// </summary>
//    /// <typeparam name="TPrimitive"></typeparam>
//    /// <param name="command"></param>
//    /// <param name="behavior"></param>
//    /// <param name="token"></param>
//    /// <returns></returns>
//    public static async IAsyncEnumerable<TPrimitive> QueryAsync<TPrimitive>(DbCommand command, CommandBehavior behavior, [EnumeratorCancellation] CancellationToken token = default)
//    {
//        //await CheckState(command.Connection, token);
//        await command.Connection!.OpenAsync(token)
//            .ConfigureAwait(false);
//#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
//        await using var reader = await command.ExecuteReaderAsync(behavior, token)
//#else
//        using var reader = await command.ExecuteReaderAsync(behavior, token)
//#endif
//            .ConfigureAwait(false);
//        while (await reader.ReadAsync(token).ConfigureAwait(false))
//            yield return ReadValue<TPrimitive>(reader, 0);
//    }
//    #endregion
}