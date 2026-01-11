using DBShadow.Execute;
using PocoEmit;
using PocoEmit.Configuration;
using ShadowSql.Engines;
using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;

namespace DBShadow;

/// <summary>
/// 编译器
/// </summary>
/// <param name="engine"></param>
/// <param name="options"></param>
/// <param name="capacity"></param>
public class ShadowBuilder(ISqlEngine engine, IMapperOptions options, int capacity = 128)
{
    #region 配置
    private readonly ISqlEngine _engine = engine;
    private readonly IMapperOptions _options = options;
    private readonly int _capacity = capacity;

    /// <summary>
    /// 数据库引擎
    /// </summary>
    public ISqlEngine Engine
        => _engine;
    /// <summary>
    /// 映射配置
    /// </summary>
    public IMapperOptions Options
        => _options;
    #endregion
    #region Build
    /// <summary>
    /// 构造编译无参sql
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public virtual NonQuery BuildQuery(IExecuteSql sql)
        => _engine.BuildQuery(sql, _capacity);
    /// <summary>
    /// 构造编译含参sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="sql"></param>
    /// <returns></returns>
    public virtual NonQuery<TParam> BuildQuery<TParam>(IExecuteSql sql)
        => _engine.BuildQuery<TParam>(_options, sql, _capacity);
    /// <summary>
    /// 构造无参查询sql
    /// </summary>
    /// <param name="select"></param>
    /// <returns></returns>
    public virtual Scalar BuildScalar(ISelect select)
        => _engine.BuildScalar(select, _capacity);
    /// <summary>
    /// 构造含参查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public virtual ParamScalar<TParam> BuildScalar<TParam>(ISelect select)
        => _engine.BuildScalar<TParam>(_options, select, _capacity);
    /// <summary>
    /// 构造计数查询sql
    /// </summary>
    /// <param name="view"></param>
    /// <returns></returns>
    public virtual Counter BuildCounter(ITableView view)
        => _engine.BuildCounter(view, _capacity);
    /// <summary>
    /// 构造计数查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <returns></returns>
    public virtual ParamCounter<TParam> BuildCounter<TParam>(ITableView view)
        => _engine.BuildCounter<TParam>(_options, view, _capacity);
    /// <summary>
    /// 构造无参结果映射查询sql
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public virtual IQuery<TEntity> BuildResult<TEntity>(ISelect select)
      => _engine.BuildResultQuery<TEntity>(_options, select, _capacity);
    /// <summary>
    /// 构造含参结果映射查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public virtual IParamQuery<TParam, TEntity> BuildResult<TParam, TEntity>(ISelect select)
        => _engine.BuildResultQuery<TParam, TEntity>(_options, select, _capacity);
    #endregion
    /// <summary>
    /// 无缓存执行器
    /// </summary>
    /// <param name="engine"></param>
    /// <param name="mapper"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ShadowBuilder CreateNoCache(ISqlEngine engine, IMapper mapper, int capacity = 128)
        => new(engine, (IMapperOptions)mapper, capacity);
    /// <summary>
    /// 缓存执行器
    /// </summary>
    /// <param name="engine"></param>
    /// <param name="mapper"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ShadowBuilder CreateCache(ISqlEngine engine, IMapper mapper, int capacity = 128)
        => new ShadowCachedBuilder(engine, (IMapperOptions)mapper, capacity);
}
