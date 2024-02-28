namespace Web;

public class Program
{
    public static async Task Main(string[] args)
    {
        if (args.Length < 2)
        {
            Console.WriteLine("Usage :\n" +
                              "./Program client port addr\n" +
                              "./Program server port");
            return;
        }

        int port = int.Parse(args[1]);
        switch (args[0])
        {
            case "server":
            {
                Server server = new(port);
                await server.StartAsync();
                break;
            }
            case "client":
            {
                Client client = new();
                await client.ConnectAsync(args[2], port);
                break;
            }
        }
    }
}
