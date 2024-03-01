using DominoCommon.com.domino.common.Scripts.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using Models;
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

        //TODO delete this and replace with int
        public enum Rank
        {
            FirstPlace,
            SecondPlace,
            ThirdPlace,
            FourthPlace
        }

        //test several time for id Value
        private static int id = 0;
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
        private int levelId;
        private Rank rank;

        public Game()
        {
            gameId = id++;
            startTime = DateTime.Now;
        }

        //call when the game finish
        //TODO finish this method
        public void EndGame()
        {
            GameDuration();
        }

        //set gameDuration field with the duration of the game
        private void GameDuration()
        {
            gameDuration = DateTime.Now - startTime;
        }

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

        private int scoreDistribution2Players(int bet)
        {
            switch (rank)
            {
                case Rank.FirstPlace:
                    return bet;
                case Rank.SecondPlace:
                    return 0;
                default: throw new InvalidRankException();
            }
        }
        private int scoreDistribution3Players(int bet)
        {
            switch (rank)
            {
                case Rank.FirstPlace:
                    return (int)(bet * 0.65);
                case Rank.SecondPlace:
                    return (int)(bet * 0.35);
                case Rank.ThirdPlace:
                    return 0;
                default: throw new InvalidRankException();
            }
        }
        private int scoreDistribution4Players(int bet)
        {
            switch (rank)
            {
                case Rank.FirstPlace:
                    return (int)(bet * 0.5);
                case Rank.SecondPlace:
                    return (int)(bet * 0.3);
                case Rank.ThirdPlace:
                    return (int)(bet * 0.2);
                case Rank.FourthPlace:
                    return 0;
                default: throw new InvalidRankException();
            }

        }

        private void repartirMise()
        {
            int bet = GetBet();
            int pointEarned = 0;
            for (int i = 0; i < listOfPlayer.Count; i++)
            {
                switch (listOfPlayer.Count)
                {
                    case 2:
                        pointEarned = scoreDistribution2Players(bet);
                        listOfPlayer[i].SetLevel(listOfPlayer[i].GetLevel() + pointEarned);
                        continue;
                    case 3:
                        pointEarned = scoreDistribution3Players(bet);
                        listOfPlayer[i].SetLevel(listOfPlayer[i].GetLevel() + pointEarned);
                        continue;
                    case 4:
                        pointEarned = scoreDistribution4Players(bet);
                        listOfPlayer[i].SetLevel(listOfPlayer[i].GetLevel() + pointEarned);
                        continue;
                    default:
                        throw new InvalidNumberOfPlayerException();
                }

            }
        }

        //permet de mettre le score a jour
        public void MajScore()
        {
            repartirMise();
        }

        public int GetId()
        {
            return gameId;
        }
    }
}