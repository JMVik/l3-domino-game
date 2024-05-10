using System.Collections.Generic;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<GamePlayerItem> gamePlayers;
    [SerializeField] private HandManager handManager;
    [SerializeField] private GameStartTimer gameStartTimer;
    [SerializeField] private GameGrid gameGrid;

    private IClient client;

    private LobbyDto lobby;
    
    private void Start()
    {
        client = Networking.Instance.GetClient();
        SetUpGameFromLobby(InLobby.Lobby);
        client.AddToSendQueue(MessageFrameBuilder.ReadyInGameFrame());

        client.EventHandlers.GameStartingTimerEvent += GameStartingTimerCallback;
        client.EventHandlers.DominoDistrubitionEvent += DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent += ChangePlayerTurnCallback;
        client.EventHandlers.PlayerPlaysEvent += PlayerPlaysCallback;
        client.EventHandlers.PossiblesMovesEvent += PossiblesMovesCallback;
        gameGrid.PossibleMoveSelectedEvent += PossibleMoveSelectedCallback;
        handManager.DominoSelectedEvent += DominoSelectedCallback;
    }

    private void OnDestroy()
    {
        client.EventHandlers.GameStartingTimerEvent -= GameStartingTimerCallback;
        client.EventHandlers.DominoDistrubitionEvent -= DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent -= ChangePlayerTurnCallback;
        client.EventHandlers.PlayerPlaysEvent -= PlayerPlaysCallback;
        client.EventHandlers.PossiblesMovesEvent -= PossiblesMovesCallback;
        gameGrid.PossibleMoveSelectedEvent -= PossibleMoveSelectedCallback;
        handManager.DominoSelectedEvent -= DominoSelectedCallback;
    }

    private void GameStartingTimerCallback(TimerDto dto)
    {
        gameStartTimer.gameObject.SetActive(true);
        gameStartTimer.StartTimer(dto);
    }

    private void DominoDistrubitionCallback(HandDto dto)
    {
        handManager.SetUpHand(dto);
    }

    private void PlayerPlaysCallback(PlayerPlayDto dto)
    {
        if (dto.PlayActionType == PlayActionType.PlaceDomino)
        {
            gameGrid.PlaceDomino(dto.Moves);
            if (dto.IdUserPlayed == client.User!.Id)
            {
                handManager.RemoveDomino(dto.Moves.Domino);
            }
            gameGrid.CachePossiblesMoves(null);
        }
    }

    private void ChangePlayerTurnCallback(PlayerTurnDto dto)
    {

    }

    private void PossibleMoveSelectedCallback(MoveDto move)
    {
        client.AddToSendQueue(MessageFrameBuilder.PlayerPlaysFrame(new PlayerPlayDto
        {
            IdUserPlayed = client.User!.Id,
            Moves = move,
            PlayActionType = PlayActionType.PlaceDomino
        }));
    }

    private void PossiblesMovesCallback(PossibleMovesDto dto)
    {
        gameGrid.CachePossiblesMoves(dto);
    }

    private void DominoSelectedCallback(DominoDto domino)
    {
        gameGrid.ShowPossiblesMovesForDomino(domino);
    }

    private void SetUpGameFromLobby(LobbyDto lobbyDto)
    {
        lobby = lobbyDto;
        int playerIndex = 1;
        foreach (PlayerDto player in lobby.Players)
        {
            if (player.Id == client.User!.Id)
            {
                gamePlayers[0].SetUpPlayer(player);
            }
            else
            {
                gamePlayers[playerIndex].SetUpPlayer(player);
                gamePlayers[playerIndex].gameObject.SetActive(true);
                playerIndex++;
            }
        }
    }
}
