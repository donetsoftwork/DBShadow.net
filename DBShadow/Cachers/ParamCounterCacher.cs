using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Identifiers;

#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ParamCounterCacher(ShadowBuilder builder)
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
    /// 编译
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <returns></returns>
    public ParamCounter<TParam> GetCounter<TParam>(ITableView view)
    {
        var key = new TypedSqlCacheKey(typeof(TParam), view);
        if (TryGetCache<TParam>(in key, out var counter))
            return counter!;
        lock (_cacherLock)
        {
            if (TryGetCache(in key, out counter))
                return counter!;
            counter = _builder.BuildCounter<TParam>(view);
            Save(key, counter);
        }
        return counter!;

    }
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetCache<TParam>(in TypedSqlCacheKey key, out ParamCounter<TParam>? value)
    {
        if (TryGetCache(key, out var cached) && cached is ParamCounter<TParam> query)
        {
            value = query;
            return true;
        }
        value = default;
        return false;
    }
}
