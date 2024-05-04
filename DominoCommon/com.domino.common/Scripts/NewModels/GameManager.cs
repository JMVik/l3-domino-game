using System.Collections.Generic;
using System.Linq;

namespace NewModels
{
    public delegate void EndGameEvent();
    public class GameManager
    {

        public event EndGameEvent CheckEndGameMethodEvent;
        private const int numberOfDominoPerGame = 7;
        private readonly int numberOfDominoPerPlayer = 2;
        private const int numberOfRow = 40;
        private const int numberOfCol = 40;
        public readonly List<Player> players;
        private readonly DominoStack stack;
        public readonly Grid grid;
        public DominoPlacer placer;
        public int CurrentPlayerIndex = 0;
        public int InGamePlayerId = 0;
        private int ImpossibleId = -1;
        private int ImpossibleIndex = -1;
        private bool tie = false; //TODO : implement this
        public bool gameIsFinish = false;
        private int emptyStack = 0;
        private int noMovePossible = 0;
        public Player CurrentPlayer => players[CurrentPlayerIndex];

        public GameManager(int numPlayers, int numberOfDominoPerPlayer)
        {
            stack = new DominoStack(numberOfDominoPerGame);
            grid = new Grid(numberOfRow, numberOfCol);
            placer = new DominoPlacer(grid);

            //add players to the game
            players = new List<Player>();
            for (int i = 0; i < numPlayers; i++)
            {
                // TODO : add this to the button join
                players.Add(new Player(i, "Elias" + i, InGamePlayerId));
                InGamePlayerId++;
            }

            this.numberOfDominoPerPlayer = numberOfDominoPerPlayer;
        }

        public void StartGame()
        {
            DistributeDominos();
            PlaceFirstDomino();
        }

        private void DistributeDominos()
        {
            foreach (Player player in players)
            {
                for (int i = 0; i < numberOfDominoPerPlayer; i++)
                {
                    Domino domino = stack.Draw();
                    if (domino != null)
                        player.AddDominoToHand(domino);
                }
            }
        }

        public void PlaceFirstDomino()
        {
            int playerId, dominoIndex;
            (playerId, dominoIndex) = PlayerWithBiggestDomino(true);
            CurrentPlayerIndex = playerId;
            if (playerId != ImpossibleId && dominoIndex != ImpossibleIndex) // placer un double
                placer.PlaceFirstDomino(CurrentPlayer, new Move(CurrentPlayer.Hand[dominoIndex], numberOfRow / 2, numberOfCol / 2, Orientation.PerpendicularVerticalFromLeft));
            else // placer un non-double
            {
                (playerId, dominoIndex) = PlayerWithBiggestDomino(false);
                CurrentPlayerIndex = playerId;
                if (playerId != ImpossibleId && dominoIndex != ImpossibleIndex)
                    placer.PlaceFirstDomino(CurrentPlayer, new Move(CurrentPlayer.Hand[dominoIndex], numberOfRow / 2, numberOfCol / 2, Orientation.HorizontalLeft));
            }
        }

        private (int playerDoubleId, int dominoDoubleIndex) PlayerWithBiggestDomino(bool focusOnDouble)
        {
            int playerIdWithBiggestDouble = ImpossibleId;
            int biggestDoubleIndex = ImpossibleIndex;
            int biggestDouble = int.MinValue;
            foreach (Player player in players)
                foreach (Domino domino in player.Hand)
                    if (!focusOnDouble || domino.Side1 == domino.Side2)
                    {
                        int temp = domino.SumOfGivenDomino();
                        if (temp > biggestDouble)
                        {
                            biggestDoubleIndex = player.Hand.IndexOf(domino);
                            biggestDouble = temp;
                            playerIdWithBiggestDouble = player.Id;
                        }
                    }
            return (playerIdWithBiggestDouble, biggestDoubleIndex);
        }

        public int PlayerWithLowestTotalPointInHand() //TODO: Rename this method
        {
            int idPlayerLowestScore = ImpossibleId;
            int minScore = int.MaxValue;
            int totalPointPlayer;
            foreach (Player player in players)
            {
                totalPointPlayer = player.Hand.Sum(d => d.SumOfGivenDomino());

                if (totalPointPlayer < minScore)
                {
                    minScore = totalPointPlayer;
                    idPlayerLowestScore = player.InGameId;
                }
            }
            return idPlayerLowestScore;
        }


        //EndGame detection
        private int PlayerWithEmptyHand()
        {
            foreach (Player player in players)
            {
                if (player.EmptyHand())
                {
                    return player.InGameId;
                }
            }
            //No player has an empty hand
            return ImpossibleId;
        }

        public bool StackIsEmpty() //refactored
        {
            return stack.dominos.Count == emptyStack;
        }

        public bool IsBlocked()// almost refactored may be call PlayerBlocked
        {
            int isBlocked = 0;
            foreach (Player player in players)
            {
                if (PlayerBlocked(player))
                {
                    isBlocked++;
                }
            }
            //if everyone is blocked, the game is blocked
            return isBlocked == players.Count;//&& Gameboard.StackIsEmpty(); // TODO put it back

        }


        public int CheckWin() //refactored
        {
            if (!IsBlocked())
            {
                return PlayerWithEmptyHand();
            }
            else
            {
                return PlayerWithLowestTotalPointInHand();
            }
        }

        public List<Player> FindClassement()//refactored
        {
            List<Player> classement = new List<Player>();

            // Perform ordering and selection
            var orderedPlayers = players.OrderBy(player => player.Hand.Sum(domino => domino.SumOfGivenDomino()));

            // Extract player IDs with minimum points
            foreach (Player player in orderedPlayers)
                classement.Add(player);
            // TODO: we don't check if two players has a tie
            return classement;
        }

        public void NextTurn()//refactored
        {
            CurrentPlayerIndex = (CurrentPlayerIndex + 1) % players.Count;
            if (CheckWin() != ImpossibleId) // if different from ImpossibleId then there is a winner and the game is finish
            {
                gameIsFinish = true;
                //invoke of the event to display the ranking screen at the end of a game
                CheckEndGameMethodEvent.Invoke();
            }
            else
            {
                if (PlayerBlocked(CurrentPlayer)) //If the game is not blocked we check if the current player is. If he is we go next turn
                {
                    gameIsFinish = false;
                    NextTurn();
                }

            }
        }

        //if the call is from IsBlocked we dont change the currentPlayer
        public bool PlayerBlocked(Player player) //refactored
        {
            foreach (Domino domino in player.Hand)
            {
                // TODO: Fix bug found while playing ???? 
                //List of all possible move for a player (Up, down, right , left)
                List<List<Move>> possibleMove = placer.GetDominoPossibleMoves(domino);
                for (int i = 0; i < possibleMove.Count; i++)
                {
                    //if a sublist contain something it means that there is an available move, the player is not blocked
                    if (possibleMove[i].Count != noMovePossible)  //extract in a method
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }


}
