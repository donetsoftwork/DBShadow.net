using Hand.Cache;
using PocoEmit.Configuration;
using DBShadow.Execute;
using ShadowSql.Engines;
using ShadowSql.Select;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ExecuteQueryCacher(ShadowBuilder builder)
    : DictionaryCacher<TypedSqlCacheKey, object>()
{
    #region 配置
    private readonly ShadowBuilder _builder = builder;
#if NET9_0_OR_GREATER
    private readonly Lock _cacherLock = new();
#else
    private readonly object _cacherLock = new();
#endif
    #endregion
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public IQuery<TEntity> GetQuery<TEntity>(ISelect select)
    {
        var key = new TypedSqlCacheKey(typeof(TEntity), select);
        if (TryGetCache<TEntity>(in key, out var query))
            return query!;
        lock (_cacherLock)
        {
            if (TryGetCache(in key, out query))
                return query!;
            query = _builder.BuildResult<TEntity>(select);
            Save(key, query);
        }
        return query;

    }
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetCache<TEntity>(in TypedSqlCacheKey key, out IQuery<TEntity>? value)
    {
        if (TryGetCache(key, out var cached) && cached is IQuery<TEntity> query)
        {
            value = query;
            return true;
        }
        value = default;
        return false;
    }
}
