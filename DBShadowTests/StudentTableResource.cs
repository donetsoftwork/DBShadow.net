using DBShadow;
using Shadow.DDL;
using ShadowSql;
using ShadowSql.Insert;
using static DBShadowTests.ExecuteTestBase;

namespace DBShadowTests;

internal class StudentTableResource(ShadowExecutor executor, StudentTable table)
    : TableResource<StudentTable>(executor, table)
{
    public StudentTableResource(ShadowExecutor executor)
        : this(executor, new StudentTable("Students"))
    {
    }
    public override async ValueTask InitAsync()
    {
        try
        {
            await _executor.ExecuteAsync(_table.ToCreate());
            var insert = new SingleInsert(_table)
                .InsertSelfColumns();
            await _executor.ExecuteAsync(insert, new Student(1, "张三", 10, 1));
            await _executor.ExecuteAsync(insert, new Student(2, "李四", 11, 1));
        }
        catch { }
    }
}
