using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using DominoCommon.com.domino.common.Scripts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
//namespace Models
namespace DominoCommon.com.domino.common.Scripts.Models
{
    public class Game
    {
        //Check the different field with the team
        //message de Olivier du 24/02/2024 à 16:07 dans base-de-donnee sur discord
        /*public enum GameMode
        {
            Ranked,    //partie normale
            UnRanked, //partie test
            Tourney  //tournoi
        }*/

        public static HashSet<string> RegisteredLogins = new HashSet<string>();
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
        
        /* #################### everything level related code section ####################################*/

        //compute the total bet for the current game
        private int StartingBet(double percentageOfLevelBetted)
        {
            int bet = 0;
            for (int i = 0; i < NumberOfPlayers ; i++)
            {
                //each player give some of his level point for the bet
                bet += (int)(ListOfPlayer[i].Level * percentageOfLevelBetted) + 10;
                int newLevel = ListOfPlayer[i].Level - ((int)(ListOfPlayer[i].Level * percentageOfLevelBetted) + 10);
                ListOfPlayer[i].Level=newLevel;
            }
            return bet;
        }

        //GetBet call StartingBet with a parameter associated with the type of game 
        //and return the computed bet
        private int GetBet()
        {
            switch (Mode)
            {
                case GameMode.Ranked:
                    return StartingBet(0.01);
                case GameMode.UnRanked:
                    return 0;
                case GameMode.Tourney:
                    return StartingBet(0.1);//we might change the value
                default: throw new InvalidTypeGameException("InvalidTypeGameException : The type of the selected game is unknown");
            }
        }

        //split the bet between two player
        //the share depends on the ranking of each player
        private int ScoreDistribution2Players(int bet, Player player)
        {
            switch (player.PlayerRanking)
            {
                case 1:
                    return bet;
                case 2:
                    return 0;
                default: throw new InvalidRankingException("InvalidRankingException : The given rank is invalid");
            }
        }

        //split the bet between three player
        //the share depends on the ranking of each player
        private int scoreDistribution3Players(int bet, Player player)
        {
            switch (player.PlayerRanking)
            {
                case 1:
                    return (int)(bet * 0.65);
                case 2:
                    return (int)(bet * 0.35);
                case 3:
                    return 0;
                default: throw new InvalidRankingException("InvalidRankingException : The given rank is invalid");
            }
        }

        //split the bet between four player
        //the share depends on the ranking of each player
        private int scoreDistribution4Players(int bet, Player player)
        {
            switch (player.PlayerRanking)
            {
                case 1:
                    return (int)(bet * 0.5);
                case 2:
                    return (int)(bet * 0.3);
                case 3:
                    return (int)(bet * 0.2);
                case 4:
                    return 0;
                default: throw new InvalidRankingException("InvalidRankingException : The given rank is invalid");
            }

        }

        //total bet of the game is stored in the variable bet
        //the loop iterate over every player of the game and 
        //update his score with the point he earned based on his ranking
        //the number of player and the type of game
        private void BetDistribution()
        {
            int bet = GetBet();
            int pointEarned = 0;
            for (int i = 0; i < NumberOfPlayers ; i++)
            {
                //The Number of player cannot be more than 4 due to 
                // AddPlayerToGame method
                switch (NumberOfPlayers )
                {
                    case 2:
                        pointEarned = ScoreDistribution2Players(bet, ListOfPlayer[i]);
                        ListOfPlayer[i].Level = ListOfPlayer[i].Level  +pointEarned;
                        continue;
                    case 3:
                        pointEarned = scoreDistribution3Players(bet, ListOfPlayer[i]);
                        ListOfPlayer[i].Level = ListOfPlayer[i].Level +pointEarned;
                        continue;
                    case 4:
                        pointEarned = scoreDistribution4Players(bet, ListOfPlayer[i]);
                        ListOfPlayer[i].Level = ListOfPlayer[i].Level +pointEarned;
                        continue;
                }

            }
        }

        //Only UpdateScore is accessible from outside this class
        //this method manage the score for each player and game
        public void UpdateScore()
        {
            BetDistribution();
        }


        /* #################### Getters & Setters ####################################*/
        public int GetId()
        {
            return GameId;
        }

        //public static List<Player> GetListOfPlayer()
        //{
        //    return ListOfPlayer;
        //}

        public GameBoard GetGameBoard() { return Gameboard; }
        
