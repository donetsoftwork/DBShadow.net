// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using MySqlBenchmarks;
GetFirstBench getFirstBench = new();
await getFirstBench.Setup();
//var item1 = await getFirstBench.EF();
//var item2 = await getFirstBench.Dapper();
var item3 = await getFirstBench.ShadowCompiled();
//Console.ReadLine();
//CollectParameterBench collectParameterBench = new();
//collectParameterBench.Setup();
//collectParameterBench.Builder();


//BenchmarkRunner.Run<GetFirstBench>();
//BenchmarkRunner.Run<UpdateBench>();
//BenchmarkRunner.Run<ParameterBench>();
//BenchmarkRunner.Run<CollectParameterBench>();