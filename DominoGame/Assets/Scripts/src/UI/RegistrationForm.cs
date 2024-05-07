using System;
using System.Globalization;
using System.Text.RegularExpressions;

using TMPro;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class RegistrationForm : MonoBehaviour
{
    private static readonly DateTime MinimumDateOfBirth = new(1900, 1, 1);
    
    public TMP_InputField LoginInput;
    public TMP_InputField EmailInput;
    public TMP_Text EmailErrorText;
    public TMP_InputField BirthdayInput;
    public TMP_Text BirthdayErrorText;
    public PasswordInfo PasswordInput;
    public PasswordInfo ConfirmPasswordInput;
    public TMP_Text PasswordErrorText;

    [SerializeField] private Button registrationButton;

    public event Action RegisterButtonClicked;

    private string previousBirthdayValue = string.Empty;

    public void InputsOnValueChanged()
    {
        CheckForValidRegistration();
    }

    private void CheckForValidRegistration()
    {
        if (IsThereAnyEmptyFields() || !PasswordsAreTheSame() || !EmailIsValid() || !BirthdayIsValid())
        {
            registrationButton.interactable = false;
            if (!EmailIsValid() && EmailInput.text != string.Empty)
            {
                EmailErrorText.text = "Doit être au format +@+.##(#)";
                EmailInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-400, -7);
            }
            else
            {
                EmailErrorText.text = string.Empty;
                EmailInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-50, -7);
            }
            if (!PasswordsAreTheSame() && ConfirmPasswordInput.InputPassword.text != string.Empty)
            {
                PasswordErrorText.text = "Les mots de passe doivent être identiques";
                ConfirmPasswordInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-530, -7);
            }
            else
            {
                PasswordErrorText.text = string.Empty;
                ConfirmPasswordInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-50, -7);
            }
            if (!BirthdayIsValid())
            {
                if (BirthdayInput.text.Length < 10)
                {
                    if (BirthdayInput.text == string.Empty)
                        BirthdayErrorText.text = string.Empty;
                    else
                        BirthdayErrorText.text = "La date de naissance doit être au format jj/mm/aaaa";
                }
                else
                    BirthdayErrorText.text = "Il faut avoir au moins 7 ans";
            }
            else
                BirthdayErrorText.text = string.Empty;
            return;
        }

        registrationButton.interactable = true;
    }

    private bool IsThereAnyEmptyFields()
    {
        return string.IsNullOrWhiteSpace(LoginInput.text) || 
               string.IsNullOrWhiteSpace(EmailInput.text) ||
               string.IsNullOrWhiteSpace(BirthdayInput.text) ||
               string.IsNullOrWhiteSpace(PasswordInput.InputPassword.text) ||
               string.IsNullOrWhiteSpace(ConfirmPasswordInput.InputPassword.text);
    }

    private bool PasswordsAreTheSame()
    {
        return PasswordInput.InputPassword.text.Equals(ConfirmPasswordInput.InputPassword.text);
    }

    private bool EmailIsValid()
    {
        return Regex.IsMatch(EmailInput.text, @"^([\w\.\-]+)@([\w\-]+)((\.([a-z]){2,3})+)$");
    }

    private bool BirthdayIsValid()
    {
        if (BirthdayInput.text.Length != 10) return false;
        if (!DateTime.TryParseExact(BirthdayInput.text, "dd/MM/yyyy", null, DateTimeStyles.None, out DateTime datetime)) return false;
        return datetime >= MinimumDateOfBirth;
    }

    public void BirthdayInputOnValueChanged(string input)
    {
        // Désactive l'écouteur pour éviter les boucles infinies
        BirthdayInput.onValueChanged.RemoveListener(BirthdayInputOnValueChanged);

        // Enlever les "/" de la chaîne actuelle
        string inputWithoutSlash = input.Replace("/", string.Empty);

        // Formatter la date si la longueur est de 2 ou 5
        if (inputWithoutSlash.Length == 2)
        {
            if (previousBirthdayValue.Length < input.Length)
            {
                string formattedInput = inputWithoutSlash.Insert(2, "/");
                BirthdayInput.text = formattedInput;
            }
            else
            {
                string formattedInput = input.Remove(input.Length - 1);
                BirthdayInput.text = formattedInput;
            }
            BirthdayInput.stringPosition = BirthdayInput.text.Length;
        }
        else if (inputWithoutSlash.Length == 4)
        {
            if (previousBirthdayValue.Length < input.Length)
            {
                string formattedInput = inputWithoutSlash.Insert(2, "/").Insert(5, "/");
                BirthdayInput.text = formattedInput;
            }
            else
            {
                string formattedInput = input.Remove(input.Length - 1);
                BirthdayInput.text = formattedInput;
            }
            BirthdayInput.stringPosition = BirthdayInput.text.Length;
        }

        // Réactive l'écouteur
        BirthdayInput.onValueChanged.AddListener(BirthdayInputOnValueChanged);

        previousBirthdayValue = BirthdayInput.text;
        CheckForValidRegistration();
    }


    public void Register()
    {
        RegisterButtonClicked?.Invoke();
    }
}
