using System;
using System.Collections.Generic;
using System.Xml.Schema;

namespace Models
{
    public class GameBoard
    {
        private List<Domino> dominoStack { get; set;} = new List<Domino>();
        private List<Domino> listOfPlayedDomino { get; set; } = new List<Domino>(); //list of all the played domino  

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
                    dominoStack.Add(newDomino);
                }
            }
            DominoShuffle();
        }

        //on peux surement supprimer cette fonction 
        //et juste remelanger a chaque partie
        public void EmptyDominoStack()
        {
            dominoStack = new List<Domino>();
        }

        //remove avery played domino from the gameboard
        public void EmptyListOfPlayedDomino()
        {
            listOfPlayedDomino = new List<Domino>();
        }

        public List<Domino> GetDominoStack()
        {
            return dominoStack;
        }
        
        public void RemoveDominoInStackByIndex(int index)
        {
            dominoStack.RemoveAt(index);
        }

        //use when a player plays a domino in order to add the domino on the gameboard
        public void AddDominoToGameBoard(Domino playedDomino)
        {
            listOfPlayedDomino.Add(playedDomino);
        }
        
        // Use to determine if the Stack is empty
        public Boolean StackIsEmpty()
        {
            return dominoStack.Count == 0;
        }
    }
}