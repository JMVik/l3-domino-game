using TMPro;
using UnityEngine;

namespace Assets.Scripts.src
{
    public class ProfileOld : MonoBehaviour
    {
        public TMP_Text Pseudo;
        private readonly string startPlayerPseudo = "Bob";
        public TMP_InputField NewPseudo;

        public TMP_Text Email;
        private readonly string startPlayerEmail = "bobob@gmail.com";

        public TMP_Text InscriptionDate;
        private readonly string startPlayerInscriptionDate = "12/04/2024";

        public TMP_Text Nationality;
        private readonly string startPlayerNationality = "France";

        public TMP_Dropdown NationalityDropdown;

        public void Start()
        {
            Pseudo.text = startPlayerPseudo;
            Email.text = startPlayerEmail;
            Nationality.text = startPlayerNationality;
            InscriptionDate.text = startPlayerInscriptionDate;
        }

        public void UpdateProfile()
        {
            if (!string.IsNullOrWhiteSpace(NewPseudo.text)) 
            {
                Pseudo.text = NewPseudo.text;
            }
            Nationality.text = NationalityDropdown.captionText.text;
        }
    }
}
