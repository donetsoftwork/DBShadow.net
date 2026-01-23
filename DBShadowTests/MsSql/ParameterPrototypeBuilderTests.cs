using DBShadow.Parameters;
using Microsoft.Data.SqlClient;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Data;
using System.Linq.Expressions;

namespace DBShadowTests.MsSql;

/// <summary>
/// 参数原型构造器测试
/// </summary>
public class ParameterPrototypeBuilderTests
{
    private static readonly ParameterFactory _original = ParameterFactory.Create(new SqlCommand());
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner<SqlParameter>();
    private static readonly CloneParameterBuilder _builder = new(_original, _cloner);

    [Fact]
    public void GetProtoType()
    {
        string name = "Id";
        var protoType = _builder.GetProtoType(name, typeof(long)) as SqlParameter;
        Assert.NotNull(protoType);
        Assert.Equal(name, protoType.ParameterName);
        Assert.Equal(SqlDbType.BigInt, protoType.SqlDbType);
    }
    [Fact]
    public void Long()
        => Create("Id", 1L, 1L);
    [Fact]
    public void Null()
        => Create<long?>("Id", null, DBNull.Value);
    [Fact]
    public void NullAble()
        => Create<long?>("Id", 1L, 1L);
    [Fact]
    public void String()
        => Create("Name", "Jxj", "Jxj");


    private static void Create<TValue>(string name, TValue parameterValue, object expected)
    {
        var func = CreateFunc<TValue>(_builder, name);
        var idParameter = func(parameterValue);
        Assert.NotNull(idParameter);
        Assert.Equal(name, idParameter.ParameterName);
        Assert.Equal(expected, idParameter.Value);
    }

    private static Func<TValue, SqlParameter> CreateFunc<TValue>(IParameterBuilder parameterBuilder, string name)
    {
        var value = Expression.Variable(typeof(TValue), "value");
        var builder = new ArgumentBuilder(value);
        var parameter = parameterBuilder.Create(builder, name, value);
        ParameterExpression[] parameters = [value];
        var body = builder.CreateFunc(false, parameter, parameters);
        var lambda = Expression.Lambda<Func<TValue, SqlParameter>>(body, parameters);
        var code = FastExpressionCompiler.ToCSharpPrinter.ToCSharpString(lambda);
        Console.WriteLine(code);
        return lambda.Compile();
    }
}
