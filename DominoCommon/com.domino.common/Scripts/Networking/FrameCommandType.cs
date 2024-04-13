namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public enum FrameCommandType
    {
        Default = 1,

        // Account Command Type
        Registration,
        Connection,
        Disconnection,
        InfoProfile,
        UpdateProfile,

        // Game Creation Command Type
        CreationLobby,
        JoinLobby,
        LeaveLobby,
        GetAllLobbies,
        ReadyStateChange,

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
