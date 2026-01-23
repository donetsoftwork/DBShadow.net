using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Fragments;

#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class NonQuery2Cacher(ShadowBuilder builder)
    : DictionaryCacher<TypedSqlCacheKey, SqlHelper>()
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
    /// <param name="sql"></param>
    /// <returns></returns>
    public NonQuery<TParam> GetQuery<TParam>(IExecuteSql sql)
    {
        var key = new TypedSqlCacheKey(typeof(TParam), sql);
        if (TryGetCache<TParam>(in key, out var query))
            return query!;
        lock (_cacherLock)
        {
            if (TryGetCache(in key, out query))
                return query!;
            query = _builder.BuildQuery<TParam>(sql);
            Save(key, query);
        }
        return query;
    }
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetCache<TParam>(in TypedSqlCacheKey key, out NonQuery<TParam>? value)
    {
        if (TryGetCache(key, out var cached) && cached is NonQuery<TParam> query)
        {
            value = query;
            return true;
        }
        value = default;
        return false;
    }
}
