using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Net;
using ThabeSoft.EdgeGateway.Ports;
using ThabeSoft.Triggers;
using ThabeSoft.EdgeGateway.ValueGenerators;
using ThabeSoft.Protocols.Modbus;
using ThabeSoft.Simulation;
using ThabeSoft.Transports.Ethernet;

namespace ThabeSoft.Simulator.Console.Hosting;


internal sealed class LaunchHostedService(ISimulator simulator, ILogger<LaunchHostedService> logger) : IHostedService
{
    private const int _deviceCount = 2;
    private const int _deviceValueCount = 10;
    private static TriggerDescriptor TriggerDescriptor { get; } = Trigger.Interval(100);

    private Task? _flakyPortRunningTask;
    private CancellationTokenSource? _flakyPortRunningTaskCts;


    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var network = simulator.AddPort(Simulation.Simulation.ModbusIpPort(Ethernet.Tcp(IPAddress.Loopback, 2333)));
        for (byte i = 1; i <= _deviceCount; i++)
            await AddDeviceAsync(i, network, cancellationToken);

        await simulator.StartAsync(cancellationToken);

        if (_flakyPortRunningTaskCts is not null)
            await _flakyPortRunningTaskCts.CancelAsync();

        _flakyPortRunningTaskCts = new();
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _flakyPortRunningTaskCts.Token);
        _flakyPortRunningTask = RunFlakyPortSimulationAsync(cts.Token);
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_flakyPortRunningTaskCts is not null)
            await _flakyPortRunningTaskCts.CancelAsync();
        _flakyPortRunningTaskCts = null;

        try
        {
            if (_flakyPortRunningTask is not null)
                await _flakyPortRunningTask;
        }
        catch (OperationCanceledException)
        {

        }
        catch (Exception ex)
        {
            logger.LogError(ex, "不稳定端口任务异常");
        }
        finally
        {
            _flakyPortRunningTask = null;
        }
    }


    private async Task RunFlakyPortSimulationAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var network = simulator.AddPort(Simulation.Simulation.ModbusIpPort(Ethernet.Tcp(IPAddress.Loopback, 2334)));

                for (byte i = 1; i <= _deviceCount; i++)
                    await AddDeviceAsync(i, network, cancellationToken);


                // 模拟掉线
                await network.StartAsync(cancellationToken);
                await Task.Delay(TimeSpan.FromSeconds(Random.Shared.Next(10, 30)), cancellationToken);
                await network.StopAsync(cancellationToken);


                await network.DisposeAsync();
                await simulator.RemovePortAsync(network.Endpoint, cancellationToken);
                await Task.Delay(Random.Shared.Next(1000, 3000), cancellationToken);
            }
        }
        catch (OperationCanceledException)
        {
            // 正常退出，忽略
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "不稳定的端口模拟挂了");
        }
    }



    private static async Task AddDeviceAsync(byte id, ISimulationPort network, CancellationToken cancellationToken)
    {
        var slave = await network.AddDeviceAsync(Simulation.Simulation.ModbusDevice(id), cancellationToken);
        var generators = CreateGenerators(_deviceValueCount);

        for (int i = 0; i < _deviceValueCount; i++)
        {
            // Double 占 4 个寄存器，地址按 4 递增
            var tag = Modbus.HoldingRegister(id, (ushort)(i * 4), Codecs.Codec.DoubleBigEndian);
            // 模拟从站写入
            await slave.ValueAsync(tag, TriggerDescriptor, generators[i], cancellationToken);
        }
    }
    private static IValueGenerator<double>[] CreateGenerators(int count)
    {
        var generators = new IValueGenerator<double>[count];
        for (int i = 0; i < count; i++)
        {
            var index = Random.Shared.Next(0, 7);
            // 8 种生成器循环复用
            generators[i] = /*(index % 8)*/ index switch
            {
                0 => Simulation.Simulation.SineWaveValue(1, 2 * Math.PI / 20),
                1 => Simulation.Simulation.SquareWaveValue(-1, 1, 10, 0.3),
                2 => Simulation.Simulation.TriangleWaveValue(-1, 1, 20),
                3 => Simulation.Simulation.SawtoothWaveValue(0, 100, 20),
                4 => Simulation.Simulation.RandomValue(0, 100, seed: 42 + i),   // 每个标签不同种子，避免完全同步
                5 => Simulation.Simulation.StepValue(0, 1, 50),
                6 => Simulation.Simulation.ConstantValue(3.14),
                7 => Simulation.Simulation.NoisySineWaveValue(1, 0, 20, 0.2),
                _ => throw new InvalidOperationException()
            };
        }
        return generators;
    }


}
