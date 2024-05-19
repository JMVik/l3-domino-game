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
        UserNotFound,
        InvalidRegexPassword,
        LoginTooLong,
        InvalidRegexEmail,

        // Lobby
        CreationLobbyFailed,
        LobbyFull,
        AlreadyInALobby,
        PlayerNotInALobby,
        LobbyNotFound,

        // Chat
        UserAlreadyConnectedToChat,
        UserNotInChat,

        // InGame
        WrongPositionForDomino,
        EmptyStack,

        // Friends
        NoFriendRequest,
        AlreadyFriend,
        NotInFriendsList,

        Unknown,
    }
}
