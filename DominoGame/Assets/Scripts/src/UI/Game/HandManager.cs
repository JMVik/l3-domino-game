using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using UnityEngine;
using UnityEngine.UI;

public class HandManager : MonoBehaviour
{
    [SerializeField] private GameObject dominoPrefab;

    private readonly List<DominoHand> dominoes = new();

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

    public void MoveDomino(DominoDto dominoDto)
    {
        foreach (DominoHand domino in dominoes.ToList())
        {
            if (domino.Domino.Side1 == dominoDto.Side1 && domino.Domino.Side2 == dominoDto.Side2)
            {
                domino.DominoSelectedEvent -= DominoSelectedCallback;
                GameObject go = domino.gameObject;
                go.GetComponent<Button>().interactable = false;
                RectTransform DominoTransform = go.GetComponent<RectTransform>();
                DominoTransform.SetParent(GameObject.Find("Grid").GetComponent<RectTransform>());
                dominoes.Remove(domino);

                Vector3 targetPosition = new Vector3(500, 100, 0); // The target position to move the Domino to
                float duration = 1.0f; // For how much time the Domino moves

                StartCoroutine(MoveOverTime(DominoTransform, targetPosition, duration));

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

    private IEnumerator MoveOverTime(Transform objectToMove, Vector3 endPosition, float duration)
    {
        Vector3 startPosition = objectToMove.position;
        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            objectToMove.position = Vector3.Lerp(startPosition, endPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        objectToMove.position = endPosition; // Ensure the final position is set
    }
}
