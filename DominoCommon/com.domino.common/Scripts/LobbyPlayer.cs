using System;

namespace DominoCommon.com.domino.common.Scripts
{
    public class LobbyPlayer
    {
        public long Id { get; set; }
        public string Login { get; set; }

        public override bool Equals(object obj)
        {
            return obj is LobbyPlayer lb && lb.Id == Id;
        }
    }
}
