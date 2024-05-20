using DominoCommon.com.domino.common.Scripts.Networking.Dto.User;

using TMPro;

using UnityEngine;

public class PanelProfile : MonoBehaviour
{
    [SerializeField] private TMP_Text loginText;
    [SerializeField] private TMP_Text emailText;
    [SerializeField] private TMP_Text nationalityText;
    [SerializeField] private TMP_Text signupText;

    private void OnEnable()
    {
        SetUpProfile(Networking.Instance.GetClient().User!);
    }

    private void SetUpProfile(UserDto user)
    {
        loginText.text = user.Login;
        emailText.text = user.Email;
        nationalityText.text = user.Nationality ?? string.Empty;
        signupText.text = user.DateSignup;
    }
}
