using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using DominoCommon.com.domino.common.Scripts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models
{
    public class Game
    {
        private const int MaxNumberOfPlayer = 4;
        private const int MaxNumberOfDominoPerPlayer = 7;
        private const int impossibleId = -1;
        private static int gameGeneralId = 0;
        public int GameId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public GameMode Mode { get; set; }
        public TimeSpan GameDuration { get; set; }
        public List<Player> ListOfPlayer { get; set; }
        public int TableId { get; set; }
        public GameBoard Gameboard { get; set; }
        public int NumberOfPlayers { get; set; }
        public int CurrentPlayer { get; set; }
        public int InGamePlayerId { get; set; }

        public Game(GameMode mode)
        {
            GameId = gameGeneralId++; //a retirer et mettre dans bdd
            StartTime = DateTime.Now;
            SetMode(mode); // check if the type of game is valid might be useless
            ListOfPlayer = new List<Player>();
            Gameboard = new GameBoard();
            InGamePlayerId = 0;
        }

        private void GameTotalDuration()
        {
            EndTime = DateTime.Now;
            GameDuration = EndTime - StartTime;
        }

        public void StartGame()
        {
            DominoDistribution();
            int currentPlayer = FirstPlayerToPlay();
        }

        public void EndGame()
        {
            GameTotalDuration();
            Bet.UpdateScore(this);
        }

        private void SetMode(GameMode mode)
        {
            if (!(Enum.IsDefined(typeof(GameMode), mode)))
            {
                throw new InvalidTypeGameException("The type of the selected game is unknown");
            }
            else
            {
                this.Mode = mode;
            }
        }

        public void AddPlayerToGame(Player player)
        {
            player.InGameId = InGamePlayerId;
            InGamePlayerId++; // remove and use the bdd
            if (NumberOfPlayers < MaxNumberOfPlayer)
            {
                ListOfPlayer.Add(player);
                NumberOfPlayers++;
            }
            else
            {
                throw new InvalidNumberOfPlayerException("The given rank is invalid");
            }
        }

        public void DominoDistribution()
        {
            for (int i = 0; i < MaxNumberOfDominoPerPlayer; i++)
            {
                for (int j = 0; j < NumberOfPlayers; j++)
                {
                    ListOfPlayer[j].Hand.AddDominoToHand(Gameboard.DominoStack[0]);
                    Gameboard.RemoveDominoInStackByIndex(0);
                }
            }
        }

        public void SetCurrentPlayer()
        {
            CurrentPlayer = (CurrentPlayer + 1) % NumberOfPlayers;
        }

        public int GetCurrentPlayer()
        {
            return CurrentPlayer;
        }

        public void DominoPlayed(Domino dominoPlayed)
        {
            ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
            Gameboard.AddDominoToGameBoard(dominoPlayed);
        }
        private int PlayerWithBiggestDouble()
        {
            int biggestDouble = 0;
            int InGameIdPlayerWithBiggestDouble = impossibleId;
            int temp = 0;
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                List<Domino> playerHand = ListOfPlayer[i].Hand.PlayerHand;
                for (int j = 0; j < MaxNumberOfDominoPerPlayer; j++)
                {
                    if (playerHand[j].Side1 == playerHand[j].Side2)
                    {
                        temp= playerHand[j].SumOfGivenDomino();
                        if (temp > biggestDouble)
                        {
                            biggestDouble = temp;
                            InGameIdPlayerWithBiggestDouble = ListOfPlayer[i].InGameId;
                        }
                    }
                }
            }
            return InGameIdPlayerWithBiggestDouble;
        }

        private int PlayerWithBiggestDifferentSide()
        {
            int biggestDomino = 0;
            int inGameIdPlayerWithBiggestDomino = impossibleId;
            int temp = 0;
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                List<Domino> playerHand = ListOfPlayer[i].Hand.PlayerHand;
                for (int j = 0; j < MaxNumberOfDominoPerPlayer; j++)
                {
                    temp = playerHand[j].SumOfGivenDomino();
                    if (temp > biggestDomino)
                    {
                        biggestDomino = playerHand[j].SumOfGivenDomino();
                        inGameIdPlayerWithBiggestDomino = ListOfPlayer[i].InGameId;
                    }
                }
            }
            return inGameIdPlayerWithBiggestDomino;
        }

        public int FirstPlayerToPlay()
        {
            int firstPlayerId = PlayerWithBiggestDouble();
            if (firstPlayerId != impossibleId)
            {
                return firstPlayerId;
            }
            return PlayerWithBiggestDifferentSide();
        }

    }
}