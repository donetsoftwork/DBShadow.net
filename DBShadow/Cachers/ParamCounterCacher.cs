using Hand.Cache;
using PocoEmit.Configuration;
using DBShadow.Execute;
using ShadowSql.Engines;
using ShadowSql.Identifiers;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ParamCounterCacher(ISqlEngine engine, IMapperOptions options, int capacity = 128)
    : DictionaryCacher<TypedSqlCacheKey, SqlHelper>()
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
#if NET9_0_OR_GREATER
        lock (_cacherLock)
#else
        lock (_cacher)
#endif
        {
            if (TryGetCache(in key, out counter))
                return counter!;
            counter = _engine.BuildCounter<TParam>(_options, view, _capacity);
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
