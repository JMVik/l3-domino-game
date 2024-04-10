using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DominoCommon.com.domino.common.Scripts.Models;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;
using UnityEngine.UI;
using TMPro;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using System.Threading;
using NFluent.Helpers;
using UnityEngine.SceneManagement;



public class GameSetUp : MonoBehaviour
{
    public static Game game;
    public GameObject DominoPrefab;
    public Transform ParentElement;
    public static GameObject ZoneDeJeu;
    public static GameObject DisplayMessage;
    private Domino DominoV;
    private Player player1 = new Player("joan", PlayerAvatar.Avatar1, 30, Role.Player);
    private Player player2 = new Player("elias", PlayerAvatar.Avatar1, 30, Role.Player);
    private Vector3 position;
    // Start is called before the first frame update
    void Start()
    {
        DisplayMessage = GameObject.Find("Message");
        ZoneDeJeu = GameObject.Find("ZoneDeJeu");
        game = new Game(GameMode.UnRanked); //TODO changer le parametre
        game.AddPlayerToGame(player1);
        game.AddPlayerToGame(player2);
        game.StartGame();
        position = new Vector3(-300, 0, 0);
        int indexOfStartPlayer = game.CurrentPlayer;
        int indexOfBiggestDomino = game.indexBiggestDomino;
        List<Domino> currentPlayerHand = game.ListOfPlayer[game.CurrentPlayer].Hand.PlayerHand;
        for (int n = 0; n < game.NumberOfPlayers; n++)
        {
            if (n == 1)
            {
                GameObject obj = GameObject.Find("ZonePocheO1");
                ParentElement = obj.transform;
            }
            for (int i = 0; i < game.MaxNumberOfDominoesPerPlayer; i++)
            {
                DominoV = game.ListOfPlayer[n].Hand.PlayerHand[i];
                if (n == indexOfStartPlayer)
                {

                    if (i != indexOfBiggestDomino)
                    {
                        DisplayDomino(DominoV, position, ParentElement, "Domino" + n + i, new Vector3(0, 0, 0));
                        position += new Vector3(100, 0, 0);
                    }
                    else
                    {
                        Transform ParentElement2 = ZoneDeJeu.transform;
                        Vector3 position2 = new Vector3(0, -50, 0);
                        DisplayDomino(DominoV, position2, ParentElement2, "Domino" + n + i, new Vector3(0, 0, 90));
                        DominoPlacment.positionLeft = new Vector3(-154, -50, 0);
                        DominoPlacment.positionRight = new Vector3(154, -50, 0);

                        //indexOfBiggestDomino = 99;
                        //i--;
                    }

                }
                else
                {
                    DisplayDomino(DominoV, position, ParentElement, "Domino" + n + i, new Vector3(0, 0, 0));
                    position += new Vector3(100, 0, 0);
                }
                game.ListOfPlayer[n].Hand.PlayerHand[i].ComponentName = "Domino" + n + i;
            }
            position = new Vector3(-300, 0, 0);

        }
        //TODO method
        //the first domino can be put wherever we want
        //game.Gameboard.AddDominoToGameBoard(game.ListOfPlayer[indexOfStartPlayer].Hand.PlayerHand[indexOfBiggestDomino], 0);
        //game.ListOfPlayer[indexOfStartPlayer].Hand.RemoveDominoFromHand(game.ListOfPlayer[indexOfStartPlayer].Hand.PlayerHand[indexOfBiggestDomino]);
        game.AddDominoToGameboardIHM(game.ListOfPlayer[indexOfStartPlayer].Hand.PlayerHand[indexOfBiggestDomino], PlacementSide.Left);


        UpdateDominoesLeft();
        game.SetCurrentPlayer();
        if (game.FindWinner() !=-1)
        {
            StartCoroutine(ShowMessageForDuration("Player "+game.FindWinner()+" won!"));
            game.CurrentPlayer = -1;
            SetInteractable();
        }
        else if (GameSetUp.game.PlayerBlocked())
        {
            StartCoroutine(ShowMessageForDuration("Player " + (game.CurrentPlayer + 1) + " blocked!"));
            GameSetUp.game.SetCurrentPlayer();
            GameSetUp.SetInteractable();
        }



        //disable opponent dominoes for the current player
        SetInteractable();

        

    }
    
    // Update is called once per frame
    void Update()
    {
        float Scroll = Input.mouseScrollDelta.y;

        if (Scroll != 0)
        {
            // Calculer le changement d'échelle en fonction de la vitesse de zoom
            float ScaleFactor = 1 + Scroll * 0.1f;
            ZoneDeJeu.transform.localScale *= ScaleFactor;

            // Limiter l'échelle minimale et maximale
            ZoneDeJeu.transform.localScale = Vector3.Max(ZoneDeJeu.transform.localScale, Vector3.one * 0.3f);
            ZoneDeJeu.transform.localScale = Vector3.Min(ZoneDeJeu.transform.localScale, Vector3.one * 2f);
            
            //ZoneDeJeu.transform.position += new Vector3(Input.mousePosition[0] - ZoneDeJeu.transform.width/2, Input.mousePosition[1] - ZoneDeJeu.transform.height/2, 0);
        }

        //Déplacements de la ZoneDeJeu avec les flèches du clavier
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            ZoneDeJeu.transform.position += new Vector3(200 * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            ZoneDeJeu.transform.position += new Vector3(-200 * Time.deltaTime, 0, 0);
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            ZoneDeJeu.transform.position += new Vector3(0, -200 * Time.deltaTime, 0);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            ZoneDeJeu.transform.position += new Vector3(0, 200 * Time.deltaTime, 0);
        }
    }
  
