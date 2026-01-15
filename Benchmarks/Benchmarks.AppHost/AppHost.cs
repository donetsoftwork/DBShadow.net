var builder = DistributedApplication.CreateBuilder(args);

var dbName = "Benchmarks";
var mysql = builder.AddMySql("mysql")
    .WithEnvironment("MYSQL_DATABASE", dbName)
    .WithLifetime(ContainerLifetime.Persistent);

builder.AddProject<Projects.MySqlBenchmarks>("mysqlbenchmarks");

builder.Build().Run();
