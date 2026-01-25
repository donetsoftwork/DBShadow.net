using DBShadowTests.Supports;

namespace DBShadowTests.Services;

/// <summary>
/// 账户修改
/// </summary>
/// <param name="service"></param>
public class AccountModify(AccountModifyService<Account> service)
    : Account
{
    private readonly AccountModifyService<Account> _service = service;
    /// <summary>
    /// 账户修改
    /// </summary>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task ModifyAsync(long amount, CancellationToken token = default)
    {
        Amount = amount;
        return _service.ModifyAsync(this, token);
    }
}
