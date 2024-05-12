using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSetUp : MonoBehaviour
{
    public GameObject DominoPrefab;
    public static GameObject ZoneDeJeu;
    //Pour chaque tableau, la première valeur est la valeur actuelle, la deuxième est la valeur minimale et la troisième est la valeur maximale
    public static float[][] BordsZoneDeJeu;
    public static bool LastDominoLeftDouble = true;
    public static bool LastDominoRightDouble = true;
    public static GameObject DisplayMessage;
    public GameObject EndGame;

    public static Game game;
    private Domino DominoV;

    // Players information
    private readonly Player player1 = new Player("Joan", PlayerAvatar.Avatar1, 30, Role.Player);
    private readonly Player player2 = new Player("Elias", PlayerAvatar.Avatar1, 30, Role.Player);
    public List<TMP_Text> PlayerName;
    public List<TMP_Text> PlayerNameEndGame;

    public Transform ParentElement;
    private Vector3 position;

    // Default position
    private Vector3 defaultPosition;
    private Vector3 defaultScale;
    public static float[][] defaultBordsZoneDeJeu = new float[][] { new float[] { 0f, -300f }, new float[] { 0f, -150f }, new float[] { 0f, 375f }, new float[] { 0f, 150f } };

    private bool isDragging = false;
    private Vector3 oldMousePosition;
    // List of GameObject where it is not allowed to move the game board
    public List<GameObject> NoMouvementGameObject;

    //Last player to play
    public static int lastPlayer;

    public GameTimer gameTimer;

    public List<PlayerTimer> playerTimers;
    public GameObject LoadingScreenPanel;
    public LoadingScreen LoadScene;

    void Start()
    {
        BordsZoneDeJeu = defaultBordsZoneDeJeu.Select(x => x.ToArray()).ToArray(); //copy array

        LoadingScreenPanel.SetActive(true);
        LoadScene.LoadingScreenFunctionInGame();

        DisplayMessage = GameObject.Find("Message");
        ZoneDeJeu = GameObject.Find("ZoneDeJeu");
        defaultPosition = ZoneDeJeu.transform.position;
        defaultScale = ZoneDeJeu.transform.localScale;

        game = new Game(GameMode.UnRanked); //TODO changer le parametre
        game.AddPlayerToGame(player1);
        game.AddPlayerToGame(player2);
        int index = 0;
        foreach (Player player in game.ListOfPlayer)
        {
            PlayerName[index++].text = player.Login;
        }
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
                        Vector3 position2 = new Vector3(0, 0, 0);
                        DisplayDomino(DominoV, position2, ParentElement2, "Domino" + n + i, new Vector3(0, 0, 0));
                        DominoPlacement.positionLeft = new Vector3(0, 0, 0);
                        DominoPlacement.positionRight = new Vector3(0, 0, 0);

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

        StartPlayerTimerEvent += StartPlayerTimer;
        CheckEndGameWinnerEvent += CheckEndGameWinner;

        if (game.FindWinner() != -1)
        {
            index = 0;
            foreach (Player player in game.ListOfPlayer)
            {
                PlayerNameEndGame[index++].text = player.Login;
            }
            EndGame.SetActive(true);
            StartCoroutine(ShowMessageForDuration("Player " + game.FindWinner() + " won!"));
            game.CurrentPlayer = -1;
            SetInteractable();
        }
        else if (game.PlayerBlocked())
        {
            if (game.IsBlocked())
            {
                index = 0;
                foreach (Player player in game.ListOfPlayer)
                {
                    PlayerNameEndGame[index++].text = player.Login;
                }
                EndGame.SetActive(true);
            }
            StartCoroutine(ShowMessageForDuration("Player " + (game.CurrentPlayer + 1) + " blocked!"));
            game.SetCurrentPlayer();
            SetInteractable();
        }

        //disable opponent dominoes for the current player
        SetInteractable();
    }

    // Update is called once per frame
    void Update()
    {
        if (NoMouvementGameObject.Any(g => g.activeInHierarchy))
        {
            return;
        }

        if (Input.GetKey(KeyCode.F))
        {
            ZoneDeJeu.transform.position = defaultPosition;
            ZoneDeJeu.transform.localScale = defaultScale;
            BordsZoneDeJeu = defaultBordsZoneDeJeu.Select(x => x.ToArray()).ToArray();
        }

        ScrollManagement();
        MoveGameZoneArrows();
        MoveGameZoneClick();
    }

    private bool IsInsideGameZone()
    {
        if (BordsZoneDeJeu[0][0] < BordsZoneDeJeu[0][1] || BordsZoneDeJeu[1][0] < BordsZoneDeJeu[1][1]
         || BordsZoneDeJeu[2][0] > BordsZoneDeJeu[2][1] || BordsZoneDeJeu[3][0] > BordsZoneDeJeu[3][1])
        {
            return false;
        }
        return true;
    }

    private void ScrollManagement()
    {
        float Scroll = Input.mouseScrollDelta.y;
        if (Scroll != 0)
        {
            Vector3 oldPosition = ZoneDeJeu.transform.position;

            Vector3 mousePosition = Input.mousePosition;
            Vector3 newPosition = new Vector3(0.05f * (mousePosition.x - 700f), 0.05f * (mousePosition.y - 400f), ZoneDeJeu.transform.position.z);

            ZoneDeJeu.transform.position -= newPosition * Scroll;

            float[] PreviousBords = new float[4];
            for (int i = 0; i < 4; i++)
            {
                PreviousBords[i] = BordsZoneDeJeu[i][0];
                BordsZoneDeJeu[i][0] -= newPosition[i%2] * Scroll;
            }
            if (!IsInsideGameZone() || (1f + Scroll * 0.1f) * ZoneDeJeu.transform.localScale.x <= 0.3f || (1f + Scroll * 0.1f) * ZoneDeJeu.transform.localScale.x >= 2f)
            {
                for (int i = 0; i < 4; i++)
                {
                    BordsZoneDeJeu[i][0] = PreviousBords[i];
                }
                ZoneDeJeu.transform.position = oldPosition;
                return;
            }

            float ScaleFactor = Math.Min(Math.Max((1f + Scroll*0.1f)*ZoneDeJeu.transform.localScale.x, 0.3f), 2f) / ZoneDeJeu.transform.localScale.x;
            
            ZoneDeJeu.transform.localScale *= ScaleFactor;
        }
    }

    private void MoveGameZoneArrows()
    {
        if (Input.GetKey(KeyCode.RightArrow) && IsInsideGameZone())
        {
            ZoneDeJeu.transform.position -= new Vector3(200 * Time.deltaTime, 0, 0);
            BordsZoneDeJeu[0][0] -= 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.UpArrow) && IsInsideGameZone())
        {
            ZoneDeJeu.transform.position -= new Vector3(0, 200 * Time.deltaTime, 0);
            BordsZoneDeJeu[1][0] -= 200f * Time.deltaTime;
            BordsZoneDeJeu[3][0] -= 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftArrow) && IsInsideGameZone())
        {
            ZoneDeJeu.transform.position += new Vector3(200 * Time.deltaTime, 0, 0);
            BordsZoneDeJeu[0][0] += 200f * Time.deltaTime;
            BordsZoneDeJeu[2][0] += 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow) && IsInsideGameZone())
        {
            ZoneDeJeu.transform.position += new Vector3(0, 200 * Time.deltaTime, 0);
            BordsZoneDeJeu[1][0] += 200f * Time.deltaTime;
            BordsZoneDeJeu[3][0] += 200f * Time.deltaTime;
        }
    }

    private void MoveGameZoneClick()
    {
        if (Input.GetMouseButton(0))
        {
            if (!isDragging)
            {
                isDragging = true;
                oldMousePosition = Input.mousePosition;
                return;
            }
            Vector3 oldPosition = ZoneDeJeu.transform.position;
            Vector3 changingPosition = Input.mousePosition - oldMousePosition;
            ZoneDeJeu.transform.position += changingPosition;
            for (int i = 0; i < 4; i++)
            {
                BordsZoneDeJeu[i][0] += changingPosition[i % 2];
            }

            if (BordsZoneDeJeu[0][0] < BordsZoneDeJeu[0][1])
            {
                BordsZoneDeJeu[0][0] -= changingPosition[0];
                BordsZoneDeJeu[2][0] -= changingPosition[0];
                ZoneDeJeu.transform.position = new Vector3(oldPosition[0], ZoneDeJeu.transform.position[1], ZoneDeJeu.transform.position[2]);
            }
            if (BordsZoneDeJeu[1][0] < BordsZoneDeJeu[1][1])
            {
                BordsZoneDeJeu[1][0] -= changingPosition[1];
                BordsZoneDeJeu[3][0] -= changingPosition[1];
                ZoneDeJeu.transform.position = new Vector3(ZoneDeJeu.transform.position[0], oldPosition[1], ZoneDeJeu.transform.position[2]);
            }
            if (BordsZoneDeJeu[2][0] > BordsZoneDeJeu[2][1])
            {
                BordsZoneDeJeu[0][0] -= changingPosition[0];
                BordsZoneDeJeu[2][0] -= changingPosition[0];
                ZoneDeJeu.transform.position = new Vector3(oldPosition[0], ZoneDeJeu.transform.position[1], ZoneDeJeu.transform.position[2]);
            }
            if (BordsZoneDeJeu[3][0] > BordsZoneDeJeu[3][1])
            {
                BordsZoneDeJeu[1][0] -= changingPosition[1];
                BordsZoneDeJeu[3][0] -= changingPosition[1];
                ZoneDeJeu.transform.position = new Vector3(ZoneDeJeu.transform.position[0], oldPosition[1], ZoneDeJeu.transform.position[2]);
            }

            oldMousePosition = Input.mousePosition;
        }
        else if (isDragging)
        {
            isDragging = false;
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

    public static void Turn(Vector3 positionD, Vector3 rotationD, string ComponentName)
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
        CheckEndGameWinnerEvent.Invoke(); //affichage fenetre
        ChangePlayerSignal();
        GameObject.Find("Right" + lastPlayer).GetComponent<Button>().interactable = false;
        GameObject.Find("Left" + lastPlayer).GetComponent<Button>().interactable = false;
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
                StartPlayerTimerEvent.Invoke();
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

    public static event Action StartPlayerTimerEvent;
    public static event Action CheckEndGameWinnerEvent;

    public void StartPlayerTimer()
    {
        playerTimers[game.CurrentPlayer].StartTimer();
    }
    
    public void CheckEndGameWinner()
    {
        if (game.FindWinner() != -1)
        {
            int index = 0;
            foreach (Player player in game.ListOfPlayer)
            {
                PlayerNameEndGame[index++].text = player.Login;
            }
            EndGame.SetActive(true);
        }
    }

    void UnDisable()
    {
        StartPlayerTimerEvent -= StartPlayerTimer;
        CheckEndGameWinnerEvent -= CheckEndGameWinner;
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
