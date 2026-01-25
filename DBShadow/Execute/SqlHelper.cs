using System.Data.Common;
using System.Runtime.CompilerServices;

namespace DBShadow.Execute;

/// <summary>
/// SQL工具类
/// </summary>
/// <param name="commandText"></param>
public class SqlHelper(string commandText)
{
    #region 配置
    /// <summary>
    /// sql文本
    /// </summary>
    protected readonly string _commandText = commandText;
    /// <summary>
    /// sql文本
    /// </summary>
    public string CommandText
        => _commandText;
    #endregion
    /// <summary>
    /// 读取值
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="reader"></param>
    /// <param name="ordinal"></param>
    /// <returns></returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TValue ReadValue<TValue>(DbDataReader reader, int ordinal = 0)
        => reader.IsDBNull(ordinal) ? default! : reader.GetFieldValue<TValue>(ordinal);    
}