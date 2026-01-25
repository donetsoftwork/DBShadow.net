using DBShadow;
using ShadowSql;
using ShadowSql.Select;
using ShadowSql.Tables;
using Xunit.Abstractions;

namespace DBShadowTests.Select;

public class CollectParameterTests(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    /// <summary>
    /// 数组参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Array()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var q = new CollectParameter { Array = [10, 11] };
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("Array"));
        var count = await query.CountAsync(SqliteExecutor, q);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<CollectParameter, Student>(SqliteExecutor, q);
        await Any(students);
    }
    /// <summary>
    /// 数组参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Array2()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();
        int[] ages = [10, 11];
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("Array"));
        var count = await query.CountAsync(SqliteExecutor, ages);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<int[], Student>(SqliteExecutor, ages);
        await Any(students);
    }
    /// <summary>
    /// 列表参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task List()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var q = new CollectParameter { List = [10, 11] };
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("List"));
        var count = await query.CountAsync(SqliteExecutor, q);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<CollectParameter, Student>(SqliteExecutor, q);
        await Any(students);
    }
    /// <summary>
    /// 列表参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task List2()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();
        List<int> ages = [10, 11];
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("List"));
        var count = await query.CountAsync(SqliteExecutor, ages);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<List<int>, Student>(SqliteExecutor, ages);
        await Any(students);
    }
    /// <summary>
    /// 复合
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Multiple()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var q = new CollectParameter { Array = [10, 11],  List = [10, 11] };
        var table = new StudentTable("Students");
        var query = table.ToQuery()
            .And(table.Age.In("Array"))
            .And(table.Age.In("List"));
        var count = await query.CountAsync(SqliteExecutor, q);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<CollectParameter, Student>(SqliteExecutor, q);
        await Any(students);
    }
    /// <summary>
    /// 迭代参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Enumerable()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var q = new CollectParameter { Enumerable = [10, 11] };
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("Enumerable"));
        var count = await query.CountAsync(SqliteExecutor, q);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<CollectParameter, Student>(SqliteExecutor, q);
        await Any(students);
    }
    /// <summary>
    /// 迭代参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Enumerable2()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();
        IEnumerable<int> ages = [10, 11];
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("Enumerable"));
        var count = await query.CountAsync(SqliteExecutor, ages);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<IEnumerable<int>, Student>(SqliteExecutor, ages);
        await Any(students);
    }
    /// <summary>
    /// 字典参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Dictionary()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var q = new CollectParameter { Dictionary = { { 0, 10 }, { 1, 11 } } };
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("Dictionary"));
        var count = await query.CountAsync(SqliteExecutor, q);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<CollectParameter, Student>(SqliteExecutor, q);
        await Any(students);
    }
    /// <summary>
    /// 字典参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task Dictionary2()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();
        Dictionary<int, int> ages = new() { { 0, 10 }, { 1, 11 } };
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.In("Dictionary"));
        var count = await query.CountAsync(SqliteExecutor, ages);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Dictionary<int, int>, Student>(SqliteExecutor, ages);
        await Any(students);
    }
    class CollectParameter
    {
        public int[] Array { get; set; }
        public List<int> List { get; set; }
        public IEnumerable<int> Enumerable { get; set; }
        public Dictionary<int, int> Dictionary { get; set; } = [];
    }
}
