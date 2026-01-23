using DBShadow;
using Hand.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using MsSqlBenchmarks.Infrastructure;
using PocoEmit;
using Shadow.DDL;
using Shadow.DDL.Components;
using ShadowSql;
using ShadowSql.Components;
using ShadowSql.Engines;
using ShadowSql.Engines.MsSql;
using ShadowSql.MsSql;
using System.Collections;
using System.Data.Common;

namespace MsSqlBenchmarks;

public abstract class BenchBase
{
    #region 配置
    public const string ConnectionString = "Data Source=192.168.1.122;Database=Benchmarks;User ID=sa;Password=MSsql@123;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
    protected readonly MydbContext _efContext;
    protected readonly DbDataSource _dataSource;
    protected readonly SqlSource _sqlSource;
    protected readonly IShadowBuilder _builder;
    protected readonly ShadowExecutor _executor;
    protected readonly static TodoTable _table = new("Todo");
    #endregion
    public BenchBase()
    {
        var provider = new DictionaryProvider(new Hashtable())
            .AddComponent<IDefineColumComponent>(new DefineMsSqlColumComponent());
        ISqlEngine engine = new MsSqlEngine(new MsSqlSelectComponent(), new SqlValueComponent("1", "0", "NULL"), provider);
        _dataSource = new StringDataSource(ConnectionString, conn => new SqlConnection(ConnectionString));
        _sqlSource = new(_dataSource);
        _builder = ShadowBuilder.CreateCache(Mapper.Default, engine, _dataSource);
        var services = new ServiceCollection()
            .AddDbContext<MydbContext>()
            .AddSingleton(engine)
            .AddSingleton(_dataSource)
            .AddSingleton(_sqlSource)
            .AddSingleton(_builder)
            .AddSingleton<ShadowExecutor>();
        var serviceProvider = services.BuildServiceProvider();
        _efContext = serviceProvider.GetRequiredService<MydbContext>();
        _executor = serviceProvider.GetRequiredService<ShadowExecutor>();
    }

    public Task CreateTableAsync()
        => _executor.ExecuteAsync(_table.ToCreate());
    public Task TruncateTableAsync()
        => _executor.ExecuteAsync(_table.ToTruncate());
}
