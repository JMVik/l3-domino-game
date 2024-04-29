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
        public List<Domino> Hand { get; } = new List<Domino>();

        public Player(int id, string login,int InGameId) //TODO : completer avec le reste de OldPlayer
        {
            Id = id;
            Login = login;
            this.InGameId = InGameId;
        }   

        public void AddDominoToHand(Domino domino)
        {
            Hand.Add(domino);
        }

        public string GetPlayerHand() // Temp: print in the console
        {
            string hand = string.Empty;
            foreach (Domino domino in Hand)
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
