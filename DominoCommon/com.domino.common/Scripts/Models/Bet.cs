using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using Models;
using System;
using System.Collections.Generic;
using System.Text;
using DominoCommon.com.domino.common.Scripts.Models;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    public static class Bet
    {
        /* #################### everything level related code section ####################################*/

        //compute the total bet for the current game
        private static int StartingBet(double percentageOfLevelBetted,List<Player> listOfPlayer)
        {
            int bet = 0;
            foreach (Player player in listOfPlayer)
            {
                //each player give some of his level point for the bet
                bet += (int)(player.Level * percentageOfLevelBetted) + 10;
                int newLevel = player.Level - ((int)(player.Level * percentageOfLevelBetted) + 10);
                player.Level = newLevel;
            }
            return bet;
        }

        //GetBet call StartingBet with a parameter associated with the type of game 
        //and return the computed bet
        private static int GetBet(List<Player> listOfPlayer, GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Ranked:
                    return StartingBet(0.01,listOfPlayer);
                case GameMode.UnRanked:
                    return 0;
                case GameMode.Tourney:
                    return StartingBet(0.1, listOfPlayer);//we might change the value
                default: throw new InvalidTypeGameException();
            }
        }

        //split the bet between two player
        //the share depends on the ranking of each player
        private static int ScoreDistribution2Players(int bet, Player player)
        {
            switch (player.PlayerRanking)
            {
                case 1:
                    return bet;
                case 2:
                    return 0;
                default: throw new InvalidRankingException();
            }
        }

        //split the bet between three player
        //the share depends on the ranking of each player
        private static int scoreDistribution3Players(int bet, Player player) //factoriser ca 
        {
            switch (player.PlayerRanking)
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

        //split the bet between four player
        //the share depends on the ranking of each player
        private static int scoreDistribution4Players(int bet, Player player)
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
                default: throw new InvalidRankingException();
            }

        }

        //total bet of the game is stored in the variable bet
        //the loop iterate over every player of the game and 
        //update his score with the point he earned based on his ranking
        //the number of player and the type of game
        private static void BetDistribution(List<Player> listOfPlayer)
        {
            int bet = GetBet(listOfPlayer, );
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
        public static void UpdateScore()
        {
            BetDistribution();
        }
    }
}
