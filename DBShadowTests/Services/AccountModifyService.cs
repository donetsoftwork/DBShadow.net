using DBShadow;
using DBShadow.Execute;
using DBShadowTests.Supports;
using Hand.Data;
using ShadowSql;

namespace DBShadowTests.Services;

/// <summary>
/// 账户修改服务
/// </summary>
/// <param name="table"></param>
/// <param name="builder"></param>
public class AccountModifyService<TAccount>(AccountTable table, IShadowBuilder builder)
{
    private readonly SqlSource _source = new(builder.DataSource);
    private readonly NonQuery<TAccount> _updateAccountQuery
        = builder.BuildQuery<TAccount>(
            table.ToQuery()
                .And(account => account.Id.Equal())
                .ToUpdate()
                .Set(account => account.Amount.Assign())
        );

    /// <summary>
    /// 新建账户
    /// </summary>
    /// <param name="account"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task ModifyAsync(TAccount account, CancellationToken token = default)
        => _updateAccountQuery.ExecuteAsync(_source, account, token);
}
