using BenchmarkDotNet.Attributes;
using DBShadow.Parameters;
using MySqlConnector;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Linq.Expressions;

namespace MySqlBenchmarks;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 1000000)]
public class CollectParameterBench
{
    private static readonly MySqlCommand _command = new();
    private static MySqlParameter _idParameter;
    private static readonly ParameterFactory _factory = ParameterFactory.Create(_command);
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner(typeof(MySqlParameter));
    private static readonly CloneCollectParameterBuilder _builder = new(_factory, _cloner);
    private Func<int, long, MySqlParameter> _builderFunc;
    private Func<int, long, MySqlParameter> _factoryFunc;
    private static readonly long[] _ids = [1L, 2L, 3L, 4L, 5L, 6L, 7L, 8L, 9L];

    [Benchmark(Baseline = true)]
    public void CreateParameter()
    {
        //List<DbParameter> parameters = [];
        for (int i = 0; i < _ids.Length; i++)
        {
            var parameter = _command.CreateParameter();
            parameter.ParameterName = "Id" + i;
            parameter.DbType = System.Data.DbType.Int64;
            parameter.Value = _ids[i];
            //parameters.Add(parameter);
        }
    }
    [Benchmark]
    public void Clone()
    {
        //List<DbParameter> parameters = [];
        for (int i = 0; i < _ids.Length; i++)
        {
            var parameter = _idParameter.Clone();
            parameter.ParameterName = "Id" + i;
            parameter.Value = _ids[i];
            //parameters.Add(parameter);
        }
    }
    [Benchmark]
    public void New()
    {
        //List<DbParameter> parameters = [];
        for (int i = 0; i < _ids.Length; i++)
        {
            var parameter = new MySqlParameter("Id" + i, MySqlDbType.Int64);
            parameter.Value = _ids[i];
            //parameters.Add(parameter);
        }
    }
    [Benchmark]
    public void Factory()
    {
        //List<DbParameter> parameters = [];
        for (int i = 0; i < _ids.Length; i++)
        {
            var parameter = _factoryFunc(i, _ids[i]);
            parameter.Value = _ids[i];
            //parameters.Add(parameter);
        }
    }
    [Benchmark]
    public void Builder()
    {
        //List<DbParameter> parameters = [];
        for (int i = 0; i < _ids.Length; i++)
        {
            var parameter = _builderFunc(i, _ids[i]);
            //parameters.Add(parameter);
        }
    }

    [GlobalSetup]
    public void Setup()
    {
        _idParameter = _command.CreateParameter();
        _idParameter.DbType = System.Data.DbType.Int64;

        var prototype = _builder.GetProtoType(typeof(long));
        _builderFunc = BuildIndex<long>("Id", prototype);
        _factoryFunc = BuildIndex<long>("Id", _factory);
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
