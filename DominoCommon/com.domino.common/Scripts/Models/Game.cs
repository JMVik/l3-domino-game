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
            Ranked,//partie normale
            UnRanked, //partie test
            Tourney //tournoi
        }

        //test several time for id Value
        private static int gameGeneralId = 0;
        private int gameId;
        private DateTime startTime;
        //will be setted once the game finished
        private DateTime endTime;
        private GameMode mode;
        //gameDuration will be set at the end of the game
        //TimeSpam represent a duration 
        private TimeSpan gameDuration;
        private List<Player> listOfPlayer;
        private int tableId;
        private GameBoard gameboard;

        //use this constructor to start/initiate a game
        public Game(GameMode mode)
        {
            gameId = gameGeneralId++;
            startTime = DateTime.Now;
            this.mode = mode;
            listOfPlayer = new List<Player>();
            gameboard = new GameBoard();
            //distribution of the domino between the player
            DominoDistribution();
        }

        //call when the game finish
        public void EndGame()
        {
            GameDuration();
            UpdateScore();
            EmptyListOfPlayer();
        }

        /* #################### everything level related code section ####################################*/

        //compute the total bet
        private int startingBet(double percentageOfLevelBetted)
        {
            int bet = 0;
            for (int i = 0; i < listOfPlayer.Count; i++)
            {
                bet += (int)(listOfPlayer[i].GetLevel() * percentageOfLevelBetted) + 10;
                int newLevel = listOfPlayer[i].GetLevel() - ((int)(listOfPlayer[i].GetLevel() * percentageOfLevelBetted) + 10);
                listOfPlayer[i].SetLevel(newLevel);
            }
            return bet;
        }

        //return the total bet based on the type of game
        private int GetBet()
        {
            switch (mode)
            {
                case GameMode.Ranked:
                    return startingBet(0.01);
                case GameMode.UnRanked:
                    return 0;
                case GameMode.Tourney:
                    return startingBet(0.1);//we might change the value
                default: throw new InvalidTypeGameException();
            }

        }

        ////split the bet between the player
        /////the share depends of the number of players
        private int ScoreDistribution2Players(int bet, Player player)
        {
            switch (player.GetRanking())
            {
                case 1:
                    return bet;
                case 2:
                    return 0;
                default: throw new InvalidRankingException();
            }
        }

        ////split the bet between the player
        /////the share depends of the number of players
        private int scoreDistribution3Players(int bet, Player player)
        {
            switch (player.GetRanking())
            {
                case 1:
                    return (int)(bet * 0.65);
                case 2:
                    return (int)(bet * 0.35);
                case 3:
                    return 0;
                default: throw new InvalidRankingException();
            }
        }

        ////split the bet between the player
        /////the share depends of the number of players
        private int scoreDistribution4Players(int bet, Player player)
        {
            switch (player.GetRanking())
            {
                case 1:
                    return (int)(bet * 0.5);
                case 2:
                    return (int)(bet * 0.3);
                case 3:
                    return (int)(bet * 0.2);
                case 4:
                    return 0;
                default: throw new InvalidRankingException();
            }

        }


        //compute the earned point using the scoreDistribution function
        //and update the level of each player
        private void BetDistribution()
        {
            int bet = GetBet();
            int pointEarned = 0;
            for (int i = 0; i < listOfPlayer.Count; i++)
            {
                //The Number of player cannot be more than 4 due to 
                // AddPlayerToGame method
                switch (listOfPlayer.Count)
                {
                    case 2:
                        pointEarned = ScoreDistribution2Players(bet, listOfPlayer[i]);
                        listOfPlayer[i].SetLevel(listOfPlayer[i].GetLevel() + pointEarned);
                        continue;
                    case 3:
                        pointEarned = scoreDistribution3Players(bet, listOfPlayer[i]);
                        listOfPlayer[i].SetLevel(listOfPlayer[i].GetLevel() + pointEarned);
                        continue;
                    case 4:
                        pointEarned = scoreDistribution4Players(bet, listOfPlayer[i]);
                        listOfPlayer[i].SetLevel(listOfPlayer[i].GetLevel() + pointEarned);
                        continue;
                }

            }
        }

        //only this function can be accessed outside of the class 
        //and manage the score
        public void UpdateScore()
        {
            BetDistribution();
        }


        /* #################### Getters & Setters ####################################*/

        //set gameDuration field with the duration of the game
        private void GameDuration()
        {
            gameDuration = DateTime.Now - startTime;
        }

        public int GetId()
        {
            return gameId;
        }

        public List<Player> GetListOfPlayer()
        {
            return listOfPlayer;
        }


        /* #################### To name section ####################################*/

        //add player in listOfPlayer
        public void AddPlayerToGame(Player player)
        {
            if (listOfPlayer.Count() <= 3)
            {
                listOfPlayer.Add(player);
            }
            else
            {
                throw new InvalidNumberOfPlayerException();
            }
        }

        //make listOfPlayer empty 
        private void EmptyListOfPlayer()
        {
            listOfPlayer = new List<Player>();
        }

        // distribute the domino between the different player
        private void DominoDistribution()
        {
            for (int i = 0; i < 8; i++)
            {
                for(int j = 0; j < listOfPlayer.Count; j++)
                {
                    listOfPlayer[j].GetHand().AddDominoToHand(gameboard.GetDominoStack()[0]);
                    gameboard.RemoveDominoInStackByIndex(0);
                }
            }

        }
    }
}