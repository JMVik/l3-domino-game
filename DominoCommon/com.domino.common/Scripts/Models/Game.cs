using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using DominoCommon.com.domino.common.Scripts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Models
{
    public class Game
    {
        private const int MaxNumberOfPlayer = 4;
        private const int MaxNumberOfDominoPerPlayer = 7;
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

        public Game(GameMode mode)
        {
            GameId = gameGeneralId++; //a retirer et mettre dans bdd
            StartTime = DateTime.Now;
            SetMode(mode); // check if the type of game is valid might be useless
            ListOfPlayer = new List<Player>();
            Gameboard = new GameBoard();
            InGamePlayerId = 0;
        }

        /* #################### everything time related code section ####################################*/
        //set gameDuration field with the duration of the game
        private void GameTotalDuration()
        {
            EndTime = DateTime.Now;
            GameDuration = EndTime - StartTime;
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
            GameTotalDuration();
            Bet.UpdateScore(ListOfPlayer, Mode);
        }


        /* #################### Getters & Setters ####################################*/

        private void SetMode(GameMode mode)
        {
            if (!(Enum.IsDefined(typeof(GameMode), mode)))
            {
                throw new InvalidTypeGameException("The type of the selected game is unknown");
            }
            else
            {
                this.Mode = mode;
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
            player.InGameId = InGamePlayerId;
            InGamePlayerId++;
            if (NumberOfPlayers < MaxNumberOfPlayer)
            {
                ListOfPlayer.Add(player);
                NumberOfPlayers++;
            }
            else
            {
                throw new InvalidNumberOfPlayerException("The given rank is invalid");
            }
        }

        // distribute the domino between the different player
        //might switch this back to private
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

        //current player call each turn
        //check if private or public
        //TODO test with inGameId call first
        public void SetCurrentPlayer()
        {
            CurrentPlayer = (CurrentPlayer + 1) % NumberOfPlayers;
        }

        //TODO test with inGameId call first
        public int GetCurrentPlayer()
        {
            return CurrentPlayer;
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
            ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
            Gameboard.AddDominoToGameBoard(dominoPlayed);
        }

        //use to detect the biggest Double in a domino hand if there is not then it return null
        //TODO test
        private int PlayerWithBiggestDouble()
        {
            int biggestDouble = 0;
            int InGameIdPlayerWithBiggestDouble = -1;
            //iteration over every player's hand
            for (int i = 0; i < NumberOfPlayers; i++)
            {
                List<Domino> playerHand = ListOfPlayer[i].Hand.PlayerHand;//method name is bad
                //search of the biggest double in a player hand
                for (int j = 0; j < MaxNumberOfDominoPerPlayer; j++)
                {
                    if (playerHand[j].Side1 == playerHand[j].Side2) //we've found a double
                    {
                        biggestDouble = playerHand[j].SumOfGivenDomino();
                        InGameIdPlayerWithBiggestDouble = ListOfPlayer[i].InGameId; //Possible error here because of non initialization of the list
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
            for (int i = 0; i < NumberOfPlayers; i++) //for each
            {
                List<Domino> playerHand = ListOfPlayer[i].Hand.PlayerHand;//method name is bad
                for (int j = 0; j < MaxNumberOfDominoPerPlayer; j++)
                {
                    //search of the biggest domino in a player hand
                    temp = playerHand[j].SumOfGivenDomino();
                    if (temp > biggestDomino)
                    {
                        biggestDomino = playerHand[j].SumOfGivenDomino();
                        inGameIdPlayerWithBiggestDomino = ListOfPlayer[i].InGameId; //Possible error here because of non initialization of the list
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

    }
}