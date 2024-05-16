using Application.Interfaces;
using Application.Interfaces.Managers;

using Domain;

namespace Infrastructure.Services.Managers;

public class ChatManager : IChatManager
{
    public int GlobalChatId => 1;
    private readonly List<Chat> chats;

    public ChatManager()
    {
        chats = [new Chat(GlobalChatId)];
    }

    public bool ClientIsInChat(IClient client, int chatId)
    {
        lock (chats)
        {
            Chat chat = chats.First(c => c.Id == chatId);
            return chat.Users.Any(u => u.Id == client.User!.Id);
        }
    }

    public void ClientJoinChat(IClient client, int chatId)
    {
        lock (chats)
        {
            Chat chat = chats.First(c => c.Id == chatId);
            chat.Users.Add(client.User!);
        }
    }

    public void ClientLeaveChat(IClient client, int chatId)
    {
        lock (chats)
        {
            Chat chat = chats.First(c => c.Id == chatId);
            chat.Users.Remove(client.User!);
        }
    }

    public List<Chat> GetChatsForClient(IClient client)
    {
        lock (chats)
        {
            return chats.Where(c => c.Users.Any(u => u.Id == client.User!.Id)).ToList();
        }
    }
}
