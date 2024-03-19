using System;
using System.Collections.Generic;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    public class GameBoard
    {

        private const int MaxNumberOfDominoPerPlayer = 7;

        public List<Domino> DominoStack { get; set; }  = new List<Domino>();
        public List<Domino> ListOfPlayedDomino { get; set; }  = new List<Domino>(); 


        public GameBoard()
        {
            InitiateDominoStack();
        }

        //fisher yates algorithm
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

        private void InitiateDominoStack()
        {
            //side 0 is the blank side of a domino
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

        public List<Domino> GetDominoStack()
        {
            return DominoStack;
        }
        

        public void RemoveDominoInStackByIndex(int index)
        {
            DominoStack.RemoveAt(index);
        }
        
        // We need to add a function that determines whether the addition of the given Dominop
        // Is valid. (Same number)
        // 0 means to the left (beginnign of the list), 1 means to the right (end) of the list
        public void AddDominoToGameBoard(Domino playedDomino, int position)
        {
            // Add to the left (beginning) of the list
            if (position == 0)
            {
                // Verify if placement is valid
                if (playedDomino.Side2 == ListOfPlayedDomino[0].Side1 ||
                    playedDomino.Side1 == ListOfPlayedDomino[0].Side1)
                {
                    ListOfPlayedDomino.Insert(0,playedDomino);
                }
                else
                {
                    throw new InvalidPieceException("InvalidPieceException: Emplacement non valide");
                    
                }
            }
            // Add to the right
            if (position == 1)
            {
                // Verify if placement is valid
                int LastDominoIndex = ListOfPlayedDomino.Count - 1;
                if (playedDomino.Side2 == ListOfPlayedDomino[LastDominoIndex].Side2 ||
                    playedDomino.Side1 == ListOfPlayedDomino[LastDominoIndex].Side2)
                {
                    ListOfPlayedDomino.Add(playedDomino);
                    
                }
                else
                {
                    throw new InvalidPieceException("InvalidPieceException: Emplacement non valide");
                }
            }
            else
            {
                throw new InvalidSideException("Côté non valide");
            }
        }

        public void AddDominoToGameBoard(Domino playedDomino)
        {
            ListOfPlayedDomino.Add(playedDomino);
        }
        // Modification
        public bool StackIsEmpty()
        {
            return DominoStack.Count == 0;
        }
    }
}