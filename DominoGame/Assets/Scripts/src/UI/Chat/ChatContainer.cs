using System.Collections.Generic;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;

using UnityEngine;

public class ChatContainer : MonoBehaviour
{
    [SerializeField] private GameObject chatContainer;
    [SerializeField] private ChatMessage chatMessagePrefab;

    private readonly List<ChatMessage> chatMessages = new();

    public int ChatId { get; private set; }
    
    public void SetChatId(int chatId)
    {
        ChatId = chatId;
    }

    public void ReceiveChatMessage(ReceiveChatMessageDto dto, bool isActualClient)
    {
        ChatMessage chatMessage = Instantiate(chatMessagePrefab, chatContainer.transform);
        chatMessage.SetMessage(dto.Message, dto.Sender, isActualClient);
        chatMessages.Add(chatMessage);
    }
}
