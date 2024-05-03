namespace DominoCommon.com.domino.common.Scripts.Networking
{
    public class User
    {
        public long Id { get; set; }
        public string Email { get; set; }
        public string Login { get; set; }

        // Default constructor for json serialization
        public User()
        {
        }

        public User(string email, string login)
        {
            Email = email;
            Login = login;
        }

        public User(User user) : this(user.Email, user.Login)
        {
            Id = user.Id;
        }

        public override bool Equals(object obj)
        {
            return obj is User user && Id == user.Id;
        }

        public override int GetHashCode()
        {
            return Email.GetHashCode() ^ Login.GetHashCode();
        }
    }
}
