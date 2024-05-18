using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;

using TMPro;

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.Localization.Settings;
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

    private Dictionary<string, Dictionary<string, string>> messages =
        new Dictionary<string, Dictionary<string, string>>()
        {
            { "en", new Dictionary<string, string>()
                {
                    { "email_format_error", "Must be in the format +@+.##(#)" },
                    { "password_match_error", "Passwords must match" },
                    {"birthday_format_error", "Birthday must be in the format dd/mm/yyyy"},
                    {"birthday_age_error", "Must be at least 7 years old"}
                }
            },
            { "es", new Dictionary<string, string>()
                {
                    { "email_format_error", "Debe estar en el formato +@+.##(#)" },
                    { "password_match_error", "Las contraseñas deben coincidir" },
                    {"birthday_format_error", "La fecha de naicmiento debe estar en el formato dd/mm/aaaa"},
                    {"birthday_age_error", "Debe tener al menos 7 años"}
                }
                
            },
            { "fr-FR", new Dictionary<string, string>()
                {
                    { "email_format_error", "Doit être au format +@+.##(#)" },
                    { "password_match_error", "Les mots de passe doivent être identiques" },
                    {"birthday_format_error", "La date de naissance doit être au format jj/mm/aaaa"},
                    {"birthday_age_error", "Il faut avoir au moins 7 ans"}
                }
            },
            { "de", new Dictionary<string, string>()
                {
                    { "email_format_error", "Muss im Format +@+.##(#) sein" },
                    { "password_match_error", "Passwörter müssen übereinstimmen" },
                    {"birthday_format_error", "Geburtsdatum muss im Format tt/mm/jjjj sein"},
                    {"birthday_age_error", "Muss mindestens 7 Jahre alt sein"}
                }
            }
        };

    private string GetTranslation(string key)
    {
        string currentLanguageCode = LocalizationSettings.SelectedLocale.Identifier.Code;
        if (messages.ContainsKey(currentLanguageCode) && messages[currentLanguageCode].ContainsKey(key))
        {
            return messages[currentLanguageCode][key];
        }
        return key; // Default to the key if the translation is not found
    }
    public void InputsOnValueChanged()
    {
        CheckForValidRegistration();
    }

    /*private void CheckForValidRegistration()
    {
        if (IsThereAnyEmptyFields() || !PasswordsAreTheSame() || !EmailIsValid() || !BirthdayIsValid())
        {
            registrationButton.interactable = false;
            if (!EmailIsValid() && EmailInput.text != string.Empty)
            {
                EmailErrorText.text = GetTranslation("email_format_error");
                EmailInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-400, -7);
            }
            else
            {
                EmailErrorText.text = string.Empty;
                EmailInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-50, -7);
            }
            if (!PasswordsAreTheSame() && ConfirmPasswordInput.InputPassword.text != string.Empty)
            {
                PasswordErrorText.text = GetTranslation("password_match_error");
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
                        BirthdayErrorText.text = GetTranslation("birthday_format_error");
                }
                else
                    BirthdayErrorText.text = GetTranslation("birthday_age_error");
            }
            else
                BirthdayErrorText.text = string.Empty;
            return;
        }

        registrationButton.interactable = true;
    }*/
    
    private void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
    }

    private void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void OnLocaleChanged(UnityEngine.Localization.Locale locale)
    {
        UpdateErrorMessages();
    }
    private void CheckForValidRegistration()
    {
        UpdateErrorMessages();
        
        if (IsThereAnyEmptyFields() || !PasswordsAreTheSame() || !EmailIsValid() || !BirthdayIsValid())
        {
            registrationButton.interactable = false;
            return;
        }

        registrationButton.interactable = true;
    }

    private void UpdateErrorMessages()
    {
        if (!EmailIsValid() && EmailInput.text != string.Empty)
        {
            EmailErrorText.text = GetTranslation("email_format_error");
            EmailInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-400, -7);
        }
        else
        {
            EmailErrorText.text = string.Empty;
            EmailInput.transform.Find("Text Area").GetComponent<RectTransform>().offsetMax = new Vector2(-50, -7);
        }

        if (!PasswordsAreTheSame() && ConfirmPasswordInput.InputPassword.text != string.Empty)
        {
            PasswordErrorText.text = GetTranslation("password_match_error");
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
                    BirthdayErrorText.text = GetTranslation("birthday_format_error");
            }
            else
            {
                BirthdayErrorText.text = GetTranslation("birthday_age_error");
            }
        }
        else
        {
            BirthdayErrorText.text = string.Empty;
        }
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

    public void BirthdayInputOnValueChanged()
    {
        string input = BirthdayInput.text;
        if (input == previousBirthdayValue) return;
        if (input.Length == 2 || input.Length == 5)
        {
            if (previousBirthdayValue.Length < input.Length)
            {
                input += "/";
                previousBirthdayValue = input;
                BirthdayInput.text = input;
                BirthdayInput.stringPosition = input.Length;
            }
            else
            {
                input = input.Remove(input.Length - 1, 1);
                previousBirthdayValue = input;
                BirthdayInput.text = input;
                BirthdayInput.stringPosition = input.Length;
            }
        }
        CheckForValidRegistration();
    }


    public void Register()
    {
        RegisterButtonClicked?.Invoke();
    }
}
