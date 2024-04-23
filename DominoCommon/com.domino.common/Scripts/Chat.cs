using System.Collections.Generic;

namespace DominoCommon.com.domino.common.Scripts
{
    public class Chat
    {
        public int Id { get; set; }
        public List<User> Users { get; set; } = new List<User>();

        public Chat(int id)
        {
            Id = id;
        }
    }
}
