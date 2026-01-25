using DBShadow;
using DBShadow.Execute;
using DBShadowTests.Supports;
using Hand.Data;
using ShadowSql;

namespace DBShadowTests.Services;

/// <summary>
/// 账户创建服务
/// </summary>
/// <param name="table"></param>
/// <param name="builder"></param>
public class AccountCreateService<TAccount>(AccountTable table, IShadowBuilder builder)
{
    private readonly SqlSource _source = new(builder.DataSource);
    private readonly NonQuery<TAccount> _insertAccountQuery
        = builder.BuildQuery<TAccount>(
            table.ToInsert()
                .Insert(table.Id.Insert())
                .Insert(table.Amount.Insert())
        );

    /// <summary>
    /// 新建账户
    /// </summary>
    /// <param name="account"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task CreateAsync(TAccount account, CancellationToken token = default)
        => _insertAccountQuery.ExecuteAsync(_source, account, token);
}
