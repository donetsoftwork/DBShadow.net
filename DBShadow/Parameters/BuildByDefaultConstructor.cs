using PocoEmit.Builders;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace DBShadow.Parameters;

/// <summary>
/// 通过构造函数创建参数
/// </summary>
/// <param name="parameterType"></param>
/// <param name="constructor"></param>
/// <param name="setParameterNameMethod"></param>
/// <param name="setParameterDbTypeMethod"></param>
/// <param name="setParameterValueMethod"></param>
public class BuildByDefaultConstructor(Type parameterType, ConstructorInfo constructor, MethodInfo setParameterNameMethod, MethodInfo setParameterDbTypeMethod, MethodInfo setParameterValueMethod)
    : ParameterBuilder(parameterType, setParameterNameMethod, setParameterDbTypeMethod, setParameterValueMethod)
{
    #region 配置
    private readonly ConstructorInfo _constructor = constructor;
    #endregion
    /// <inheritdoc />
    public override Expression New(IEmitBuilder builder, Expression parameterName)
    {
        // var parameter = new SqlParameter();
        var parameter = builder.Temp(_parameterType, Expression.New(_constructor));
        // parameter.ParameterName = parameterName;
        SetParameterName(builder, parameter, parameterName);
        return parameter;
    }
}
