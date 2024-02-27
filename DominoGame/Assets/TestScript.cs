using DominoCommon;
using TMPro;

using UnityEngine;

public class TestScript : MonoBehaviour
{
    [SerializeField] public TextMeshProUGUI text;

    // Start is called before the first frame update
    void Start()
    {
        text.text = $"{new TestCommon(1000).A}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
