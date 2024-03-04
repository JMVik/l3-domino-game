using Models;
using System;
using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    public class Programm
    {
        public static void Main()
        {
            GameBoard board = new GameBoard();
            //the stack of domino is already initiate in the constructor of GameBoard
            foreach (Domino element in board.GetDominoStack())
            {
                Console.WriteLine(element);
            }
        }
    }
}