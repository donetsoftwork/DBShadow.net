using Shadow.DDL;
using Shadow.DDL.Schemas;
using DBShadow;

namespace DBShadowTests;

/// <summary>
/// 数据表资源
/// </summary>
/// <typeparam name="TTable"></typeparam>
/// <param name="executor"></param>
/// <param name="table"></param>
internal class TableResource<TTable>(ShadowExecutor executor, TTable table)
    : IAsyncDisposable
    where TTable : TableSchema
{
    protected readonly ShadowExecutor _executor = executor;
    protected readonly TTable _table = table;

    /// <summary>
    /// 初始化
    /// </summary>
    /// <returns></returns>
    public virtual async ValueTask InitAsync()
    {
        try
        {
            
            await _executor.ExecuteAsync(_table.ToCreate());
        }
        catch { }
    }
    async ValueTask IAsyncDisposable.DisposeAsync()
    {
        try
        {
            await _executor.ExecuteAsync(_table.ToDrop());
        }
        catch { }
    }
}
