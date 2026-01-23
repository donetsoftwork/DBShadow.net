using DBShadow.Parameters;
using Microsoft.Data.SqlClient;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Data;
using System.Linq.Expressions;

namespace DBShadowTests.MsSql;

public class CollectParameterPrototypeTests
{
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner<SqlParameter>();
    private const string prefix = "Id";
    private static readonly ParameterFactory _original = ParameterFactory.Create(new SqlCommand());
    private static readonly CollectParameterPrototype _prototype = new(_original.ParameterBuilder, new SqlParameter(prefix, SqlDbType.BigInt), _cloner);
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
        var func = BuildIndex<long>(prototype);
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
    private static Func<int, TValue, SqlParameter> BuildIndex<TValue>(ICollectParameterBuilder prototype)
    {
        var index = Expression.Variable(typeof(int), "index");
        var value = Expression.Variable(typeof(TValue), "value");
  
        var builder = new ArgumentBuilder(value);
        var parameter = prototype.CreateIndex(builder, Expression.Constant(prefix), index, value);
        ParameterExpression[] parameters = [index, value];
        var body = builder.CreateFunc(false, parameter, parameters);
        var lambda = Expression.Lambda<Func<int, TValue, SqlParameter>>(body, parameters);
        return lambda.Compile();
    }
}
