using Hand.Data;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 查询Sql
/// </summary>
/// <param name="commandText"></param>
public class Scalar(string commandText)
    : ScalarBase(commandText)
{
    #region ExecuteScalarAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="source"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<TValue> GetScalarAsync<TValue>(ISqlSource source, CancellationToken token = default)
        => ScalarCoreAsync<TValue>(source, token);
    #endregion;
}
