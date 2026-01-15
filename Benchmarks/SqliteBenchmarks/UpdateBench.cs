using BenchmarkDotNet.Attributes;
using Dapper;
using DBShadow;
using DBShadow.Execute;
using Microsoft.EntityFrameworkCore;
using ShadowSql;
using ShadowSql.Fragments;
using ShadowSql.Insert;
using SqliteBenchmarks.Models;

namespace SqliteBenchmarks;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 1000000)]
public class UpdateBench : BenchBase
{
    #region 配置
    //private readonly IQueryable<Todo> _efQuery;
    private readonly IExecuteSql _shadowUpdate;
    private readonly NonQuery<Todo> _shadowCompiled;
    private static readonly Todo _todo = new() { Title = "Walk the dog", Content = "Walk the dog", LastTime = DateTime.Now };
    //private Todo _efTodo = _todo;
    #endregion
    public UpdateBench()
        : base()
    {
        //_efQuery = _efContext.Todos.Where(todo => todo.Id == _todo.Id);
        _shadowUpdate = _table.ToQuery()
            .And(_table.Id.Equal())
            .ToUpdate()
            .Set(_table.LastTime.Assign());
        _shadowCompiled = _shadowUpdate.Build<Todo>(_builder);

        
    }

    [Benchmark]
    public async Task EF()
    {
        //var todo = _todo with { LastTime = DateTime.Now };
        //_efContext.Attach(todo);
        //_efContext.Entry(todo).Property(t => t.LastTime).IsModified = true;
        //await _efContext.SaveChangesAsync();
        await _efContext.Todos
            .Where(todo => todo.Id == _todo.Id)
            .ExecuteUpdateAsync(todo => todo.SetProperty(t => t.LastTime, t => DateTime.Now));
    }
    [Benchmark(Baseline = true)]
    public async Task Dapper()
    {
        await using var conn = _dataSource.CreateConnection();
        var sql = "UPDATE Todo SET LastTime=@LastTime WHERE Id=@Id";
        var todo = _todo with { LastTime = DateTime.Now };
        await conn.ExecuteAsync(sql, todo);
    }
    [Benchmark]
    public async Task Shadow()
    {
        var todo = _todo with { LastTime = DateTime.Now };
        await _shadowUpdate.ExecuteAsync(_executor, todo);
    }
    [Benchmark]
    public async Task ShadowCompiled()
    {
        var todo = _todo with { LastTime = DateTime.Now };
        await _shadowCompiled.ExecuteAsync(_sqlSource, todo);
    }

    [GlobalSetup]
    public async Task Setup()
    {
        //await CreateTableAsync();
        await new SingleInsert(_table)
            .InsertSelfColumns()
            .ExecuteAsync(_executor, _todo);
        //_efTodo = await _efContext.Todos.Where(todo => todo.Id == _todo.Id).FirstAsync();
    }
}
