using System;
using System.Data.Common;
using System.Runtime.CompilerServices;

namespace DBShadow.Execute;

/// <summary>
/// 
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
    /// <summary>
    /// 准备Command
    /// </summary>
    /// <param name="command"></param>
    /// <param name="param"></param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Prepare(DbCommand command, TParam param)
        => _prepareAction(command, param);
    ///// <summary>
    ///// 构造Command
    ///// </summary>
    ///// <returns></returns>
    //public IDisposableResource<DbCommand> CreateCommand(ISqlSource source, TParam param)
    //{
    //    var commandWrapped = source.CreateCommand(_commandText);
    //    _prepareAction(commandWrapped.Original, param);
    //    return commandWrapped;
    //}
    ///// <summary>
    ///// 初始化Command
    ///// </summary>
    ///// <param name="connection"></param>
    ///// <param name="param"></param>
    ///// <param name="transaction"></param>
    ///// <returns></returns>
    //public DbCommand CreateCommand(DbConnection connection, TParam param, DbTransaction? transaction = null)
    //{
    //    var cmd = CreateCommand(connection, _commandText, transaction);
    //    _prepareAction(cmd, param);
    //    //cmd.Prepare();
    //    return cmd;
    //}
}