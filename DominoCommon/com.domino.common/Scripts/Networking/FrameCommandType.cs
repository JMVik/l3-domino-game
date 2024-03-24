namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public enum FrameCommandType
    {
        Default = 1,
        Connexion, /* Used when a client wants to connect to the server  */
        Deconnexion,
        TokenAndIdSharing, // Only server -> client
        Registration
    }
}
