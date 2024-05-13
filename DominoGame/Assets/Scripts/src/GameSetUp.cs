using NewModels;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public delegate void ChangeTurnEvent(); //TODO modifier ca pour changer 

public class GameSetUp : MonoBehaviour
{
    public event ChangeTurnEvent ChangeTurnEvent;
    public GameObject DominoPrefab;
    public static GameObject ZoneDeJeu;
    //Pour chaque tableau, la première valeur est la valeur actuelle et la deuxième est la limite
    public static float[][] BordsZoneDeJeu = new float[][] { new float[] { 35f, -812f }, new float[] { 75f, -455f }, new float[] { -35f, 812f }, new float[] { -75f, 455f } };
    public static bool LastDominoLeftDouble = true;
    public static bool LastDominoRightDouble = true;
    public GameObject DisplayMessage;
    public GameObject EndGame;

    private int totalDominoAlreadyDisplayed = 0;

    //new GameManager
    public static GameManager gameManager;
    private Domino DominoV;
    private Domino FirstDominoToDisplay;

    // Players information///
    public List<TMP_Text> PlayerName;
    public List<TMP_Text> PlayerNameEndGame;

    public Transform ParentElement;
    private Vector3 position;

    // Default position
    private Vector3 defaultPosition;
    private Vector3 defaultScale;

    // List of GameObject where it is not allowed to move the game board
    public List<GameObject> NoMouvementGameObject;

    //Last player to play
    public static int lastPlayer;

    public GameTimer gameTimer;

    public List<PlayerTimer> playerTimers;


    private void SavePlayerName()
    {
        //use to display message and ranking
        int index = 0;
        foreach (Player player in gameManager.players)
        {
            PlayerName[index++].text = player.Login;
        }
    }

    private void EnableEvent()
    {
        //use to display the ranking when there is a winner
        gameManager.CheckEndGameMethodEvent += CheckEndGameWinner;
        gameManager.StartPlayerTimerEvent += StartPlayerTimer;
        gameManager.DisplayHandMethodEvent += UpdateHand;
        //ChangeTurnEvent += SetInteractable;

    }

    //TODO : Call it
    private void DisableEvent()
    {
        //use to display the ranking when there is a winner
        gameManager.CheckEndGameMethodEvent += CheckEndGameWinner;
        gameManager.StartPlayerTimerEvent += StartPlayerTimer;
        gameManager.DisplayHandMethodEvent -= UpdateHand;
        //ChangeTurnEvent -= SetInteractable;
    }

    public void PlayerHandInitialization() //TODO : once we can play on multiple client this need to only initialize the player in front of the desktop
    {
        //use to place the domino of each hand of player correctly on the screen 
        for (int n = 0; n < gameManager.players.Count; n++)
        {

            GameObject obj;
            if (n != 0)
                obj = GameObject.Find("ZonePocheO" + n);
            else
                obj = GameObject.Find("ZonePoche");
            ParentElement = obj.transform;
            for (int i = 0; i < gameManager.players[n].Hand.Count; i++)
            {
                DominoV = gameManager.players[n].Hand[i];

                DisplayDomino(DominoV, position, ParentElement, "Domino" + n + i, new Vector3(0, 0, 0));
                position += new Vector3(100, 0, 0);

                gameManager.players[n].Hand[i].ComponentName = "Domino" + n + i;
                totalDominoAlreadyDisplayed ++;
            }
            position = new Vector3(-300, 0, 0);
        }
    }

    public void UpdateHand() //TODO : once we can play on multiple client this need to only initialize the player in front of the desktop
    {
        //use to place the domino of each hand of player correctly on the screen 
        
        GameObject obj;
        int n = (gameManager.CurrentPlayerIndex+ gameManager.players.Count) %gameManager.players.Count;
        if (n != 0)
            obj = GameObject.Find("ZonePocheO" + n);
        else
            obj = GameObject.Find("ZonePoche");
        ParentElement = obj.transform;

        foreach (Transform child in ParentElement)
        {
            if (child.name.Contains("Domino"))
            {
                GameObject.Destroy(child.gameObject);
            }
        }

        for (int i = 0; i < gameManager.players[n].Hand.Count; i++)
        {
            DominoV = gameManager.players[n].Hand[i];

            DisplayDomino(DominoV, position, ParentElement, "Domino" + n + (i+ totalDominoAlreadyDisplayed) , new Vector3(0, 0, 0));
            position += new Vector3(100, 0, 0);

            gameManager.players[n].Hand[i].ComponentName = "Domino" + n + (i + totalDominoAlreadyDisplayed);
            totalDominoAlreadyDisplayed++;
        }
        position = new Vector3(-300, 0, 0);
        
    }

