using System;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace NewModels
{
    public class Domino
    {
        public int Side1 { get; private set; }
        public int Side2 { get; private set; }
        public string ComponentName { get; set; }

        private const int minSideValue=0;
        private const int maxSideValue=6;
        public Domino(int side1, int side2)
        {
            SetDominoSide(side1, side2);
        }

        public int SumOfGivenDomino()
        {
            return Side1 + Side2;
        }

        private void SetDominoSide(int side1, int side2)
        {
            if (side1 < minSideValue || side1 > maxSideValue || side2 < minSideValue || side2 > maxSideValue)
            {
                throw new InvalidSideException("The values given as parameters are not valid.");
            }
            Side1 = side1;
            Side2 = side2;
        }

        public override string ToString() // Temp: print in the console
        {
            return $"[{Side1}|{Side2}]";
        }

        public bool isDouble()
        {
            return Side1 == Side2;
        }
    }
}
