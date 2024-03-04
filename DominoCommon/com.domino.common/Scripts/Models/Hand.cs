using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Models
{
    public class Hand
    {
        private List<Domino> hand = new List<Domino>();

        public void AddDominoToHand(Domino domino)
        {
            hand.Add(domino);
        }
    }
}