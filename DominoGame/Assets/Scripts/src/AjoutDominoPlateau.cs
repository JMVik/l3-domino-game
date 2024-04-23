using DominoCommon.com.domino.common.Scripts.Models;
using NewModels;
using UnityEngine;

public class AjoutDominoPlateau : MonoBehaviour
{
    public GameObject DominoPrefab;
    public Transform ParentElement;
    private NDomino DominoV;

    // Start is called before the first frame update
    void Start()
    {
        GameObject instance = Instantiate(DominoPrefab, Vector3.zero, Quaternion.identity);
        instance.transform.SetParent(ParentElement);

        // Optionally, you can also reset the local position and rotation of the prefab
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.name = "Domino2";
        DominoV = new NDomino(5, 1);
        instance.GetComponent<DominoUI>().DominoV = DominoV;
    }
}
