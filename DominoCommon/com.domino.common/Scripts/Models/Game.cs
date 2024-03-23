using System;
using System.Collections.Generic;
using System.Linq;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    public class Game
    {
        private const int MaxNumberOfPlayer = 4;
        private const int MaxNumberOfDominoPerPlayer = 7;
        private const int impossibleId = -1;
        private static int gameGeneralId = 0;
        private const int allDominoOfCategories = 7;
        public static HashSet<string> RegisteredLogins = new HashSet<string>();

        public int GameId { get; set; }
        public DateTime StartTime { get; set; } = DateTime.Now;
        public DateTime EndTime { get; set; }
        public GameMode Mode { get; set; }
        public TimeSpan GameDuration { get; set; }
        public List<Player> ListOfPlayer { get; set; } = new List<Player>();
        public int TableId { get; set; }
        public GameBoard Gameboard { get; set; } = new GameBoard();
        public int NumberOfPlayers { get; set; }
        public int CurrentPlayer { get; set; }
        public int InGamePlayerId { get; set; }

        public Game(GameMode mode)
        {
            GameId = gameGeneralId++; //a retirer et mettre dans bdd
            SetMode(mode); // check if the type of game is valid might be useless
        }

        private void GameTotalDuration()
        {
            EndTime = DateTime.Now;
            GameDuration = EndTime - StartTime;
        }

        public void StartGame()
        {
            DominoDistribution();
            //while a player has all 7 pieces we shuffle and redistribute
            while (PlayerHasAll7Pieces())
            {
                Gameboard.InitiateDominoStack();
                DominoDistribution();
            }
            CurrentPlayer = FirstPlayerToPlay();
        }

        public void EndGame() // TODO: ref ?
        {
            GameTotalDuration();
            Bet.UpdateScore(this);
        }

        private void SetMode(GameMode mode)
        {
            if (!(Enum.IsDefined(typeof(GameMode), mode)))
            {
                throw new InvalidTypeGameException("The type of the selected game is unknown");
            }
            Mode = mode;
        }

        public void AddPlayerToGame(Player player)
        {
            player.InGameId = InGamePlayerId;
            InGamePlayerId++; // remove and use the bdd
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

        public void DominoDistribution()
        {
            for (int i = 0; i < MaxNumberOfDominoPerPlayer; i++)
            {
                foreach (Player player in ListOfPlayer)
                {
                    player.Hand.AddDominoToHand(Gameboard.DominoStack[0]);
                    Gameboard.RemoveDominoInStackByIndex(0);
                }
            }
        }

        public void SetCurrentPlayer()
        {
            CurrentPlayer = (CurrentPlayer + 1) % NumberOfPlayers;
        }

        public int GetCurrentPlayer()
        {
            return CurrentPlayer;
        }

        //TODO correct this
        public bool LeftSideValidPlacement(Domino domino) // TODO : may be return a tuple with (true/false, id of the correct Side)
        {
            int leftExtremity = 0;
            return Gameboard.ListOfPlayedDominoIsEmpty() ||
                   (domino.Side2 == Gameboard.ListOfPlayedDomino[leftExtremity].Side1) ||
                   (domino.Side1 == Gameboard.ListOfPlayedDomino[leftExtremity].Side1);
        }

        public bool RightSideValidPlacement(Domino domino) // TODO : may be return a tuple with (true/false, id of the correct Side)
        {
            int rightExtremity = Gameboard.ListOfPlayedDomino.Count - 1;
            return Gameboard.ListOfPlayedDominoIsEmpty() ||
                   (domino.Side2 == Gameboard.ListOfPlayedDomino[rightExtremity].Side1) ||
                   (domino.Side1 == Gameboard.ListOfPlayedDomino[rightExtremity].Side1); 
        }


        //This function is use to check a move and if its legal to process it
        public void DominoPlayed(Domino dominoPlayed, int position)
        {
            if (LeftSideValidPlacement(dominoPlayed)||RightSideValidPlacement(dominoPlayed))
            {
                ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
                Gameboard.AddDominoToGameBoard(dominoPlayed, position);// TODO : the player need to be able to choose left or right by himself
            }
            else
            {
                return;
            }
        }

        private int PlayerWithBiggestDouble()
        {
            int biggestDouble = 0;
            int inGameIdPlayerWithBiggestDouble = impossibleId;
            foreach (Player player in ListOfPlayer) 
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    if (domino.Side1 == domino.Side2)
                    {
                        int temp = domino.SumOfGivenDomino();
                        if (temp > biggestDouble)
                        {
                            biggestDouble = temp;
                            inGameIdPlayerWithBiggestDouble = player.InGameId;
                        }
                    }
                }
            }
            return inGameIdPlayerWithBiggestDouble;
        }

        private int PlayerWithBiggestDifferentSide()
        {
            int biggestDomino = 0;
            int inGameIdPlayerWithBiggestDomino = impossibleId;
            foreach (Player player in ListOfPlayer)
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    int temp = domino.SumOfGivenDomino();
                    if (temp > biggestDomino)
                    {
                        biggestDomino = domino.SumOfGivenDomino();
                        inGameIdPlayerWithBiggestDomino = player.InGameId;
                    }
                }
            }
            return inGameIdPlayerWithBiggestDomino;
        }

        public int FirstPlayerToPlay()
        {
            int firstPlayerId = PlayerWithBiggestDouble();
            if (firstPlayerId != impossibleId)
            {
                return firstPlayerId;
            }
            return PlayerWithBiggestDifferentSide();
        }

        // Function that calculates whether a single player has all 7 pieces of a given number (argument)
        // If true, then a X Exception is thrown InvalidCardDistributionException
        public bool PlayerHasAll7Pieces() // TODO: bool et pas d'exception
        {
            // Parcourir toute la liste de joueurs
            foreach (Player player in ListOfPlayer)
            {
                List<int> dominoCount = new List<int>(new int[MaxNumberOfDominoPerPlayer]); // TODO: variable name is bad 
                // We assume that hands, at this point, are already full of the 7 dominoes.

                // Iteration over the domino pieces of the hand of a given player
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    dominoCount[domino.Side1]++; 
                    if (domino.Side1 != domino.Side2)
                    {
                        dominoCount[domino.Side2]++;
                    }
                    if (dominoCount.Contains(allDominoOfCategories))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        // Function that calculates the score of all players, stores them in an array that is subsequently sorted
        // in order to find the smallest value, which is the winner if the game is blocked.
        // Return: The InGameId of the Player with the lowest points
        public int PlayerWithLowestTotalPointInHand() //TODO: Changer le nom
        {
            // Ajouter Exception
            int idPlayerLowestScore = impossibleId;
            int minScore = int.MaxValue; // search for a min value
            int totalPointPlayer;
            foreach (Player player in ListOfPlayer)
            {
                totalPointPlayer = player.Hand.PlayerHand.Sum(d => d.SumOfGivenDomino());

                if (totalPointPlayer < minScore)
                {
                    minScore = totalPointPlayer;
                    idPlayerLowestScore = player.InGameId;
                }
            }
            return idPlayerLowestScore;
        }

        private int PlayerWithEmptyHand()
        {
            foreach (Player player in ListOfPlayer)
            {
                if (player.Hand.EmptyHand())
                {
                    return player.InGameId;
                }
            }
            //No player has an empty hand
            return impossibleId;
        }

        // Function that determines the winner, the argument is set to be the return of other 
        // function that determines whether the game is blocked or not
        // TODO: Modify for the possibility of ties
        //I think it can be a grat idea to call this function at each turn 
        //to check wether or not ther is a winner and to auto-check if the game is blocked
        // see SetCurrentPlayer for exemple
        public int FindWinner() //generate error but its normal well need to discuss
        {
            // Change later once a way to determine whether the game is blocked or not
            if (!IsBlocked())
            {
                return PlayerWithEmptyHand();
            }
            else
            {
                return PlayerWithLowestTotalPointInHand();
            }
        }

        // Function that determines whether a Game is blocked or not.
        // For a game to be blocked, the stack needs to be empty and no player has to have a valid
        // piece corresponding to either the end or the start of the played dominoes on the Board.
        public bool IsBlocked()
        {            
            bool isBlocked = true;

            // Get number of players
            foreach (Player player in ListOfPlayer) //TODO:  foreach
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    // Iterate through all the elements of the player hand, if none are 
                    if (LeftSideValidPlacement(domino)||RightSideValidPlacement(domino)) //TODO:  extract method ValidPlacment?
                    {
                        isBlocked = false;
                    }
                }
            }
            return isBlocked&& Gameboard.StackIsEmpty();
        }
        
        private void EmptyStackDraw()
        {
            // if the game is not blocked then we skip the player because there is nothing to draw
            if (!IsBlocked())
            {
                SetCurrentPlayer();
                return;
            }
            //else we need to stop the game because its blocked
            //int winner = PlayerWithLowestTotalPointInHand();
            //EndGame();
            return;
        }


        private void FullStackDraw()
        {
            //The stack is not empty
            Domino drawedPiece = Gameboard.DominoStack[Gameboard.DominoStack.Count - 1];

            //Remove the drawed domino from stack
            Gameboard.RemoveDominoInStackByIndex(Gameboard.DominoStack.Count - 1);

            // Verify if whether the piece is playable or not
            // If playable, we add it and then move on to the next player
            // If not playable, we move on to the next player
            if (LeftSideValidPlacement(drawedPiece)|| RightSideValidPlacement(drawedPiece))
            {
                // Valid Placement, we ask the player where he wanna play the domino
                int position = 0;
                DominoPlayed(drawedPiece, position); //need to find a better way to set the position based on player choice
            }
            else
            {
                //if the player can't play the domino he had it to his hand
                ListOfPlayer[CurrentPlayer].Hand.AddDominoToHand(drawedPiece);
                SetCurrentPlayer();
            }

        }

        // Function that takes n pieces off of the stack of dominoes until we find something playable
        // Basic version: Take 1 single piece, if not playable, pass turn on to next player
        public void Draw()
        {
            // The stack is empty
            if (Gameboard.StackIsEmpty())
            {
               EmptyStackDraw();
            }
            else
            {
                FullStackDraw();
            }
        }


    }
}