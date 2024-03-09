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

        private static int playerGeneralId;
        private int idPlayer;
        private string login;
        private Avatar avatar;
        private int age;
        private Role role = Role.Player; //Default role is Player
        private static int tourneyGeneralId;
        private int tourneyId;
        private DateTime deletionDate;
        private DateTime inscriptionDate;
        private DateTime lastLogin;
        private int level = 10000; //might be remove and we'll only use the database.
        //Update ranking after each game
        private int playerRanking;
        //hand of the player
        private Hand hand;
        //in game id use for the round
        private int inGameId;

        //Called when a new player sign up
        //Default Role is player
        public Player(string login, Avatar avatar, int age)
        {
            idPlayer = playerGeneralId++;
            //TODO login unicity checking
            this.login = login;
            //We'll have some image of avatar. Once we've clicked on one it will automatically
            //assign a value to the parameter avatar using the enum
            this.avatar = avatar;
            hand = new Hand();
            SetAge(age);
            RegisterInscriptionDate();
        }

        /* #################### player registration section ####################################*/

        //Called when the player log in 
        public void RegisterLastLogin()
        {
            lastLogin = DateTime.Now;
        }

        //Called when the player delete his account
        public void RegisterDeletionDate()
        {
            deletionDate = DateTime.Now;
        }

        //Called when the player sign up
        public void RegisterInscriptionDate()
        {
            inscriptionDate = DateTime.Now;
        }

        /* #################### Getters & Setters ####################################*/
        public void SetAge(int age)
        {
            //temporary minimal age
            if (age <= 0)
            {
                throw new InvalidAgeException();
            }
            else
            {
                this.age = age;
            }
        }

        public int GetLevel()
        {
            return level;
        }
        public void SetLevel(int level)
        {
            this.level = level;
        }

        public int GetId()
        {
            return idPlayer;
        }

        public int GetRanking()
        {
            return playerRanking;
        }

        //use to test the score function
        public void SetRanking(int ranking)
        {
            playerRanking = ranking;
        }

        public int GetIdPlayer()
        {
            return idPlayer;
        }

        public Hand GetHand()
        {
            return hand;
        }

        public int GetInGameId()
        {
            return inGameId;
        }

        public void SetInGameId(int inGameId)
        {
            this.inGameId = inGameId;
        }
    }

}