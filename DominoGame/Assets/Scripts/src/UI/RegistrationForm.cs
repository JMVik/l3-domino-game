using System;
using System.Globalization;
using System.Text.RegularExpressions;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class RegistrationForm : MonoBehaviour
{
    private static readonly DateTime MinimumDateOfBirth = new(1930, 1, 1);
    
    public TMP_InputField LoginInput;
    public TMP_InputField EmailInput;
    public TMP_InputField BirthdayInput;
    public PasswordInfo PasswordInput;
    public PasswordInfo ConfirmPasswordInput;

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
        return Regex.IsMatch(EmailInput.text, @"^([\w\.\-]+)@([\w\-]+)((\.(\w){2,3})+)$");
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
        if (string.IsNullOrWhiteSpace(input)) return;
        if (input.Length == 2 || input.Length == 5)
        {
            if (previousBirthdayValue.Length < input.Length)
            {
                input += "/";
                BirthdayInput.text = input;
                BirthdayInput.stringPosition = input.Length;
            }
            else
            {
                input = input.Remove(input.Length - 1);
                BirthdayInput.text = input;
                BirthdayInput.stringPosition = input.Length;
            }
        }
        previousBirthdayValue = input;
        CheckForValidRegistration();
    }

    public void Register()
    {
        RegisterButtonClicked?.Invoke();
    }
}
