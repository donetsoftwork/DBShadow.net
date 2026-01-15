using DBShadow.Builders;
using DBShadow.Cachers;
using DBShadow.Contexts;
using DBShadow.Execute;
using PocoEmit.Builders;
using PocoEmit.Configuration;
using ShadowSql;
using ShadowSql.Engines;
using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq.Expressions;

namespace DBShadow;

/// <summary>
/// sql编译服务
/// </summary>
public static partial class CompileServices
{
    #region BuildSql
    #region BuildQuery
    /// <summary>
    /// 构造编译无参sql
    /// </summary>
    /// <param name="engine"></param>
    /// <param name="sql"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static NonQuery BuildQuery(this ISqlEngine engine, IExecuteSql sql, int capacity = 128)
        => new(engine.Sql(sql, capacity));
    /// <summary>
    /// 构造编译含参sql
    /// </summary>
    /// <typeparam name="TParam">参数类型</typeparam>
    /// <param name="engine"></param>
    /// <param name="options"></param>
    /// <param name="sql"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static NonQuery<TParam> BuildQuery<TParam>(this ISqlEngine engine, IMapperOptions options, IExecuteSql sql, int capacity = 128)
    {
        var context = new ParameterSqlContext(engine);
        var commandText = context.Sql(sql, capacity);
        var prepareAction = BuildPrepareAction<TParam>(options, context.Parameters, context.Collect);
        return new NonQuery<TParam>(commandText, prepareAction);
    }
    #endregion
    #region BuildScalar
    /// <summary>
    /// 构造无参查询sql
    /// </summary>
    /// <param name="engine"></param>
    /// <param name="select"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static Scalar BuildScalar(this ISqlEngine engine, ISelect select, int capacity = 128)
        => new(engine.Sql(select, capacity));
    /// <summary>
    /// 构造含参查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="engine"></param>
    /// <param name="options"></param>
    /// <param name="select"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ParamScalar<TParam> BuildScalar<TParam>(this ISqlEngine engine, IMapperOptions options, ISelect select, int capacity = 128)
    {
        var context = new ParameterSqlContext(engine);
        var commandText = context.Sql(select, capacity);
        var prepareAction = BuildPrepareAction<TParam>(options, context.Parameters, context.Collect);
        return new ParamScalar<TParam>(commandText, prepareAction);
    }
    #endregion
    #region BuildCounter
    /// <summary>
    /// 构造计数查询
    /// </summary>
    /// <param name="engine"></param>
    /// <param name="view"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static Counter BuildCounter(this ISqlEngine engine, ITableView view, int capacity = 128)
        => new(engine.CountSql(view, capacity));
    /// <summary>
    /// 构造计数查询
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="engine"></param>
    /// <param name="options"></param>
    /// <param name="view"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static ParamCounter<TParam> BuildCounter<TParam>(this ISqlEngine engine, IMapperOptions options, ITableView view, int capacity = 128)
    {
        var context = new ParameterSqlContext(engine);
        var commandText = context.CountSql(view, capacity);
        var prepareAction = BuildPrepareAction<TParam>(options, context.Parameters, context.Collect);
        return new ParamCounter<TParam>(commandText, prepareAction);
    }
    #endregion
    #region BuildResultQuery
    /// <summary>
    /// 构造无参结果映射查询sql
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="engine"></param>
    /// <param name="options"></param>
    /// <param name="select"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static IQuery<TEntity> BuildResultQuery<TEntity>(this ISqlEngine engine, IMapperOptions options, ISelect select, int capacity = 128)
    {
        var commandText = engine.Sql(select, capacity);

        if (options.CheckPrimitive(typeof(TEntity)))
            return new PrimitiveQuery<TEntity>(commandText);
        var readResultCacher = new ReadResultCacher<TEntity>(options, [.. select.Selected]);
        return new AnonymousQuery<TEntity>(commandText, readResultCacher);
        //var fieldNames = select.Selected.Select(v=> v.ViewName).ToArray();
        //if (fieldNames.Length == 0)
        //{
   
        //}
        //var readResultFunc = ResultBuilder.BuildReadResultFunc<TEntity>(options, fieldNames);
        //return new Query<TEntity>(commandText, readResultFunc);
    }
    /// <summary>
    /// 构造含参结果映射查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="engine"></param>
    /// <param name="options"></param>
    /// <param name="select"></param>
    /// <param name="capacity"></param>
    /// <returns></returns>
    public static IParamQuery<TParam, TEntity> BuildResultQuery<TParam, TEntity>(this ISqlEngine engine, IMapperOptions options, ISelect select, int capacity = 128)
    {
        var context = new ParameterSqlContext(engine);
        var commandText = context.Sql(select, capacity);
        var prepareAction = BuildPrepareAction<TParam>(options, context.Parameters, context.Collect);

        if (options.CheckPrimitive(typeof(TEntity)))
            return new ParamPrimitiveQuery<TParam, TEntity>(commandText, prepareAction);
        var readResultCacher = new ReadResultCacher<TEntity>(options, [.. select.Selected]);
        return new AnonymousParamQuery<TParam, TEntity>(commandText, prepareAction, readResultCacher);
        //var fieldNames = select.Selected.Select(v => v.ViewName).ToArray();
        //if (fieldNames.Length == 0)
        //{
        //    var readResultCacher = new ReadResultCacher<TEntity>(options, [.. select.Selected]);
        //    return new AnonymousParamQuery<TParam, TEntity>(commandText, prepareAction, readResultCacher);
        //}
        //var readResult = ResultBuilder.BuildReadResultFunc<TEntity>(options, fieldNames);
        //return new ParamQuery<TParam, TEntity>(commandText, prepareAction, readResult);
    }
    #endregion
    #endregion
    /// <summary>
    /// 构造参数初始化委托
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="options"></param>
    /// <param name="parameterNames"></param>
    /// <param name="collect"></param>
    /// <returns></returns>
    public static Action<DbCommand, TParam> BuildPrepareAction<TParam>(this IMapperOptions options, IEnumerable<string> parameterNames, IDictionary<string, string> collect)
    {
        var command = Expression.Parameter(typeof(DbCommand), "command");
        var actionBuilder = new ArgumentBuilder(command);
        var param = ParametersBuilder.Build<TParam>(actionBuilder, command, options, parameterNames, collect);
        ParameterExpression[] parameters = [command, param];
        var body = actionBuilder.CreateAction(false, parameters);
        var lambda = Expression.Lambda<Action<DbCommand, TParam>>(body, parameters);
        return Compiler.Instance.CompileDelegate(lambda);
    }
}
