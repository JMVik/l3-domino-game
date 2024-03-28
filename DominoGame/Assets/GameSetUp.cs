using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using UnityEngine.UI;


public class GameSetUp : MonoBehaviour
{
    public static Game game;
    public GameObject DominoPrefab;
    public Transform ParentElement;
    private Domino DominoV;
    private Player player1 = new Player("joan", PlayerAvatar.Avatar1, 30, Role.Player);
    private Player player2 = new Player("elias", PlayerAvatar.Avatar1, 30, Role.Player);
    private Vector3 position;
    // Start is called before the first frame update
    void Start()
    {
        game = new Game(GameMode.UnRanked); //TODO changer le parametre
        game.AddPlayerToGame(player1);
        game.AddPlayerToGame(player2);
        game.StartGame();
        position = new Vector3(-500, 0, 0);

        List<Domino> currentPlayerHand = game.ListOfPlayer[game.CurrentPlayer].Hand.PlayerHand;
        for (int i=0;i<currentPlayerHand.Count;i++) {
            GameObject instance = Instantiate(DominoPrefab, position, Quaternion.identity);
            instance.transform.SetParent(ParentElement);

            // Optionally, you can also reset the local position and rotation of the prefab
            instance.transform.localPosition = position;
            instance.transform.localRotation = Quaternion.identity;
            instance.name = "Domino"+i;
            DominoV = game.ListOfPlayer[game.CurrentPlayer].Hand.PlayerHand[i];
            instance.GetComponent<DominoUI>().DominoV = DominoV;

            string number1SpritePath = "Images/Dots/Dots" + DominoV.Side1;
            string number2SpritePath = "Images/Dots/Dots" + DominoV.Side2;
            Sprite number1Sprite = Resources.Load<Sprite>(number1SpritePath);
            Sprite number2Sprite = Resources.Load<Sprite>(number2SpritePath);            
            Image number1Image = instance.transform.Find("Numero1").GetComponent<Image>();
            Image number2Image = instance.transform.Find("Numero2").GetComponent<Image>();
            number1Image.sprite = number1Sprite;
            number2Image.sprite = number2Sprite;

            position += new Vector3(100, 0, 0);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private Domino FirstDomino()
    {
       return game.ListOfPlayer[game.CurrentPlayer].Hand.PlayerHand[0];
    }
}
