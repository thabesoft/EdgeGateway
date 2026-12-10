using Microsoft.Extensions.Logging.Abstractions;
using ThabeSoft.Triggers;

namespace ThabeSoft.UnitTests.Triggers;


[TestClass]
public class TriggerSchedulerSkipTests
{
    [TestMethod]
    public async Task Tick_WhenPreviousTickNotFinished_IsSkipped_NotPiledUp()
    {
        var scheduler = CreateScheduler();
        var gate = new TaskCompletionSource();
        var entered = new TaskCompletionSource();
        int concurrent = 0;
        int maxConcurrent = 0;
        int invocations = 0;

        var trigger = new ManualTrigger();
        scheduler.Register(new ManualDescriptor(trigger), async _ =>
        {
            var current = Interlocked.Increment(ref concurrent);
            InterlockedMax(ref maxConcurrent, current);
            Interlocked.Increment(ref invocations);

            entered.TrySetResult();
            await gate.Task;            // 卡住第一轮
            Interlocked.Decrement(ref concurrent);

            // 第一轮结束信号：主循环随后才能把 _inFlight 复位
        });

        trigger.Fire();                 // 第 1 轮：进入回调并阻塞
        await entered.Task;

        trigger.Fire();                 // 第 2、3 轮：上一轮未完 → 应被跳过
        trigger.Fire();
        await WaitUntilAsync(() => trigger.ConsumedSignals >= 3);   // 主循环必须已把这两次消费掉

        gate.SetResult();               // 放开第一轮
        await WaitUntilAsync(() => trigger.ConsumedSignals >= 3);
        trigger.Fire();                 // 第 4 轮：应正常执行
        await WaitUntilAsync(() => Volatile.Read(ref invocations) >= 2, 5000);

        Assert.AreEqual(2, invocations, "只应执行首尾两轮，中间两轮被跳过");
        Assert.AreEqual(1, Volatile.Read(ref maxConcurrent), "同一触发器内绝不允许并发 tick");
    }

    [TestMethod]
    public async Task Tick_WhenCallbackThrows_OtherCallbacksStillRun_AndLoopSurvives()
    {
        var scheduler = CreateScheduler();
        var trigger = new ManualTrigger();
        int goodRuns = 0;

        scheduler.Register(new ManualDescriptor(trigger), async _ =>
        {
            await Task.Yield();
            throw new InvalidOperationException("boom");
        });
        scheduler.Register(new ManualDescriptor(trigger), _ =>
        {
            Interlocked.Increment(ref goodRuns);
            return ValueTask.CompletedTask;
        });

        trigger.Fire();
        await WaitUntilAsync(() => Volatile.Read(ref goodRuns) >= 1);

        // 等第一轮彻底收尾（_inFlight 复位），否则第二轮会被 skip 规则吃掉
        await WaitUntilAsync(() => trigger.ConsumedSignals >= 1);
        await Task.Delay(200);

        trigger.Fire();
        await WaitUntilAsync(() => Volatile.Read(ref goodRuns) >= 2, 5000);

        Assert.AreEqual(2, goodRuns, "异常回调不应影响其他回调，也不应终止主循环");
    }

    [TestMethod]
    public async Task Register_SameTriggerDescriptor_SharesOneLoop()
    {
        var scheduler = CreateScheduler();
        var trigger = new ManualTrigger();
        var descriptor = new ManualDescriptor(trigger);

        int a = 0, b = 0;
        scheduler.Register(descriptor, _ => { Interlocked.Increment(ref a); return ValueTask.CompletedTask; });
        scheduler.Register(descriptor, _ => { Interlocked.Increment(ref b); return ValueTask.CompletedTask; });

        trigger.Fire();
        await WaitUntilAsync(() => Volatile.Read(ref a) >= 1 && Volatile.Read(ref b) >= 1);

        Assert.AreEqual(1, a, "同一描述符的两个订阅者共享一次 tick");
        Assert.AreEqual(1, b);
    }

    [TestMethod]
    public async Task Release_StopsReceivingTicks()
    {
        var scheduler = CreateScheduler();
        var trigger = new ManualTrigger();
        int runs = 0;

        var release = scheduler.Register(new ManualDescriptor(trigger), _ =>
        {
            Interlocked.Increment(ref runs);
            return ValueTask.CompletedTask;
        });

        trigger.Fire();
        await WaitUntilAsync(() => Volatile.Read(ref runs) >= 1);

        release.Dispose();

        trigger.Fire();
        await Task.Delay(100);

        Assert.AreEqual(1, runs, "释放后不应再收到 tick");
    }


    private static ITriggerScheduler CreateScheduler() =>
        new TriggerScheduler(
            new ManualTriggerFactory(),
            NullLoggerFactory.Instance);

    private static async Task WaitUntilAsync(Func<bool> condition, int timeoutMs = 3000)
    {
        var deadline = Environment.TickCount64 + timeoutMs;
        while (Environment.TickCount64 < deadline)
        {
            if (condition()) return;
            await Task.Delay(10);
        }
        Assert.Fail("等待条件超时");
    }

    private static void InterlockedMax(ref int target, int value)
    {
        int current;
        while ((current = Volatile.Read(ref target)) < value &&
               Interlocked.CompareExchange(ref target, value, current) != current) { }
    }


    private sealed record class ManualDescriptor(ITrigger Trigger) : TriggerDescriptor
    {
        public override TriggerType Type => TriggerType.Signal;
    }

    private sealed class ManualTriggerFactory : ITriggerFactory
    {
        public ITrigger Create(TriggerDescriptor triggerDescriptor) =>
            ((ManualDescriptor)triggerDescriptor).Trigger;
    }

    /// <summary>由测试手动放行的触发器。</summary>
    private sealed class ManualTrigger : ITrigger
    {
        private readonly SemaphoreSlim _signal = new(0);
        private int _consumed;

        /// <summary>已被主循环 Wait 走的信号次数。</summary>
        public int ConsumedSignals => Volatile.Read(ref _consumed);

        public void Fire() => _signal.Release();

        public async ValueTask<bool> WaitForNextTickAsync(CancellationToken cancellationToken = default)
        {
            await _signal.WaitAsync(cancellationToken);
            Interlocked.Increment(ref _consumed);
            return true;
        }

        public ValueTask DisposeAsync()
        {
            _signal.Dispose();
            return ValueTask.CompletedTask;
        }
    }
}
