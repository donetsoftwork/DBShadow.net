using DBShadow;
using ShadowSql;
using ShadowSql.Delete;
using ShadowSql.Tables;
using Xunit.Abstractions;

namespace DBShadowTests.Delete;

public class TableDeleteTests(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    [Fact]
    public async Task ExecuteAsync()
    {
        var table = new StudentTable();
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var query = new TableSqlQuery(table)
            .Where(table.Age.LessValue(7));
        var delete = new TableDelete(table, query.Filter);
        var result = await delete.ExecuteAsync(SqliteExecutor);
        Assert.Equal(0, result);
    }
    [Fact]
    public async Task Executor()
    {
        var table = new StudentTable();
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var query = new TableSqlQuery(table)
            .Where(table.Age.LessValue(7));
        var delete = new TableDelete(table, query.Filter);
        var result = await SqliteExecutor.ExecuteAsync(delete);
        Assert.Equal(0, result);
    }
    [Fact]
    public async Task Build()
    {
        var table = new StudentTable();
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var query = new TableSqlQuery(table)
            .Where(table.Age.LessValue(7));
        var delete = new TableDelete(table, query.Filter);
        var compiled = SqliteBuilder.BuildQuery(delete);
        var result = await compiled.ExecuteAsync(SqliteSource);
        Assert.Equal(0, result);
    }
}
