using System.Collections.Generic;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField] private GameObject dominoPrefab;

    private List<DominoItem> dominoes = new();

    public void SetUpHand(HandDto hand)
    {
        foreach (DominoDto domino in hand.Dominoes)
        {
            GameObject go = Instantiate(dominoPrefab, gameObject.transform);
            DominoItem item = go.GetComponent<DominoItem>();
            item.SetUp(domino);
            dominoes.Add(item);
        }
    }
}
