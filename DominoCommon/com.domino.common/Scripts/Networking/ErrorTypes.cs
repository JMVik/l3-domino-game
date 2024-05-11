namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public enum ErrorTypes
    {
        // User
        UserAlreadyExist,
        WrongLoggingOrPassword,
        UserAlreadyLoggedIn,
        UserAlreadyLoggedOut,
        UserNotLoggedIn,

        // Lobby
        CreationLobbyFailed,
        LobbyFull,
        AlreadyInALobby,
        PlayerNotInALobby,
        LobbyNotFound,

        // Chat
        UserAlreadyConnectedToChat,

        // InGame
        WrongPositionForDomino,
        EmptyStack,

        Unknown
    }
}
