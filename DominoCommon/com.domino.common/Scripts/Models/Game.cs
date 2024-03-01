using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
        private static int id=0;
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
        private int winnerId;

        public Game() {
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
            gameDuration=DateTime.Now-startTime;
        }
    }
}