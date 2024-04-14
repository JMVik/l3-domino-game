using System.Threading.Tasks;
using UnityEngine;

public class Networking : MonoBehaviour
{
    [SerializeField] private int port = 10000;
    [SerializeField] private string host = "127.0.0.1";

    private bool endClient;
    private Task clientTask;

    void Start()
    {
        Client.Setup(host, port);
        clientTask = Task.Factory.StartNew(async () => await Client.Instance.StartAsync());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F) && !endClient)
        {
            Client.Instance.Stop();
            clientTask.Wait();
            Debug.Log("Client ended");
        }
    }

    void OnDisable()
    {
        Client.Instance.Stop();
        clientTask.Wait();
    }
}
