using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Lobby;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private List<GamePlayerItem> gamePlayers;
    [SerializeField] private HandManager handManager;
    [SerializeField] private GameStartTimer gameStartTimer;
    [SerializeField] private GameGrid gameGrid;
    [SerializeField] private PlayerRankings playerRankings;
    [SerializeField] private GameTimer gameTimer;

    private IClient client;

    private LobbyDto lobby;
    private long userIdPlaying = -1;

    private void Start()
    {
        playerRankings.gameObject.SetActive(false);
        client = Networking.Instance.GetClient();
        SetUpGameFromLobby(InLobby.Lobby);
        /*SetUpGameFromLobby(new LobbyDto
        {
            Players = new List<PlayerDto> { new PlayerDto
            {
                Id = 1,
                Name = "test"
            },
             new PlayerDto
            {
                 Id = 2,
                Name = "teszzzzzt"
            },}
        });
        client.AddToSendQueue(MessageFrameBuilder.ReadyInGameFrame());
        client.EventHandlers.GameStartingTimerEvent += GameStartingTimerCallback;
        client.EventHandlers.DominoDistrubitionEvent += DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent += ChangePlayerTurnCallback;
        client.EventHandlers.GameGeneralTimerEvent += GameGeneralTimerCallback;
        client.EventHandlers.PlayerPlaysEvent += PlayerPlaysCallback;
        client.EventHandlers.PlayerPlaysResponseEvent += PlayerPlaysResponseCallback;
        client.EventHandlers.PossiblesMovesEvent += PossiblesMovesCallback;
        client.EventHandlers.NumberOfDominoPerPlayerEvent += NumberOfDominoPerPlayerCallback;
        client.EventHandlers.EndGameEvent += EndGameCallback;
        client.EventHandlers.PlayerLeftGameEvent += PlayerLeftGameCallback;
        client.EventHandlers.LeaveGameResponseEvent += LeaveGameCallback;
        gameGrid.PossibleMoveSelectedEvent += PossibleMoveSelectedCallback;
        handManager.DominoSelectedEvent += DominoSelectedCallback;

        List<DominoDto> Dominoes = new() {
            new DominoDto
            {
                Side1 = 1,
                Side2 = 6
            },
            new DominoDto
            {
                Side1 = 2,
                Side2 = 3
            }
        };

        DominoDistrubitionCallback(new HandDto
        {
            Dominoes = Dominoes
        });

        PlayerPlaysCallback(new PlayerPlayDto
        {
            PlayActionType = PlayActionType.PlaceDomino,
            IdUserPlayed = 1,
            Moves = new MoveDto
            {
                Domino = Dominoes[0],
                Row = 32,
                Col = 27,
                Orientation = Orientation.VerticalDown
            }
        });

        StartCoroutine(nameof(PlaceSecondDomino));*/
    }

    private void OnDestroy()
    {
        client.EventHandlers.GameStartingTimerEvent -= GameStartingTimerCallback;
        client.EventHandlers.DominoDistrubitionEvent -= DominoDistrubitionCallback;
        client.EventHandlers.ChangePlayerTurnEvent -= ChangePlayerTurnCallback;
        client.EventHandlers.GameGeneralTimerEvent -= GameGeneralTimerCallback;
        client.EventHandlers.PlayerPlaysEvent -= PlayerPlaysCallback;
        client.EventHandlers.PlayerPlaysResponseEvent -= PlayerPlaysResponseCallback;
        client.EventHandlers.PossiblesMovesEvent -= PossiblesMovesCallback;
        client.EventHandlers.NumberOfDominoPerPlayerEvent -= NumberOfDominoPerPlayerCallback;
        client.EventHandlers.EndGameEvent -= EndGameCallback;
        client.EventHandlers.PlayerLeftGameEvent += PlayerLeftGameCallback;
        client.EventHandlers.PlayerLeftGameEvent -= PlayerLeftGameCallback;
        gameGrid.PossibleMoveSelectedEvent -= PossibleMoveSelectedCallback;
        handManager.DominoSelectedEvent -= DominoSelectedCallback;
    }

    private void LeaveGameCallback(ResponseDto dto)
    {
        if (!dto.OkResult)
        {
            Debug.LogError($"LeaveGameCallback failed : {dto.ErrorType}");
        }
        SceneManager.LoadScene(1);
    }

    private void GameGeneralTimerCallback(TimerDto dto)
    {
        gameTimer.StartTimer(dto.Duration);
    }

    private void PlayerLeftGameCallback(PlayerDto dto)
    {
        lobby.Players.Remove(lobby.Players.First(p => p.Id == dto.Id));

        foreach (GamePlayerItem player in gamePlayers)
        {
            if (player.Player == null || player.Player.Id == client.User!.Id) continue;
            player.gameObject.SetActive(false);
            player.IsActive = false;
        }
        SetUpGameFromLobby(lobby);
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
            //TODO: animation pour le placement des domino
            

            gameGrid.PlaceDomino(dto.Moves);
            if (dto.IdUserPlayed == client.User!.Id)
            {
                handManager.RemoveDomino(dto.Moves.Domino);
                //gameGrid.MoveDomino(dto.Moves);
                gameGrid.ClearPossiblesMoves();
            }
            else
            {
                //gameGrid.PlaceDomino(dto.Moves);
            }
            gameGrid.CachePossiblesMoves(null);
        }
        else if (dto.PlayActionType == PlayActionType.Draw)
        {
            //TODO: animation si le player qui draw n'est pas nous

            if (dto.IdUserPlayed == client.User!.Id)
            {
                handManager.AddDomino(dto.Moves.Domino);
            }
        }
    }

    private void ChangePlayerTurnCallback(PlayerTurnDto dto)
    {
        if (userIdPlaying == -1) // First time setting userIdPlaying
        {
            userIdPlaying = dto.IdUserPlaying;
            gamePlayers.First(gp => gp.Player.Id == userIdPlaying).StartTurn(dto.Timer.Duration);
        }
        else
        {
            gamePlayers.First(gp => gp.Player.Id == userIdPlaying).StopTurn();
            userIdPlaying = dto.IdUserPlaying;
            gamePlayers.First(gp => gp.Player.Id == userIdPlaying).StartTurn(dto.Timer.Duration);
        }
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

    private void NumberOfDominoPerPlayerCallback(NumberOfDominoPerPlayerDto dto)
    {
        foreach (GamePlayerItem player in gamePlayers)
        {
            if (!player.IsActive || player.Player.Id == client.User!.Id) continue;
            player.SetNumberOfDomino(dto.NumberOfDomino[player.Player.Id]);
        }
    }

    private void EndGameCallback(EndGameDto dto)
    {
        // We stop every timer
        foreach (GamePlayerItem player in gamePlayers)
        {
            if (player.IsActive)
            {
                player.StopTurn();
            }
        }

        playerRankings.gameObject.SetActive(true);
        playerRankings.ShowRankings(lobby, dto);
    }

    private void PlayerPlaysResponseCallback(ResponseDto dto)
    {
        if (!dto.OkResult)
        {
            Debug.LogError($"Player plays response event error : {dto.ErrorType}");
        }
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

    public void Draw()
    {
        if (client.User!.Id != userIdPlaying) return; // We don't want to draw if we are not player playing

        client.AddToSendQueue(MessageFrameBuilder.PlayerPlaysFrame(new PlayerPlayDto
        {
            IdUserPlayed = client.User!.Id,
            PlayActionType = PlayActionType.Draw
        }));
    }

    public void QuitGame()
    {
        client.AddToSendQueue(MessageFrameBuilder.LeaveGameFrame());
    }

    public void QuitScene()
    {
        SceneManager.LoadScene(1);
    }

    private IEnumerator PlaceSecondDomino()
    {
        yield return new WaitForSeconds(5f);
        PlayerPlaysCallback(new PlayerPlayDto
        {
            PlayActionType = PlayActionType.PlaceDomino,
            IdUserPlayed = 1,
            Moves = new MoveDto
            {
                Domino = new DominoDto
                {
                    Side1 = 2,
                    Side2 = 3
                },
                Row = 32,
                Col = 27,
                Orientation = Orientation.HorizontalLeft
            }
        });
    }
}
