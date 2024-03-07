namespace Web.Implementations;

public class FrameId
{
    public enum Cmd
    {
        Default = 0x01,
        Connexion = 0x02, /* Used when a client wants to connect to the server  */
        Deconnexion = 0x03
    }
}
