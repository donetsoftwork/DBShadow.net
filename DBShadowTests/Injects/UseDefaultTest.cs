using DBShadow;
using DBShadowTests.Services;
using DBShadowTests.Supports;
using PocoEmit;
using Xunit.Abstractions;

namespace DBShadowTests.Injects;

public class UseDefaultTest(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    private static readonly IMapper _mapper = Mapper.Create(); 
    private static readonly IShadowBuilder _builder = ShadowBuilder.CreateCache(_mapper, _engine, _dataSource);
    private static readonly AccountTable _table = new();
    private static readonly AccountCreateService<Account> _createService = new(_table, _builder);
    private static readonly AccountGetService<long, Account> _accountService = new(_table, _builder);
    private static readonly AccountGetService<Account, AccountModify> _accountService2 = new(_table, _builder);
    private static readonly AccountModifyService<Account> _modifyService = new(_table, _builder);

    [Fact]
    public async Task Get()
    {
        _mapper.UseDefault(_modifyService);

        await using var resource = new TableResource<AccountTable>(SqliteExecutor, _table);
        await resource.InitAsync();
        var accountNew = new Account { Id = 1L, Amount = 1000L };
        await _createService.CreateAsync(accountNew);

        var accountModify = await _accountService2.GetAsync(accountNew);
        Assert.NotNull(accountModify);
        Assert.Equal(1L, accountModify.Id);
        Assert.Equal(1000L, accountModify.Amount);
        await accountModify.ModifyAsync(500L);
        var account = await _accountService.GetAsync(1L);
        Assert.NotNull(account);
        Assert.Equal(1L, account.Id);
        Assert.Equal(500L, account.Amount);
    }
}
