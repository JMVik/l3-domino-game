using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Models
{
    public class Domino
    {
        private int side1;
        private int side2;

        public Domino(int side1, int side2)
        {
            this.side1 = side1;
            this.side2 = side2;
        }

        public int GetFace1() { return side1; }
        public int GetFace2() { return side2; }

        public int SumOfGivenDomino()
        {
            return side1 + side2;
        }

        //ToString Domino
        public override string ToString()
        {
            return $"[{side1}|{side2}]";
        }
    }
}