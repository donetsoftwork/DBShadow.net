using DBShadow;
using DBShadowTests.Supports;
using Shadow.DDL;
using ShadowSql;
using ShadowSql.Insert;
using Xunit.Abstractions;

namespace DBShadowTests.Transaction;

public class TransactionExecutorTests(ITestOutputHelper output)
    : ExecuteTestBase(output)
{
    [Fact]
    public async Task Rollback()
    {
        var table = new AccountTable();
        try
        {
            await SqliteExecutor.ExecuteAsync(table.ToCreate());
        }
        catch { }
        await new SingleInsert(table)
            .Insert(table.Id.InsertValue(1L))
            .Insert(table.Amount.InsertValue(100L))
            .ExecuteAsync(SqliteExecutor);
        var query = table.ToSqlQuery().Where("Id=1");
        var amount = await query
            .ToSelect()
            .Select(account => account.Amount)
            .GetScalarAsync<long>(SqliteExecutor);
        // 原有100
        Assert.Equal(100L, amount);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var transaction = await SqliteExecutor.BeginTransaction();
#else
        using var transaction = await SqliteExecutor.BeginTransaction();
#endif
        {
            await query.ToUpdate()
                .Set(account => account.Amount.AssignValue(90L))
                .ExecuteAsync(transaction);
            var amount2 = await query
                .ToSelect()
                .Select(account => account.Amount)
                .GetScalarAsync<long>(transaction);
            // 减成了90
            Assert.Equal(90L, amount2);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            await transaction.RollbackAsync();
#else
            transaction.Rollback();
#endif
        }
        var amount3 = await query
            .ToSelect()
            .Select(account => account.Amount)
            .GetScalarAsync<long>(SqliteExecutor);
        // 回滚后恢复为100
        Assert.Equal(100L, amount3);
    }
    [Fact]
    public async Task Commit()
    {
        var builder = SqliteExecutor.Builder;
        var table = new AccountTable();        
        var query = table.ToSqlQuery().Where("Id=1");

        #region Compile
        var createCompiled = builder.BuildQuery(table.ToCreate());
        var insertCompiled = builder.BuildQuery(new SingleInsert(table)
            .Insert(table.Id.InsertValue(1L))
            .Insert(table.Amount.InsertValue(100L)));
        var amountCompiled = builder.BuildScalar(query
            .ToSelect()
            .Select(account => account.Amount));
        var updateCompiled = builder.BuildQuery(query.ToUpdate()
            .Set(account => account.Amount.AssignValue(90L)));
        #endregion

        try
        {
            await createCompiled.ExecuteAsync(SqliteSource);
        }
        catch { }
        await insertCompiled.ExecuteAsync(SqliteSource);
        var amount = await amountCompiled.GetScalarAsync<long>(SqliteSource);
        // 原有100
        Assert.Equal(100L, amount);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
        await using var transaction = await SqliteSource.BeginTransaction();
#else
        using var transaction = await SqliteSource.BeginTransaction();
#endif
        {
            await updateCompiled.ExecuteAsync(transaction);
            var amount2 = await amountCompiled.GetScalarAsync<long>(transaction);
            // 减成了90
            Assert.Equal(90L, amount2);
#if NET7_0_OR_GREATER || NETSTANDARD2_1_OR_GREATER
            await transaction.CommitAsync();
#else
            transaction.Commit();
#endif
        }
        var amount3 = await amountCompiled.GetScalarAsync<long>(SqliteSource);
        // 提交后保持为90
        Assert.Equal(90L, amount3);
    }
}
