using BenchmarkDotNet.Attributes;
using Dapper;
using DBShadow;
using DBShadow.Execute;
using Microsoft.EntityFrameworkCore;
using ShadowSql;
using ShadowSql.Insert;
using ShadowSql.Select;
using SqliteBenchmarks.Models;

namespace SqliteBenchmarks;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 100000)]
public class GetFirstBench : BenchBase
{
    #region 配置
    private readonly IQueryable<Todo> _efQuery;
    private readonly ISelect _shadowSelect;
    private readonly IParamQuery<Todo, Todo> _shadowCompiled;
    private static readonly Todo _todo = new() { Id =1, Title = "Walk the dog", Content = "Walk the dog", LastTime = DateTime.Now };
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
        var sql = "SELECT \"Id\",\"Title\",\"Content\",\"Done\",\"LastTime\" FROM \"Todo\" WHERE \"Id\"=@Id";
        // System.InvalidOperationException:“Must add values for the following parameters: @Id”
        var first = await conn.QueryFirstOrDefaultAsync<Todo>(sql, _todo.Id);
        return first;
    }
    [Benchmark]
    public async Task<Todo?> Shadow()
    {
        var first = await _shadowSelect.GetFirstAsync<long, Todo?>(_executor, _todo.Id);
        return first;
    }
    [Benchmark]
    public async Task<Todo?> ShadowCompiled()
    {
        var first = await _shadowCompiled.GetFirstAsync(_sqlSource, _todo);
        return first;
    }

    [GlobalSetup]
    public async Task Setup()
    {
        Console.WriteLine("Setup");
        try
        {
            await CreateTableAsync();
        }
        catch (Exception ex)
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
