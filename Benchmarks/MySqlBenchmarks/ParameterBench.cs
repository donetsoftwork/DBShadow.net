using BenchmarkDotNet.Attributes;
using DBShadow.Parameters;
using MySqlConnector;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Data.Common;
using System.Linq.Expressions;

namespace MySqlBenchmarks;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 10000000)]
public class ParameterBench
{
    private static readonly MySqlCommand _command = new();
    private static MySqlParameter _idParameter;
    private static readonly ParameterFactory _originalFactory = ParameterFactory.Create(_command);
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner(typeof(MySqlParameter));
    private static readonly CloneParameterBuilder _builder = new(_originalFactory, _cloner);
    private Func<long, MySqlParameter> _factoryFunc;
    private Func<long, MySqlParameter> _builderFunc;

    [Benchmark(Baseline = true)]
    public DbParameter CreateParameter()
    {
        var id = _command.CreateParameter();
        id.ParameterName = "Id";
        id.DbType = System.Data.DbType.Int64;
        id.Value = 1L;
        return id;
    }
    [Benchmark]
    public DbParameter Clone()
    {
        var id = _idParameter.Clone();
        id.Value = 1L;
        return id;
    }
    [Benchmark]
    public DbParameter New()
    {
        var id = new MySqlParameter("Id", MySqlDbType.Int64);
        id.Value = 1L;
        return id;
    }
    [Benchmark]
    public DbParameter Factory()
    {
        var id = _factoryFunc(1L);
        return id;
    }
    [Benchmark]
    public DbParameter Builder()
    {
        var id = _builderFunc(1L);
        return id;
    }

    [GlobalSetup]
    public void Setup()
    {
        _idParameter = _command.CreateParameter();
        _idParameter.ParameterName = "Id";
        _idParameter.DbType = System.Data.DbType.Int64;

        _factoryFunc = CreateFunc<long>(_originalFactory, "Id");
        _builderFunc = CreateFunc<long>(_builder, "Id");
    }

    private static Func<TValue, MySqlParameter> CreateFunc<TValue>(IParameterBuilder parameterBuilder, string name)
    {
        var value = Expression.Variable(typeof(TValue), "value");
        var builder = new ArgumentBuilder(value);
        var parameter = parameterBuilder.Create(builder, name, value);
        ParameterExpression[] parameters = [value];
        var body = builder.CreateFunc(false, parameter, parameters);
        var lambda = Expression.Lambda<Func<TValue, MySqlParameter>>(body, parameters);
        return lambda.Compile();
    }
}
