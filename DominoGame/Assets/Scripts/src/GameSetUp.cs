using NewModels;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSetUp : MonoBehaviour
{
    public GameObject DominoPrefab;
    public static GameObject ZoneDeJeu;
    //Pour chaque tableau, la première valeur est la valeur actuelle et la deuxième est la limite
    public static float[][] BordsZoneDeJeu = new float[][] {new float[] {35f, -812f}, new float[] {75f, -455f}, new float[] {-35f, 812f }, new float[] {-75f, 455f}};
    public static bool LastDominoLeftDouble = true;
    public static bool LastDominoRightDouble = true;
    public  GameObject DisplayMessage;
    public  GameObject EndGame;


    //blic static Game game;
    //new GameManager
    public static GameManager gameManager ;
    private Domino DominoV;
    private Domino FirstDominoToDisplay;

    // Players information///
    //private readonly Player player1 = new Player(10, "Joan");
    //private readonly Player player2 = new Player(11, "Elias");
    public List<TMP_Text> PlayerName;
    public  List<TMP_Text> PlayerNameEndGame;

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

    

    void Start()
    {
        DisplayMessage = GameObject.Find("Message");
        ZoneDeJeu = GameObject.Find("ZoneDeJeu");
        defaultPosition = ZoneDeJeu.transform.position;
        defaultScale = ZoneDeJeu.transform.localScale;

        

        int nbPlayer = 2;
        int nbDominoesPlayer = 7;
        gameManager = new GameManager(nbPlayer, nbDominoesPlayer);
       // OnEnable();


        int index = 0;
        foreach (Player player in gameManager.players)
        {
            PlayerName[index++].text = player.Login;
        }
        gameManager.CheckEndGameMethodEvent += CheckEndGameWinner;
        gameManager.StartGame();

        position = new Vector3(-300, 0, 0);
        int indexOfStartPlayer = gameManager.CurrentPlayerIndex;
        
        FirstDominoToDisplay = gameManager.placer.moveHistory.moveHistory[0].Domino;
        Transform ParentElement2 = ZoneDeJeu.transform;
        Vector3 position2 = new Vector3(0, 0, 0);
        DisplayDomino(FirstDominoToDisplay, position2, ParentElement2, "FirstDomino", new Vector3(0, 0, 0));
        DominoPlacement.positionLeft = new Vector3(0, 0, 0);
        DominoPlacement.positionRight = new Vector3(0, 0, 0);
        for (int n = 0; n < nbPlayer; n++)
        {
            
            GameObject obj;
            if (n != 0)
                obj = GameObject.Find("ZonePocheO"+n);
            else
                obj = GameObject.Find("ZonePoche");
            ParentElement = obj.transform;
            for (int i = 0; i < gameManager.players[n].Hand.Count; i++)
            {
                DominoV = gameManager.players[n].Hand[i];
                
                DisplayDomino(DominoV, position, ParentElement, "Domino" + n + i, new Vector3(0, 0, 0));
                position += new Vector3(100, 0, 0);
                
                gameManager.players[n].Hand[i].ComponentName = "Domino" + n + i;
            }
            position = new Vector3(-300, 0, 0);
        }
        //TODO method
        //the first domino can be put wherever we want
        //game.Gameboard.AddDominoToGameBoard(game.ListOfPlayer[indexOfStartPlayer].Hand.PlayerHand[indexOfBiggestDomino], 0);
        //game.ListOfPlayer[indexOfStartPlayer].Hand.RemoveDominoFromHand(game.ListOfPlayer[indexOfStartPlayer].Hand.PlayerHand[indexOfBiggestDomino]);
        //game.AddDominoToGameboardIHM(game.ListOfPlayer[indexOfStartPlayer].Hand.PlayerHand[indexOfBiggestDomino], PlacementSide.Left);

        UpdateDominoesLeft();
        gameManager.NextTurn();
        if (gameManager.gameIsFinish)
        {
            CheckEndGameWinner();
        }
        

        StartPlayerTimerEvent += StartPlayerTimer;
        CheckEndGameWinnerEvent += CheckEndGameWinner;

        if (gameManager.CheckWin()!=-1)  /// Appel a game a retirer
        {
            index = 0;
            foreach (Player player in gameManager.players)
            {
                PlayerNameEndGame[index++].text = player.Login;
            }
            EndGame.SetActive(true);
            StartCoroutine(ShowMessageForDuration("Player " + gameManager.CheckWin() + " won!"));
            gameManager.CurrentPlayerIndex = -1;
            SetInteractable();
        }
        else if (gameManager.PlayerBlocked(gameManager.CurrentPlayer)) //deplacer dans newmodels
        {
            if (gameManager.IsBlocked())
            {
                index = 0;
                foreach (Player player in gameManager.players)
                {
                    PlayerNameEndGame[index++].text = player.Login;
                }
                EndGame.SetActive(true);
            }
            StartCoroutine(ShowMessageForDuration("Player " + (gameManager.CurrentPlayerIndex + 1) + " blocked!"));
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
            BordsZoneDeJeu = new float[][] {new float[] {35f, -812f}, new float[] {75f, -455f}, new float[] {-35f, 812f}, new float[] {-75f, 455f}};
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
            float ScaleFactor = Math.Min(Math.Max((1f + Scroll*0.1f)*ZoneDeJeu.transform.localScale[0], 0.3f), 2f) / ZoneDeJeu.transform.localScale[0];
            
            ZoneDeJeu.transform.localScale *= ScaleFactor;
            /*Array.ForEach(BordsZoneDeJeu, x => x[0] *= ScaleFactor);

            if (BordsZoneDeJeu[0][0] <= BordsZoneDeJeu[0][1] || BordsZoneDeJeu[1][0] <= BordsZoneDeJeu[1][1] 
             || BordsZoneDeJeu[2][0] >= BordsZoneDeJeu[2][1] || BordsZoneDeJeu[3][0] >= BordsZoneDeJeu[3][1])
            {
                ZoneDeJeu.transform.localScale /= ScaleFactor;
                Array.ForEach(BordsZoneDeJeu, x => x[0] /= ScaleFactor);
            }*/

            //ZoneDeJeu.transform.position += new Vector3(Input.mousePosition[0] - ZoneDeJeu.transform.width/2, Input.mousePosition[1] - ZoneDeJeu.transform.height/2, 0);
        }
    }

    public void DeplacementZoneDeJeu()
    {
        if (Input.GetKey(KeyCode.RightArrow) && BordsZoneDeJeu[0][0] - ZoneDeJeu.transform.localScale[0]*35 > BordsZoneDeJeu[0][1])
        {
            ZoneDeJeu.transform.position += new Vector3(-200 * Time.deltaTime, 0, 0);
            BordsZoneDeJeu[0][0] -= 200f * Time.deltaTime;
            BordsZoneDeJeu[2][0] -= 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.UpArrow) && BordsZoneDeJeu[1][0] - ZoneDeJeu.transform.localScale[1]*75 > BordsZoneDeJeu[1][1])
        {
            ZoneDeJeu.transform.position += new Vector3(0, -200 * Time.deltaTime, 0);
            BordsZoneDeJeu[1][0] -= 200f * Time.deltaTime;
            BordsZoneDeJeu[3][0] -= 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftArrow) && BordsZoneDeJeu[2][0] + ZoneDeJeu.transform.localScale[0]*35 < BordsZoneDeJeu[2][1])
        {
            ZoneDeJeu.transform.position += new Vector3(200 * Time.deltaTime, 0, 0);
            BordsZoneDeJeu[0][0] += 200f * Time.deltaTime;
            BordsZoneDeJeu[2][0] += 200f * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow) && BordsZoneDeJeu[3][0] + ZoneDeJeu.transform.localScale[1]*75 < BordsZoneDeJeu[3][1])
        {
            ZoneDeJeu.transform.position += new Vector3(0, 200 * Time.deltaTime, 0);
            BordsZoneDeJeu[1][0] += 200f * Time.deltaTime;
            BordsZoneDeJeu[3][0] += 200f * Time.deltaTime;
        }
    }

    public void DisplayDomino(Domino DominoV, Vector3 position, Transform ParentElement, string nameOfDomino, Vector3 rotation)
    {

        //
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

        //inverser les cotes 
        Move lastMove = gameManager.placer.moveHistory.moveHistory[gameManager.placer.moveHistory.moveHistory.Count - 1];

        if (lastMove.Orientation == Orientation.HorizontalRight)
        {
            if (lastMove.Domino.Side2 == gameManager.grid.grid[lastMove.Row][lastMove.Col - 1])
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
            if (lastMove.Domino.Side1 == gameManager.grid.grid[lastMove.Row][lastMove.Col + 1])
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

    //private Domino FirstDomino()
    //{
    //    return game.ListOfPlayer[game.CurrentPlayer].Hand.PlayerHand[0];
    //}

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
        /*if (gameManager.finDePartie)
        {
            CheckEndGameWinner();
        }*/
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
                    //Debug.Log("la");
                    GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = true;
                }
                else
                {
                    //Debug.Log("ici");
                    GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = false;
                }
            }
        }
        /*foreach (NDomino domino in game.Gameboard.ListOfPlayedDomino)  //Domino deja joue
        {
            //TODO : Add it in a method AddDominoToGameboard
            GameObject.Find(domino.ComponentName).GetComponent<Button>().interactable = false;
        }*/
        CheckEndGameWinnerEvent.Invoke(); //affichage fenetre
        ChangePlayerSignal();
        GameObject.Find("Right" + lastPlayer).GetComponent<Button>().interactable = false;
        GameObject.Find("Left" + lastPlayer).GetComponent<Button>().interactable = false;
    }

    public static void ChangePlayerSignal()
    {
        //Debug.Log(gameManager.CurrentPlayerIndex);
        foreach (Player p in gameManager.players)
        {
            if (p.InGameId == gameManager.CurrentPlayerIndex)
            {
                GameObject signalTurn = GameObject.Find("SignalTurn" + gameManager.CurrentPlayerIndex);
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
        gameManager.CheckEndGameMethodEvent += CheckEndGameWinner;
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
        Color newColor = DisplayMessage.GetComponent<Image>().color;
        newColor.a = 255;
        DisplayMessage.GetComponent<Image>().color = newColor;
        TextMeshProUGUI textMeshProComponent = DisplayMessage.GetComponentInChildren<TextMeshProUGUI>();
        textMeshProComponent.text = text;
        yield return new WaitForSeconds(2f);
        textMeshProComponent.text = "";// Hide the text after the duration
        newColor.a = 0;
        DisplayMessage.GetComponent<Image>().color = newColor;
    }
}