    private void PlayFirstDomino()
    {
        //the first domino is played automaticaly 
        Transform ParentElement2 = ZoneDeJeu.transform;
        Vector3 position2 = new Vector3(0, 0, 0);
        FirstDominoToDisplay = gameManager.placer.moveHistory.moveHistory[0].Domino;
        DisplayDomino(FirstDominoToDisplay, position2, ParentElement2, "FirstDomino", new Vector3(0, 0, 0));
        gameManager.NextTurn();
    }

    void Start()
    {
        //locate element
        DisplayMessage = GameObject.Find("Message");
        ZoneDeJeu = GameObject.Find("ZoneDeJeu");
        defaultPosition = ZoneDeJeu.transform.position;
        defaultScale = ZoneDeJeu.transform.localScale;

        //TODO : nbPlayer et nbDominoesPlayer doivent etre automatise dans Unity
        int nbPlayer = 2;
        int nbDominoesPlayer = 7;

        //initialization of a new GameManager
        gameManager = new GameManager(nbPlayer, nbDominoesPlayer);
        gameManager.StartGame(); // initialize the game
        SavePlayerName(); //save the player name for the message and raking display
        EnableEvent(); //event to display the event when someone has won

        //Hand display and first domino display
        position = new Vector3(-300, 0, 0);
        PlayFirstDomino();
        DominoPlacement.positionLeft = new Vector3(0, 0, 0);
        DominoPlacement.positionRight = new Vector3(0, 0, 0);
        DominoPlacement.CurrentDirectionLeft = "Left";
        DominoPlacement.CurrentDirectionRight = "Right";
        PlayerHandInitialization();

        //display the remaining domino in hand
        UpdateDominoesLeft();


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
            BordsZoneDeJeu = new float[][] { new float[] { 35f, -812f }, new float[] { 75f, -455f }, new float[] { -35f, 812f }, new float[] { -75f, 455f } };
        }

        ScrollManagement();

