using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Models
{
    public class Hand
    {
        private List<Domino> hand=new List<Domino>();

        public Hand(List<Domino> hand)
        {
            //"hand" is a reference to a pointer its not a copie so this.hand is a pointer reference
            //this.hand = new List<Domino>(hand);
            this.hand = hand;
        }
    }
}