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
    [SerializeField] private UpdateProfileForm updateProfileForm;

    private IClient client;

    private void OnEnable()
    {
        client = Networking.Instance.GetClient();
        SetUpProfile(client.User!);
    }

    private void SetUpProfile(UserDto user)
    {
        loginText.text = user.Login;
        emailText.text = user.Email;
        nationalityText.text = user.Nationality ?? string.Empty;
        signupText.text = user.DateSignup;
        updateProfileForm.SetUp(user);
    }

    public void ApplyModifications()
    {
        if (NeedToSendUpdate())
        {
            //TODO: nationalité / email ?
            client.AddToSendQueue(MessageFrameBuilder.UpdateProfileFrame(new UpdateProfileDto
            {
                Login = updateProfileForm.LoginInputField.text
            }));
        }
    }

    private bool NeedToSendUpdate()
    {
        //TODO: ajouter d'autre verifs
        return !client.User.Login.Equals(updateProfileForm.LoginInputField.text);
    }
}
