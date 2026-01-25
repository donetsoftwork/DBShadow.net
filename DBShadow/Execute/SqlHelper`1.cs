using System;
using System.Data.Common;

namespace DBShadow.Execute;

/// <summary>
/// SQL工具类
/// </summary>
/// <typeparam name="TParam"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
public class SqlHelper<TParam>(string commandText, Action<DbCommand, TParam> prepareAction)
    : SqlHelper(commandText)
{
    #region 配置
    /// <summary>
    /// 参数初始化委托
    /// </summary>
    protected readonly Action<DbCommand, TParam> _prepareAction = prepareAction;
    /// <summary>
    /// 参数初始化委托
    /// </summary>
    public Action<DbCommand, TParam> PrepareAction
        => _prepareAction;
    #endregion
    ///// <summary>
    ///// 准备Command
    ///// </summary>
    ///// <param name="command"></param>
    ///// <param name="param"></param>
    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public void Prepare(DbCommand command, TParam param)
    //    => _prepareAction(command, param);
}