using DBShadow.Execute;
using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;
#if NET7_0_OR_GREATER
using System.Data.Common;
#else
using DbDataSource = Hand.Data.StringDataSource;
#endif

namespace DBShadow;

/// <summary>
/// 编译器接口
/// </summary>
public interface IShadowBuilder
{
    /// <summary>
    /// 数据源
    /// </summary>
    DbDataSource DataSource { get; }
    /// <summary>
    /// 转化为执行器
    /// </summary>
    /// <param name="commandTimeout"></param>
    /// <returns></returns>
    ShadowExecutor ToExecutor(int? commandTimeout = null);
    /// <summary>
    /// 构造无参计数查询sql
    /// </summary>
    /// <param name="view"></param>
    /// <returns></returns>
    Counter BuildCounter(ITableView view);
    /// <summary>
    /// 构造含参计数查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <returns></returns>
    ParamCounter<TParam> BuildCounter<TParam>(ITableView view);
    /// <summary>
    /// 构造编译无参sql
    /// </summary>
    /// <param name="sql"></param>
    /// <returns></returns>
    NonQuery BuildQuery(IExecuteSql sql);
    /// <summary>
    /// 构造编译含参sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="sql"></param>
    /// <returns></returns>
    NonQuery<TParam> BuildQuery<TParam>(IExecuteSql sql);
    /// <summary>
    /// 构造无参结果映射查询sql
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    IQuery<TEntity> BuildResult<TEntity>(ISelect select);
    /// <summary>
    /// 构造含参结果映射查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    IParamQuery<TParam, TEntity> BuildResult<TParam, TEntity>(ISelect select);
    /// <summary>
    /// 构造无参查询sql
    /// </summary>
    /// <param name="select"></param>
    /// <returns></returns>
    Scalar BuildScalar(ISelect select);
    /// <summary>
    /// 构造含参查询sql
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <returns></returns>
    ParamScalar<TParam> BuildScalar<TParam>(ISelect select);
}