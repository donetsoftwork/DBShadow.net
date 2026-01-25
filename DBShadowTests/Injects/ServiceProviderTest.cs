using DBShadow;
using DBShadowTests.Services;
using DBShadowTests.Supports;
using Microsoft.Extensions.DependencyInjection;
using PocoEmit;
using Xunit.Abstractions;

namespace DBShadowTests.Injects;

public class ServiceProviderTest(ITestOutputHelper output)
    : ExecuteTestBase(output)
{

    [Fact]
    public async Task Get()
    {
        var mapper = Mapper.Default;
        IShadowBuilder builder = ShadowBuilder.CreateCache(mapper, _engine, _dataSource);
        var services = new ServiceCollection()
            .AddSingleton(mapper)
            .AddSingleton(builder)
            .AddSingleton<AccountTable>()
            .AddSingleton(typeof(AccountCreateService<>))
            .AddSingleton(typeof(AccountModifyService<>))
            .AddSingleton(typeof(AccountGetService<,>));
        var serviceProvider = services.BuildServiceProvider();
        mapper.UseSingleton(serviceProvider);

        var table = serviceProvider.GetRequiredService<AccountTable>();
        var createService = serviceProvider.GetRequiredService<AccountCreateService<Account>>();
        await using var resource = new TableResource<AccountTable>(SqliteExecutor, table);
        await resource.InitAsync();
        var accountNew = new Account { Id = 1L, Amount = 1000L };
        await createService.CreateAsync(accountNew);

        var accountService = serviceProvider.GetRequiredService<AccountGetService<long, Account>>();
        var accountService2 = serviceProvider.GetRequiredService<AccountGetService<long, AccountModify>>();

        var accountModify = await accountService2.GetAsync(1L);
        Assert.NotNull(accountModify);
        Assert.Equal(1L, accountModify.Id);
        Assert.Equal(1000L, accountModify.Amount);
        await accountModify.ModifyAsync(500L);
        var account = await accountService.GetAsync(1L);
        Assert.NotNull(account);
        Assert.Equal(1L, account.Id);
        Assert.Equal(500L, account.Amount);
    }
}
