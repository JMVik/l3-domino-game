using System;
using System.Collections.Generic;
using System.Xml.Schema;

//namespace Models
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

        //on peux surement supprimer cette fonction 
        //et juste remelanger a chaque partie
        public void EmptyDominoStack()
        {
            DominoStack = new List<Domino>();
        }

        //remove avery played domino from the gameboard
        public void EmptyListOfPlayedDomino()
        {
            ListOfPlayedDomino = new List<Domino>();
        }

        public List<Domino> GetDominoStack()
        {
            return DominoStack;
        }
        

        public void RemoveDominoInStackByIndex(int index)
        {
            DominoStack.RemoveAt(index);
        }

        public void AddDominoToGameBoard(Domino playedDomino)
        {
            ListOfPlayedDomino.Add(playedDomino);
        }
        
        // Use to determine if the Stack is empty
        public Boolean StackIsEmpty()
        {
            return DominoStack.Count == 0;
        }
    }
}