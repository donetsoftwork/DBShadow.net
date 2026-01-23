using DBShadow.Execute;
using Hand.Cache;
using ShadowSql.Engines;
using ShadowSql.Select;

#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ParamScalarCacher(ShadowBuilder builder)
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
    /// <param name="select"></param>
    /// <returns></returns>
    public ParamScalar<TParam> GetScalar<TParam>(ISelect select)
    {
        var key = new TypedSqlCacheKey(typeof(TParam), select);
        if (TryGetCache<TParam>(in key, out var scalar))
            return scalar!;
        lock (_cacherLock)
        {
            if (TryGetCache(in key, out scalar))
                return scalar!;
            scalar = _builder.BuildScalar<TParam>(select);
            Save(key, scalar);
        }
        return scalar!;

    }
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="key"></param>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetCache<TParam>(in TypedSqlCacheKey key, out ParamScalar<TParam>? value)
    {
        if (TryGetCache(key, out var cached) && cached is ParamScalar<TParam> query)
        {
            value = query;
            return true;
        }
        value = default;
        return false;
    }
}
