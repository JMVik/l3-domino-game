using System;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace NewModels
{
    public class Domino
    {
        public int Side1 { get; private set; }
        public int Side2 { get; private set; }
        public string ComponentName { get; set; }
        public Domino(int side1, int side2)
        {
            if (side1 < 0 || side1 > 6 || side2 < 0 || side2 > 6)
            {
                throw new InvalidSideException("The values given as parameters are not valid.");
            }
            Side1 = side1;
            Side2 = side2;
        }

        public int SumOfGivenDomino()
        {
            return Side1 + Side2;
        }

        public override string ToString() // Temp: print in the console
        {
            return $"[{Side1}|{Side2}]";
        }

        public void Flip()
        {
            (Side1, Side2) = (Side2, Side1);
        }

        public bool isDouble()
        {
            return Side1 == Side2;
        }
    }
}
