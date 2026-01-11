using DBShadow.Builders;
using Hand.Cache;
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
/// <param name="mapper"></param>
public class ReadResultCacher(IMapperOptions mapper)
    : DictionaryCacher<Type, Delegate>()
{
    private readonly IMapperOptions _mapper = mapper;
#if NET9_0_OR_GREATER
    private readonly Lock _cacherLock = new();
#else
    private readonly object _cacherLock = new();
#endif

    /// <summary>
    /// 获取读取结果委托
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="fieldNames"></param>
    /// <returns></returns>
    public Func<DbDataReader, TResult> GetFunc<TResult>(string[] fieldNames)
    {
        if (TryGetCache<TResult>(out var func))
            return func!;
#if NET9_0_OR_GREATER
        lock (_cacherLock)
#else
        lock (_cacherLock)
#endif
        {
            if (TryGetCache(out func))
                return func!;
            func = ResultBuilder.BuildReadResultFunc<TResult>(_mapper, fieldNames);
            Save(typeof(TResult), func);
        }
        return func!;
    }
    ///// <summary>
    ///// 获取读取结果委托
    ///// </summary>
    ///// <typeparam name="TResult"></typeparam>
    ///// <param name="reader"></param>
    ///// <returns></returns>
    //public Func<DbDataReader, TResult> GetFunc<TResult>(DbDataReader reader)
    //    => GetFunc<TResult>(GetFieldNames(reader));
    /// <summary>
    /// 获取缓存
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="value"></param>
    /// <returns></returns>
    private bool TryGetCache<TResult>(out Func<DbDataReader, TResult>? value)
    {
        if (TryGetCache(typeof(TResult), out var cached) && cached is Func<DbDataReader, TResult> func)
        {
            value = func;
            return true;
        }
        value = default;
        return false;
    }
    ///// <summary>
    ///// 获取字段名
    ///// </summary>
    ///// <param name="reader"></param>
    ///// <returns></returns>
    //public static string[] GetFieldNames(DbDataReader reader)
    //{
    //    var fieldCount = reader.FieldCount;
    //    var fieldNames = new string[fieldCount];
    //    for (int i = 0; i < fieldCount; i++)
    //    {
    //        fieldNames[i] = reader.GetName(i);
    //    }
    //    return fieldNames;
    //}
}
