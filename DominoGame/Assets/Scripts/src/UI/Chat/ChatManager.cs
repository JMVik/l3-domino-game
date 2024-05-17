using System.Collections;
using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using TMPro;

using UnityEngine;

public class ChatManager : MonoBehaviour
{
    [SerializeField] private GameObject chatsContainer;
    [SerializeField] private GameObject chatsSelectorContainer;
    [SerializeField] private TMP_InputField messageInput;
    [SerializeField] private ChatSelector chatSelectorPrefab;
    [SerializeField] private ChatContainer chatContainerPrefab;

    private ChatContainer actualChatContainer;
    private readonly List<ChatContainer> chats = new();
    private readonly List<ChatSelector> chatSelectors = new();
    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();

        client.EventHandlers.ReceiveChatMessageEvent += ReceiveChatMessageCallback;
        client.EventHandlers.JoinChatEvent += JoinChatCallback;
        messageInput.onSubmit.AddListener(SendMessageStr);
    }

    private void OnDestroy()
    {
        client.EventHandlers.ReceiveChatMessageEvent -= ReceiveChatMessageCallback;
        client.EventHandlers.JoinChatEvent -= JoinChatCallback;
        messageInput.onSubmit.RemoveListener(SendMessageStr);

        foreach (ChatSelector chatSelector in chatSelectors)
        {
            chatSelector.ChatSelectedEvent -= ChatSelectedButtonCallback;
        }
    }

    private void JoinChatCallback(ChatDto dto)
    {
        CreateChatAndSetup(dto);
    }

    private void ChatSelectedButtonCallback(int chatId)
    {
        if (actualChatContainer == null)
        {
            actualChatContainer = chats.First(c => c.Chat.Id == chatId);
            actualChatContainer.gameObject.SetActive(true);
        }
        else if (actualChatContainer.Chat.Id != chatId)
        {
            actualChatContainer.gameObject.SetActive(false);
            actualChatContainer = chats.First(c => c.Chat.Id == chatId);
            actualChatContainer.gameObject.SetActive(true);
        }
    }

    private void CreateChatAndSetup(ChatDto dto)
    {
        ChatContainer chatContainer = Instantiate(chatContainerPrefab, chatsContainer.transform);
        chatContainer.SetChat(dto);
        chats.Add(chatContainer);
        ChatSelector chatSelector = Instantiate(chatSelectorPrefab, chatsSelectorContainer.transform);
        chatSelector.SetChat(dto);
        chatSelector.ChatSelectedEvent += ChatSelectedButtonCallback;
        chatSelectors.Add(chatSelector);

        if (chats.Count == 1)
        {
            // Select the first chat which has been added
            ChatSelectedButtonCallback(dto.Id);
        }
    }

    private void ReceiveChatMessageCallback(ReceiveChatMessageDto dto)
    {
        ChatContainer chatContainer = chats.First(c => c.Chat.Id == dto.ChatId);
        chatContainer.ReceiveChatMessage(dto, client.User!.Login.Equals(dto.Sender));
    }

    public void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(messageInput.text) || actualChatContainer == null)
        {
            return;
        }

        client.AddToSendQueue(MessageFrameBuilder.SendMessageFrame(new SendChatMessageDto
        {
            ChatId = actualChatContainer.Chat.Id,
            Message = messageInput.text
        }));

        messageInput.text = string.Empty;
        messageInput.Select();
    }

    private void SendMessageStr(string _)
    {
        SendMessage();
    }
}
