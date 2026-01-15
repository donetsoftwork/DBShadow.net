using DBShadow;
using Hand.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using PocoEmit;
using Shadow.DDL;
using Shadow.DDL.Components;
using ShadowSql;
using ShadowSql.Components;
using ShadowSql.Engines;
using ShadowSql.Engines.Sqlite;
using ShadowSql.Sqlite;
using SqliteBenchmarks.Infrastructure;
using System.Collections;
using System.Data.Common;

namespace SqliteBenchmarks;

public abstract class BenchBase
{
    #region 配置
    protected readonly MydbContext _efContext;
    protected readonly DbDataSource _dataSource;
    protected readonly SqlSource _sqlSource;
    protected readonly ShadowBuilder _builder;
    protected readonly ShadowExecutor _executor;
    protected readonly static TodoTable _table = new("Todo");

    public ShadowExecutor Executor
        => _executor;
    #endregion
    public BenchBase()
    {
        var provider = new DictionaryProvider(new Hashtable())
            .AddComponent<IDefineColumComponent>(new DefineSqliteColumComponent());
        ISqlEngine engine = new SqliteEngine(new SqliteSelectComponent(), new SqlValueComponent("1", "0", "NULL"), provider);
        _dataSource = new StringDataSource("Data Source=file::memory:;Cache=Shared", conn => new SqliteConnection(conn));
        _sqlSource = new(_dataSource);

        var services = new ServiceCollection()
            .AddDbContext<MydbContext>()
            .AddSingleton(engine)
            .AddSingleton(_dataSource)
            .AddSingleton(_sqlSource)
            .AddSingleton(ShadowBuilder.CreateCache(engine, Mapper.Default))
            .AddSingleton<ShadowExecutor>();
        var serviceProvider = services.BuildServiceProvider();
        _efContext = serviceProvider.GetRequiredService<MydbContext>();
        _builder = serviceProvider.GetRequiredService<ShadowBuilder>();
        _executor = serviceProvider.GetRequiredService<ShadowExecutor>();
    }
    public Task CreateTableAsync()
        => _executor.ExecuteAsync(_table.ToCreate());
    public Task TruncateTableAsync()
        => _executor.ExecuteAsync(_table.ToTruncate());
}
