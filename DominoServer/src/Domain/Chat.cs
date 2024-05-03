using DominoCommon.com.domino.common.Scripts.Networking;

namespace Domain;

public class Chat(int id)
{
    public int Id { get; set; } = id;
    public List<User> Users { get; set; } = [];
}