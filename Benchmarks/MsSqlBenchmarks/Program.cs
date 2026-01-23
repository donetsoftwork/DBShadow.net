// See https://aka.ms/new-console-template for more information
using BenchmarkDotNet.Running;
using MsSqlBenchmarks;
//GetFirstBench getFirstBench = new();
//await getFirstBench.Setup();
//var item1 = await getFirstBench.EF();
//var item2 = await getFirstBench.Dapper();
//var item3 = await getFirstBench.ShadowCompiled();

//ParameterBench parameterBench = new();
//parameterBench.Setup();
//parameterBench.Clone();
//Console.ReadLine();
//BenchmarkRunner.Run<GetFirstBench>();
//BenchmarkRunner.Run<UpdateBench>();
BenchmarkRunner.Run<ParameterBench>();