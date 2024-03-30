using System.Net;
using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts;

namespace Infrastructure.Services;

public class TimerManager : ITimerManager
{
    private const int OneMinute = 60;
    private const int TenSeconds = 10;
    
    public static void SetTimerInLobby(Lobby lobby, int numberOfPlayerReady)
    {
        int timer = -1;
        switch (numberOfPlayerReady)
        {
            case 1:
                timer = OneMinute;
                break;
            case 4:
                timer = TenSeconds;
                break;
            default:
                timer = lobby.Timer;
                break;
        }
        lobby.Timer = timer;
    }
}