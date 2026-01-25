// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using SqliteBenchmarks;
GetFirstBench getFirstBench = new();
await getFirstBench.Setup();
//var item1 = await getFirstBench.EF();
var item2 = await getFirstBench.Dapper();
var item3 = await getFirstBench.Shadow();
//var item4 = await getFirstBench.ShadowCompiled();
Console.ReadLine();
//BenchmarkRunner.Run<GetFirstBench>();
//BenchmarkRunner.Run<UpdateBench>();
