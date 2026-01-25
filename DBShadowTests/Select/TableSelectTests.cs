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
    [Fact]
    public async Task Entity()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();
        var idFilter = Column.Use("Id").EqualValue(1);
        var query = new TableSqlQuery("Students")
            .Where(idFilter);
        var select = new TableSelect(query);
        var entity = await select.GetFirstAsync<StudentEntity>(SqliteExecutor);
        Assert.NotNull(entity);
        var id = entity.Id;
        Assert.NotNull(id);
        Assert.Equal(1, id.Value);
        var name = entity.Name;
        Assert.NotNull(name);
        Assert.NotEmpty(name.Value);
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
    public async Task Param()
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
    /// 参数化查询
    /// </summary>
    /// <returns></returns>
    [Fact]
    public async Task PrimitiveParam()
    {
        await using var resource = new StudentTableResource(SqliteExecutor);
        await resource.InitAsync();

        var table = new StudentTable("Students");
        var query = new TableSqlQuery(table)
            .Where(table.Age.Equal());
        var count = await query.CountAsync(SqliteExecutor, 10);
        Assert.True(count > 0);
        var select = new TableSelect(query);
        var students = select.QueryAsync<int, Student>(SqliteExecutor, 10);
        await Any(students);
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

    class StudentEntity
    {
        public StudentId Id { get; set; }
        public StudentName Name { get; set; }
        public string Teacher { get; set; }
    }
    class StudentId(long value)
    {
        public long Value { get; } = value;
    }
    class StudentName(string value)
    {
        public string Value { get; } = value;
    }
}
