using DBShadow;
using DBShadow.Parameters;
using Hand.Data;
using Microsoft.Extensions.DependencyInjection;
using MySqlBenchmarks.Infrastructure;
using MySqlConnector;
using PocoEmit;
using Shadow.DDL;
using Shadow.DDL.Components;
using ShadowSql;
using ShadowSql.Components;
using ShadowSql.Engines;
using ShadowSql.Engines.MySql;
using ShadowSql.MySql;
using System.Collections;
using System.Data.Common;

namespace MySqlBenchmarks;

public abstract class BenchBase
{
    #region 配置
    public const string ConnectionString = "Server=localhost;Database=Benchmarks;User=root;Password=123456;";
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
            .AddComponent<IDefineColumComponent>(new DefineMySqlColumComponent());
        ISqlEngine engine = new MySqlEngine(new MySqlSelectComponent(), new SqlValueComponent("1", "0", "NULL"), provider);
        _dataSource = new MySqlDataSource(ConnectionString);
        _sqlSource = new(_dataSource);
        _builder = ShadowBuilder.CreateCache(Mapper.Default, engine, _dataSource, ParameterFactory.CloneParameter(new MySqlCommand()));
        //_builder = ShadowBuilder.CreateCache(Mapper.Default, engine, _dataSource);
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
