using System.Timers;

using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts;
using DominoCommon.com.domino.common.Scripts.Networking;

using Timer = System.Timers.Timer;

namespace CommonTests.Fixtures;

public class ClientMock : IClient, IDisposable
{
    public const int ThreadSleepTime = 250;
    public bool IsConnectedReturns { get; set; } = true;
    public MessageFrame ReceiveAsyncReturns { get; set; } = new(FrameCommandType.Default, string.Empty);
    public MessageFrame? FrameSended { get; private set; }
    public int Id { get; set; } = idCounter++;
    public bool IsLoggedIn { get; set; } = false;
    public User? User { get; set; } = null;
    private readonly Timer timer = new(new TimeSpan(0, 0, 2));
    private static int idCounter;

    public ClientMock(int? id = null)
    {
        if (id is not null) Id = id.Value;
        timer.Elapsed += OnTimeElapsed;
        timer.Start();
    }

    public void CloseConnection()
    {
        
    }

    public async Task<MessageFrame> ReceiveAsync()
    {
        await Task.Delay(ThreadSleepTime);
        return ReceiveAsyncReturns;
    }

    public Task SendAsync(MessageFrame frame)
    {
        FrameSended = frame;
        return Task.CompletedTask;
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
