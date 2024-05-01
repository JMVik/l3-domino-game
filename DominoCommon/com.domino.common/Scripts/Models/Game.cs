using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    /// <summary>
    /// Represents a game.
    /// </summary>
    public class Game
    {


        public int indexBiggestDomino { get; set; }

        //TODO : change it when a domino is added to the gameboard
        private int pointTeteListe { get; set; }
        
        private bool tie { get; set; }
        private int pointQueueListe { get; set; }

        private bool isFirstMove { get; set; }


        /// <summary>
        /// The maximum number of players allowed in the game.
        /// </summary>
        private const int MaxNumberOfPlayers = 4;

        /// <summary>
        /// The maximum number of dominoes per player.
        /// </summary>
        public int MaxNumberOfDominoesPerPlayer { get; set; } = 7;

        /// <summary>
        /// The identifier used when no valid ID is present.
        /// </summary>
        private const int ImpossibleId = -1;

        /// <summary>
        /// Bool to identify whether the game is set to continue or stup test
        /// </summary>
        public bool isRunning { get; set; }

        /// <summary>
        /// The unique identifier for the game instance. 
        /// </summary>
        private static int gameGeneralId = 0;

        /// <summary>
        /// The total number of dominoes in all categories.
        /// </summary>
        private const int AllDominoesOfCategories = 7;

        /// <summary>
        /// The set of registered logins.
        /// </summary>
        public static HashSet<string> RegisteredLogins = new HashSet<string>();

        /// <summary>
        /// Gets or sets the unique identifier of the game.
        /// </summary>
        public int GameId { get; set; }

        /// <summary>
        /// Gets or sets the start time of the game.
        /// </summary>
        public DateTime StartTime { get; set; } = DateTime.Now;

        /// <summary>
        /// Gets or sets the end time of the game.
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// Gets or sets the mode of the game.
        /// </summary>
        public GameMode Mode { get; set; }

        /// <summary>
        /// Gets or sets the duration of the game.
        /// </summary>
        public TimeSpan GameDuration { get; set; }

        /// <summary>
        /// Gets or sets the list of players in the game.
        /// </summary>
        public List<Player> ListOfPlayer { get; set; } = new List<Player>();

        /// <summary>
        /// Gets or sets the identifier of the table associated with the game.
        /// </summary>
        public int TableId { get; set; }

        /// <summary>
        /// Gets or sets the game board.
        /// </summary>
        public GameBoard Gameboard { get; set; } = new GameBoard();

        /// <summary>
        /// Gets or sets the number of players in the game.
        /// </summary>
        public int NumberOfPlayers { get; set; }

        /// <summary>
        /// Gets or sets the current player's index.
        /// </summary>
        public int CurrentPlayer { get; set; }

        /// <summary>
        /// Gets or sets the in-game player ID.
        /// </summary>
        public int InGamePlayerId { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Game"/> class with the specified mode.
        /// </summary>
        /// <param name="mode">The mode of the game.</param>
        public Game(GameMode mode)
        {
            GameId = gameGeneralId++; // To be removed and replaced with database-generated ID.
            SetMode(mode); // Checks if the type of game is valid; might be unnecessary.
        }

        /// <summary>
        /// Calculates the total duration of the game.
        /// </summary>
        private void GameTotalDuration()
        {
            EndTime = DateTime.Now;
            GameDuration = EndTime - StartTime;
        }


        /// <summary>
        /// Initiates the start of the game by distributing dominoes to players. Verifies that there are at
        /// least 2 players.
        /// </summary>
        public void StartGame()
        {
            if (ListOfPlayer.Count < 2)
            {
                throw new InvalidNumberOfPlayerException("There must be at least 2 players!");
            }
            isRunning = true;
            DominoDistribution();
            // While a player has all 7 pieces, we shuffle and redistribute.
            while (PlayerHasAll7Pieces())
            {
                Gameboard.InitiateDominoStack();
                DominoDistribution();
            }
            CurrentPlayer = FirstPlayerToPlay();
        }

        /// <summary>
        /// Concludes the game by calculating its total duration and updating scores. Call when all but one player has an empty hand.
        /// </summary>
        public void EndGame()
        {
            isRunning = false;
            GameTotalDuration();
            Bet.UpdateScore(this);
            ListOfPlayer.Clear();
            Gameboard = null;
        }

        /// <summary>
        /// Sets the mode of the game.
        /// </summary>
        /// <param name="mode">The mode to set.</param>
        /// <exception cref="InvalidTypeGameException">Thrown when the specified game mode is invalid.</exception>
        private void SetMode(GameMode mode)
        {
            if (!(Enum.IsDefined(typeof(GameMode), mode)))
            {
                throw new InvalidTypeGameException("The selected game mode is unknown.");
            }
            Mode = mode;
        }

        /// <summary>
        /// Adds a player to the game.
        /// </summary>
        /// <param name="player">The player to add.</param>
        /// <exception cref="InvalidNumberOfPlayerException">Thrown when the maximum number of players is reached.</exception>
        public void AddPlayerToGame(Player player)
        {
            player.InGameId = InGamePlayerId;
            InGamePlayerId++; // remove and use the bdd
            if (NumberOfPlayers < MaxNumberOfPlayers)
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
            for (int i = 0; i < MaxNumberOfDominoesPerPlayer; i++)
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
        public List<int> LeftSideValidPlacement(Domino domino) // TODO : may be return a tuple with (true/false, id of the correct Side)
        {
            if (Gameboard.ListOfPlayedDomino.Count == 0)
            {
                throw new EmptyListOfPlayedDominoException("Empty list of played domino");
            }
            pointTeteListe = Gameboard.ListOfPlayedDomino[0].Side1;
            // The number inside the list represents the valid side of the domino for the left side of the list
            List<int> result = new List<int>();
            if (domino.Side2 == pointTeteListe)
            {
                result.Add(2);
            }
            if (domino.Side1 == pointTeteListe)
            {
                result.Add(1);
            }
            return result;
        }

        public List<int> RightSideValidPlacement(Domino domino) // TODO : may be return a tuple with (true/false, id of the correct Side)
        {
            int size = Gameboard.ListOfPlayedDomino.Count;
            pointQueueListe = Gameboard.ListOfPlayedDomino[size - 1].Side2;

            // The number inside the list represents the valid side of the domino for the right side of the list
            List<int> result = new List<int>();
            if (domino.Side2 == pointQueueListe)
            {
                result.Add(2);
            }
            if (domino.Side1 == pointQueueListe)
            {
                result.Add(1);
            }

            return result;
        }

        /// <summary>
        /// Checks if a domino is equal to other domino
        /// </summary>
        /// <param name="domino1">The domino to check.</param>
        /// /// <param name="domino2">The domino to check.</param>
        /// <returns>True if the dominoes are the same, false otherwise</returns>
        public static bool CompareDomino(Domino domino1, Domino domino2)
        {
            bool oneSide = domino1.Side1 == domino2.Side1 && domino1.Side2 == domino2.Side2;
            bool otherSide = domino1.Side2 == domino2.Side1 && domino1.Side1 == domino2.Side2;
            return oneSide || otherSide;
        }

        /// <summary>
        /// Plays the biggest valid piece. Priority is given to the left side
        /// </summary>
        public void ia()
        {
            // TODO: Test
            // We assume that the current player is an AI
            // First, we go through all his/her cards
            Player player_ai = ListOfPlayer[CurrentPlayer];
            List<int> playerIds = new List<int>();
            List<Domino> valid = new List<Domino>();
            foreach (Domino domino in player_ai.Hand.PlayerHand)
            {
                if ((LeftSideValidPlacement(domino).Count > 0) || (RightSideValidPlacement(domino).Count > 0))
                {
                    valid.Append(domino);
                }
            }
            // If the list is empty, we take pieces from the pioche
            if (valid.Count != 0)
            {
                // Sort the list by descending sums of the domino
                valid.OrderByDescending(domino => domino.SumOfGivenDomino()).ToList();
                // Play the first domino on this list
                if (LeftSideValidPlacement(valid[0]).Count != 0)
                {
                    // Play to the left
                    AddDominoToGameboardIHM(valid[0], PlacementSide.Left);
                }
                else if (RightSideValidPlacement(valid[0]).Count != 0)
                {
                    // Play to the right
                    AddDominoToGameboardIHM(valid[0], PlacementSide.Right);
                }

            }
            else
            {
                FullStackDraw();
            }
        }

        
        public void FirstDomino(Domino dominoPlayed)
        {
            isFirstMove = false;
            ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
            Gameboard.AddDominoToGameBoard(dominoPlayed, 0);
            SetCurrentPlayer();
        }
        

        //This function is use to check a move and if its legal to process it
        public void DominoPlayed(Domino dominoPlayed, PlacementSide position)
        {
            // What if the piece is valid for both left and right ? If the player
            // wants to add his/her piece on the right, he won't be able to...
            // Hence, we use position.
            int size = Gameboard.ListOfPlayedDomino.Count;
            // Min value of size is 1, the list of played dominoes is never empty!
            pointQueueListe = Gameboard.ListOfPlayedDomino[size - 1].Side2;
            pointTeteListe = Gameboard.ListOfPlayedDomino[0].Side1;


            if (LeftSideValidPlacement(dominoPlayed).Count != 0 && position == PlacementSide.Left)
            {
                //he wants to play left
                // Careful, if there is a valid left side placement and the function returns 1, then we have
                // to turn the domino in order to have it correctly placed. This happens because, if the list
                // of LeftSideValidPlacement(dominoPlayed) contains 1, then the valid side of the piece is the
                // one opposite to the beginning of the played dominoes
                if (LeftSideValidPlacement(dominoPlayed).Contains(1)) dominoPlayed.Flip();

                ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
                Gameboard.AddDominoToGameBoard(dominoPlayed, 0);
                SetCurrentPlayer();
                return;

            }
            if (RightSideValidPlacement(dominoPlayed).Count != 0 && position == PlacementSide.Right)
            {
                //he wants to play right
                // Careful, if there is a valid right side placement and the function returns 2, then we have
                // to turn the domino in order to have it correctly placed.
                if (RightSideValidPlacement(dominoPlayed).Contains(2)) dominoPlayed.Flip();

                ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
                Gameboard.ListOfPlayedDomino.Add(dominoPlayed);
                SetCurrentPlayer();
                //return;
            }
            else
            {
                throw new InvalidPieceException("Piece not valid");
            }
        }

        private int PlayerWithBiggestDouble()
        {
            int biggestDouble = 0;
            int inGameIdPlayerWithBiggestDouble = ImpossibleId;
            foreach (Player player in ListOfPlayer)
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    if (domino.Side1 == domino.Side2)
                    {
                        int temp = domino.SumOfGivenDomino();
                        if (temp > biggestDouble)
                        {
                            indexBiggestDomino = player.Hand.PlayerHand.IndexOf(domino);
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
            int inGameIdPlayerWithBiggestDomino = ImpossibleId;
            foreach (Player player in ListOfPlayer)
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    int temp = domino.SumOfGivenDomino();
                    if (temp > biggestDomino)
                    {
                        indexBiggestDomino = player.Hand.PlayerHand.IndexOf(domino);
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
            if (firstPlayerId != ImpossibleId)
            {
                return firstPlayerId;
            }
            return PlayerWithBiggestDifferentSide();
        }

        // Function that calculates whether a single player has all 7 pieces of a given number (argument)
        // If true, then a X Exception is thrown InvalidCardDistributionException
        public bool PlayerHasAll7Pieces()
        {
            // Parcourir toute la liste de joueurs
            foreach (Player player in ListOfPlayer)
            {
                List<int> dominoCount = new List<int>(new int[MaxNumberOfDominoesPerPlayer]); // TODO: variable name is bad 
                // We assume that hands, at this point, are already full of the 7 dominoes.

                // Iteration over the domino pieces of the hand of a given player
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    dominoCount[domino.Side1]++;
                    if (domino.Side1 != domino.Side2)
                    {
                        dominoCount[domino.Side2]++;
                    }
                    if (dominoCount.Contains(AllDominoesOfCategories))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        
        // Function that calculates the score of all players, stores them in an array that is subsequently sorted
        // in order to find the smallest value, which is the winner if the game is blocked.
        // Return: List of GameIDs based on their score, from small to big (the 0th players is the player with the lowest 
        // total points on their hand
        public List<int> PlayerWithLowestTotalPointInHand()
        {
            List<int> playerIds = new List<int>();

            // Perform ordering and selection
            var orderedPlayers = ListOfPlayer.OrderBy(player => player.Hand.PlayerHand.Sum(domino => domino.SumOfGivenDomino()));

            // Get the minimum points
            int minPoints = orderedPlayers.First().Hand.PlayerHand.Sum(domino => domino.SumOfGivenDomino());

            // Extract player IDs with minimum points
            foreach (Player player in orderedPlayers)
            {
                int playerPoints = player.Hand.PlayerHand.Sum(domino => domino.SumOfGivenDomino());
                if (playerPoints == minPoints)
                {
                    playerIds.Add(player.InGameId);
                }
                else
                {
                    break; // If we reach players with more points, we can stop since we have the minimum.
                }
            }
            
            // We only return the list with the minimum Ids, this will take into account ties
            int size = playerIds.Count;
            if (size > 1)
            {
                tie = true;
            }
            
            return playerIds;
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
            return ImpossibleId;
        }

        // Function that determines the winner, the argument is set to be the return of other 
        // function that determines whether the game is blocked or not
        // TODO: Modify for the possibility of ties
        //I think it can be a grat idea to call this function at each turn 
        //to check wether or not ther is a winner and to auto-check if the game is blocked
        // see SetCurrentPlayer for exemple
        public int FindWinner() //generate error but its normal well need to discuss
        {
            // What to do if there is a tie ? 
            // Change later once a way to determine whether the game is blocked or not
            if (!IsBlocked())
            {
                return PlayerWithEmptyHand();
            }
            
                
            // We turned this into a comment because, if they are the same, 
            // it is redudant to check it.
                
            return PlayerWithLowestTotalPointInHand()[0];
            
        }

        // Function that determines whether a Game is blocked or not.
        // For a game to be blocked, the stack needs to be empty and no player has to have a valid
        // piece corresponding to either the end or the start of the played dominoes on the Board.
        public bool IsBlocked()
        {
            bool isBlocked = true;

            // Get number of players
            foreach (Player player in ListOfPlayer)
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    // Iterate through all the elements of the player hand, if none are 
                    if (LeftSideValidPlacement(domino).Count != 0 || RightSideValidPlacement(domino).Count != 0) //TODO:  extract method ValidPlacment?
                    {
                        // As soon as there is a single player with a valid piece, the game is not blocked
                        isBlocked = false;
                    }
                }
            }
            // TODO: Tester fonction avec nouvelle structure
            return isBlocked;//&& Gameboard.StackIsEmpty(); // TODO put it back
            
        }

        public bool PlayerBlocked()
        {
            bool k = true;
            foreach (Domino domino in ListOfPlayer[CurrentPlayer].Hand.PlayerHand)
            {
                // TODO: Fix bug found while playing
                // Iterate through all the elements of the player hand, if none are 
                if (LeftSideValidPlacement(domino).Count != 0 || RightSideValidPlacement(domino).Count != 0) //TODO:  extract method ValidPlacment?
                {
                    k=false;
                }
            }
            return k;
        }
        private void EmptyStackDraw()
        {
            // if the game is not blocked then we skip the player because there is nothing to draw
            if (!IsBlocked())
            {
                SetCurrentPlayer();
            }
            /*else we need to stop the game because its blocked
            int winner = PlayerWithLowestTotalPointInHand();
            EndGame();
            return;*/
        }


        private void FullStackDraw()
        {
            //The stack is not empty
            Domino drawnPiece = Gameboard.DominoStack[Gameboard.DominoStack.Count - 1];

            //Remove the drawed domino from stack
            Gameboard.RemoveDominoInStackByIndex(Gameboard.DominoStack.Count - 1);

            // Verify if whether the piece is playable or not
            // If playable, we add it and then move on to the next player
            // If not playable, we move on to the next player
            
            /*if ((LeftSideValidPlacement(drawnPiece).Count == 1) && (RightSideValidPlacement(drawnPiece).Count == 1))
            {
                // If the piece is playable for both sides, we randomly determine which side goes
                // PSUEDOCODE
                int random = Random(0, 1);
                if (random == 0)
                {
                    // Play to the right
                }
                else if (random == 1)
                {
                    // play to the left
                }
                
            }*/
            if (LeftSideValidPlacement(drawnPiece).Count == 1)
            {
                // Valid Placement, we ask the player where he wanna play the domino
                DominoPlayed(drawnPiece,
                    PlacementSide.Left); //need to find a better way to set the position based on player choice
                SetCurrentPlayer();
                return;
            }

            if (RightSideValidPlacement(drawnPiece).Count == 1)
            {
                DominoPlayed(drawnPiece,
                    PlacementSide.Right); //need to find a better way to set the position based on player choice
                SetCurrentPlayer();
                //return;
            }
            else
            {
                //if the player can't play the domino he had it to his hand
                ListOfPlayer[CurrentPlayer].Hand.AddDominoToHand(drawnPiece);
                SetCurrentPlayer();
            }

        }

        private void FullStackDrawAlternative()
        {
            // Alternative version, here, the player takes pieces from the stack until he/she finds a playable piece
            //The stack is not empty
            Domino drawnPiece = Gameboard.DominoStack[Gameboard.DominoStack.Count - 1];
            
            if (LeftSideValidPlacement(drawnPiece).Count > 0)
            {
                // Valid Placement, we ask the player where he wanna play the domino
                DominoPlayed(drawnPiece,
                    PlacementSide.Left); //need to find a better way to set the position based on player choice
                SetCurrentPlayer();
                return;
            }

            if (RightSideValidPlacement(drawnPiece).Count > 0)
            {
                DominoPlayed(drawnPiece,
                    PlacementSide.Right); //need to find a better way to set the position based on player choice
                SetCurrentPlayer();
                return;
            }
            else
            {
                //if the player can't play the domino he had it to his hand
                ListOfPlayer[CurrentPlayer].Hand.AddDominoToHand(drawnPiece);
                // Recursive Call
                FullStackDrawAlternative();
            }
        }
        /// <summary>
        /// Function that takes n pieces off of the stack of dominoes until we find something playable
        /// Basic version: Take 1 single piece, if not playable, pass turn on to next player
        /// </summary>
        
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

        public void AddDominoToGameboardIHM(Domino dominoPlayed, PlacementSide side)
        {
            Gameboard.AddDominoToGameBoard(dominoPlayed, side);
            ListOfPlayer[CurrentPlayer].Hand.PlayerHand.Remove(dominoPlayed);
        }
    }

}
