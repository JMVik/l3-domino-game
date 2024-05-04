using System.Threading.Tasks;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

public class ClientMock : IClient
{
    public MessageFrameEventHandler EventHandlers { get; } = new();

    public UserDto User { get; } = new()
    {
        Email = "UserTest@test.com",
        Login = "UserTest",
        Id = 123456
    };

    public void Start()
    {
        
    }

    public void Stop()
    {
        
    }

    public void AddToSendQueue(MessageFrame frame)
    {
        Task.Factory.StartNew(async() =>
        {
            await Task.Delay(500);
            MainThread.Instance.AddActionToQueue(() =>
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
                    case FrameCommandType.Disconnection:
                        EventHandlers.MessageFrameReceive(MessageFrameHelper.ResponseFrame(ResponseDto.Ok(), FrameCommandType.Disconnection));
                        //EventHandlers.MessageFrameReceive(MessageFrameHelper.ResponseFrame(ResponseDto.Error(ErrorTypes.UserAlreadyLoggedOut), FrameCommandType.Disconnection));
                        break;
                }
            });
        });
    }
}
