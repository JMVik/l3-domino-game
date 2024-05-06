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

    private IClient client;

    private LobbyDto lobby;
    
    private void Start()
    {
        SetupGameFromLobby(InLobby.Lobby);
        client = Networking.Instance.GetClient();
        client.AddToSendQueue(MessageFrameBuilder.ReadyInGameFrame());
        client.EventHandlers.DominoDistrubitionEvent += DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent += ChangePlayerTurnCallback;
        client.EventHandlers.PlayerPlaysEvent += PlayerPlaysCallback;
    }

    private void OnDestroy()
    {
        client.EventHandlers.DominoDistrubitionEvent -= DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent -= ChangePlayerTurnCallback;
        client.EventHandlers.PlayerPlaysEvent -= PlayerPlaysCallback;
    }

    private void PlayerPlaysCallback(PlayerPlayDto dto)
    {
        playerActionText.text = $"Dernière action : \n Joueur {dto.IdUserPlayed} du type {dto.PlayActionType}";
    }

    private void ChangePlayerTurnCallback(PlayerTurnDto dto)
    {
        playerPlayText.text = $"Qui joue (id) : {dto.IdUserPlaying}";
    }

    private void DominoDistrubitionCallback(HandDto dto)
    {
        dominoesText.text = "Mes domino : \n";
        foreach (DominoDto domino in dto.Dominoes)
        {
            dominoesText.text += $"- {domino.Side1}:{domino.Side2}\n";
        }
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
