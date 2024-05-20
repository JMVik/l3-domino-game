using System;

using TMPro;

using UnityEngine;
using UnityEngine.UI;

public class ConnectionForm : MonoBehaviour
{
    public TMP_InputField LoginInput;
    public PasswordInfo PasswordInput;

    [SerializeField] private Button connectionButton;

    public event Action ConnectionButtonClicked;

    public void InputsOnValueChanged()
    {
        CheckForValidInputs();
    }

    private void CheckForValidInputs()
    {
        connectionButton.interactable = !IsThereAnyEmptyFields();
    }

    private bool IsThereAnyEmptyFields()
    {
        return string.IsNullOrWhiteSpace(LoginInput.text) ||
               string.IsNullOrWhiteSpace(PasswordInput.InputPassword.text);
    }

    public void Connect()
    {
        ConnectionButtonClicked?.Invoke();
    }
}
