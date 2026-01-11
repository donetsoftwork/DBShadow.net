using Hand.Cache;
using PocoEmit.Configuration;
using DBShadow.Execute;
using ShadowSql.Engines;
using ShadowSql.Select;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

internal class ParamScalarCacher(ISqlEngine engine, IMapperOptions options, int capacity = 128)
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
    /// <param name="select"></param>
    /// <returns></returns>
    public ParamScalar<TParam> GetScalar<TParam>(ISelect select)
    {
        var key = new TypedSqlCacheKey(typeof(TParam), select);
        if (TryGetCache<TParam>(in key, out var scalar))
            return scalar!;
#if NET9_0_OR_GREATER
        lock (_cacherLock)
#else
        lock (_cacher)
#endif
        {
            if (TryGetCache(in key, out scalar))
                return scalar!;
            scalar = _engine.BuildScalar<TParam>(_options, select, _capacity);
            Save(key, scalar);
        }
        return scalar!;

    }
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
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
