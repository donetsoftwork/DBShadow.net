using DBShadow;
using DBShadowTests.Supports;
using PocoEmit;
using Xunit.Abstractions;

namespace DBShadowTests.Services;

public class ServiceTests(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    private static readonly IMapper _mapper = Mapper.Create();
    private static readonly IShadowBuilder _builder = ShadowBuilder.CreateCache(_mapper, _engine, _dataSource);
    private static readonly AccountTable _table = new();
    private static readonly AccountCreateService<Account> _createService = new(_table, _builder);

    [Fact]
    public async Task Batch()
    {
        await using var resource = new TableResource<AccountTable>(SqliteExecutor, _table);
        await resource.InitAsync();
        await _createService.CreateAsync(new Account { Id = 1L, Amount = 100L });
        await _createService.CreateAsync(new Account { Id = 2L, Amount = 200L });
        await _createService.CreateAsync(new Account { Id = 3L, Amount = 300L });

        var count = 0;
        var service = new AccountBatchService(_table, _builder);
        var list = service.GetAsync([1L, 2L, 3L]);
        await foreach (var item in list)
        {
            _output.WriteLine($"{item.Id}:{item.Amount}");
            count++;
        }
        Assert.Equal(3, count);
    }
    [Fact]
    public async Task Get()
    {
        await using var resource = new TableResource<AccountTable>(SqliteExecutor, _table);
        await resource.InitAsync();
        await _createService.CreateAsync(new Account { Id = 1L, Amount = 100L });

        var service = new AccountGetService<Account, Account>(_table, _builder);
        var account = await service.GetAsync(new Account { Id = 1L } );
        Assert.NotNull( account );
        Assert.Equal( 1L, account.Id );
    }
}
