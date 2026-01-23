using DBShadow.Parameters;
using MySqlConnector;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Linq.Expressions;

namespace DBShadowTests.MySql;

/// <summary>
/// 原型工厂测试
/// </summary>
public class PrototypeFactoryTests
{
    private static readonly ParameterFactory _original = ParameterFactory.Create(new MySqlCommand());
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner<MySqlParameter>();
    private static readonly CloneParameterBuilder _parameterBuilder = new(_original, _cloner);
    private static readonly CloneCollectParameterBuilder _collectBuilder = new(_original, _cloner);
    private static readonly CloneParameterFactory _factory = new(_parameterBuilder, _collectBuilder);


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
    [Fact]
    public void GetCollectBuilder()
    {
        var builder = _factory.GetCollectBuilder(typeof(long));
        Assert.NotNull(builder);
        Ids(builder);
    }

    private static void Ids(ICollectParameterBuilder prototype)
    {
        const string prefix = "Id";
        var func = BuildIndex<long>(prefix, prototype);
        var ids = new List<long> { 1L, 2L, 3L };
        for (var i = 0; i < ids.Count; i++)
        {
            var id = ids[i];
            var indexParameter = func(i, id);
            Assert.NotNull(indexParameter);
            Assert.Equal(prefix + i, indexParameter.ParameterName);
            Assert.Equal(id, indexParameter.Value);
        }
    }

    private static void Create<TValue>(string name, TValue parameterValue, object expected)
    {
        var value = Expression.Variable(typeof(TValue), "value");
        var builder = new ArgumentBuilder(value);
        var parameter = _factory.Create(builder, name, value);
        ParameterExpression[] parameters = [value];
        var body = builder.CreateFunc(false, parameter, parameters);
        var lambda = Expression.Lambda<Func<TValue, MySqlParameter>>(body, parameters);
        var func = lambda.Compile();
        var idParameter = func(parameterValue);
        Assert.NotNull(idParameter);
        Assert.Equal(name, idParameter.ParameterName);
        Assert.Equal(expected, idParameter.Value);
    }

    private static Func<int, TValue, MySqlParameter> BuildIndex<TValue>(string prefix, ICollectParameterBuilder collectBuilder)
    {
        var index = Expression.Variable(typeof(int), "index");
        var value = Expression.Variable(typeof(TValue), "value");

        var builder = new ArgumentBuilder(value);
        var parameter = collectBuilder.CreateIndex(builder, Expression.Constant(prefix), index, value);
        ParameterExpression[] parameters = [index, value];
        var body = builder.CreateFunc(false, (Expression)parameter, parameters);
        var lambda = Expression.Lambda<Func<int, TValue, MySqlParameter>>(body, parameters);
        var code = FastExpressionCompiler.ToCSharpPrinter.ToCSharpString(lambda);
        Console.WriteLine(code);
        return lambda.Compile();
    }
}
