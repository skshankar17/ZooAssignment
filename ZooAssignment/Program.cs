// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.DependencyInjection;
using ZooAssignment.Definition;
using ZooAssignment.Implement;

var services = new ServiceCollection();

// register service
services.AddSingleton<IZooService, ZooService>();

// build container
var serviceProvider = services.BuildServiceProvider();

// resolve service
var zooService = serviceProvider.GetRequiredService<IZooService>();

var results = zooService.FindAnimalFeedingCost().ToList();

foreach (var r in results)
{
    Console.WriteLine($"{r.Species} {r.Name} ({r.Weight}Kg) = {r.Cost:F2}");
}

Console.WriteLine("----------------------");

Console.WriteLine($"Total Cost: {results.Sum(x => x.Cost):F2}");
