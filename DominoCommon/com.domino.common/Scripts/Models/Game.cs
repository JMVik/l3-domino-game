using DominoCommon.com.domino.common.Scripts.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models
{
    public class Game
    {
        //Check the different field with the team
        //message de Olivier du 24/02/2024 à 16:07 dans base-de-donnee sur discord
        public enum GameMode
        {
            Ranked,    //partie normale
            UnRanked, //partie test
            Tourney  //tournoi
        }
        public static HashSet<string> RegisteredLogins = new HashSet<string>();
        private static int gameGeneralId = 0;
        private int gameId;
        private DateTime startTime;
        //DateTime represents a date
        private DateTime endTime;
        private GameMode mode;
        //TimeSpam represent a duration 
        private TimeSpan gameDuration;
        private static List<Player> listOfPlayer;
        private int tableId;
        private GameBoard gameboard;
        private int numberOfPlayers;
        private int currentPlayer;
        //us for the round
        private int inGameId;

        public Game(GameMode mode)
        {
            gameId = gameGeneralId++;
            startTime = DateTime.Now;
            SetMode(mode); // check if the type of game is valid might be useless
            listOfPlayer = new List<Player>();
            gameboard = new GameBoard();
            inGameId = 0;
        }

        /* #################### everything time related code section ####################################*/
        //set gameDuration field with the duration of the game
        private void GameDuration()
        {
            endTime = DateTime.Now;
            gameDuration = endTime - startTime;
        }

        //call to start a domino game
        public void StartGame()
        {
            //first step of a domino game is to distribute the domino
            DominoDistribution();
            //first player to play
            //TODO give a game id between 0 and numberOfPlayer to each player when we add him
            int currentPlayer = FirstPlayerToPlay();
        }

        //call once the game finish
        public void EndGame()
        {
            GameDuration();
            UpdateScore();
            EmptyListOfPlayer();

            //empty every domino list in the class GameBoard
            //might remove those method
            gameboard.EmptyDominoStack();
            gameboard.EmptyListOfPlayedDomino();
        }

        /* #################### everything level related code section ####################################*/

        //compute the total bet for the current game
        private int StartingBet(double percentageOfLevelBetted)
        {
            int bet = 0;
            for (int i = 0; i < numberOfPlayers; i++)
            {
                //each player give some of his level point for the bet
                bet += (int)(listOfPlayer[i].Level * percentageOfLevelBetted) + 10;
                int newLevel = listOfPlayer[i].Level - ((int)(listOfPlayer[i].Level * percentageOfLevelBetted) + 10);
                listOfPlayer[i].Level=newLevel;
            }
            return bet;
        }

        //GetBet call StartingBet with a parameter associated with the type of game 
        //and return the computed bet
        private int GetBet()
        {
            switch (mode)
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
            for (int i = 0; i < numberOfPlayers; i++)
            {
                //The Number of player cannot be more than 4 due to 
                // AddPlayerToGame method
                switch (numberOfPlayers)
                {
                    case 2:
                        pointEarned = ScoreDistribution2Players(bet, listOfPlayer[i]);
                        listOfPlayer[i].Level = listOfPlayer[i].Level  +pointEarned;
                        continue;
                    case 3:
                        pointEarned = scoreDistribution3Players(bet, listOfPlayer[i]);
                        listOfPlayer[i].Level = listOfPlayer[i].Level +pointEarned;
                        continue;
                    case 4:
                        pointEarned = scoreDistribution4Players(bet, listOfPlayer[i]);
                        listOfPlayer[i].Level = listOfPlayer[i].Level +pointEarned;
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
            return gameId;
        }

        public static List<Player> GetListOfPlayer()
        {
            return listOfPlayer;
        }

        public GameBoard GetGameBoard() { return gameboard; }

        private void SetMode(GameMode mode)
        {
            if (!(Enum.IsDefined(typeof(GameMode), mode)))
            {
                throw new InvalidTypeGameException("InvalidTypeGameException : The type of the selected game is unknown");
            }
            else
            {
                this.mode = mode;
            }
        }


        /* #################### To name section ####################################*/

        //add player in listOfPlayer
        //i might fix this using 4 parameter with the last two setted to null and add a player only if hes different to null
        // i'll call this function before Distribution in the constructor
        //or using a list but i think it will be a bit hard to implement with unity
        public void AddPlayerToGame(Player player)
        {
            //each player has a in game id
            player.InGameId=inGameId;
            inGameId++;
            if (numberOfPlayers <= 3)
            {
                listOfPlayer.Add(player);
                numberOfPlayers++;
            }
            else
            {
                throw new InvalidNumberOfPlayerException("InvalidNumberOfPlayerException : Number of player invalid.");
            }
        }

        //make listOfPlayer empty (end of the game)
        private void EmptyListOfPlayer()
        {
            listOfPlayer = new List<Player>();
        }

        // distribute the domino between the different player
        //might switch this back to private
        public void DominoDistribution()
        {
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < numberOfPlayers; j++)
                {
                    listOfPlayer[j].Hand.AddDominoToHand(gameboard.GetDominoStack()[0]);
                    gameboard.RemoveDominoInStackByIndex(0);
                }
            }
        }

        //current player call each turn
        //check if private or public
        //TODO test with inGameId call first
        public void SetCurrentPlayer()
        {
            currentPlayer = (currentPlayer + 1) % numberOfPlayers;
        }

        //TODO test with inGameId call first
        public int GetCurrentPlayer()
        {
            return currentPlayer;
        }

        /* #################### Round managment (timer, player turn ...) section ####################################*/
        //turn method using modulo operator and numberOfPlayerField to set currentPlayer field

        /* #################### player move section ####################################*/
        //DominoPlayed is used to add the played Domino on the gameboard
        //and remove it from the player hand
        //TODO check if the move is valid before
        //TODO test this
        public void DominoPlayed(Domino dominoPlayed)
        {
            listOfPlayer[currentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
            gameboard.AddDominoToGameBoard(dominoPlayed);
        }

        //use to detect the biggest Double in a domino hand if there is not then it return null
        //TODO test
        private int PlayerWithBiggestDouble()
        {
            int currentDoubleFound = 0;
            int biggestDouble = 0;
            int InGameIdPlayerWithBiggestDouble = -1;
            //iteration over every player's hand
            for (int i = 0; i < numberOfPlayers; i++)
            {
                List<Domino> playerHand = listOfPlayer[i].Hand.PlayerHand;//method name is bad
                //search of the biggest double in a player hand
                for (int j = 0; j < 7; j++)
                {
                    if (playerHand[j].Side1 == playerHand[j].Side2) //we've found a double
                    {
                        currentDoubleFound = playerHand[j].SumOfGivenDomino();
                        if (currentDoubleFound > biggestDouble)
                        {
                            biggestDouble = currentDoubleFound;
                            InGameIdPlayerWithBiggestDouble = listOfPlayer[i].InGameId; //Possible error here because of non initialization of the list
                        }
                    }
                }
            }
            return InGameIdPlayerWithBiggestDouble;
        }

        //TODO test
        private int PlayerWithBiggestDifferentSide()
        {
            int biggestDomino = 0;
            int inGameIdPlayerWithBiggestDomino = -1;
            int temp = 0;
            //iteration over every player's hand
            for (int i = 0; i < numberOfPlayers; i++)
            {
                List<Domino> playerHand = listOfPlayer[i].Hand.PlayerHand;//method name is bad
                for (int j = 0; j < 7; j++)
                {
                    //search of the biggest domino in a player hand
                    temp = playerHand[j].SumOfGivenDomino();
                    if (temp > biggestDomino)
                    {
                        biggestDomino = playerHand[j].SumOfGivenDomino();
                        inGameIdPlayerWithBiggestDomino = listOfPlayer[i].InGameId; //Possible error here because of non initialization of the list
                    }
                }
            }
            return inGameIdPlayerWithBiggestDomino;
        }

        //first player to play is the one with the biggest double then if there is no double
        //it's the biggest sum of point on domino that start
        //TODO test
        public int FirstPlayerToPlay()
        {
            int firstPlayerId = PlayerWithBiggestDouble();
            if (firstPlayerId != -1)
            { //check this
                return firstPlayerId;
            }
            //if we arrive here it means that no player have a double in his hand
            return PlayerWithBiggestDifferentSide();
        }
        // Function that calculates whether a single player has all 7 pieces of a given number (argument)
        // If true, then a X Exception is thrown InvalidCardDistributionException
        public void PlayerHasAll7Pieces()
        {
            
            // Parcourir toute la liste de joueurs
            for (int i = 0; i < numberOfPlayers; i++)
            {
                int sumZero = 0;
                int sumUn = 0;
                int sumDeux = 0;
                int sumTrois = 0;
                int sumQuatre = 0;
                int sumCinq = 0;
                int sumSix = 0;
                List<Domino> playerHand = listOfPlayer[i].Hand.PlayerHand; //method name is bad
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
            
            for (int i = 0; i < numberOfPlayers; i++)
            {
                int temp = 0;
                List<Domino> playerHand = listOfPlayer[i].Hand.PlayerHand;
                for (int j = 0; j < 7; j++) // utiliser for each plutot
                {
                    temp += playerHand[j].SumOfGivenDomino();
                }

                if (temp < scores)
                {
                    scores = temp;
                    id_PlayerLowestScore = listOfPlayer[i].InGameId;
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
                List<Player> listPlayers = listOfPlayer;
                for (int i = 0; i < numberOfPlayers; i++)
                {
                    List<Domino> playerHand = listOfPlayer[i].Hand.PlayerHand;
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

    }
}