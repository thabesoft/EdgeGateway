using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ThabeSoft.Codecs.DependencyInjection;
using ThabeSoft.Lifecycles.DependencyInjection;
using ThabeSoft.Simulation.DependencyInjection;
using ThabeSoft.Simulator.Console.Hosting;
using ThabeSoft.Triggers.DependencyInjection;

Console.Title = "ModbusSalveSimulator";


await Host.CreateDefaultBuilder(args)
    .ConfigureLogging(x => x.SetMinimumLevel(LogLevel.Debug))
    .ConfigureServices(services => services
        .AddTriggers()
        .AddLifecycles()
        .AddCodecs()
        // 模拟器
        .AddSimulation()
        .AddSimulationHost()
        .AddModbusSimulator()
        .AddHostedService<LaunchHostedService>()
    )
    .RunConsoleAsync();