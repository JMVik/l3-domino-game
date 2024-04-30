using System;
using DominoCommon.com.domino.common.Scripts.Enums;
using DominoCommon.com.domino.common.Scripts.Exceptions;

namespace DominoCommon.com.domino.common.Scripts.Models
{
    /// <summary>
    /// Represents a player in the game.
    /// </summary>
    public class Player
    {
        /// <summary>
        /// The minimum age allowed for a player.
        /// </summary>
        private const int minimumAge = 0;

        /// <summary>
        /// The age of the player.
        /// </summary>
        private int age;

        /// <summary>
        /// Gets the general identifier for players.
        /// </summary>
        public static int PlayerGeneralId { get; private set; }

        /// <summary>
        /// Gets the unique identifier for the player.
        /// </summary>
        public int IdPlayer { get; private set; }

        /// <summary>
        /// Gets the login name of the player.
        /// </summary>
        public string Login { get; private set; }

        /// <summary>
        /// Gets the avatar of the player.
        /// </summary>
        public PlayerAvatar PlayerAvatar { get; private set; }

        /// <summary>
        /// Gets the role of the player.
        /// </summary>
        public Role PlayerRole { get; private set; }

        /// <summary>
        /// Gets or sets the general identifier for tournaments.
        /// </summary>
        public static int TourneyGeneralId { get; set; }

        /// <summary>
        /// Gets or sets the identifier for the tournament the player is in.
        /// </summary>
        public int TourneyId { get; set; }

        /// <summary>
        /// Gets the deletion date of the player account.
        /// </summary>
        public DateTime DeletionDate { get; private set; }

        /// <summary>
        /// Gets the date of player registration.
        /// </summary>
        public DateTime InscriptionDate { get; private set; }

        /// <summary>
        /// Gets the date of the player's last login.
        /// </summary>
        public DateTime LastLogin { get; private set; }

        /// <summary>
        /// Gets or sets the player's level.
        /// </summary>
        public int Level { get; set; } = 10000;

        /// <summary>
        /// Gets or sets the player's ranking.
        /// </summary>
        public int PlayerRanking { get; set; }

        /// <summary>
        /// Gets or sets the hand of the player.
        /// </summary>
        public Hand Hand { get; set; }

        /// <summary>
        /// Gets or sets the in-game identifier of the player.
        /// </summary>
        public int InGameId { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="Player"/> class.
        /// </summary>
        /// <param name="login">The login name of the player.</param>
        /// <param name="avatar">The avatar of the player.</param>
        /// <param name="age">The age of the player.</param>
        /// <param name="playerRole">The role of the player (default is Player).</param>
        public Player(string login, PlayerAvatar avatar, int age, Role playerRole = Role.Player)
        {
            IdPlayer = PlayerGeneralId++;
            // TODO: Implement login uniqueness checking
            Login = login;
            if (!ValidLogin())
            {
                throw new InvalidLoginException("Login can not be empty or null");
            }
            PlayerAvatar = avatar;
            PlayerRole = playerRole;
            Hand = new Hand();
            SetAge(age);
            RegisterInscriptionDate();
        }

        /// <summary>
        /// Registers the last login of the player.
        /// </summary>
        public void RegisterLastLogin()
        {
            LastLogin = DateTime.Now;
        }

        /// <summary>
        /// Registers the deletion date of the player account.
        /// </summary>
        public void RegisterDeletionDate()
        {
            DeletionDate = DateTime.Now;
        }
        
        /// <summary>
        /// Verifies the validity of a player's data
        /// </summary>
        /// <param name="player">The player to verify.</param>
        /// <returns>true if data is valid, false otherwise</returns>
        private bool ValidLogin()
        {
            // TODO: Modify so it checks the uniqueness of the login
            return !string.IsNullOrEmpty(Login) || Login.Length != 0;
        }

        /// <summary>
        /// Registers the inscription date of the player.
        /// </summary>
        public void RegisterInscriptionDate()
        {
            InscriptionDate = DateTime.Now;
        }

        /// <summary>
        /// Sets the age of the player.
        /// </summary>
        /// <param name="age">The age of the player.</param>
        /// <exception cref="InvalidAgeException">Thrown when the age is less than or equal to 0.</exception>
        public void SetAge(int age)
        {
            if (age <= minimumAge)
            {
                throw new InvalidAgeException("The age must be greater than 0");
            }
            this.age = age;
            
        }
    }
}
