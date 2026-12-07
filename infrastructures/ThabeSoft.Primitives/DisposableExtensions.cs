using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace ThabeSoft.Primitives;


public static class DisposableExtensions
{
    extension(IDisposable disposable)
    {
        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public bool TryDispose(ILogger? logger = null)
        {
            try
            {
                disposable?.Dispose();
                return true;
            }
            catch (Exception ex)
            {
                (logger ?? NullLogger.Instance).LogError(ex, "资源释放失败");
                return false;
            }
        }

        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public void DisposeSafely(ILogger? logger = null)
        {
            disposable.TryDispose(logger);
        }
    }

    extension(IAsyncDisposable asyncDisposable)
    {
        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public async ValueTask<bool> TryDisposeAsync(ILogger? logger = null)
        {
            try
            {
                await asyncDisposable.DisposeAsync();
                return true;
            }
            catch (Exception ex)
            {
                (logger ?? NullLogger.Instance).LogError(ex, "资源释放失败");
                return false;
            }
        }

        /// <summary>
        /// 安全释放对象, 错误记录日志
        /// </summary>
        public async ValueTask DisposeSafelyAsync(ILogger? logger = null)
        {
            await asyncDisposable.TryDisposeAsync(logger);
        }
    }
}