using BenchmarkDotNet.Attributes;
using Dapper;
using DBShadow;
using DBShadow.Execute;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MsSqlBenchmarks.Models;
using ShadowSql;
using ShadowSql.Insert;
using ShadowSql.Select;
using System.Data;

namespace MsSqlBenchmarks;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 1000)]
public class GetFirstBench : BenchBase
{
    #region 配置
    private readonly IQueryable<Todo> _efQuery;
    private readonly ISelect _shadowSelect;
    private readonly IParamQuery<Todo, Todo> _shadowCompiled;
    private static readonly Todo _todo = new() { Id = 1, Title = "Walk the dog", Content = "Walk the dog", LastTime = DateTime.Now };
    #endregion
    public GetFirstBench()
        : base()
    {
        _efQuery = _efContext.Todos.Where(todo => todo.Id == _todo.Id)
            .AsNoTracking();
        _shadowSelect = _table.ToQuery()
            .And(_table.Id.Equal())
            .ToSelect()
            .SelectSelfColumns();
        _shadowCompiled = _shadowSelect.BuildQuery<Todo, Todo>(_builder);
    }
    [Benchmark]
    public async Task<Todo?> EF()
    {
        var first = await _efQuery.FirstOrDefaultAsync();
        return first;
    }
    [Benchmark(Baseline = true)]
    public async Task<Todo?> Dapper()
    {
        await using var conn = _dataSource.CreateConnection();
        var sql = "SELECT [Id],[Title],[Content],[Done],[LastTime] FROM [Todo] WHERE [Id]=@Id";
        var first = await conn.QueryFirstOrDefaultAsync<Todo>(sql, _todo);
        return first;
    }
    [Benchmark]
    public async Task<Todo?> Shadow()
    {
        var first = await _shadowSelect.GetFirstAsync<Todo, Todo?>(_executor, _todo);
        return first;
    }
    [Benchmark]
    public async Task<Todo?> ShadowCompiled()
    {
        var first = await _shadowCompiled.GetFirstAsync(_sqlSource, _todo);
        return first;
    }

    [Benchmark]
    public async Task<Todo?> HardCode()
    {
        CancellationToken token = default;
        await using var connect = new SqlConnection(ConnectionString);
        await using var command = connect.CreateCommand();
        command.CommandText = "SELECT [Id],[Title],[Content],[Done],[LastTime] FROM [Todo] WHERE [Id]=@Id";
        var id = command.CreateParameter();
        id.DbType = DbType.Int64;
        id.ParameterName = "Id";        
        id.Value = _todo.Id;
        command.Parameters.Add(id);
        await connect.OpenAsync(token);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.CloseConnection | CommandBehavior.SequentialAccess, token);
        if(await reader.ReadAsync(token).ConfigureAwait(false))
        {
            var todo = new Todo
            {
                Id = reader.GetFieldValue<long>(0),
                Title = reader.GetFieldValue<string>(1),
                Content = reader.GetFieldValue<string>(2),
                Done = reader.GetFieldValue<bool>(3),
                LastTime = reader.GetFieldValue<DateTime>(4),
            };
            //await connect.CloseAsync();
            return todo;
        }
        //await connect.CloseAsync();
        return default;
    }

    [GlobalSetup]
    public async Task Setup()
    {
        Console.WriteLine("Setup");
        try
        {
            await CreateTableAsync();
        }
        catch(Exception ex)
        {
            Console.WriteLine(ex.Message);
            await TruncateTableAsync();
        }
        await new SingleInsert(_table)
            .InsertSelfColumns()
            .ExecuteAsync(_executor, _todo);
    }
    [GlobalCleanup]
    public async Task Cleanup()
    {
        Console.WriteLine("Cleanup");
        await TruncateTableAsync();
    }
}
