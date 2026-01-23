using DBShadow.Parameters;
using MySqlConnector;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Linq.Expressions;

namespace DBShadowTests.MySql;

public class CollectParameterPrototypeTests
{
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner<MySqlParameter>();
    private const string _prefix = "Id";
    private static readonly ParameterFactory _original = ParameterFactory.Create(new MySqlCommand());
    private static readonly CollectParameterPrototype _prototype = new(_original.ParameterBuilder, new MySqlParameter(_prefix, MySqlDbType.Int64), _cloner);    
    private static readonly CloneCollectParameterBuilder _builder = new(_original, _cloner);

    [Fact]
    public void GetProtoType()
    {
        var protoType = _builder.GetProtoType(typeof(long));
        Assert.NotNull(protoType);
        Ids(protoType);
    }
    [Fact]
    public void CreateIndex()
        => Ids(_prototype);

    private static void Ids(ICollectParameterBuilder prototype)
    {
        var func = BuildIndex<long>(_prefix, prototype);
        var ids = new List<long> { 1L, 2L, 3L };
        for (var i = 0; i < ids.Count; i++)
        {
            var id = ids[i];
            var indexParameter = func(i, id);
            Assert.NotNull(indexParameter);
            Assert.Equal(_prefix + i, indexParameter.ParameterName);
            Assert.Equal(id, indexParameter.Value);
        }
    }
    private static Func<int, TValue, MySqlParameter> BuildIndex<TValue>(string prefix, ICollectParameterBuilder prototype)
    {
        var index = Expression.Variable(typeof(int), "index");
        var value = Expression.Variable(typeof(TValue), "value");
  
        var builder = new ArgumentBuilder(value);
        var parameter = prototype.CreateIndex(builder, Expression.Constant(prefix), index, value);
        ParameterExpression[] parameters = [index, value];
        var body = builder.CreateFunc(false, parameter, parameters);
        var lambda = Expression.Lambda<Func<int, TValue, MySqlParameter>>(body, parameters);
        return lambda.Compile();
    }
}
