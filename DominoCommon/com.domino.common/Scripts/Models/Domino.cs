using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//namespace Models
namespace DominoCommon.com.domino.common.Scripts.Models
{
    public class Domino
    {
        public int Side1 { get; private set; }
        public int Side2 { get; private set; }

        public Domino(int side1, int side2)
        {
            Side1 = side1;
            Side2 = side2;
        }

        public int SumOfGivenDomino()
        {
            return Side1 + Side2;
        }

        public override string ToString()
        {
            return $"[{Side1}|{Side2}]";
        }
    }
}