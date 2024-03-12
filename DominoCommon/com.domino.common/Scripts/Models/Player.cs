using System;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace Models
{
    public class Player
    {
        //constant
        private int minimumAge = 0;

        private int age;

        public static int PlayerGeneralId { get; private set; }
        public int IdPlayer { get; private set; }
        public string Login { get; private set; }
        public Avatar PlayerAvatar { get; private set; }
        public Role PlayerRole { get; private set;}
        public static int TourneyGeneralId { get; set; }
        public int TourneyId { get; set; }
        public DateTime DeletionDate { get; private set; }
        public DateTime InscriptionDate { get; private set; }
        public DateTime LastLogin { get; private set; }
        public int Level { get; set; } = 10000;
        public int PlayerRanking { get; set; }
        public Hand Hand { get; set; }
        public int InGameId { get; set; }

        //Called when a new player sign up
        //Default Role is player
        public Player(string login, Avatar avatar, int age, Role playerRole=Role.Player)
        {
            IdPlayer = PlayerGeneralId++;
            //TODO login unicity checking
            Login = login;
            //We'll have some image of avatar. Once we've clicked on one it will automatically
            //assign a value to the parameter avatar using the enum
            PlayerAvatar = avatar;
            PlayerRole = playerRole;
            Hand = new Hand();
            SetAge(age);
            RegisterInscriptionDate();
        }

        /* #################### player registration section ####################################*/

        //Called when the player log in 
        public void RegisterLastLogin()
        {
            LastLogin = DateTime.Now;
        }

        //Called when the player delete his account
        public void RegisterDeletionDate()
        {
            DeletionDate = DateTime.Now;
        }

        //Called when the player sign up
        public void RegisterInscriptionDate()
        {
            InscriptionDate = DateTime.Now;
        }

        /* #################### Getters & Setters ####################################*/
        public void SetAge(int age)
        {
            //temporary minimal age
            if (age <= minimumAge)
            {
                throw new InvalidAgeException("The age must be greater than 0");
            }
            else
            {
                this.age = age;
            }
        }
    }

}