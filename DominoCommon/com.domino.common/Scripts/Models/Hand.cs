using NewModels;
using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    /// <summary>
    /// Represents the hand of a player.
    /// </summary>
    public class Hand
    {
        /// <summary>
        /// Gets or sets the dominoes in the player's hand.
        /// </summary>
        public List<NDomino> PlayerHand { get; set; } = new List<NDomino>();

        // Adds the given domino to the player's hand.
        /// <summary>
        /// Adds a domino to the player's hand.
        /// </summary>
        /// <param name="domino">The domino to add.</param>
        public void AddDominoToHand(NDomino domino)
        {
            PlayerHand.Add(domino);
        }

        // Removes the given domino from the player's hand.
        /// <summary>
        /// Removes a domino from the player's hand.
        /// </summary>
        /// <param name="domino">The domino to remove.</param>
        public void RemoveDominoFromHand(NDomino domino)
        {
            PlayerHand.Remove(domino);
        }

        /// <summary>
        /// Checks if the player's hand is empty.
        /// </summary>
        /// <returns>True if the hand is empty, otherwise false.</returns>
        public bool EmptyHand()
        {
            return PlayerHand.Count == 0;
        }
    }
}
