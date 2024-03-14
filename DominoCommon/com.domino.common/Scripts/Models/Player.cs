using System;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace Models
{
    public class Player
    {
        //check visibility level
        public enum Role
        {
            Player,
            Spectator,
            Moderator
        }

        //check visibility level
        public enum Avatar
        {
            Avatar1,
            Avatar2,
            Avatar3
        }


        private int age;

        public static int PlayerGeneralId { get; set; }
        public int IdPlayer { get; set; }
        public string Login { get; set; }
        public Avatar PlayerAvatar { get; set; }
        public Role PlayerRole { get; set; } = Role.Player;
        public static int TourneyGeneralId { get; set; }
        public int TourneyId { get; set; }
        public DateTime DeletionDate { get; set; }
        public DateTime InscriptionDate { get; set; }
        public DateTime LastLogin { get; set; }
        public int Level { get; set; } = 10000;
        public int PlayerRanking { get; set; }
        public Hand Hand { get; set; }
        public int InGameId { get; set; }

        //Called when a new player sign up
        //Default Role is player
        public Player(string login, Avatar avatar, int age)
        {
            IdPlayer = PlayerGeneralId++;
            //TODO login unicity checking
            SetLogin(login);
            //We'll have some image of avatar. Once we've clicked on one it will automatically
            //assign a value to the parameter avatar using the enum
            PlayerAvatar = avatar;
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
            if (age <= 0)
            {
                throw new InvalidAgeException("InvalidAgeException : The age must be greater than 0");
            }
            else
            {
                this.age = age;
            }
        }

        public void SetLogin(string login)
        {
            if (Game.RegisteredLogins.Contains(login))
            {
                throw new ArgumentException("Login already exists.", nameof(login));
            }
            Login = login;
            Game.RegisteredLogins.Add(login);
        }
    }

}