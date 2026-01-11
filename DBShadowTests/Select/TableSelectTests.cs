using DBShadow;
using ShadowSql;
using ShadowSql.Cursors;
using ShadowSql.Identifiers;
using ShadowSql.Select;
using ShadowSql.Tables;
using Xunit.Abstractions;

namespace DBShadowTests.Select;

public class TableSelectTests(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    [Fact]
    public async Task Get()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new Table("Students");
        var count = await table.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(table);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 原生sql查询
    /// </summary>
    [Fact]
    public async Task Where()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var query = new TableSqlQuery("Students")
            .Where("Age=10");
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 逻辑运算查询
    /// </summary>
    [Fact]
    public async Task AtomicLogic()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var ageFilter = Column.Use("Age").EqualValue(10);
        var query = new TableSqlQuery("Students")
            .Where(ageFilter);
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// Or查询
    /// </summary>
    [Fact]
    public async Task Or()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var query = new TableSqlQuery("Students")
           .Where("Age=10")
            .ToOr()
            .Where("Name like '张%'");
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }

    /// <summary>
    /// 按列名
    /// </summary>
    [Fact]
    public async Task ColumnValue()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var query = new TableSqlQuery("Students")
            .Where("Age=10");
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 自定义列查询
    /// </summary>
    [Fact]
    public async Task CustomizeColumn()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var age = Column.Use("Age");
        var query = new TableSqlQuery("Students")
            .Where(age.EqualValue(10));
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 自定义表查询
    /// </summary>
    [Fact]
    public async Task CustomizeTable()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.EqualValue(10));
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task ParamAge()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var q = new Q { Age = 10 };
        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.Equal());
        var count = await query.CountAsync(SqliteExecutor, q);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Q, Student>(SqliteExecutor, q);
        await Any(students);
    }
    class Q
    {
        public int Age { get; set; }
    }
    /// <summary>
    /// 表定义列查询
    /// </summary>
    [Fact]
    public async Task DefineColums()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new Table("Students")
            .DefineColums("Age");
        var query = new TableSqlQuery(table)
            .Where(student => student.Strict("Age").EqualValue(10));
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }

    /// <summary>
    /// 虚拟字段查询
    /// </summary>
    [Fact]
    public async Task Field()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var query = new TableSqlQuery("Students")
            .Where(student => student.Field("Age").EqualValue(10));
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 自定义列过滤
    /// </summary>
    [Fact]
    public async Task FilterColumn()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new Table("Students");
        var age = Column.Use("Age");
        var filter = new TableFilter(table, age.EqualValue(10));
        var select = new TableSelect(filter);
        var count = await select.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// 自定义表过滤
    /// </summary>
    [Fact]
    public async Task FilterTable()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new StudentTable("Students");
        var filter = new TableFilter(table, table.Age.EqualValue(10));
        var select = new TableSelect(filter);
        var count = await select.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
    /// <summary>
    /// Cursor(分页及排序)
    /// </summary>
    [Fact]
    public async Task Cursor()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.GreaterEqualValue(9));
        var count = await query.CountAsync(SqliteExecutor);
        Assert.True(count > 0);
        var cursor = new TableCursor(query)
            .Desc(table.Id)
            .Skip(1)
            .Take(10);
        var select = new TableSelect(cursor);
        var students = select.QueryAsync<Student>(SqliteExecutor);
        await Any(students);
    }
}
