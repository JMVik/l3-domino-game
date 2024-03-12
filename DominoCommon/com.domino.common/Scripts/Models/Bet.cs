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
        private const double PercentageOfLevelBettedRanked = 0.01;
        private const double PercentageOfLevelBettedTourney = 0.1; // we might change the value
        private const int FlatBet = 10;

        /* #################### everything level related code section ####################################*/

        //compute the total bet for the current game
        private static int StartingBet(double percentageOfLevelBetted, List<Player> listOfPlayer)
        {
            int totalBet = 0;
            foreach (Player player in listOfPlayer)
            {
                //each player give some of his level point for the bet
                int playerBet = (int)(player.Level * percentageOfLevelBetted) + FlatBet;
                totalBet += playerBet;
                int newLevel = player.Level - playerBet;
                player.Level = newLevel;
            }
            return totalBet;
        }

        //GetBet call StartingBet with a parameter associated with the type of game 
        //and return the computed bet
        private static int GetBet(List<Player> listOfPlayer, GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Ranked:
                    return StartingBet(PercentageOfLevelBettedRanked, listOfPlayer);
                case GameMode.UnRanked:
                    return 0;
                case GameMode.Tourney:
                    return StartingBet(PercentageOfLevelBettedTourney, listOfPlayer);
                default: throw new InvalidTypeGameException("The type of the selected game is unknown");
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
                default: throw new InvalidRankingException("The given rank is invalid");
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
                default: throw new InvalidRankingException("The given rank is invalid");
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
                default: throw new InvalidRankingException("The given rank is invalid");
            }

        }

        //total bet of the game is stored in the variable bet
        //the loop iterate over every player of the game and 
        //update his score with the point he earned based on his ranking
        //the number of player and the type of game
        private static void BetDistribution(List<Player> listOfPlayer, GameMode mode)
        {
            int bet = GetBet(listOfPlayer, mode);
            foreach (Player player in listOfPlayer)
            {
                //The Number of player cannot be more than 4 due to 
                // AddPlayerToGame method
                switch (listOfPlayer.Count)
                {
                    case 2:
                        player.Level += ScoreDistribution2Players(bet, player);
                        break;
                    case 3:
                        player.Level += scoreDistribution3Players(bet, player);
                        break;
                    case 4:
                        player.Level += scoreDistribution4Players(bet, player);
                        break;
                    default:
                        player.Level += ScoreDistributionPlayers(bet, listOfPlayer);
                        break;
                }

            }
        }

        private static void ScoreDistributionPlayers(int bet, List<Player> listOfPlayer)
        {
            int somme = 0;
            for (int i = 1; i < listOfPlayer.Count; i++)
            {
                somme += i;
            }

            foreach (Player player in listOfPlayer)
            {
                player.Level += (listOfPlayer.Count - player.PlayerRanking)/somme;
            }
        }

        //Only UpdateScore is accessible from outside this class
        //this method manage the score for each player and game
        public static void UpdateScore(List<Player> listOfPlayer, GameMode mode)
        {
            BetDistribution(listOfPlayer, mode);
        }
    }
}
