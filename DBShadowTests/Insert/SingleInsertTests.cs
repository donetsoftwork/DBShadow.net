using DBShadowTests;
using ShadowSql;
using ShadowSql.Identifiers;
using ShadowSql.Insert;
using Xunit.Abstractions;

namespace PocoEmit.ShadowSqlTests.Insert;

public class SingleInsertTests(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    static readonly DB _db = DB.Use("MyDB");
    /// <summary>
    /// 按值添加
    /// </summary>
    [Fact]
    public async Task InsertValue()
    {
        var table = new StudentTable("Students");
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var table2 = _db.From("Students")
            .AddColums(_name, _age);
        var insert = new SingleInsert(table2)
            .Insert(_name.InsertValue("张三"))
            .Insert(_age.InsertValue(11));

        var result = await SqliteExecutor.ExecuteAsync(insert);
        Assert.Equal(1, result);        
    }

    [Fact]
    public async Task Table()
    {
        var table = new StudentTable();
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var insert = new  SingleInsert(table)
            .Insert(table.Name.Insert("StudentName"))
            .Insert(table.Age.InsertValue(11));

        var result = await SqliteExecutor.ExecuteAsync(insert, new Param { StudentName = "张三" });
        Assert.Equal(1, result);
    }
    [Fact]
    public async Task Build()
    {
        var table = new StudentTable();
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var insert = new SingleInsert(table)
            .Insert(table.Name.Insert("StudentName"))
            .Insert(table.Age.InsertValue(11));

        // 预编译
        var query = SqliteBuilder.BuildQuery<Param>(insert);
        Assert.NotNull(query);
        var result = await query.ExecuteAsync(SqliteSource, new Param { StudentName = "张三" });
        Assert.Equal(1, result);
    }
    [Fact]
    public async Task Execute()
    {
        var table = new StudentTable();
        await using var resource = new TableResource<StudentTable>(SqliteExecutor, table);
        await resource.InitAsync();

        var insert = new SingleInsert(table)
            .Insert(table.Name.Insert())
            .Insert(table.Age.InsertValue(11));

        var result = await SqliteExecutor.ExecuteAsync(insert, new { Name = "张三" });
        Assert.Equal(1, result);
    }

    class Param
    {
        public string StudentName { get; set; }
    }

}
