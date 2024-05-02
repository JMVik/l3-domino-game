using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using UnityEngine;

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
        public int IdentifiantJoueurEnPartie = 0;
        private int ImpossibleId = -1;
        private bool tie = false;
        public bool gameIsFinish=false;
        public Player CurrentPlayer => players[CurrentPlayerIndex];

        public GameManager(int numPlayers, int numberOfDominoPerPlayer)
        {
            stack = new DominoStack(numberOfDominoPerGame);
            grid = new Grid(numberOfRow, numberOfCol);
            placer = new DominoPlacer(grid);

            players = new List<Player>();
            for (int i = 0; i < numPlayers; i++)
            {
                ////////// iciiiiiiiiiiiiiiiiiiii   ajout de joueur
                players.Add(new Player(i,"Elias"+i,IdentifiantJoueurEnPartie));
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
            return stack.dominos.Count == 0;
        }

        public bool IsBlocked()// almost refactored
        {
            foreach (Player player in players)
            {
                foreach (Domino domino in player.Hand)
                {
                    //List of all possible move for a player (Up, down, right , left)
                    List<List<Move>> possibleMoves = placer.GetDominoPossibleMoves(domino);
                    for(int i=0; i<possibleMoves.Count;i++)
                    {
                        //if a sublist contain something it means that there is an available move, the player is not blocked
                        if (possibleMoves[i].Count != 0) //extract in a method
                        {
                            // As soon as there is a single player with a valid piece, the game is not blocked
                            return false;
                        }
                    }
                }
            }
            return true;//&& Gameboard.StackIsEmpty(); // TODO put it back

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
            if (CheckWin() !=ImpossibleId) // if different from ImpossibleId then there is a winner and the game is finish
            {
                gameIsFinish = true;
                //invoke of the event to display the ranking screen at the end of a game
                CheckEndGameMethodEvent.Invoke();
            }
            else
            {
                PlayerBlocked(); //If the game is not blocked we check if the current player is. If he is we go next turn
                gameIsFinish =  false;
            }
        }

        public bool PlayerBlocked() //refactored
        {
            bool playerIsBlocked = true;
            foreach (Domino domino in CurrentPlayer.Hand)
            {
                // TODO: Fix bug found while playing ???? 
                //List of all possible move for a player (Up, down, right , left)
                List<List<Move>> possibleMove = placer.GetDominoPossibleMoves(domino);
                for (int i = 0; i < possibleMove.Count; i++)
                {
                    //if a sublist contain something it means that there is an available move, the player is not blocked
                    if (possibleMove[i].Count != 0)  //extract in a method
                    {
                        return false;
                    }
                }
            }
            if (playerIsBlocked) //if the current player is blocked, we change players
            {
                NextTurn();
            }

            
            return playerIsBlocked;
        }
    }

    
}
