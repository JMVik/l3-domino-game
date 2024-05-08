using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using TMPro;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TMP_Text playersText;
    [SerializeField] private TMP_Text dominoesText;
    [SerializeField] private TMP_Text playerPlayText;
    [SerializeField] private TMP_Text playerActionText;
    [SerializeField] private HandManager handManager;
    [SerializeField] private GameStartTimer gameStartTimer;
    [SerializeField] private GameGrid gameGrid;

    private IClient client;

    private LobbyDto lobby;
    
    private void Start()
    {
        //SetupGameFromLobby(InLobby.Lobby);
        client = Networking.Instance.GetClient();
        client.AddToSendQueue(MessageFrameBuilder.ReadyInGameFrame());
        client.EventHandlers.GameStartingTimerEvent += GameStartingTimerCallback;
        client.EventHandlers.DominoDistrubitionEvent += DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent += ChangePlayerTurnCallback;
        client.EventHandlers.PlayerPlaysEvent += PlayerPlaysCallback;
        gameGrid.PossibleMoveSelectedEvent += PossibleMoveSelectedCallback;
    }

    private void OnDestroy()
    {
        client.EventHandlers.GameStartingTimerEvent -= GameStartingTimerCallback;
        client.EventHandlers.DominoDistrubitionEvent -= DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent -= ChangePlayerTurnCallback;
        client.EventHandlers.PlayerPlaysEvent -= PlayerPlaysCallback;
        gameGrid.PossibleMoveSelectedEvent -= PossibleMoveSelectedCallback;
    }

    private void GameStartingTimerCallback(TimerDto dto)
    {
        gameStartTimer.StartTimer(dto);
    }

    private void DominoDistrubitionCallback(HandDto dto)
    {
        handManager.SetUpHand(dto);
    }

    private void PlayerPlaysCallback(PlayerPlayDto dto)
    {
        playerActionText.text = $"Dernière action : \n Joueur {dto.IdUserPlayed} du type {dto.PlayActionType}";
    }

    private void ChangePlayerTurnCallback(PlayerTurnDto dto)
    {
        playerPlayText.text = $"Qui joue (id) : {dto.IdUserPlaying}";
    }

    private void PossibleMoveSelectedCallback(MoveDto move)
    {
        Debug.Log($"Possible move for {move.Domino.Side1}:{move.Domino.Side2} [{move.Orientation}]");
        client.AddToSendQueue(MessageFrameBuilder.PlayerPlaysFrame(new PlayerPlayDto
        {
            IdUserPlayed = client.User!.Id,
            Moves = move,
            PlayActionType = PlayActionType.PlaceDomino
        }));
    }

    private void SetupGameFromLobby(LobbyDto lobbyDto)
    {
        lobby = lobbyDto;
        playersText.text = "Liste Joueurs : \n";
        foreach (PlayerDto player in lobbyDto.Players)
        {
            playersText.text += $"- {player.Name} ({player.Id})\n";
        }
    }
}
