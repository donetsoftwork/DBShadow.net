using DBShadow.Builders;
using PocoEmit.Configuration;
using ShadowSql.Identifiers;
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
/// <param name="fields"></param>
public class ReadResultCacher<TEntity>(IMapperOptions mapper, IFieldView[] fields)
{
    #region 配置
    private readonly IMapperOptions _mapper = mapper;
    private readonly IFieldView[] _fields = fields;
    private Func<DbDataReader, TEntity>? _readFunc;
#if NET9_0_OR_GREATER
    private readonly Lock _cacherLock = new();
#else
    private readonly object _cacherLock = new();
#endif
    /// <summary>
    /// 读取委托
    /// </summary>
    public Func<DbDataReader, TEntity>? ReadFunc
        => _readFunc;
    #endregion
    /// <summary>
    /// 获取读取结果委托
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public Func<DbDataReader, TEntity> GetFunc(DbDataReader reader)
    {
        if (_readFunc is null)
        {
            lock (_cacherLock)
            {
                if (_readFunc is not null)
                    return _readFunc;
                var fieldNames = _fields.Length == 0 ? GetNamesByReader(reader) : GetNamesByField(_fields);
                var func = ResultBuilder.BuildReadResultFunc<TEntity>(_mapper, reader, fieldNames);
                _readFunc = func;
            }
        }

        return _readFunc;
    }
    /// <summary>
    /// 读取实体
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public TEntity Read(DbDataReader reader)
        => GetFunc(reader)(reader);
    /// <summary>
    /// 从Reader获取字段名
    /// </summary>
    /// <param name="reader"></param>
    /// <returns></returns>
    public static string[] GetNamesByReader(DbDataReader reader)
    {
        var fieldCount = reader.FieldCount;
        var fieldNames = new string[fieldCount];
        for (int i = 0; i < fieldCount; i++)
        {
            fieldNames[i] = reader.GetName(i);
        }
        return fieldNames;
    }
    /// <summary>
    /// 从字段获取字段名
    /// </summary>
    /// <param name="fields"></param>
    /// <returns></returns>
    public static string[] GetNamesByField(IFieldView[] fields)
    {
        var fieldCount = fields.Length;
        var fieldNames = new string[fieldCount];
        for (int i = 0; i < fieldCount; i++)
        {
            fieldNames[i] = fields[i].ViewName;
        }
        return fieldNames;
    }
}
