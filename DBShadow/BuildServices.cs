using DBShadow.Execute;
using ShadowSql.Fragments;
using ShadowSql.Identifiers;
using ShadowSql.Select;

namespace DBShadow;

/// <summary>
/// 编译扩展方法
/// </summary>
public static partial class CompileServices
{
    #region Build
    /// <summary>
    /// 异步执行编译
    /// </summary>
    /// <param name="sql">sql</param>
    /// <param name="builder">编译器</param>
    /// <returns></returns>
    public static NonQuery Build(this IExecuteSql sql, IShadowBuilder builder)
        => builder.BuildQuery(sql);
    /// <summary>
    /// 异步执行编译
    /// </summary>
    /// <param name="sql">sql</param>
    /// <param name="builder">执行器</param>
    /// <returns></returns>
    public static NonQuery<TParam> Build<TParam>(this IExecuteSql sql, IShadowBuilder builder)
        => builder.BuildQuery<TParam>(sql);
    #endregion
    #region BuildScalar
    /// <summary>
    /// 获取第一行第一列编译
    /// </summary>
    /// <param name="select"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static Scalar BuildScalar(this ISelect select, IShadowBuilder builder)
        => builder.BuildScalar(select);
    /// <summary>
    /// 获取第一行第一列编译
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static ParamScalar<TParam> BuildScalar<TParam>(this ISelect select, IShadowBuilder builder)
         => builder.BuildScalar<TParam>(select);
    #endregion
    #region BuildCounter
    #region ITableView
    /// <summary>
    /// 计数
    /// </summary>
    /// <param name="view"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static Counter BuildCounter(this ITableView view, IShadowBuilder builder)
        => builder.BuildCounter(view);
    /// <summary>
    /// 计数编译
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="view"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static ParamCounter<TParam> BuildCounter<TParam>(this ITableView view, IShadowBuilder builder)
        => builder.BuildCounter<TParam>(view);
    #endregion
    #region ISelect
    /// <summary>
    /// 计数编译
    /// </summary>
    /// <param name="select"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static Counter BuildCounter(this ISelect select, IShadowBuilder builder)
        => builder.BuildCounter(select.Original);
    /// <summary>
    /// 计数编译
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <param name="select"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static ParamCounter<TParam> BuildCounter<TParam>(this ISelect select, IShadowBuilder builder)
        => builder.BuildCounter<TParam>(select.Original);
    #endregion
    #endregion
    #region BuildQuery
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <param name="select"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static IQuery<TEntity> BuildQuery<TEntity>(this ISelect select, IShadowBuilder builder)
        => builder.BuildResult<TEntity>(select);
    /// <summary>
    /// 获取多行
    /// </summary>
    /// <typeparam name="TParam"></typeparam>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="select"></param>
    /// <param name="builder"></param>
    /// <returns></returns>
    public static IParamQuery<TParam, TEntity> BuildQuery<TParam, TEntity>(this ISelect select, IShadowBuilder builder)
        => builder.BuildResult<TParam, TEntity>(select);
    #endregion
}