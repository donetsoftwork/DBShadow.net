using DBShadow;
using Hand.Data;
using Microsoft.Data.Sqlite;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using PocoEmit;
using Shadow.DDL.Components;
using Shadow.DDL.Schemas;
using ShadowSql.Components;
using ShadowSql.Engines.Sqlite;
using ShadowSql.Identifiers;
using ShadowSql.Sqlite;
using System.Collections;
using Xunit.Abstractions;

namespace DBShadowTests;

/// <summary>
/// 执行sql测试基类
/// </summary>
public abstract class ExecuteTestBase(ITestOutputHelper output)
{
    protected ITestOutputHelper _output = output;

    private static readonly DictionaryProvider _provider = new DictionaryProvider(new Hashtable())
            .AddComponent<IDefineColumComponent>(new DefineSqliteColumComponent());
    private static readonly SqliteEngine _engine = new(new SqliteSelectComponent(), new SqlValueComponent("1", "0", "NULL"), _provider);
    private static readonly StringDataSource _dataSource = new StringDataSource("Data Source=file::memory:;Cache=Shared", conn => new SqliteConnection(conn));
    /// <summary>
    /// 编译器
    /// </summary>
    public static readonly ShadowBuilder SqliteBuilder = ShadowBuilder.Create(Mapper.Default, _engine, _dataSource);
    /// <summary>
    /// 数据源
    /// </summary>
    public static readonly SqlSource SqliteSource = new(_dataSource);
    /// <summary>
    /// 执行器
    /// </summary>
    public static readonly ShadowExecutor SqliteExecutor = new (SqliteBuilder, SqliteSource);
    ///// <summary>
    ///// Sqlite执行器
    ///// </summary>
    //public ShadowExecutor SqliteExecutor
    //    => _sqlite.Value;

    //private static ShadowExecutor CreateSqlite()
    //{
    //    var dataSource = new StringDataSource("Data Source=file::memory:;Cache=Shared", conn => new SqliteConnection(conn));
    //    return new ShadowExecutor(SqliteBuilder, new SqlSource(dataSource));
    //}

    public static readonly ColumnSchema _id = new("Id", "INTEGER") { ColumnType = ColumnType.Identity | ColumnType.Key };
    public static readonly ColumnSchema _name = new("Name", "TEXT");
    public static readonly ColumnSchema _age = new("Age", "INTEGER");
    public static readonly ColumnSchema _classId = new("ClassId", "INTEGER");
    public static readonly ColumnSchema _teacher = new("Teacher", "TEXT");

     protected async Task Any(IAsyncEnumerable<Student> students)
    {
        bool state = false;
        await foreach (var student in students)
        {
            _output.WriteLine($"Name:{student.Name}");
            state = true;
            break;
        }
        Assert.True(state);
    }
    public class StudentTable(string tableName = "Students")
        : TableSchema(tableName, [_id, ExecuteTestBase._name, _age, _classId])
    {
        public readonly IColumn Id = _id;
        new public readonly IColumn Name = ExecuteTestBase._name;
        public readonly IColumn Age = _age;
        public readonly IColumn ClassId = _classId;
    }
    public class SchoolClassTable(string tableName = "Classes")
    : TableSchema(tableName, [_id, ExecuteTestBase._name, _teacher])
    {
        public readonly IColumn Id = _id;
        new public readonly IColumn Name = ExecuteTestBase._name;
        public readonly IColumn Teacher = _teacher;
    } 

    public class SchoolClass
    {
        /// <summary>
        /// ORM调用
        /// </summary>
        protected SchoolClass()
        {
        }
        public SchoolClass(int id, string name, string teacher)
        {
            Id = id;
            Name = name;
            Teacher = teacher;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Teacher { get; set; }
    }
    public class Student
    {
        /// <summary>
        /// ORM调用
        /// </summary>
        protected Student()
        {
        }
        public Student(int id, string name, int age, int classId)
        {
            Id = id;
            Name = name;
            Age = age;
            ClassId = classId;
        }
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int ClassId { get; set; }
    }

    public class StudentView : Student
    {
        public string ClassName { get; set; }
        public string Teacher { get; set; }
    }
}