        private void SetMode(GameMode mode)
        {
            if (!(Enum.IsDefined(typeof(GameMode), mode)))
            {
                throw new InvalidTypeGameException("InvalidTypeGameException : The type of the selected game is unknown");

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
                throw new InvalidNumberOfPlayerException("InvalidNumberOfPlayerException : Number of player invalid.");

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
            //int currentDoubleFound = 0;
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
        // Function that calculates whether a single player has all 7 pieces of a given number (argument)
        // If true, then a X Exception is thrown InvalidCardDistributionException
        public void PlayerHasAll7Pieces()
        {
            
            // Parcourir toute la liste de joueurs
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                int sumZero = 0;
                int sumUn = 0;
                int sumDeux = 0;
                int sumTrois = 0;
                int sumQuatre = 0;
                int sumCinq = 0;
                int sumSix = 0;
                List<Domino> playerHand = ListOfPlayer[i].Hand.PlayerHand; //method name is bad
                // We assume that hands, at this point, are already full of the 7 dominoes.

                // Iteration over the domino pieces of the hand of a given player
                for (int j = 0; j < 7; j++)
                {
                    // Tester pour les cas 0 - 6
                    // Cas 0
                    if (playerHand[j].Side1 == 0 || playerHand[j].Side2 == 0)
                    {
                        sumZero++;
                    }

                    // Cas 1
                    if (playerHand[j].Side1 == 1 || playerHand[j].Side2 == 1)
                    {
                        sumUn++;
                    }

                    // Cas 2
                    if (playerHand[j].Side1 == 2 || playerHand[j].Side2 == 2)
                    {
                        sumDeux++;
                    }

                    // Cas 3
                    if (playerHand[j].Side1 == 3 || playerHand[j].Side2 == 3)
                    {
                        sumTrois++;
                    }

                    // Cas 4
                    if (playerHand[j].Side1 == 4 || playerHand[j].Side2 == 4)
                    {
                        sumQuatre++;
                    }

                    // Cas 5
                    if (playerHand[j].Side1 == 5 || playerHand[j].Side2 == 5)
                    {
                        sumCinq++;
                    }

                    // Cas 6
                    if (playerHand[j].Side1 == 6 || playerHand[j].Side2 == 6)
                    {
                        sumSix++;
                    }
                }

                if (sumZero == 7 || sumUn == 7 || sumDeux == 7 || sumTrois == 7 || sumQuatre == 7 || sumCinq == 7 || sumSix == 7)
                {
                    throw new InvalidCardDistributionException("InvalidCardDistributionException : A single player possesses all 7 pieces of a number");
                }
            }
        }
        
        // Function that calculates the score of all players, stores them in an array that is subsequently sorted
        // in order to find the smallest value, which is the winner if the game is blocked.
        // Return: The InGameId of the Player with the lowest points
        public int LowestScore()
        {
            // Ajouter Exception
            int id_PlayerLowestScore = -1;
            int scores = 100; // 100 is the magic number
            
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                int temp = 0;
                List<Domino> playerHand = ListOfPlayer[i].Hand.PlayerHand;
                for (int j = 0; j < 7; j++) // utiliser for each plutot
                {
                    temp += playerHand[j].SumOfGivenDomino();
                }

                if (temp < scores)
                {
                    scores = temp;
                    id_PlayerLowestScore = ListOfPlayer[i].InGameId;
                }
                
            }

            return id_PlayerLowestScore;
        }
        
        // Function that determines the winner, the argument is set to be the return of other 
        // function that determines whether the game is blocked or not
        // TODO: Modify for the possibility of ties
        public int winner(Boolean blocked)
        {
            // Change later once a way to determine whether the game is blocked or not
            int id_winner = -1;
            if (!blocked)
            {
                List<Player> listPlayers = ListOfPlayer;
                for (int i = 0; i < NumberOfPlayers; i++)
                {
                    List<Domino> playerHand = listPlayers[i].Hand.PlayerHand;
                    if (playerHand.Count == 0)
                    {
                        id_winner = listPlayers[i].InGameId;
                        break;
                    }
                }
            }
            else
            {
                id_winner = LowestScore();
            }
            
            return id_winner;
        }
        
        // Function that determines whether a Game is blocked or not.
        // For a game to be blocked, the stack needs to be empty and no player has to have a valid
        // piece corresponding to either the end or the start of the played dominoes on the Board.
        public Boolean IsBlocked()
        {
            // Check is the stack is Empty
            if (Gameboard.GetDominoStack().Count != 0)
            {
                return false;
            }
            // Check for both ends of the list of Dominoes
            List<Domino> PlayedDominos = Gameboard.ListOfPlayedDomino;

            int start = PlayedDominos[0].Side1;

            int end = PlayedDominos[PlayedDominos.Count - 1].Side2;

            // Iterate through the players and their hand
            List<Player> Players = ListOfPlayer;

            Boolean isBlocked = true;

            // Get number of players
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                List<Domino> CurrentHand = Players[i].Hand.PlayerHand;
                for (int j = 0; j < 7; j++)
                {
                    // Iterate through all the elements of the player hand, if none are 
                    if (CurrentHand[j].Side1 == start || CurrentHand[j].Side1 == end || CurrentHand[j].Side2 == start ||
                        CurrentHand[j].Side2 == end)
                    {
                        isBlocked = false;
                    }
                }
            }

            return isBlocked;

        }

    }
}