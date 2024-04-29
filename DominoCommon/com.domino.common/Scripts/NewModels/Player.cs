using System.Collections.Generic;

namespace NewModels
{
    public class Player
    {
        public int Id { get; }
        public int Level { get; set; } = 10000;
        public int InGameId { get; set; }
        public string Login { get; private set; }
        public int PlayerRanking { get; set; }
        public List<NDomino> Hand { get; } = new List<NDomino>();

        public Player(int id, string login,int InGameId) //TODO : completer avec le reste de OldPlayer
        {
            Id = id;
            Login = login;
            this.InGameId = InGameId;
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
        public bool EmptyHand()
        {
            return Hand.Count == 0;
        }
    }
}
