using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Player
{
    enum Role
    {
        Joueur,
        Spectateur,
        Moderateur
    }

    private int id;
    private string login;
    private string avatar;
    private int age;
    private Role role;
    private int tourney_id;
    private DateTime deletionDate;
    private DateTime inscriptionDate;
    private DateTime lastLogin;

    //Called when a new player sign up
    //Default Role is player
    public Player(int id, string login, string avatar, int age)
    {
        this.id = id;
        this.login = login;
        this.avatar = avatar;
        this.age = age;

        RegisterInscriptionDate();
    }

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

    public void SetAge(int age)
    {
        if (age < 0)
        {
            age = 0;
        }
    }
}