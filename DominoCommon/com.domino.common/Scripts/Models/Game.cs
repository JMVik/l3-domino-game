using System;
using System.Collections.Generic;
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
        /// <summary>
        /// The maximum number of players allowed in the game.
        /// </summary>
        private const int MaxNumberOfPlayers = 4;

        /// <summary>
        /// The maximum number of dominoes per player.
        /// </summary>
        public int MaxNumberOfDominoesPerPlayer {get;set;}=7;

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
            InGamePlayerId++; // To be removed and replaced with database-generated ID.
            if (NumberOfPlayers < MaxNumberOfPlayers)
            {
                ListOfPlayer.Add(player);
                NumberOfPlayers++;
            }
            else
            {
                throw new InvalidNumberOfPlayerException("The maximum number of players has been reached.");
            }
        }

        /// <summary>
        /// Distributes dominoes to players at the start of the game.
        /// </summary>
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

        /// <summary>
        /// Sets the current player in the game.
        /// </summary>
        /// <remarks>
        /// This method increments the current player and ensures that the number stays within the bounds of available players.
        /// </remarks>
        public void SetCurrentPlayer()
        {
            // Increment the current player and ensure the number stays within the bounds of available players.
            CurrentPlayer = (CurrentPlayer + 1) % NumberOfPlayers;
        }

        /// <summary>
        /// Gets the current player index.
        /// </summary>
        /// <returns>The index of the current player.</returns>
        public int GetCurrentPlayer()
        {
            return CurrentPlayer;
        }

        // TODO: Correct this method
        /// <summary>
        /// Checks if a domino can be placed on the left side of the played domino.
        /// </summary>
        /// <param name="domino">The domino to check.</param>
        /// <returns>True if the placement is valid, otherwise false.</returns>
        public bool LeftSideValidPlacement(Domino domino) // TODO : may be return a tuple with (true/false, id of the correct Side)
        {
            int leftExtremity = 0;
            bool Empty = Gameboard.ListOfPlayedDominoIsEmpty();
            if (Empty) return true;
            if (!Empty)
            {
                bool flipCondition = (domino.Side1 == Gameboard.ListOfPlayedDomino[leftExtremity].Side1);
                if(flipCondition) domino.Flip();
            }
            return (domino.Side2 == Gameboard.ListOfPlayedDomino[leftExtremity].Side1); 
        }

        /// <summary>
        /// Checks if a domino can be placed on the right side of the played domino.
        /// </summary>
        /// <param name="domino">The domino to check.</param>
        /// <returns>True if the placement is valid, otherwise false.</returns>
        public bool RightSideValidPlacement(Domino domino) // TODO : may be return a tuple with (true/false, id of the correct Side)
        {
            int rightExtremity = Gameboard.ListOfPlayedDomino.Count - 1;
            bool Empty = Gameboard.ListOfPlayedDominoIsEmpty();
            if (Empty) return true;
            if (!Empty)
            {
                bool flipCondition = (domino.Side2 == Gameboard.ListOfPlayedDomino[rightExtremity].Side2);
                if(flipCondition) domino.Flip();
            }
            
            return  (domino.Side1 == Gameboard.ListOfPlayedDomino[rightExtremity].Side2);
        }

        /// <summary>
        /// Checks if a domino is equal to other domino
        /// </summary>
        /// <param name="domino1">The domino to check.</param>
        /// /// <param name="domino2">The domino to check.</param>
        /// <returns>True if the dominoes are the same, false otherwise</returns>
        public static bool CompareDomino(Domino domino1, Domino domino2)
        {
            bool OneSide = domino1.Side1 == domino2.Side1 && domino1.Side2 == domino2.Side2;
            bool OtherSide = domino1.Side2 == domino2.Side1 && domino1.Side1 == domino2.Side2;
            return OneSide || OtherSide;
        }

        /// <summary>
        /// Processes a played domino and updates the game state accordingly.
        /// </summary>
        /// <param name="dominoPlayed">The domino that was played.</param>
        /// <param name="position">The position on the game board where the domino was played.</param>
        public void DominoPlayed(Domino dominoPlayed, PlacementSide position)
        {
            // If the domino is not on the players hand, Exception
            
            bool valid = false;

            foreach (Domino domino in ListOfPlayer[CurrentPlayer].Hand.PlayerHand)
            {
                // If true, there is at least one domino in the hand that corresponds to the 
                // domino that the player wants to play
                
                if (CompareDomino(domino, dominoPlayed)) valid = true;

            }

            if (!valid)
            {
                throw new InvalidPieceException("Piece not available in hand");
            }
            
            if (position == PlacementSide.Right && RightSideValidPlacement(dominoPlayed))
            {
                ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
                Gameboard.AddDominoToGameBoard(dominoPlayed, position);
                SetCurrentPlayer(); // Switch to the next player after each move
            }

            else if (position == PlacementSide.Left && LeftSideValidPlacement(dominoPlayed))
            {
                ListOfPlayer[CurrentPlayer].Hand.RemoveDominoFromHand(dominoPlayed);
                Gameboard.AddDominoToGameBoard(dominoPlayed, position);
                SetCurrentPlayer(); // Switch to the next player after each move
            }
            else
            {
                // Exception
                throw new InvalidPieceException("Piece not valid");
            }
        }

        /// <summary>
        /// Determines the player with the highest double domino.
        /// </summary>
        /// <returns>The in-game ID of the player with the highest double domino.</returns>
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
                            indexBiggestDomino=player.Hand.PlayerHand.IndexOf(domino);
                            biggestDouble = temp;
                            inGameIdPlayerWithBiggestDouble = player.InGameId;
                        }
                    }
                }
            }
            return inGameIdPlayerWithBiggestDouble;
        }

        /// <summary>
        /// Determines the player with the highest sum of the domino's sides.
        /// </summary>
        /// <returns>The in-game ID of the player with the highest sum of domino sides.</returns>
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

        /// <summary>
        /// Determines the first player to play based on the dominoes they hold.
        /// </summary>
        /// <returns>The in-game ID of the first player to play.</returns>
        public int FirstPlayerToPlay()
        {
            int firstPlayerId = PlayerWithBiggestDouble();
            if (firstPlayerId != ImpossibleId)
            {
                return firstPlayerId;
            }
            return PlayerWithBiggestDifferentSide();
        }

        /// <summary>
        /// Checks if any player has all 7 domino pieces.
        /// </summary>
        /// <returns>True if a player has all 7 pieces, otherwise false.</returns>
        public bool PlayerHasAll7Pieces() // TODO: bool instead of throwing an exception
        {
            foreach (Player player in ListOfPlayer)
            {
                List<int> dominoCount = new List<int>(new int[MaxNumberOfDominoesPerPlayer]);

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


        /// <summary>
        /// Calculates the player with the lowest total points in hand.
        /// </summary>
        /// <returns>The InGameId of the player with the lowest total points, adapt for ties.</returns>
        /*public int PlayerWithLowestTotalPointInHand() //TODO: Rename this method, adapt for ties
        {
            int idPlayerLowestScore = ImpossibleId;
            int minScore = int.MaxValue;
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
        }*/

        public List<int> PlayerWithLowestTotalPointInHand()
        {
            List<int> idPlayersLowestScore = new List<int>();
            int minScore = int.MaxValue;

            foreach (Player player in ListOfPlayer)
            {
                int totalPointPlayer = player.Hand.PlayerHand.Sum(d => d.SumOfGivenDomino());
                if (totalPointPlayer < minScore)
                {
                    // If a new minimum score is found, clear the list and update the minimum score
                    idPlayersLowestScore.Clear();
                    minScore = totalPointPlayer;
                }
                
                // If the current player has the minimum score, add their name to the list
                if (totalPointPlayer == minScore)
                {
                    idPlayersLowestScore.Add(player.InGameId);
                }
            }

            return idPlayersLowestScore;
        }

        /// <summary>
        /// Finds the player with an empty hand.
        /// </summary>
        /// <returns>The InGameId of the player with an empty hand.</returns>
        private int PlayerWithEmptyHand()
        {
            foreach (Player player in ListOfPlayer)
            {
                if (player.Hand.EmptyHand())
                {
                    return player.InGameId;
                }
            }
            return ImpossibleId;
        }

        /// <summary>
        /// Determines the winner of the game.
        /// </summary>
        /// <returns>The InGameId of the winner.</returns>
        public int FindWinner()
        {
            if (!IsBlocked())
            {
                return PlayerWithEmptyHand();
            }
            return PlayerWithLowestTotalPointInHand()[0];

        }

        /// <summary>
        /// Checks if the game is blocked.
        /// </summary>
        /// <returns>True if the game is blocked, otherwise false.</returns>
        public bool IsBlocked()
        {
            if (Gameboard.ListOfPlayedDominoIsEmpty()) return false;
            
            bool isBlocked = true;

            foreach (Player player in ListOfPlayer)
            {
                foreach (Domino domino in player.Hand.PlayerHand)
                {
                    if (LeftSideValidPlacement(domino) || RightSideValidPlacement(domino))
                    {
                        isBlocked = false;
                    }
                }
            }
            return isBlocked && Gameboard.StackIsEmpty();
        }

        /// <summary>
        /// Initiates a draw when the stack is empty.
        /// </summary>
        private void EmptyStackDraw()
        {
            if (!IsBlocked())
            {
                SetCurrentPlayer();
                return;
            }
            else
            {
                // We need to stop the game because it's blocked
                int winner = PlayerWithLowestTotalPointInHand()[0];
                // EndGame();
                // Trouver le moyen de completement arreter la partie
                //return;
            }
        }

        /// <summary>
        /// Draws a piece from the stack.
        /// </summary>
        private void FullStackDraw()
        {
            // The stack is not empty
            Domino drawedPiece = Gameboard.DominoStack[Gameboard.DominoStack.Count - 1];

            // Remove the drawn domino from the stack
            Gameboard.RemoveDominoInStackByIndex(Gameboard.DominoStack.Count - 1);
            
            // Verify if the piece is playable
            if (LeftSideValidPlacement(drawedPiece))
            {
                // Valid left placement, ask the player where they want to play the domino
                PlacementSide position = PlacementSide.Left;
                DominoPlayed(drawedPiece, position);
            }

            
            if (RightSideValidPlacement(drawedPiece))
            {
                // Valid right placement, ask the player where they want to play the domino
                PlacementSide position = PlacementSide.Right;
                DominoPlayed(drawedPiece, position);
            }
            else
            {
                // If the player can't play the domino, add it to their hand
                ListOfPlayer[CurrentPlayer].Hand.AddDominoToHand(drawedPiece);
                SetCurrentPlayer(); // Move to the next player
            }
        }

        /// <summary>
        /// Draws a piece from the stack.
        /// </summary>
        public void Draw()
        {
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
