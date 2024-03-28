namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public enum FrameCommandType
    {
        Default = 1,
        // Account Command Type
        Registration,
        Connexion,
        Deconnexion,
        InfoProfile,
        UpdateProfile,
        // Game Creation Command Type
        CreationLobby,
        JoinLobby,
        LeaveLobby,
        GetAllLobbies,
        GameReadyToStart, // Only server -> client
        // In Game Command Type
        PlayerPoints,
        Draw,
        ValidMovements,
        // Chat Command Type
        JoinGlobalChat,
        JoinChat,
        SendChatMessage,
        LeaveChat,
        Report,
        // Other
        TokenAndIdSharing, // Only server -> client
        Response // Good or bad result
    }
}
