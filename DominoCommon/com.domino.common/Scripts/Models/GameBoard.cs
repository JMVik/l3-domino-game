using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Models
{
    public class GameBoard
    {
        public List<Domino> dominoStack = new List<Domino>();

        //called each time a Game is created
        //TODO discuss this with the algo team and if ok add the 
        //constructor call in the Game constructor
        public GameBoard() { 
            InitiateDominoStack();
        }

        //called each time a new GameBoard is created
        public void InitiateDominoStack()
        {
            for (int i = 1; i < 7; i++)
            {
                for(int j = i;j<7; j++)
                {
                    Domino newDomino = new Domino(i,j);
                    dominoStack.Add(newDomino);
                }
            }
        }
    }
}