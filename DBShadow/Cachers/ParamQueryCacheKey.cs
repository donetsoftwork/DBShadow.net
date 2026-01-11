using ShadowSql.Fragments;
using ShadowSql.Select;
using System;

namespace DBShadow.Cachers;

internal readonly struct ParamQueryCacheKey(Type paramType, Type typed, ISelect select)
    : IEquatable<ParamQueryCacheKey>
{
    #region 配置
    private readonly Type _paramType = paramType;
    private readonly Type _typed = typed;
    private readonly ISelect _select = select;
    /// <summary>
    /// 类型
    /// </summary>
    public Type Typed
        => _typed;
    /// <summary>
    /// Sql实体
    /// </summary>
    public ISqlEntity Select
        => _select;
    #endregion
    /// <inheritdoc />
    public override int GetHashCode()
#if (NETSTANDARD1_1 || NETSTANDARD1_3 || NETSTANDARD1_6 || NET45)
        => _paramType.GetHashCode() ^ _typed.GetHashCode() ^ _sql.GetHashCode();
#else
        => HashCode.Combine(_paramType, _typed, _select);
#endif
    #region IEquatable
    /// <inheritdoc />
    public bool Equals(ParamQueryCacheKey other)
        => _paramType.Equals(other._paramType) && _typed.Equals(other._typed) && _select.Equals(other._select);
    /// <inheritdoc />
    public override bool Equals(object? other)
        => other is TypedSqlCacheKey key && Equals(key);
    #endregion
}
