using System;
using System.Collections.Generic;
namespace Models
{
    public class GameBoard
    {
        public List<Domino> DominoStack { get; set; }  = new List<Domino>();
        public List<Domino> ListOfPlayedDomino { get; set; }  = new List<Domino>(); //list of all the played domino  

        //called each time a Game is created
        //in order to initiate the game board
        //TODO discuss this with the algo team and if ok add the 
        //constructor call in the Game constructor
        public GameBoard()
        {
            InitiateDominoStack();
        }

        //shuffle the domino stack
        //fisher yates algorithm
        //read documentation about this !!!!!!
        //might switch this method to the class Game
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

        //might switch this method to the class Game
        //called each time a new GameBoard is created
        //this method initiate a new stack of domino
        //and shuffle it using DominoShuffle()
        private void InitiateDominoStack()
        {
            //side 0 is the blank side of a domino
            for (int i = 0; i < 7; i++)
            {
                for (int j = i; j < 7; j++)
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

        //use when a player plays a domino in order to add the domino on the gameboard
        public void AddDominoToGameBoard(Domino playedDomino)
        {
            ListOfPlayedDomino.Add(playedDomino);
        }
    }
}