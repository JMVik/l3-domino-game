using Application.Common;
using Application.Interfaces;
using Application.Messages.Commands.Chat;
using Application.Messages.Queries.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Chat;
using DominoCommon.com.domino.common.Scripts.Networking.Frame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.NetworkFrame;

namespace Infrastructure.Services.FrameHandlers;

public class ChatFrameHandlers(IMessageDispatcher dispatcher) : BaseFrameHandlers
{
    public override void RegisterHandlers(IMessageFrameHandler handler)
    {
        handler.RegisterHandler(FrameCommandType.JoinGlobalChat, JoinGlobalChatCallback);
        handler.RegisterHandler(FrameCommandType.SendChatMessage, SendChatMessageCallback);
        handler.RegisterHandler(FrameCommandType.LeaveGlobalChat, LeaveGlobalChatCallback);
    }

    private async Task JoinGlobalChatCallback(MessageFrame frame, IClient client)
    {
        int chatId = await dispatcher.Dispatch(new JoinGlobalChatCommand(client));
        ResponseObjectDto<ChatDto> response = DtoBuilder.GetResponseChatDto(chatId);
        await client.SendAsync(new NetworkFrame(MessageFrameBuilder.ResponseFrame(response, frame.CommandType)));
    }

    private async Task SendChatMessageCallback(MessageFrame frame, IClient client)
    {
        SendChatMessageDto dto = frame.GetObjectFromMessage<SendChatMessageDto>();
        List<IClient> clients = await dispatcher.Dispatch(new GetAllClientsForChatQuery(dto.ChatId));
        ReceiveChatMessageDto dtoToSend = new()
        {
            ChatId = dto.ChatId,
            Message = dto.Message,
            Sender = client.User!.Login
        };
        foreach (IClient clientToSend in clients)
        {
            if (clientToSend.Id == client.Id) continue; // We don't send message to the client who sends it
            await clientToSend.SendAsync(new NetworkFrame(MessageFrameBuilder.ReceiveMessageFrame(dtoToSend)));
        }
    }

    private async Task LeaveGlobalChatCallback(MessageFrame frame, IClient client)
    {
        await dispatcher.Dispatch(new LeaveGlobalChatCommand(client));
        await SendOkToClient(client, frame.CommandType);
    }
}