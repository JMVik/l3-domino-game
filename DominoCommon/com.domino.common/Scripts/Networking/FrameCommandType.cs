namespace DominoCommon.com.domino.common.Scripts.Networking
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

        // Game Creation Command Type
        CreationLobby,
        JoinLobby,
        LeaveLobby,
        GetAllLobbies,
        ReadyStateChange,
        LobbyTimerUpdated,

        // In Game Command Type
        PlayerPoints,
        Draw,
        ValidMovements,

        // Chat Command Type
        JoinGlobalChat,
        JoinChat,
        SendChatMessage,
        ReceiveChatMessage,
        LeaveChat,
        Report,

        // Other
        Response // Good or bad result
    }
}
