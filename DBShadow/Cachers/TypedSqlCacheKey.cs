using ShadowSql.Fragments;
using System;

namespace DBShadow.Cachers;

/// <summary>
/// 强类型Sql缓存键
/// </summary>
/// <param name="typed"></param>
/// <param name="sql"></param>
internal readonly struct TypedSqlCacheKey(Type typed, ISqlEntity sql)
    : IEquatable<TypedSqlCacheKey>
{
    #region 配置
    private readonly Type _typed = typed;
    private readonly ISqlEntity _sql = sql;
    /// <summary>
    /// 类型
    /// </summary>
    public Type Typed
        => _typed;
    /// <summary>
    /// Sql实体
    /// </summary>
    public ISqlEntity Sql 
        => _sql;
    #endregion
    /// <inheritdoc />
    public override int GetHashCode()
#if (NETSTANDARD1_1 || NETSTANDARD1_3 || NETSTANDARD1_6 || NET45)
        => _paramType.GetHashCode() ^ _sql.GetHashCode();
#else
        => HashCode.Combine(_typed, _sql);
#endif
    #region IEquatable
    /// <inheritdoc />
    public bool Equals(TypedSqlCacheKey other)
        => _typed.Equals(other._typed) && _sql.Equals(other._sql);
    /// <inheritdoc />
    public override bool Equals(object? other)
        => other is TypedSqlCacheKey key && Equals(key);
    #endregion
}
