using ShadowSql.Components;
using ShadowSql.Cursors;
using ShadowSql.Engines;
using ShadowSql.Select;
using ShadowSql.Values;
using System.Collections.Generic;
using System.Text;

namespace DBShadow.Contexts;

/// <summary>
/// 参数化上线文
/// </summary>
/// <param name="engine">数据库引擎</param>
public class ParameterSqlContext(ISqlEngine engine)
    : ISqlEngine
{
    #region 配置
    private readonly ISqlEngine _engine = engine;
    private readonly HashSet<string> _parameters = [];
    private readonly Dictionary<string, string> _collect= [];
    ISelectComponent ISqlEngine.SelectComponent
        => _engine.SelectComponent;
    ISqlValueComponent ISqlEngine.SqlValueComponent
        => _engine.SqlValueComponent;
    IPluginProvider? ISqlEngine.PluginProvider
        => _engine.PluginProvider;
    /// <summary>
    /// 参数
    /// </summary>
    public IReadOnlyCollection<string> Parameters
        => _parameters;
    /// <summary>
    /// 集合参数(IN参数)
    /// </summary>
    public IDictionary<string, string> Collect
        => _collect;
    #endregion
    /// <summary>
    /// 清除参数
    /// </summary>
    public void Clear()
    {
        _parameters.Clear();
        _collect.Clear();
    }
    ///// <summary>
    ///// 构造sql
    ///// </summary>
    ///// <param name="fragment"></param>
    ///// <param name="capacity"></param>
    ///// <returns></returns>
    //public string Build(ISqlEntity fragment, int capacity = 128)
    //    => this.Sql(fragment, capacity);
    #region ISqlEngine
    /// <inheritdoc/>
    void ISqlEngine.Identifier(StringBuilder sql, string name)
        => _engine.Identifier(sql, name);
    /// <inheritdoc/>
    void ISqlEngine.Parameter(StringBuilder sql, string name)
    {
        _engine.Parameter(sql, name);
        if (_parameters.Contains(name))
            return;
        _parameters.Add(name);
    }
    /// <inheritdoc/>
    void ISqlEngine.CollectParameter(StringBuilder sql, string name)
    {
        _engine.CollectParameter(sql, name);
        if (_collect.ContainsKey(name))
            return;
        var sb = new StringBuilder();
        _engine.CollectParameter(sb, name);
        _collect[name] = sb.ToString();
    }
    void ISqlEngine.ColumnAs(StringBuilder sql, string alias)
        => _engine.ColumnAs(sql, alias);
    void ISqlEngine.TableAs(StringBuilder sql, string alias)
        => _engine.TableAs(sql, alias);
    void ISqlEngine.InsertPrefix(StringBuilder sql)
        => _engine.InsertPrefix(sql);
    void ISqlEngine.InsertMultiPrefix(StringBuilder sql)
        => _engine.InsertMultiPrefix(sql);
    bool ISqlEngine.InsertedIdentity(StringBuilder sql)
        => _engine.InsertedIdentity(sql);
    void ISqlEngine.Count(StringBuilder sql)
        => _engine.Count(sql);
    void ISqlEngine.LogicNot(StringBuilder sql)
        => _engine.LogicNot(sql);
    string ISqlEngine.Escape(string sqlValue)
        => _engine.Escape(sqlValue);
    void ISqlEngine.Select(StringBuilder sql, ISelect select)
        => _engine.SelectComponent.Select(this, sql, select);
    void ISqlEngine.SelectCursor(StringBuilder sql, ISelect select, ICursor cursor)
        => _engine.SelectComponent.SelectCursor(this, sql, select, cursor);
    void ISqlEngine.DeletePrefix(StringBuilder sql)
        => _engine.DeletePrefix(sql);
    void ISqlEngine.TruncatePrefix(StringBuilder sql)
        => _engine.TruncatePrefix(sql);
    void ISqlEngine.UpdatePrefix(StringBuilder sql)
        => _engine.UpdatePrefix(sql);
    void ISqlEngine.SelectPrefix(StringBuilder sql)
        => _engine.SelectPrefix(sql);
    ISqlValue ISqlValueComponent.SqlValue<T>(T value)
        => _engine.SqlValueComponent.SqlValue(value);
    #endregion
}
