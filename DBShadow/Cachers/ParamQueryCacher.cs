using Hand.Cache;
using PocoEmit.Configuration;
using DBShadow.Execute;
using ShadowSql.Engines;
using ShadowSql.Select;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ParamQueryCacher(ISqlEngine engine, IMapperOptions options, int capacity = 128)
    : DictionaryCacher<ParamQueryCacheKey, object>()
{
    #region 配置
    private readonly ISqlEngine _engine = engine;
    private readonly IMapperOptions _options = options;
    /// <summary>
    /// 映射配置
    /// </summary>
    public IMapperOptions Options
        => _options;
    private readonly int _capacity = capacity;
#if NET9_0_OR_GREATER
    private readonly Lock _cacherLock = new();
#else
    private readonly object _cacher = new();
#endif
    /// <summary>
    /// 数据库引擎
    /// </summary>
    public ISqlEngine Engine
        => _engine;
    /// <summary>
    /// 
    /// </summary>
    public int Capacity
        => _capacity;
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
#if NET9_0_OR_GREATER
        lock (_cacherLock)
#else
        lock (_cacher)
#endif
        {
            if (TryGetCache(in key, out query))
                return query!;
            query = _engine.BuildResultQuery<TParam, TEntity>(_options, select, _capacity);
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
