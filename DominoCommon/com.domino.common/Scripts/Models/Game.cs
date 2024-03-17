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
        private const int allDominoOfCategories = 7;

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
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                //each player give some of his level point for the bet
                bet += (int)(ListOfPlayer[i].Level * percentageOfLevelBetted) + 10;
                int newLevel = ListOfPlayer[i].Level - ((int)(ListOfPlayer[i].Level * percentageOfLevelBetted) + 10);
                ListOfPlayer[i].Level = newLevel;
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
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                //The Number of player cannot be more than 4 due to 
                // AddPlayerToGame method
                switch (NumberOfPlayers)
                {
                    case 2:
                        pointEarned = ScoreDistribution2Players(bet, ListOfPlayer[i]);
                        ListOfPlayer[i].Level = ListOfPlayer[i].Level + pointEarned;
                        continue;
                    case 3:
                        pointEarned = scoreDistribution3Players(bet, ListOfPlayer[i]);
                        ListOfPlayer[i].Level = ListOfPlayer[i].Level + pointEarned;
                        continue;
                    case 4:
                        pointEarned = scoreDistribution4Players(bet, ListOfPlayer[i]);
                        ListOfPlayer[i].Level = ListOfPlayer[i].Level + pointEarned;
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
            //FindWinner(); //might switch this to a new playerMove method
            //if there is a winner we need to change a class variable to the winner id and stop the game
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

                        temp = playerHand[j].SumOfGivenDomino();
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
            List<int> dominoCount;
            // Parcourir toute la liste de joueurs
            foreach (Player player in ListOfPlayer)
            {
                dominoCount = new List<int>() { 0, 0, 0, 0, 0, 0, 0 }; //variable name is bad
                List<Domino> playerHand = player.Hand.PlayerHand; //method name is bad
                // We assume that hands, at this point, are already full of the 7 dominoes.

                // Iteration over the domino pieces of the hand of a given player
                foreach (Domino domino in playerHand)
                {
                    dominoCount[domino.Side1]++;
                    if (domino.Side1 != domino.Side2)
                    {
                        dominoCount[domino.Side2]++;
                    }
                    if (dominoCount.Contains(allDominoOfCategories))
                    {
                        //need to catch that somewhere to re distribute the dominoes
                        throw new InvalidCardDistributionException("InvalidCardDistributionException : A single player possesses all 7 pieces of a number");
                    }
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
            int scores = 100; // 100 is the magic number default value
            int totalPointPlayer;
            foreach (Player player in ListOfPlayer)
            {
                totalPointPlayer = 0;
                List<Domino> playerHand = player.Hand.PlayerHand;
                foreach (Domino domino in playerHand) // utiliser for each plutot
                {
                    totalPointPlayer += domino.SumOfGivenDomino();
                }

                if (totalPointPlayer < scores)
                {
                    scores = totalPointPlayer;
                    id_PlayerLowestScore = player.InGameId;
                }
            }
            return id_PlayerLowestScore;
        }

        // Function that determines the winner, the argument is set to be the return of other 
        // function that determines whether the game is blocked or not
        // TODO: Modify for the possibility of ties
        //I think it can be a grat idea to call this function at each turn 
        //to check wether or not ther is a winner and to auto-check if the game is blocked
        // see SetCurrentPlayer for exemple
        public int FindWinner() //generate error but its normal well need to discuss
        {
            // Change later once a way to determine whether the game is blocked or not
            bool blocked = IsBlocked();
            int id_winner = -1;
            List<Domino> playerHand;
            if (!blocked)
            {
                foreach (Player player in ListOfPlayer)
                {
                    playerHand = player.Hand.PlayerHand;
                    if (playerHand.Count == 0)
                    {
                        return player.InGameId;
                    }
                }
            }
            else
            {
                return LowestScore();
            }
            return id_winner; //if there is no winner the game continue 
        }

        // Function that determines whether a Game is blocked or not.
        // For a game to be blocked, the stack needs to be empty and no player has to have a valid
        // piece corresponding to either the end or the start of the played dominoes on the Board.
        public bool IsBlocked()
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