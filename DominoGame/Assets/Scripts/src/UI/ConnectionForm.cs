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

    private void Start()
    {
        LoginInput.onSubmit.AddListener(OnSubmit);
        PasswordInput.InputPassword.onSubmit.AddListener(OnSubmit);

        LoginInput.onValueChanged.AddListener(delegate { InputsOnValueChanged(); });
        PasswordInput.InputPassword.onValueChanged.AddListener(delegate { InputsOnValueChanged(); });

        CheckForValidInputs();
    }

    private void OnDestroy()
    {
        LoginInput.onSubmit.RemoveListener(OnSubmit);
        PasswordInput.InputPassword.onSubmit.RemoveListener(OnSubmit);
    }

    private void OnSubmit(string text)
    {
        if (!IsThereAnyEmptyFields())
        {
            Connect();
        }
    }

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