    public void DisplayDomino(Domino DominoV, Vector3 position, Transform ParentElement, string nameOfDomino, Vector3 rotation)
    {
        GameObject instance = Instantiate(DominoPrefab, position, Quaternion.Euler(Vector3.zero));
        instance.transform.SetParent(ParentElement);
        instance.transform.localPosition = position;
        instance.transform.localRotation = Quaternion.Euler(rotation);
        instance.transform.localScale = new Vector3(1f, 1f, 1f);
        instance.name = nameOfDomino;
        instance.GetComponent<DominoUI>().DominoV = DominoV;
        string number1SpritePath = "Images/Dots/Dots" + DominoV.Side1;
        string number2SpritePath = "Images/Dots/Dots" + DominoV.Side2;
        Sprite number1Sprite = Resources.Load<Sprite>(number1SpritePath);
        Sprite number2Sprite = Resources.Load<Sprite>(number2SpritePath);
        Image number1Image = instance.transform.Find("Numero1").GetComponent<Image>();
        Image number2Image = instance.transform.Find("Numero2").GetComponent<Image>();
        number1Image.sprite = number1Sprite;
        number2Image.sprite = number2Sprite;
    }
    //refresh domino after flip
    public static void RefreshDomino(Domino dominoVar)
    {
        GameObject instance = GameObject.Find(dominoVar.ComponentName);
        Vector3 JeuScale = ZoneDeJeu.transform.localScale;
        instance.transform.localScale = new Vector3(JeuScale[0], JeuScale[1], JeuScale[2]);
        string number1SpritePath = "Images/Dots/Dots" + dominoVar.Side1;
        string number2SpritePath = "Images/Dots/Dots" + dominoVar.Side2;
        Sprite number1Sprite = Resources.Load<Sprite>(number1SpritePath);
        Sprite number2Sprite = Resources.Load<Sprite>(number2SpritePath);
        Image number1Image = instance.transform.Find("Numero1").GetComponent<Image>();
        Image number2Image = instance.transform.Find("Numero2").GetComponent<Image>();
        number1Image.sprite = number1Sprite;
        number2Image.sprite = number2Sprite;
    }
    private Domino FirstDomino()
    {
        return game.ListOfPlayer[game.CurrentPlayer].Hand.PlayerHand[0];
    }

    public static void UpdateDominoesLeft()
    {
        GameObject dominoesLeft;
        for (int i = 1; i < game.NumberOfPlayers; i++)
        {

            dominoesLeft = GameObject.Find("DominoesRestO" + i);
            TextMeshProUGUI textMeshProComponent = dominoesLeft.GetComponent<TextMeshProUGUI>();
            textMeshProComponent.text = game.ListOfPlayer[i].Hand.PlayerHand.Count.ToString();
        }
    }
    public static void Turn(Vector3 positionD,Vector3 rotationD ,string ComponentName)
    {
        GameObject domObject = GameObject.Find(ComponentName);
        domObject.transform.SetParent(ZoneDeJeu.transform);
        domObject.transform.localPosition = positionD;
        domObject.transform.localRotation = Quaternion.Euler(rotationD);
        SetInteractable();
        UpdateDominoesLeft();

    }

    public static void SetInteractable()
    {
        foreach (Player player in game.ListOfPlayer)
        {
            foreach (Domino domino in player.Hand.PlayerHand)
            {

                if (player.InGameId == game.CurrentPlayer)
                {
                    GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = true;
                }
                else
                {
                    GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = false;
                }
            }
        }
        foreach (Domino domino in game.Gameboard.ListOfPlayedDomino)
        {
            //TODO : Add it in a method AddDominoToGameboard
            GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = false;
        }
        ChangePlayerSignal();
        GameObject.Find("Right").GetComponent<Button>().interactable = false;
        GameObject.Find("Left").GetComponent<Button>().interactable = false;

    }

    public static void ChangePlayerSignal()
    {
        foreach (Player p in game.ListOfPlayer)
        {
            if (p.InGameId == game.CurrentPlayer)
            {
                GameObject signalTurn = GameObject.Find("SignalTurn" + game.CurrentPlayer);
                Color newColor = signalTurn.GetComponent<Image>().color;
                newColor.a = 255;
                signalTurn.GetComponent<Image>().color = newColor;
            }
            else
            {
                GameObject signalTurn = GameObject.Find("SignalTurn" + p.InGameId);
                Color newColor = signalTurn.GetComponent<Image>().color;
                newColor.a = 0;
                signalTurn.GetComponent<Image>().color = newColor;
            }
        }
    }
    public void QuitterJeu()
    {
        SceneManager.LoadScene(1);
    }
    IEnumerator ShowMessageForDuration(string text)
    {
        Color newColor = GameSetUp.DisplayMessage.GetComponent<Image>().color;
        newColor.a = 255;
        GameSetUp.DisplayMessage.GetComponent<Image>().color = newColor;
        TextMeshProUGUI textMeshProComponent = GameSetUp.DisplayMessage.GetComponentInChildren<TextMeshProUGUI>();
        textMeshProComponent.text = text;
        yield return new WaitForSeconds(2f);
        textMeshProComponent.text = "";// Hide the text after the duration
        newColor.a = 0;
        GameSetUp.DisplayMessage.GetComponent<Image>().color = newColor;
    }
}
