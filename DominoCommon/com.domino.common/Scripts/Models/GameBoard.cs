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

        public void InitiateDominoStack()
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

        public void RemoveDominoInStackByIndex(int index)
        {
            DominoStack.RemoveAt(index);
        }
        
        public void AddDominoToGameBoard(Domino playedDomino,int position)
        {
            ListOfPlayedDomino.Add(playedDomino);
        }
        // Modification
        public bool StackIsEmpty()
        {
            return DominoStack.Count == 0;
        }

        public bool ListOfPlayedDominoIsEmpty()
        {
            return ListOfPlayedDomino.Count ==0;
        }
    }
}