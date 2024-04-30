using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace NewModels
{
    public class GameManager
    {
        private const int numberOfDominoPerGame = 7;
        private readonly int numberOfDominoPerPlayer = 2;
        private const int numberOfRow = 40;
        private const int numberOfCol = 40;
        public readonly List<Player> players;
        private readonly DominoStack stack;
        public readonly Grid grid;
        public DominoPlacer placer;
        public int CurrentPlayerIndex = 0;
        public int IdentifiantJoueurEnPartie = 0;
        private int ImpossibleId = -1;
        private bool tie = false;
        public Player CurrentPlayer => players[CurrentPlayerIndex];

        public GameManager(int numPlayers, int numberOfDominoPerPlayer)
        {
            stack = new DominoStack(numberOfDominoPerGame);
            grid = new Grid(numberOfRow, numberOfCol);
            placer = new DominoPlacer(grid);

            players = new List<Player>();
            for (int i = 0; i < numPlayers; i++)
            {
                players.Add(new Player(i,"Elias",IdentifiantJoueurEnPartie));
                IdentifiantJoueurEnPartie++;
            }

            this.numberOfDominoPerPlayer = numberOfDominoPerPlayer;
        }

        public void StartGame()
        {
            DistributeDominos();

            PlaceFirstDomino();
            //NextTurn();

            //bool gameRunning = true;

            /*while (gameRunning)
            {
                grid.DisplayGrid();

                //PlayTurn(CurrentPlayer);

                if (CheckWin(CurrentPlayer) || GameBlocked())
                {
                    List<NPlayer> classement = FindClassement();
                    // Temp: print in the console
                    Console.WriteLine($"Classement:");
                    for (int i = 0; i < classement.Count; i++)
                    {
                        Console.WriteLine($"{i + 1} : {classement[i].Id}");
                        Console.WriteLine($"Player's points: {classement[i].Hand.Sum(domino => domino.SumOfGivenDomino())}");
                    }
                    return;
                }

                // Temp: Add a way to quit the game
                Console.WriteLine("Type 'exit' to quit or press Enter to continue...");
                if (Console.ReadLine() == "exit")
                    gameRunning = false;

                NextTurn();
            }*/
        }

        private void DistributeDominos()
        {
            foreach (Player player in players)
                for (int i = 0; i < numberOfDominoPerPlayer; i++)
                {
                    Domino domino = stack.Draw();
                    if (domino != null)
                        player.AddDominoToHand(domino);
                }
        }

        public void PlaceFirstDomino()
        {
            int playerId, dominoIndex;
            (playerId, dominoIndex) = PlayerWithBiggestDomino(true);
            CurrentPlayerIndex = playerId;
            if (playerId != -1 && dominoIndex != -1) // placer un double
                placer.PlaceFirstDomino(CurrentPlayer, new Move(CurrentPlayer.Hand[dominoIndex], numberOfRow / 2, numberOfCol / 2, Orientation.PerpendicularVerticalFromLeft));
            else // placer un non-double
            {
                (playerId, dominoIndex) = PlayerWithBiggestDomino(false);
                CurrentPlayerIndex = playerId;
                if (playerId != -1 && dominoIndex != -1)
                    placer.PlaceFirstDomino(CurrentPlayer, new Move(CurrentPlayer.Hand[dominoIndex], numberOfRow / 2, numberOfCol / 2, Orientation.HorizontalLeft));
            }


            //indexOfBiggestDomino = 99;
            //i--;
        }

        private (int playerDoubleId, int dominoDoubleIndex) PlayerWithBiggestDomino(bool focusOnDouble)
        {
            int playerIdWithBiggestDouble = -1;
            int biggestDoubleIndex = -1;
            int biggestDouble = 0;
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

        /*public void PlayTurn(Player player)
        {
            // Temp: all possible moves are shown, we want only to know domino that we can play in reality
            ShowPossibleMoves(player);
            // Temp: print in the console
            Console.WriteLine("Select a domino by index or draw by typing 10:");
            for (int i = 0; i < player.Hand.Count; i++)
            {
                Console.WriteLine($"{i}: {player.Hand[i].Side1}|{player.Hand[i].Side2}");
            }

            // Temp: draw a domino is by writing 10
            int index = int.Parse(Console.ReadLine());
            if (index == 10 && !stack.IsEmpty())
            {
                player.AddDominoToHand(stack.Draw());
                return;
            }

            Domino selectedDomino = player.Hand[index];

            List<Move> possiblePositions = placer.GetDominoPossibleMoves(selectedDomino,1);
            // Temp: print in the console
            Console.WriteLine("Select a position to place your domino:");
            for (int i = 0; i < possiblePositions.Count; i++)
            {
                Console.WriteLine($"{i}: Place at ({possiblePositions[i].Row}, {possiblePositions[i].Col}) {possiblePositions[i].Orientation}");
            }

            int positionIndex = int.Parse(Console.ReadLine());
            Move chosenPosition = possiblePositions[positionIndex];
            placer.PlaceDomino(CurrentPlayer, new Move(selectedDomino, chosenPosition.Row, chosenPosition.Col, chosenPosition.Orientation));
        }*/

        /*public void ShowPossibleMoves(Player player)
        {
            //deviens inutile car on va afficher directement les fleches
            List<Move> moves = placer.GetPlayerPossibleMoves(player);
            if (moves.Count == 0)
            {// Temp: print in the console
                Debug.Log("No available moves.");
                NextTurn();
                return;
            }
            // Temp: print in the console
            Debug.Log("Available moves:");
            foreach (var move in moves)
            {
                Debug.Log(move);
            }
        }*/

        /*private bool GameBlocked()
        {
            bool gameBlocked = true;
            foreach (var player in players)
                if (placer.GetPlayerPossibleMoves(player).Count != 0)
                {
                    gameBlocked = false;
                    break;
                }
            return gameBlocked;
        }*/


        public List<int> PlayerWithLowestTotalPointInHand()
        {
            List<int> playerIds = new List<int>();

            // Perform ordering and selection
            var orderedPlayers = players.OrderBy(player => player.Hand.Sum(domino => domino.SumOfGivenDomino()));

            // Get the minimum points
            int minPoints = orderedPlayers.First().Hand.Sum(domino => domino.SumOfGivenDomino());

            // Extract player IDs with minimum points
            foreach (Player player in orderedPlayers)
            {
                int playerPoints = player.Hand.Sum(domino => domino.SumOfGivenDomino());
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

        public bool StackIsEmpty()
        {
            return stack.dominos.Count == 0;
        }

        public bool IsBlocked()
        {
            bool isBlocked = true;

            // Get number of players
            foreach (Player player in players)
            {
                foreach (Domino domino in player.Hand)
                {
                    // Iterate through all the elements of the player hand, if none are 
                    if (placer.GetDominoPossibleMoves(domino).Count != 0) //TODO:  extract method ValidPlacment?
                    {
                        // As soon as there is a single player with a valid piece, the game is not blocked
                        isBlocked = false;
                    }
                }
            }
            // TODO: Tester fonction avec nouvelle structure
            return isBlocked;//&& Gameboard.StackIsEmpty(); // TODO put it back

        }


        public bool CheckWin()
        {
            if (!IsBlocked())
            {
                return PlayerWithEmptyHand()!=-1;
            }
            return PlayerWithLowestTotalPointInHand()[0]!=-1;
        }

        public List<Player> FindClassement()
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

        public void NextTurn()
        {
            CurrentPlayerIndex = (CurrentPlayerIndex + 1) % players.Count;
            if (CheckWin() == false)
            {
                PlayerBlocked(); //on verifie si le joueur n'est pas bloque
            }
            else
            {
                //checkwin fais buger le projet
                UnityEngine.Debug.Log("Fin");
            }
        }

        public bool PlayerBlocked()
        {
            bool bloque = true;
            // TODO: Tester la fonction
            foreach (Domino domino in CurrentPlayer.Hand)
            {
                // TODO: Fix bug found while playing
                // Iterate through all the elements of the player hand, if none are 
                List<List<Move>> possibleMove = placer.GetDominoPossibleMoves(domino);
                for(int i=0; i< possibleMove.Count;i++)
                {
                    if (possibleMove[i].Count != 0) //TODO:  extract method ValidPlacment?
                    {
                        UnityEngine.Debug.Log("pas bloque");
                        bloque = false;
                    }
                }
            }
            if (bloque)
            {
                UnityEngine.Debug.Log("bloque");
                NextTurn();
            }
            return bloque;
        }
    }

    
}
