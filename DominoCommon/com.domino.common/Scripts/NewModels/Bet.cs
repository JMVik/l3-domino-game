using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using NewModels;
using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    /// <summary>
    /// Handles bet distribution and score update logic.
    /// </summary>
    public static class Bet
    {
        private const double PercentageOfLevelBettedRanked = 0.01;
        private const double PercentageOfLevelBettedTourney = 0.1;
        private const int FlatBet = 10;

        /// <summary>
        /// Calculates the starting bet based on the percentage of level betted and flat bet for each player.
        /// </summary>
        /// <param name="percentageOfLevelBetted">The percentage of the player's level to be betted.</param>
        /// <param name="listOfPlayer">The list of players participating in the game.</param>
        /// <returns>The total bet.</returns>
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

        /// <summary>
        /// Determines the bet based on the game mode.
        /// </summary>
        /// <param name="listOfPlayer">The list of players participating in the game.</param>
        /// <param name="mode">The mode of the game.</param>
        /// <returns>The total bet.</returns>
        public static int GetBet(List<Player> listOfPlayer, GameMode mode)
        {
            switch (mode)
            {
                case GameMode.Ranked:
                    return StartingBet(PercentageOfLevelBettedRanked, listOfPlayer);
                case GameMode.UnRanked:
                    return 0;
                case GameMode.Tourney:
                    return StartingBet(PercentageOfLevelBettedTourney, listOfPlayer);
                default:
                    throw new InvalidTypeGameException("The type of the selected game is unknown");
            }
        }

        /// <summary>
        /// Distributes the earned score among players based on their rankings.
        /// </summary>
        /// <param name="bet">The total bet.</param>
        /// <param name="listOfPlayer">The list of players participating in the game.</param>
        private static void ScoreDistributionPlayers(int bet, List<Player> listOfPlayer)
        {
            int sum = 0;
            for (int i = 1; i < listOfPlayer.Count; i++)
            {
                sum += i;
            }

            foreach (Player player in listOfPlayer)
            {
                if (player.PlayerRanking > 0 && player.PlayerRanking <= listOfPlayer.Count)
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

        /// <summary>
        /// Distributes bets among players and updates their scores.
        /// </summary>
        /// <param name="listOfPlayer">The list of players participating in the game.</param>
        /// <param name="mode">The mode of the game.</param>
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
