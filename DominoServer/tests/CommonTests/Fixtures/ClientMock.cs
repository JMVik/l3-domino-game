using System.Timers;

using Application.Interfaces;

using Timer = System.Timers.Timer;

namespace CommonTests.Fixtures;

public class ClientMock : IClient, IDisposable
{
    public const int ThreadSleepTime = 250;
    public bool IsConnectedReturns { get; set; } = true;
    private readonly Timer timer = new(new TimeSpan(0, 0, 2));

    public ClientMock()
    {
        timer.Elapsed += OnTimeElapsed;
        timer.Start();
    }

    public int Read(byte[] buffer, int offset, int count)
    {
        return 1;
    }

    public bool IsConnected()
    {
        Thread.Sleep(ThreadSleepTime);
        return IsConnectedReturns;
    }

    private void OnTimeElapsed(object? sender, ElapsedEventArgs e)
    {
        IsConnectedReturns = false;
    }

    public void Dispose()
    {
        timer.Elapsed -= OnTimeElapsed;
        timer.Stop();
        timer.Dispose();
        GC.SuppressFinalize(this);
    }
}
