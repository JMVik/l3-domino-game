using System;
using System.Collections.Generic;
namespace Models
{
    public class GameBoard
    {
        public List<Domino> dominoStack = new List<Domino>();

        //called each time a Game is created
        //TODO discuss this with the algo team and if ok add the 
        //constructor call in the Game constructor
        public GameBoard()
        {
            InitiateDominoStack();
        }

        //shuffle the domino stack
        //fisher yates algorithm
        //read documentation about this
        private void DominoShuffle()
        {
            Random random = new Random();
            int listSize = dominoStack.Count;
            int rand = 0;
            Domino temp;
            while (listSize > 1)
            {
                listSize--;
                rand = random.Next(listSize + 1);
                temp = dominoStack[rand];
                dominoStack[rand] = dominoStack[listSize];
                dominoStack[listSize] = temp;
            }
        }

        //called each time a new GameBoard is created
        private void InitiateDominoStack()
        {
            //side 0 is the blank side of a domino
            for (int i = 0; i < 7; i++)
            {
                for (int j = i; j < 7; j++)
                {
                    Domino newDomino = new Domino(i, j);
                    dominoStack.Add(newDomino);
                }
            }
            Console.WriteLine("Nombre de domino : " + (dominoStack.Count).ToString());   
            DominoShuffle(); //each time we initiate a stack we shuffle it
        }
    }
}