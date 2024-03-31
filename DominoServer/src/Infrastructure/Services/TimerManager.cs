using Application.Interfaces;

using DominoCommon.com.domino.common.Scripts;

namespace Infrastructure.Services;

public class TimerManager : ITimerManager
{
    public void UpdateTimerInLobby(Lobby lobby)
    {
        int numberOfPlayerReady = lobby.PlayersInLobby.Count(p => p.IsReady);
        if (numberOfPlayerReady >= 1 && numberOfPlayerReady < lobby.MaxNumberOfPlayer)
        {
            lobby.Timer = ITimerManager.LobbyTimerAtLeastOneReady;
        }
        else if (numberOfPlayerReady == lobby.MaxNumberOfPlayer)
        {
            lobby.Timer = ITimerManager.LobbyTimerAllReady;
        }
        else
        {
            lobby.Timer = ITimerManager.LobbyTimerCanceled;
        }
    }
}