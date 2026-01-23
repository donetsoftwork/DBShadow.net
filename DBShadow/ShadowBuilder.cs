using DBShadow.Builders;
using DBShadow.Execute;
using DBShadow.Parameters;
using PocoEmit;
using PocoEmit.Configuration;
using ShadowSql.Engines;
using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;
using System;
using System.Data.Common;
#if !NET7_0_OR_GREATER
using DbDataSource = Hand.Data.StringDataSource;
#endif

namespace DBShadow;

/// <summary>
/// 编译器
/// </summary>
/// <param name="options"></param>
/// <param name="engine"></param>
/// <param name="dataSource"></param>
/// <param name="commandBuilder"></param>
/// <param name="capacity"></param>
public sealed class ShadowBuilder(IMapperOptions options, ISqlEngine engine, DbDataSource dataSource, CommandBuilder commandBuilder, int capacity = 128)
    : IShadowBuilder
{
    #region 配置
    private readonly IMapperOptions _options = options;
    private readonly ISqlEngine _engine = engine;
    private readonly DbDataSource _dataSource = dataSource;
    private readonly CommandBuilder _commandBuilder = commandBuilder;
    private readonly int _capacity = capacity;

    /// <summary>
    /// 映射配置
    /// </summary>
    public IMapperOptions Options
        => _options;
    /// <summary>
    /// 数据库引擎
    /// </summary>
    public ISqlEngine Engine
        => _engine;
    /// <summary>
    /// 数据源
    /// </summary>
    public DbDataSource DataSource
        => _dataSource;
    #endregion
    #region Build
    /// <summary>
    /// 构造编译无参sql
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    public NonQuery BuildQuery(IExecuteSql sql)
        => _engine.BuildQuery(sql, _capacity);
    /// <summary>
    /// 构造编译含参sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="sql"></param>
    /// <returns></returns>
    public NonQuery<TParam> BuildQuery<TParam>(IExecuteSql sql)
        => _engine.BuildQuery<TParam>(_options, _commandBuilder, sql, _capacity);
    /// <summary>
    /// 构造无参查询sql
    /// </summary>
    /// <param name="select"></param>
    /// <returns></returns>
    public Scalar BuildScalar(ISelect select)
        => _engine.BuildScalar(select, _capacity);
    /// <summary>
    /// 构造含参查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public ParamScalar<TParam> BuildScalar<TParam>(ISelect select)
        => _engine.BuildScalar<TParam>(_options, _commandBuilder, select, _capacity);
    /// <summary>
    /// 构造无参计数查询sql
    /// </summary>
    /// <param name="view"></param>
    /// <returns></returns>
    public Counter BuildCounter(ITableView view)
        => _engine.BuildCounter(view, _capacity);
    /// <summary>
    /// 构造含参计数查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <returns></returns>
    public ParamCounter<TParam> BuildCounter<TParam>(ITableView view)
        => _engine.BuildCounter<TParam>(_options, _commandBuilder, view, _capacity);
    /// <summary>
    /// 构造无参结果映射查询sql
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public IQuery<TEntity> BuildResult<TEntity>(ISelect select)
      => _engine.BuildResultQuery<TEntity>(_options, select, _capacity);
    /// <summary>
    /// 构造含参结果映射查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    public IParamQuery<TParam, TEntity> BuildResult<TParam, TEntity>(ISelect select)
        => _engine.BuildResultQuery<TParam, TEntity>(_options, _commandBuilder, select, _capacity);
    #endregion
    /// <inheritdoc />
    public ShadowExecutor ToExecutor(int? commandTimeout = null)
        => new(this, new Hand.Data.SqlSource(_dataSource, commandTimeout));
    #region Create
    /// <summary>
    /// 构建编译器
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="engine"></param>
    /// <param name="dataSource"></param>
    /// <param name="parameterFactory"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ShadowBuilder Create(IMapper mapper, ISqlEngine engine, DbDataSource dataSource, IParameterFactory parameterFactory, int capacity = 128)
        => new((IMapperOptions)mapper, engine, dataSource, CommandBuilder.Create(dataSource.CreateConnection().CreateCommand(), parameterFactory), capacity);
    /// <summary>
    /// 构建编译器
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="engine"></param>
    /// <param name="dataSource"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ShadowBuilder Create(IMapper mapper, ISqlEngine engine, DbDataSource dataSource, int capacity = 128)
    {
        var command = dataSource.CreateConnection().CreateCommand();
        return Create((IMapperOptions)mapper, engine, dataSource, command, command.CreateParameter().GetType(), capacity);
    }
    /// <summary>
    /// 构建编译器
    /// </summary>
    /// <param name="options"></param>
    /// <param name="engine"></param>
    /// <param name="dataSource"></param>
    /// <param name="command"></param>
    /// <param name="parameterType"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    internal static ShadowBuilder Create(IMapperOptions options, ISqlEngine engine, DbDataSource dataSource, DbCommand command, Type parameterType, int capacity)
        => new(options, engine, dataSource, CommandBuilder.Create(command, parameterType), capacity);
    #endregion
    #region CreateCache
    /// <summary>
    /// 缓存编译器
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="engine"></param>
    /// <param name="dataSource"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ShadowCachedBuilder CreateCache(IMapper mapper, ISqlEngine engine, DbDataSource dataSource, int capacity = 128)
        => new(Create((IMapperOptions)mapper, engine, dataSource, capacity));
    /// <summary>
    /// 缓存编译器
    /// </summary>
    /// <param name="mapper"></param>
    /// <param name="engine"></param>
    /// <param name="dataSource"></param>
    /// <param name="parameterFactory"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ShadowCachedBuilder CreateCache(IMapper mapper, ISqlEngine engine, DbDataSource dataSource, IParameterFactory parameterFactory, int capacity = 128)
        => new(Create((IMapperOptions)mapper, engine, dataSource, parameterFactory, capacity));
    #endregion
}
