using TMPro;
using UnityEngine;

namespace Assets.Scripts.src
{
    public class Profile : MonoBehaviour
    {
        public TMP_Text Pseudo;
        private readonly string startPlayerPseudo = "Bob";
        public TMP_Text NewPseudo;

        public TMP_Text Email;
        private readonly string startPlayerEmail = "bobob@gmail.com";

        public TMP_Text InscriptionDate;
        private readonly string startPlayerInscriptionDate = "12/04/2024";

        public TMP_Text Nationality;
        private readonly string startPlayerNationality = "France";

        public void Start()
        {
            Pseudo.text = startPlayerPseudo;
            Email.text = startPlayerEmail;
            Nationality.text = startPlayerNationality;
            InscriptionDate.text = startPlayerInscriptionDate;
        }

        public void UpdateProfile()
        {
            Pseudo.text = NewPseudo.text;
        }
    }
}
