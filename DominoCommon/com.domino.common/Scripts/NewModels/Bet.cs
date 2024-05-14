using System.Collections.Generic;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using NewModels;

namespace DominoCommon.com.domino.common.Scripts.NewModels
{
    /// <summary>
    /// Handles bet distribution and score update logic.
    /// </summary>
    public static class Bet
    {
        private const double PercentageOfLevelBettedRanked = 0.01;
        private const double PercentageOfLevelBettedTourney = 0.1;
        private const int FlatBet = 10;
        private const int UnrankedBet = 0;

        //compute the bet and take it from the player level
        private static int StartingBet(double percentageOfLevelBetted, List<Player> listOfPlayer) 
        {
            int totalBet = 0;
            foreach (Player player in listOfPlayer)
            {
                int playerBet = (int)(player.Level * percentageOfLevelBetted) + FlatBet;
                totalBet += playerBet;
                player.Level -= playerBet;
            }
            return totalBet;
        }

        //get the bet based on the type of game
        public static int GetBet(List<Player> listOfPlayer, GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Ranked:
                    return StartingBet(PercentageOfLevelBettedRanked, listOfPlayer);
                case GameMode.UnRanked:
                    return UnrankedBet;
                case GameMode.Tourney:
                    return StartingBet(PercentageOfLevelBettedTourney, listOfPlayer);
                default:
                    throw new InvalidTypeGameException("The type of the selected game is unknown");
            }
        }

        // shared the bet once the game is finished
        //explanation : 
        //assume that listOfPlayer.Count = 4
        //sum we'll be 1+2+3=6
        //so the first player win (4-1)/6 = 50% of total bet
        //the second win (4-2)/6 = 34% of total bet
        //the third win (4-3)/6=  16% of total bet
        //the fourth win (4-4)/6 = 0% of total bet
        private static void ScoreDistributionPlayers(int bet, List<Player> listOfPlayer)
        {
            //compute the denominator of the shared fraction
            int sum = 0;
            for (int i = 1; i < listOfPlayer.Count; i++)
            {
                sum += i;
            }

            foreach (Player player in listOfPlayer)
            {
                if (player.PlayerRanking > 0 && player.PlayerRanking <= listOfPlayer.Count) //check if the ranking is between 1 and number of player
                {
                    double share = listOfPlayer.Count - player.PlayerRanking; 
                    int pointEarned = (int)((share / sum) * bet);
                    player.Level += pointEarned;
                }
                else
                {
                    throw new InvalidRankingException("The player ranking is invalid. Should be between 1 and the number of players.");
                }
            }
        }

        private static void BetDistribution(List<Player> listOfPlayer, GameMode mode)
        {
            int totalBet = GetBet(listOfPlayer, mode);
            ScoreDistributionPlayers(totalBet, listOfPlayer);
        }

        /// <summary>
        /// Updates the scores of players after the game ends.
        /// </summary>
        /// <param name="game">The current game instance.</param>
        public static void UpdateScore(List<Player> players,GameMode gameMode)
        {
            BetDistribution(players, gameMode);
        }
    }
}
