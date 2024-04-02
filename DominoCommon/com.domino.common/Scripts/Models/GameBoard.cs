using System;
using System.Collections.Generic;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    /// <summary>
    /// Represents the game board.
    /// </summary>
    public class GameBoard
    {
        /// <summary>
        /// The max number of dominoes per player.
        /// </summary>
        private const int MaxNumberOfDominoPerPlayer = 7;

        /// <summary>
        /// Gets or sets the stack of dominoes.
        /// </summary>
        public List<Domino> DominoStack { get; set; } = new List<Domino>();

        /// <summary>
        /// Gets or sets the list of played dominoes.
        /// </summary>
        public List<Domino> ListOfPlayedDomino { get; set; } = new List<Domino>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GameBoard"/> class.
        /// </summary>
        public GameBoard()
        {
            InitiateDominoStack();
        }

        // Fisher-Yates algorithm for shuffling dominoes.
        /// <summary>
        /// Shuffles the dominoes in the stack.
        /// </summary>
        private void DominoShuffle()
        {
            Random random = new Random();
            int listSize = DominoStack.Count;
            int rand = 0;
            Domino temp;
            while (listSize > 1)
            {
                listSize--;
                rand = random.Next(listSize + 1);
                temp = DominoStack[rand];
                DominoStack[rand] = DominoStack[listSize];
                DominoStack[listSize] = temp;
            }
        }

        /// <summary>
        /// Initializes the domino stack.
        /// </summary>
        public void InitiateDominoStack()
        {
            // Side 0 is the blank side of a domino.
            for (int i = 0; i < MaxNumberOfDominoPerPlayer; i++)
            {
                for (int j = i; j < MaxNumberOfDominoPerPlayer; j++)
                {
                    Domino newDomino = new Domino(i, j);
                    DominoStack.Add(newDomino);
                }
            }
            DominoShuffle();
        }

        /// <summary>
        /// Removes a domino from the stack by its index.
        /// </summary>
        /// <param name="index">The index of the domino to remove.</param>
        public void RemoveDominoInStackByIndex(int index)
        {
            DominoStack.RemoveAt(index);
        }

        /// <summary>
        /// Adds a played domino to the list of played dominoes.
        /// </summary>
        /// <param name="playedDomino">The domino that was played.</param>
        /// <param name="position">The position where the domino was played.</param>
        public void AddDominoToGameBoard(Domino playedDomino, PlacementSide position)
        {
            // Manage left or right placements
            // If placed on the right
            if (position == PlacementSide.Right || ListOfPlayedDominoIsEmpty())
            {
                ListOfPlayedDomino.Add(playedDomino);
            }
            else if (position == PlacementSide.Left)
            {
                ListOfPlayedDomino.Insert(0, playedDomino);
            }
        }

        /// <summary>
        /// Checks if the stack of dominoes is empty.
        /// </summary>
        /// <returns>True if the stack is empty, otherwise false.</returns>
        public bool StackIsEmpty()
        {
            return DominoStack.Count == 0;
        }

        /// <summary>
        /// Checks if the list of played dominoes is empty.
        /// </summary>
        /// <returns>True if the list is empty, otherwise false.</returns>
        public bool ListOfPlayedDominoIsEmpty()
        {
            return ListOfPlayedDomino.Count == 0;
        }
    }
}
