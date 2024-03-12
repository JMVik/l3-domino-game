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
        private const double PercentageOfLevelBettedTourney = 0.1; 
        private const int FlatBet = 10;

        private static int StartingBet(double percentageOfLevelBetted, List<Player> listOfPlayer)
        {
            int totalBet = 0;
            foreach (Player player in listOfPlayer)
            {
                int playerBet = (int)(player.Level * percentageOfLevelBetted) + FlatBet;
                totalBet += playerBet;
                int newLevel = player.Level - playerBet;
                player.Level = newLevel;
            }
            return totalBet;
        }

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

        private static void ScoreDistributionPlayers(int bet, List<Player> listOfPlayer)
        {
            int sum= 0;
            int pointEarned = 0;
            double share = 0;
            for (int i = 1; i < listOfPlayer.Count; i++)
            {
                sum += i;
            }

            foreach (Player player in listOfPlayer)
            {
                if (player.PlayerRanking > 0 && player.PlayerRanking <= listOfPlayer.Count)
                {
                    share = listOfPlayer.Count - player.PlayerRanking;
                    pointEarned = (int)((share / sum) * bet);
                    player.Level += pointEarned;
                }
                else
                {
                    throw new InvalidRankingException("The player ranking is invalid. Should be between 1 and number of players");
                }
            }
        }

        private static void BetDistribution(List<Player> listOfPlayer, GameMode mode)
        {
            int totalBet = GetBet(listOfPlayer, mode);

            ScoreDistributionPlayers(totalBet, listOfPlayer);
        }

        public static void UpdateScore(Game game)
        {
            BetDistribution(game.ListOfPlayer, game.Mode);
        }
    }
}
