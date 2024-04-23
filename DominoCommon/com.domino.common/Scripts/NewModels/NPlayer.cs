using System.Collections.Generic;

namespace NewModels
{
    public class NPlayer
    {
        public int Id { get; }
        public List<NDomino> Hand { get; } = new List<NDomino>();

        public NPlayer(int id)
        {
            Id = id;
        }

        public void AddDominoToHand(NDomino domino)
        {
            Hand.Add(domino);
        }

        public string GetPlayerHand() // Temp: print in the console
        {
            string hand = string.Empty;
            foreach (NDomino domino in Hand)
            {
                hand += domino.ToString();
            }
            return hand;
        }
    }
}
