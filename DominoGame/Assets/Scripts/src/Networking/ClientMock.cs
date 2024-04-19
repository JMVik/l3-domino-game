using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;

public class ClientMock : IClient
{
    public MessageFrameEventHandler EventHandlers { get; } = new();

    public void Start()
    {
        
    }

    public void Stop()
    {
        
    }

    public void AddToSendQueue(MessageFrame frame)
    {
        switch (frame.CommandType)
        {
            case FrameCommandType.Registration:
                EventHandlers.MessageFrameReceive(MessageFrameHelper.ResponseFrame(ResponseDto.Ok(), FrameCommandType.Registration));
                //EventHandlers.MessageFrameReceive(MessageFrameHelper.ResponseFrame(ResponseDto.Error(ErrorTypes.UserAlreadyExist), FrameCommandType.Registration));
                break;
            case FrameCommandType.Connection:
                EventHandlers.MessageFrameReceive(MessageFrameHelper.ResponseFrame(ResponseDto.Ok(), FrameCommandType.Connection));
                //EventHandlers.MessageFrameReceive(MessageFrameHelper.ResponseFrame(ResponseDto.Error(ErrorTypes.WrongLoggingOrPassword), FrameCommandType.Registration));
                break;
        }
    }
}
