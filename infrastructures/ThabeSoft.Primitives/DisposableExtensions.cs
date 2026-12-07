using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System.Diagnostics;

namespace ThabeSoft.Primitives;


public static class DisposableExtensions
{
    extension(IDisposable disposable)
    {
        public bool TryDispose(Action<Exception>? errorCallback = null)
        {
            try
            {
                disposable?.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                try { errorCallback?.Invoke(ex); }
                catch (Exception callbackEx)
                {
                    Trace.TraceError($"异常处理回调自身发生崩溃！原始异常: {ex}\n回调异常: {callbackEx}");
                }
                return false;
            }
        }

        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public bool TryDispose(ILogger? logger = null) =>
            disposable.TryDispose(ex => (logger ?? NullLogger.Instance).LogError(ex, "资源释放失败"));

        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public void DisposeSafely(ILogger? logger = null) =>
            disposable.TryDispose(logger);
    }

    extension(IAsyncDisposable asyncDisposable)
    {
        
        public async ValueTask<bool> TryDisposeAsync(Func<Exception, ValueTask> errorCallback)
        {
            try
            {
                await asyncDisposable.DisposeAsync();
                return true;
            }
            catch (Exception ex)
            {
                try { await errorCallback.Invoke(ex); }
                catch(Exception callbackEx)
                {
                    Trace.TraceError($"异常处理回调自身发生崩溃！原始异常: {ex}\n回调异常: {callbackEx}");
                }
                return false;
            }
        }

        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public async ValueTask<bool> TryDisposeAsync(ILogger? logger = null) =>
            await asyncDisposable.TryDisposeAsync(ex =>
            {
                (logger ?? NullLogger.Instance).LogError(ex, "资源释放失败");
                return ValueTask.CompletedTask;
            });

        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public async ValueTask DisposeSafelyAsync(ILogger? logger = null) =>
            await asyncDisposable.TryDisposeAsync(logger);



    }
}