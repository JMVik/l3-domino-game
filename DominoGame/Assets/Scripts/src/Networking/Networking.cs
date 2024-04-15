using System.Threading.Tasks;
using UnityEngine;

public class Networking : MonoBehaviour
{
    [SerializeField] private int port = 10000;
    [SerializeField] private string host = "127.0.0.1";

    private bool isActive = true;

    private void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("Networking");
        if (objs.Length > 1)
        {
            isActive = false;
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        Client.Setup(host, port);
        Client.Instance.Start();
    }

    private void OnDisable()
    {
        if (!isActive) return;
        Debug.Log("Networking object OnDisable");
        Client.Instance.Stop();
    }

    private void OnDestroy()
    {
        if(!isActive) return;
        Debug.Log("Networking object OnDestroy");
    }
}
