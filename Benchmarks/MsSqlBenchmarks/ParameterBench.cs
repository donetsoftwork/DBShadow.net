using BenchmarkDotNet.Attributes;
using DBShadow.Parameters;
using Microsoft.Data.SqlClient;
using PocoEmit.Builders;
using PocoEmit.Converters;
using System.Data;
using System.Data.Common;
using System.Linq.Expressions;

namespace MsSqlBenchmarks;

[MemoryDiagnoser, SimpleJob(launchCount: 2, warmupCount: 10, iterationCount: 10, invocationCount: 10000000)]
public class ParameterBench
{
    private static readonly SqlCommand _command = new();    
    private static readonly ParameterFactory _factory = ParameterFactory.Create(_command);
    private static readonly IEmitConverter _cloner = CloneConverter.GetCloner(typeof(SqlParameter));
    private static readonly CloneParameterBuilder _builder = new(_factory, _cloner);
    private ICloneable _idParameter;
    private Func<long, SqlParameter> _factoryFunc;
    private Func<long, SqlParameter> _builderFunc;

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
        var id = (SqlParameter)_idParameter.Clone();
        id.Value = 1L;
        return id;
    }
    [Benchmark]
    public DbParameter New()
    {
        var id = new SqlParameter("Id", SqlDbType.BigInt);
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
        var idParameter = _command.CreateParameter();
        idParameter.ParameterName = "Id";
        idParameter.DbType = System.Data.DbType.Int64;
        _idParameter = idParameter;

        _factoryFunc = CreateFunc<long>(_factory, "Id");
        _builderFunc = CreateFunc<long>(_builder, "Id");
    }

    private static Func<TValue, SqlParameter> CreateFunc<TValue>(IParameterBuilder parameterBuilder, string name)
    {
        var value = Expression.Variable(typeof(TValue), "value");
        var builder = new ArgumentBuilder(value);
        var parameter = parameterBuilder.Create(builder, name, value);
        ParameterExpression[] parameters = [value];
        var body = builder.CreateFunc(false, parameter, parameters);
        var lambda = Expression.Lambda<Func<TValue, SqlParameter>>(body, parameters);
        return lambda.Compile();
    }
}
