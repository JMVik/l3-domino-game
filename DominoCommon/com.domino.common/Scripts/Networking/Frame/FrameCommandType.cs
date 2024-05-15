namespace DominoCommon.com.domino.common.Scripts.Networking.Frame
{
    public enum FrameCommandType
    {
        None = 1,

        // Account Command Type
        Registration,
        Connection,
        Disconnection,
        GetInfoProfile,
        UpdateProfile,

        // Lobby Creation Command Type
        CreationLobby,
        JoinLobby,
        JoinLobbyWithCode,
        LeaveLobby,
        JoinRanked,
        GetAllLobbies,
        ReadyLobbyStateChanged,
        LobbyTimerUpdated,
        LobbyTimerExpired,
        PlayerJoinedLobby,
        PlayerLeftLobby,
        LobbyPlayerReadyChanged,
        LobbyCreatorChanged,

        // In Game Command Type
        ReadyInGame,
        GameStartingTimer,
        GameGeneralTimer,
        DominoDistribution,
        ChangePlayerTurn,
        PlayerPlays,
        PlayerPoints,
        Draw,
        PossibleMoves,
        NumberOfDominoPerPlayer,
        EndGame,

        // Chat Command Type
        JoinGlobalChat,
        LeaveGlobalChat,
        JoinChat,
        SendChatMessage,
        ReceiveChatMessage,
        LeaveChat,
        Report,

        // Friends
        SendFriendRequest,
        AcceptFriendRequest,
        DeclineFriendRequest,
        GetAllFriendRequests,
        RemoveFriend,
        GetAllFriends,

        // Other
        Response, // Good or bad result
    }
}
