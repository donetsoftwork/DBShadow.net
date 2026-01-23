using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Select;

#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ParamQueryCacher(ShadowBuilder builder)
    : DictionaryCacher<ParamQueryCacheKey, object>()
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
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public IParamQuery<TParam, TEntity> GetQuery<TParam, TEntity>(ISelect select)
    {
        var key = new ParamQueryCacheKey(typeof(TParam), typeof(TEntity), select);
        if (TryGetCache<TParam, TEntity>(in key, out var query))
            return query!;
        lock (_cacherLock)
        {
            if (TryGetCache(in key, out query))
                return query!;
            query = _builder.BuildResult<TParam, TEntity>(select);
            Save(key, query);
        }
        return query;

    }
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetCache<TParam, TEntity>(in ParamQueryCacheKey key, out IParamQuery<TParam, TEntity>? value)
    {
        if (TryGetCache(key, out var cached) && cached is IParamQuery<TParam, TEntity> query)
        {
            value = query;
            return true;
        }
        value = default;
        return false;
    }
}
