using System;

namespace DBShadow.Cachers;

/// <summary>
/// 命名强类型缓存键
/// </summary>
/// <param name="typed"></param>
/// <param name="name"></param>
internal readonly struct NameTypedCacheKey(string name, Type typed)
    : IEquatable<NameTypedCacheKey>
{
    #region 配置
    private readonly Type _typed = typed;
    private readonly string _name = name;
    /// <summary>
    /// 类型
    /// </summary>
    public Type Typed
        => _typed;
    /// <summary>
    /// Sql实体
    /// </summary>
    public string Name
        => _name;
    #endregion
    /// <inheritdoc />
    public override int GetHashCode()
#if (NETSTANDARD1_1 || NETSTANDARD1_3 || NETSTANDARD1_6 || NET45)
        => _type.GetHashCode() ^ _name.GetHashCode();
#else
        => HashCode.Combine(_typed, _name);
#endif
    #region IEquatable
    /// <inheritdoc />
    public bool Equals(NameTypedCacheKey other)
        => _typed.Equals(other._typed) && _name.Equals(other._name);
    /// <inheritdoc />
    public override bool Equals(object? other)
        => other is NameTypedCacheKey key && Equals(key);
    #endregion
}
