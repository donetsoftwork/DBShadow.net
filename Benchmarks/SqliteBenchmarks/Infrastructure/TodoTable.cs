using Shadow.DDL.Schemas;

namespace SqliteBenchmarks.Infrastructure;

public class TodoTable(string tableName)
    : TableSchema(tableName, [_id, _title, _content, _done, _lastTime])
{
    public TodoTable()
        : this("Todos")
    {

    }
    private static readonly ColumnSchema _id = new("Id", "INTEGER") { ColumnType = ColumnType.Identity | ColumnType.Key };
    private static readonly ColumnSchema _title = new("Title", "TEXT");
    private static readonly ColumnSchema _content = new("Content", "TEXT");
    private static readonly ColumnSchema _done = new("Done", "BOOLEAN");
    private static readonly ColumnSchema _lastTime = new("LastTime", "DATETIME");

    public ColumnSchema Id
        => _id;
    public ColumnSchema Title
        => _title;
    public ColumnSchema Content
        => _content;
    public ColumnSchema Done
        => _done;
    public ColumnSchema LastTime
        => _lastTime;
}