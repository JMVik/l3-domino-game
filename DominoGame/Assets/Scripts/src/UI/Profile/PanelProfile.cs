using System.Collections.Generic;

using DominoCommon.com.domino.common.Scripts.Networking.Dto;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;
using DominoCommon.com.domino.common.Scripts.Networking.Frame.MessageFrame;

using TMPro;

using UnityEngine;

public class PanelProfile : MonoBehaviour
{
    [SerializeField] private TMP_Text loginText;
    [SerializeField] private TMP_Text emailText;
    [SerializeField] private TMP_Text nationalityText;
    [SerializeField] private TMP_Text signupText;
    [SerializeField] private TMP_Text birthdateText;
    [SerializeField] private UpdateProfileForm updateProfileForm;

    private IClient client;

    private void OnEnable()
    {
        client = Networking.Instance.GetClient();
        client.EventHandlers.GetInfoProfileResponseEvent += GetInfoProfileCallback;
        client.AddToSendQueue(MessageFrameBuilder.GetInfoProfileFrame());
    }

    private void OnDisable()
    {
        client.EventHandlers.GetInfoProfileResponseEvent -= GetInfoProfileCallback;
    }

    private void GetInfoProfileCallback(ResponseObjectDto<InfoProfileDto> dto)
    {
        if (dto.OkResult)
        {
            SetUpProfile(dto.Object.User);
        }
    }

    private void SetUpProfile(UserDto user)
    {
        loginText.text = user.Login;
        emailText.text = user.Email;
        nationalityText.text = user.Nationality ?? string.Empty;
        signupText.text = user.DateSignup;
        birthdateText.text = user.BirthDate;
        updateProfileForm.SetUp(user);
    }

    public void ApplyModifications()
    {
        if (!NeedToSendUpdate())
        {
            return;
        }
        
        string nationality = updateProfileForm.NationalityDropDown.options[updateProfileForm.NationalityDropDown.value].text;
        client.AddToSendQueue(new List<MessageFrame>
        {
            MessageFrameBuilder.UpdateProfileFrame(new UpdateProfileDto
            {
                Login = updateProfileForm.LoginInputField.text,
                Nationality = nationality,
                Birthdate = updateProfileForm.BirthDateInputField.text
            }),
            MessageFrameBuilder.GetInfoProfileFrame()
        });
    }

    private bool NeedToSendUpdate()
    {
        string nationality = updateProfileForm.NationalityDropDown.options[updateProfileForm.NationalityDropDown.value].text;
        string clientNationality = client.User.Nationality;

        bool nationalityChange = (string.IsNullOrWhiteSpace(clientNationality) && !string.IsNullOrWhiteSpace(nationality)) ||
                                 (!string.IsNullOrWhiteSpace(clientNationality) && (string.IsNullOrWhiteSpace(nationality) || !clientNationality.Equals(nationality)));

        return !client.User.Login.Equals(updateProfileForm.LoginInputField.text) ||
               nationalityChange ||
               !client.User.BirthDate.Equals(updateProfileForm.BirthDateInputField.text);
    }
}
