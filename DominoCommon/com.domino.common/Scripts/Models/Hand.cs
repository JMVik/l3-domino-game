using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    }
}