using NModbus.IO;
using System.Diagnostics;
using ThabeSoft.Transports.Byte;

namespace ThabeSoft.Protocols.Modbus;


internal sealed class NModbusStreamAdapter(IByteDuplex byteDuplex) : IStreamResource
{
    public int InfiniteTimeout { get; set; } = -1;
    public int ReadTimeout { get; set; } = 3000;
    public int WriteTimeout { get; set; } = 3000;
    private readonly SemaphoreSlim _lock = new(1, 1);


    public int Read(byte[] buffer, int offset, int count)
    {
        _lock.Wait();
        try
        {
            using var cts = new CancellationTokenSource(ReadTimeout);
            var targetSlice = buffer.AsMemory(offset, count);

            try
            {
                return byteDuplex.ReadAsync(targetSlice, cts.Token).AsTask().GetAwaiter().GetResult();
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                throw new TimeoutException($"Read timed out after {ReadTimeout} ms.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw;
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    public async void Write(byte[] buffer, int offset, int count)
    {
        _lock.Wait();
        try
        {
            var targetSlice = buffer.AsMemory(offset, count);
            using var cts = new CancellationTokenSource(WriteTimeout);

            try
            {
                byteDuplex.WriteAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();
            }
            catch (OperationCanceledException) when (cts.IsCancellationRequested)
            {
                throw new TimeoutException($"Write timed out after {WriteTimeout} ms.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                throw;
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    public void DiscardInBuffer()
    {
        (byteDuplex as IReadBufferDiscardable)?.DiscardInputBuffer();
    }

    public void Dispose()
    {
        GC.SuppressFinalize(this);
    }
}