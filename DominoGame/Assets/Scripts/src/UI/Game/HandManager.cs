using System;
using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField] private GameObject dominoPrefab;

    public static readonly List<DominoHand> dominoes = new();

    public event Action<DominoDto> DominoSelectedEvent;

    public void SetUpHand(HandDto hand)
    {
        foreach (DominoDto domino in hand.Dominoes)
        {
            AddDomino(domino);
        }
    }

    public void RemoveDomino(DominoDto dominoDto)
    {
        foreach (DominoHand domino in dominoes.ToList())
        {
            if (domino.Domino.Side1 == dominoDto.Side1 && domino.Domino.Side2 == dominoDto.Side2)
            {
                domino.DominoSelectedEvent -= DominoSelectedCallback;
                Destroy(domino.gameObject);
                dominoes.Remove(domino);
                return;
            }
        }
    }

    public void AddDomino(DominoDto domino)
    {
        GameObject go = Instantiate(dominoPrefab, gameObject.transform);
        DominoHand item = go.GetComponent<DominoHand>();
        item.DominoSelectedEvent += DominoSelectedCallback;
        item.SetUp(domino);
        dominoes.Add(item);
    }

    private void DominoSelectedCallback(DominoDto domino)
    {
        DominoSelectedEvent?.Invoke(domino);
    }

    /*public void UnselectCallbackDomino(DominoHand domino)
    {
        domino.DominoSelectedEvent -= DominoSelectedCallback;
    }*/
}
