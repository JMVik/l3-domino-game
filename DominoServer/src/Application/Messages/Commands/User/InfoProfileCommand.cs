using Application.Common;
using Application.Exceptions;
using Application.Interfaces;
using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using MediatR;

namespace Application.Messages.Commands.User;
public class InfoProfileCommand : ICommand
{
    public required string Pseudo { get; set; }
    public required string Email { get; set; }
    public required IClient Client { get; set; }
}


public class InfoProfileCommmandHandler() : ICommandHandler<InfoProfileCommand, Unit>
{

    public async Task<Unit> Handle(InfoProfileCommand request, CancellationToken cancellationToken)
    {
        if(!request.Client.IsLoggedIn)
        {
            throw new ClientNotLoggedYetException("Client is not logged in yet");
        }

        //réccupérer les infos de la bdd et les placer dans les attributs de request
        SendInfoProfileToClient(request);

        return Unit.Value;
    }

    private async void SendInfoProfileToClient(InfoProfileCommand request)
    {
        InfoProfileDto dto = new ()
        {
            Pseudo = request.Pseudo,
            Email = request.Email,
        };
        MessageFrame frame = new(FrameCommandType.InfoProfile, dto.ToJson()); //on devrait créer une commande InfoProfile_client pout éviter la boucle infini
        await request.Client.SendAsync(frame);
    }
}
