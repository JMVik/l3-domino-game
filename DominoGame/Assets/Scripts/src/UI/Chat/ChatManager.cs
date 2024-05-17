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
    [SerializeField] private ChatContainer chatContainerPrefab;
    [SerializeField] private TMP_InputField messageInput;

    private readonly List<ChatContainer> chats = new();
    private IClient client;

    private void Start()
    {
        client = Networking.Instance.GetClient();

        client.EventHandlers.ReceiveChatMessageEvent += ReceiveChatMessageCallback;
        client.EventHandlers.JoinGlobalChatResponseEvent += JoinGlobalChatResponseCallback;
        messageInput.onSubmit.AddListener(SendMessageStr);

        StartCoroutine(TempCoroutine());
    }

    // temp
    private IEnumerator TempCoroutine()
    {
        yield return new WaitForSeconds(2);
        if (!client.HasJoinGlobalChat)
        {
            client.AddToSendQueue(MessageFrameBuilder.JoinGlobalChatFrame());
        }
    }

    private void JoinGlobalChatResponseCallback(ResponseObjectDto<ChatDto> dto)
    {
        if (dto.OkResult)
        {
            ChatContainer chatContainer = Instantiate(chatContainerPrefab, chatsContainer.transform);
            chatContainer.SetChatId(dto.Object.Id);
            chats.Add(chatContainer);
        }
    }

    private void OnDestroy()
    {
        client.EventHandlers.ReceiveChatMessageEvent -= ReceiveChatMessageCallback;
        client.EventHandlers.JoinGlobalChatResponseEvent -= JoinGlobalChatResponseCallback;
        messageInput.onSubmit.RemoveListener(SendMessageStr);
    }

    private void ReceiveChatMessageCallback(ReceiveChatMessageDto dto)
    {
        ChatContainer chatContainer = chats.First(c => c.ChatId == dto.ChatId);
        chatContainer.ReceiveChatMessage(dto, client.User!.Login.Equals(dto.Sender));
    }

    public void SendMessage()
    {
        if (string.IsNullOrWhiteSpace(messageInput.text))
        {
            return;
        }

        client.AddToSendQueue(MessageFrameBuilder.SendMessageFrame(new SendChatMessageDto
        {
            ChatId = 1, //TODO: récupérer le chat dans lequel on envoie le message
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
