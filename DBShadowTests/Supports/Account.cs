using Shadow.DDL.Schemas;
using ShadowSql.Identifiers;

namespace DBShadowTests.Supports;

public class Account
{
    public long Id { get; set; }

    public long Amount { get; set; }
}

public class AccountTable(string tableName = "Accounts")
    : TableSchema(tableName, [_id, _amount])
{
    #region 配置
    private static readonly ColumnSchema _id = new("Id", "INTEGER") { ColumnType = ColumnType.Key };
    private static readonly ColumnSchema _amount = new("Amount", "INTEGER");
    public IColumn Id
        => _id;
    public IColumn Amount
        => _amount;
    #endregion
}