        DeplacementZoneDeJeu();
    }

    public void ScrollManagement()
    {
        float Scroll = Input.mouseScrollDelta.y;
        if (Scroll != 0)
        {
            // Calculer le changement d'échelle en fonction de la vitesse de zoom
            float ScaleFactor = Math.Min(Math.Max((1f + Scroll * 0.1f) * ZoneDeJeu.transform.localScale[0], 0.3f), 2f) / ZoneDeJeu.transform.localScale[0];

            ZoneDeJeu.transform.localScale *= ScaleFactor;
        }
    }

    public void DeplacementZoneDeJeu()
    {
        if (Input.GetKey(KeyCode.RightArrow) && BordsZoneDeJeu[0][0] - ZoneDeJeu.transform.localScale[0] * 35 > BordsZoneDeJeu[0][1])
        {
            ZoneDeJeu.transform.position += new Vector3(-200 * Time.deltaTime, 0, 0);
            BordsZoneDeJeu[0][0] -= 200f * Time.deltaTime;
            BordsZoneDeJeu[2][0] -= 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.UpArrow) && BordsZoneDeJeu[1][0] - ZoneDeJeu.transform.localScale[1] * 75 > BordsZoneDeJeu[1][1])
        {
            ZoneDeJeu.transform.position += new Vector3(0, -200 * Time.deltaTime, 0);
            BordsZoneDeJeu[1][0] -= 200f * Time.deltaTime;
            BordsZoneDeJeu[3][0] -= 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftArrow) && BordsZoneDeJeu[2][0] + ZoneDeJeu.transform.localScale[0] * 35 < BordsZoneDeJeu[2][1])
        {
            ZoneDeJeu.transform.position += new Vector3(200 * Time.deltaTime, 0, 0);
            BordsZoneDeJeu[0][0] += 200f * Time.deltaTime;
            BordsZoneDeJeu[2][0] += 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow) && BordsZoneDeJeu[3][0] + ZoneDeJeu.transform.localScale[1] * 75 < BordsZoneDeJeu[3][1])
        {
            ZoneDeJeu.transform.position += new Vector3(0, 200 * Time.deltaTime, 0);
            BordsZoneDeJeu[1][0] += 200f * Time.deltaTime;
            BordsZoneDeJeu[3][0] += 200f * Time.deltaTime;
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
        //TODO : refactoring de ca
        //inverser les cotes 
        Move lastMove = gameManager.placer.moveHistory.moveHistory[gameManager.placer.moveHistory.moveHistory.Count - 1];
        
        if (lastMove.Orientation == Orientation.HorizontalRight)
        {
            if (lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row][lastMove.Col - 1]
                || lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row + 1][lastMove.Col]
                || lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row - 1][lastMove.Col])
            {
                number1Image.sprite = number2Sprite;
                number2Image.sprite = number1Sprite;
            }
            else
            {
                number1Image.sprite = number1Sprite;
                number2Image.sprite = number2Sprite;
            }
        }
        else if (lastMove.Orientation == Orientation.HorizontalLeft)
        {
            if (lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row][lastMove.Col + 1]
                || lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row + 1][lastMove.Col]
                || lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row - 1][lastMove.Col])
            {
                number1Image.sprite = number2Sprite;
                number2Image.sprite = number1Sprite;
            }
            else
            {
                number1Image.sprite = number1Sprite;
                number2Image.sprite = number2Sprite;
            }
        }
        else if (lastMove.Orientation == Orientation.VerticalUp)
        {
            if (lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row + 1][lastMove.Col]
                || lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row][lastMove.Col + 1]
                || lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row][lastMove.Col - 1])
            {
                number1Image.sprite = number2Sprite;
                number2Image.sprite = number1Sprite;
            }
            else
            {
                number1Image.sprite = number1Sprite;
                number2Image.sprite = number2Sprite;
            }
        }
        else if (lastMove.Orientation == Orientation.VerticalDown)
        {
            if (lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row-1][lastMove.Col]
                || lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row][lastMove.Col + 1]
                || lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row][lastMove.Col - 1])
            {
                number1Image.sprite = number2Sprite;
                number2Image.sprite = number1Sprite;
            }
            else
            {
                number1Image.sprite = number1Sprite;
                number2Image.sprite = number2Sprite;
            }
        }

    }

    public static void UpdateDominoesLeft()
    {
        GameObject dominoesLeft;
        for (int i = 1; i < gameManager.players.Count; i++)
        {

            dominoesLeft = GameObject.Find("DominoesRestO" + i);
            TextMeshProUGUI textMeshProComponent = dominoesLeft.GetComponent<TextMeshProUGUI>();
            textMeshProComponent.text = gameManager.players[i].Hand.Count.ToString();
        }
    }

    public static void Turn(Vector3 positionD, Vector3 rotationD, string ComponentName)
    {
        GameObject domObject = GameObject.Find(ComponentName);
        domObject.transform.SetParent(ZoneDeJeu.transform);
        domObject.transform.localPosition = positionD;
        domObject.transform.localRotation = Quaternion.Euler(rotationD);
        gameManager.NextTurn();
        SetInteractable();
        UpdateDominoesLeft();

    }

    public static void SetInteractable()
    {
        foreach (Player player in gameManager.players)
        {
            foreach (Domino domino in player.Hand)
            {

                if (player.InGameId == gameManager.CurrentPlayerIndex)
                {
                    GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = true;
                }
                else
                {
                    GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = false;
                }
            }
        }
        ChangePlayerSignal();
        //GameObject.Find("Right" + lastPlayer).GetComponent<Button>().interactable = false;
        //GameObject.Find("Left" + lastPlayer).GetComponent<Button>().interactable = false;
        ChangeActiveIfNotNull("LeftL");
        ChangeActiveIfNotNull("RightL");
        ChangeActiveIfNotNull("DownL");
        ChangeActiveIfNotNull("UpL");
        ChangeActiveIfNotNull("LeftR");
        ChangeActiveIfNotNull("RightR");
        ChangeActiveIfNotNull("DownR");
        ChangeActiveIfNotNull("UpR");
    }
    public static void ChangeActiveIfNotNull(string goName) 
    {
        GameObject go = GameObject.Find(goName);
        if(go!=null)
            go.SetActive(false);
    }
    public static void ChangePlayerSignal()
    {
        foreach (Player p in gameManager.players)
        {
            if (p.InGameId == gameManager.CurrentPlayerIndex)
            {
                GameObject signalTurn = GameObject.Find("SignalTurn" + gameManager.CurrentPlayerIndex);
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


    public void StartPlayerTimer()
    {
        playerTimers[gameManager.CurrentPlayerIndex].StartTimer();
    }

    public void CheckEndGameWinner()
    {
        if (gameManager.gameIsFinish)
        {
            int index = 0;
            foreach (Player player in gameManager.players)
            {
                PlayerNameEndGame[index++].text = player.Login;
            }
            EndGame.SetActive(true);
        }
    }

    public void QuitterJeu()
    {
        SceneManager.LoadScene(1);
        DisableEvent();
    }
}
