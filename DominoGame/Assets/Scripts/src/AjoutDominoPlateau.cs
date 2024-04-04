using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.VisualScripting;

public class AjoutDominoPlateau : MonoBehaviour
{
    public GameObject DominoPrefab;
    public Transform ParentElement;
    private Domino DominoV;
    // Start is called before the first frame update
    void Start()
    {
        GameObject instance = Instantiate(DominoPrefab,Vector3.zero, Quaternion.identity);
        instance.transform.SetParent(ParentElement);

        // Optionally, you can also reset the local position and rotation of the prefab
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.name = "Domino2";
        DominoV = new Domino(5, 1);
        instance.GetComponent<DominoUI>().DominoV=DominoV;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
