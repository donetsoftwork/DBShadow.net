using PocoEmit.Builders;
using System;
using System.Linq.Expressions;
using System.Reflection;

namespace DBShadow.Parameters;

/// <summary>
/// 通过方法创建参数
/// </summary>
/// <param name="parameterType"></param>
/// <param name="command"></param>
/// <param name="createParameterMethod"></param>
/// <param name="setParameterNameMethod"></param>
/// <param name="setParameterDbTypeMethod"></param>
/// <param name="setParameterValueMethod"></param>
public class BuildByMethod(Type parameterType, ConstantExpression command, MethodInfo createParameterMethod, MethodInfo setParameterNameMethod, MethodInfo setParameterDbTypeMethod, MethodInfo setParameterValueMethod)
    : ParameterBuilder(parameterType, setParameterNameMethod, setParameterDbTypeMethod, setParameterValueMethod)
{
    #region 配置
    private readonly ConstantExpression _command = command;
    private readonly MethodInfo _createParameterMethod = createParameterMethod;
    #endregion
    /// <inheritdoc />
    public override Expression New(IEmitBuilder builder, Expression parameterName)
    {
        // var parameter = command.CreateParameter();
        var parameter = builder.Temp(_parameterType, EmitHelper.CheckType(Expression.Call(_command, _createParameterMethod), _parameterType));
        // parameter.ParameterName = parameterName;
        SetParameterName(builder, parameter, parameterName);
        return parameter;
    }
}
