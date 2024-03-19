using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    public class Hand
    {
        public List<Domino> PlayerHand{ get; set; } = new List<Domino>();
        //TODO test this
        //add the given domino to the hand
        public void AddDominoToHand(Domino domino)
        {
            PlayerHand.Add(domino);
        }

        //remove the given Domino from the hand of the player
        public void RemoveDominoFromHand(Domino domino)
        {
            PlayerHand.Remove(domino);
        }

        public bool EmptyHand()
        {
            return PlayerHand.Count == 0;  
        }
    }
}