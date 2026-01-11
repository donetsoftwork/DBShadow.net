using Hand.Data;
using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;

namespace DBShadow.Execute;

/// <summary>
/// 含参查询SQL
/// </summary>
/// <typeparam name="TParam"></typeparam>
/// <param name="commandText"></param>
/// <param name="prepareAction"></param>
public class ParamScalar<TParam>(string commandText, Action<DbCommand, TParam> prepareAction)
    : ParamScalarBase<TParam>(commandText, prepareAction)
{
    #region GetScalarAsync
    /// <summary>
    /// 获取第一行第一列
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    /// <param name="source"></param>
    /// <param name="param"></param>
    /// <param name="token"></param>
    /// <returns></returns>
    public Task<TValue> GetScalarAsync<TValue>(ISqlSource source, TParam param, CancellationToken token = default)
        => ScalarCoreAsync<TValue>(source, param, token);
    #endregion
}
