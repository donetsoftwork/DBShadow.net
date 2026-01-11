using DBShadow.Builders;
using PocoEmit.Configuration;
using System;
using System.Data.Common;
#if NET9_0_OR_GREATER
using System.Threading;
#endif

namespace DBShadow.Cachers;

/// <summary>
/// 读取结果委托委托缓存器
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <param name="mapper"></param>
public class ReadResultCacher<TEntity>(IMapperOptions mapper)
{
    private readonly IMapperOptions _mapper = mapper;
    private Func<DbDataReader, TEntity>? _readResult;
#if NET9_0_OR_GREATER
    private readonly Lock _cacherLock = new();
#else
    private readonly object _cacherLock = new();
#endif
    /// <summary>
    /// 获取读取结果委托
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public Func<DbDataReader, TEntity> GetFunc(DbDataReader reader)
    {
        if (_readResult is null)
        {
            lock (_cacherLock)
            {
                if (_readResult is not null)
                    return _readResult;
                var fieldNames = GetFieldNames(reader);
                var func = ResultBuilder.BuildReadResultFunc<TEntity>(_mapper, fieldNames);
                _readResult = func;
            }
        }

        return _readResult;
    }
    /// <summary>
    /// 读取实体
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public TEntity Read(DbDataReader reader)
        => GetFunc(reader)(reader);
    /// <summary>
    /// 获取字段名
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public static string[] GetFieldNames(DbDataReader reader)
    {
        var fieldCount = reader.FieldCount;
        var fieldNames = new string[fieldCount];
        for (int i = 0; i < fieldCount; i++)
        {
            fieldNames[i] = reader.GetName(i);
        }
        return fieldNames;
    }
}
