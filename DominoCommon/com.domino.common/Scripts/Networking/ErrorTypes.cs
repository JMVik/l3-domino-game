namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public enum ErrorTypes
    {
        // User
        UserAlreadyExist,
        WrongLoggingOrPassword,
        UserAlreadyLoggedIn,
        UserAlreadyLoggedOut,

        // Lobby
        CreationLobbyFailed,
        LobbyFull,
        AlreadyInALobby,
        PlayerNotInALobby,
        LobbyNotFound,

        Unknown
    }
}
