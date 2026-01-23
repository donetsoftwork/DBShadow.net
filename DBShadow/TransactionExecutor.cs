using Hand.Data;
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
using System.Threading;
using System.Threading.Tasks;
#endif

namespace DBShadow;

/// <summary>
/// 事务执行器
/// </summary>
/// <param name="builder"></param>
/// <param name="source"></param>
public class TransactionExecutor(IShadowBuilder builder, TransactionSource source)
    : ExecutorBase(builder, source)
    , ITransaction
{
    #region 配置
    private readonly TransactionSource _source = source;
    /// <summary>
    /// 数据源
    /// </summary>
    public new TransactionSource Source
        => _source;
    #endregion
    #region ITransaction
    /// <summary>
    /// 提交事务
    /// </summary>
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    public ValueTask CommitAsync(CancellationToken cancellationToken = default)
        => _source.CommitAsync(cancellationToken);
#else
    public void Commit()
        => _source.Commit();
#endif
    /// <summary>
    /// 回滚事务
    /// </summary>
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    public ValueTask RollbackAsync(CancellationToken cancellationToken = default)
        => _source.RollbackAsync(cancellationToken);
#else
    public void Rollback()
        => _source.Rollback();
#endif
    /// <inheritdoc/>
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
    public ValueTask DisposeAsync()
        => _source.DisposeAsync();
#else
    public void Dispose()
        => _source.Dispose();
#endif
    #endregion
}
