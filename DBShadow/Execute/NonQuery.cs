using Hand.Data;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 执行SQL
/// </summary>
/// <param name="commandText"></param>
public class NonQuery(string commandText)
    : SqlHelper(commandText)
{
    /// <summary>
    /// 异步执行
    /// </summary>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<int> ExecuteAsync(ISqlSource source, CancellationToken token = default)
    {
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var commandWrapped = source.CreateCommand(_commandText);
#else
        using var commandWrapped = source.CreateCommand(_commandText);
#endif
        var command = commandWrapped.Original;
        await CheckState(command.Connection);
        return await command.ExecuteNonQueryAsync(token)
            .ConfigureAwait(false);
    }
}
