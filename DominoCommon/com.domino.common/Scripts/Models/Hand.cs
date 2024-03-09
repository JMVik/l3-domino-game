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

        //TODO test this
        //add the given domino to the hand
        public void AddDominoToHand(Domino domino)
        {
            hand.Add(domino);
        }

        //remove the given Domino from the hand of the player
        public void RemoveDominoFromHand(Domino domino)
        {
            hand.Remove(domino);
        }

        public List<Domino> GetHand() {  return hand; }

        public void SetHand(List<Domino> hand) { this.hand=hand; }
    }
}