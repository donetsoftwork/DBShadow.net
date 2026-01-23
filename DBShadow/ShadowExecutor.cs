using Hand.Data;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow;

/// <summary>
/// 执行器
/// </summary>
/// <param name="builder"></param>
/// <param name="source"></param>
public class ShadowExecutor(IShadowBuilder builder, SqlSource source)
    : ExecutorBase(builder, source)
{
    #region 配置
    private readonly SqlSource _source = source;   
    /// <summary>
    /// 数据源
    /// </summary>
    public new SqlSource Source
        => _source;
    #endregion
    #region BeginTransaction
    /// <summary>
    /// 开启事务
    /// </summary>
    /// <param name="commandTimeout"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<TransactionExecutor> BeginTransaction(int? commandTimeout = null, CancellationToken token = default)
    {
        var source = await _source.BeginTransaction(commandTimeout, token);
        return new TransactionExecutor(_builder, source);
    }
    /// <summary>
    /// 开启事务
    /// </summary>
    /// <param name="level"></param>
    /// <param name="commandTimeout"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public async Task<TransactionExecutor> BeginTransaction(IsolationLevel level, int? commandTimeout = null, CancellationToken token = default)
    {
        var source = await _source.BeginTransaction(level, commandTimeout, token);
        return new TransactionExecutor(_builder, source);
    }
    #endregion
}
