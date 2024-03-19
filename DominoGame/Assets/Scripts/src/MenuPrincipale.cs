using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;
using DominoCommon.com.domino.common.Scripts;
using System.Net;
using System.Net.Sockets;

public class MenuPrincipale : MonoBehaviour
{
    public static MenuPrincipale Instance;
    public static int DataBufferSize = 4096;
    public string Ip = "127.0.0.1";
    public int Port = 21001;
    public int MyId = 0;
    public TCP Tcp;

    public TMP_InputField EmailInputInscription;
    public TMP_InputField PasswordInputInscription;
    public TMP_InputField PseudoInput;
    public TMP_InputField DateDeNaissanceInput;
    public TMP_InputField EmailInputConnexion;
    public TMP_InputField PasswordInputConnexion;
    public TMP_Text ErrorMessage;
    public Button SInscrire;
    public Button SeConnecter;
    public Button toggleShowPasswordInscription;
    public Button toggleShowPasswordConnexion;
    public Sprite VisibleSprite;
    public Sprite HiddenSprite;
    private string previousValue = "";
    private bool ShowPasswordConnexion;
    private bool ShowPasswordInscription;
    private Image ShowPasswordSpriteInscription;
    private Image ShowPasswordSpriteConnexion;
    private User UserI;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Debug.Log("L'instance existe déjà, destruction de l'objet");
            Destroy(this);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        Tcp = new TCP();
        SInscrire.enabled= false;
        SeConnecter.enabled= false;
        ShowPasswordInscription = false;
        toggleShowPasswordInscription.onClick.AddListener(TogglePasswordVisibilityInscription);
        ShowPasswordSpriteInscription = toggleShowPasswordInscription.GetComponent<Image>();
        ShowPasswordConnexion = false;
        toggleShowPasswordConnexion.onClick.AddListener(TogglePasswordVisibilityConnexion);
        ShowPasswordSpriteConnexion = toggleShowPasswordConnexion.GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        InscriptionValide();
        ConnexionValide();
        
    }
    private void ConnexionValide()
    {
        //Bouton coneexion check valide
        if (!String.IsNullOrWhiteSpace(EmailInputConnexion.text) &&
           !String.IsNullOrWhiteSpace(PasswordInputConnexion.text)
           )
        {
            SeConnecter.GetComponent<Image>().color = new Color(100f / 255f, 255f / 255f, 142f / 255f);
            SeConnecter.enabled = true;
        }
        else
        {
            SeConnecter.GetComponent<Image>().color = new Color(170f / 255f, 170f / 255f, 170f / 255f);
            SeConnecter.enabled = false;
        }
    }
    private void InscriptionValide()
    {
        //Bouton inscription check valide
        if (!String.IsNullOrWhiteSpace(EmailInputInscription.text) &&
           !String.IsNullOrWhiteSpace(PasswordInputInscription.text) &&
           !String.IsNullOrWhiteSpace(PseudoInput.text) &&
           !String.IsNullOrWhiteSpace(DateDeNaissanceInput.text)
           )
        {
            SInscrire.GetComponent<Image>().color = new Color(100f / 255f, 255f / 255f, 142f / 255f);
            SInscrire.enabled = true;
        }
        else
        {
            SInscrire.GetComponent<Image>().color = new Color(170f / 255f, 170f / 255f, 170f / 255f);
            SInscrire.enabled = false;
        }
    }

    public void ConnectToServer()
    {

    }

    public class TCP
    {
        public TcpClient socket;

        private NetworkStream Stream;
        private byte[] ReceiveBuffer;

        public void Connect()
        {
            socket = new TcpClient
            {
                ReceiveBufferSize = DataBufferSize,
                SendBufferSize = DataBufferSize
            };

            ReceiveBuffer = new byte[DataBufferSize];
            socket.BeginConnect(Instance.Ip, Instance.Port, ConnectCallback, socket);
        }

        private void ConnectCallback(IAsyncResult _result)
        {
            socket.EndConnect(_result);

            if (!socket.Connected)
            {
                return;
            }

            Stream = socket.GetStream();

            Stream.BeginRead(ReceiveBuffer, 0 , DataBufferSize, ReceiveCallback, null);
        }

        private void ReceiveCallback(IAsyncResult _result)
        {
            try
            {
                int _byteLength = Stream.EndRead(_result);
                if (_byteLength <= 0)
                {
                    //TODO déconnexion
                    return;
                }

                byte[] _data = new byte[_byteLength];
                Array.Copy(ReceiveBuffer, _data, _byteLength);

                //TODO Gérer les données
                Stream.BeginRead(ReceiveBuffer, 0, DataBufferSize, ReceiveCallback, null);
            }
            catch
            {
                //TODO déconnexion
            }
        }
    }

    public void Connexion()
    {
        SceneManager.LoadScene(1);
    }
    
    public void Inscripiton()
    {
        ClearInscription();
    }
    private void ClearInscription()
    {
        EmailInputInscription.text="";
        PasswordInputInscription.text="";
        PseudoInput.text = "";
        DateDeNaissanceInput.text = "";
    }
    
    public void Deconnexion()
    {
        SceneManager.LoadScene(0);
    }

    public void Jouer()
    {
        SceneManager.LoadScene(2);
    }

    public void QuitterJeu()
    {
        SceneManager.LoadScene(1);
    }
    public void Quitter()
    {
        Application.Quit();
    }

    public void DateFormat()
    {
        string input = DateDeNaissanceInput.text;
        if (!String.IsNullOrEmpty(input))
        {
            if ((input.Length == 2 || input.Length == 5) && previousValue.Length < input.Length)
            {
                input += "/";
                DateDeNaissanceInput.text = input;
                DateDeNaissanceInput.stringPosition = input.Length;
            }
        }
        previousValue = input;
    }

    public void TogglePasswordVisibilityInscription()
    {
        ShowPasswordInscription = !ShowPasswordInscription;
        if (ShowPasswordInscription)
        {
            PasswordInputInscription.contentType = TMP_InputField.ContentType.Standard;
            ShowPasswordSpriteInscription.sprite = VisibleSprite;
        }
        else
        {
            PasswordInputInscription.contentType = TMP_InputField.ContentType.Password;
            ShowPasswordSpriteInscription.sprite = HiddenSprite;
        }
        PasswordInputInscription.ForceLabelUpdate();
    }

    public void TogglePasswordVisibilityConnexion()
    {
        ShowPasswordConnexion = !ShowPasswordConnexion;
        if (ShowPasswordConnexion)
        {
            PasswordInputConnexion.contentType = TMP_InputField.ContentType.Standard;
            ShowPasswordSpriteConnexion.sprite = VisibleSprite;
        }
        else
        {
            PasswordInputConnexion.contentType = TMP_InputField.ContentType.Password;
            ShowPasswordSpriteConnexion.sprite = HiddenSprite;
        }
        PasswordInputConnexion.ForceLabelUpdate();
    }
}
