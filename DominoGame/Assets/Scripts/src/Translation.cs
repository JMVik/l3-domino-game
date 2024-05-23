using System.Collections.Generic;

using UnityEngine.Localization.Settings;

public static class Translation
{
    public enum StringType
    {
        EmailFormatError,
        PasswordMatchError,
        BirthdayFormatError,
        BirthdayAgeError,
        SuccessfulConnectionMessage,
        SuccessfulInscriptionMessage,
        NonSuccessfulInscriptionMessage,
        UserAlreadyExistsError,
        WrongLoggingOrPasswordError,
        UserAlreadyLoggedInError,
        UserAlreadyLoggedOutError,
        UserNotFoundError,
        InvalidRegexPasswordError,
        LoginTooLongError,
        InvalidRegexEmail,
        InvalidDateFormatError,
        InvlaidCountryError,
        CreationLobbyFailed,
        LobbyFull,
        AlreadyInALobby,
        PlayerNotInALobby,
        LobbyNotFound,
        UserAlreadyConnectedToChat,
        UserNotInChat,
        WrongPositionForDomino,
        EmptyStack,
        NoFriendRequest,
        AlreadyFriend,
        NotInFriendsList,

        Unknown,
    }
    
    private static readonly Dictionary<string, Dictionary<StringType, string>> Messages =
        new()
        {
            { "en", new Dictionary<StringType, string>
                {
                    { StringType.EmailFormatError, "Must be in the format +@+.##(#)" },
                    { StringType.PasswordMatchError, "Passwords must match" },
                    { StringType.BirthdayFormatError, "Birthday must be in the format dd/mm/yyyy" },
                    { StringType.BirthdayAgeError, "Must be at least 7 years old" },
                    { StringType.SuccessfulConnectionMessage, "Successful Connection" },
                    { StringType.SuccessfulInscriptionMessage, "successful registration"},
                    { StringType.NonSuccessfulInscriptionMessage, "registration error "},
                    // User
                    { StringType.UserAlreadyExistsError, "User already exists"},
                    { StringType.WrongLoggingOrPasswordError,"Wrong Login or Password"},
                    { StringType.UserAlreadyLoggedInError, "User already logged in"},
                    { StringType.UserAlreadyLoggedOutError, "User already disconnected"},
                    { StringType.UserNotFoundError, "User not found"},
                    { StringType.InvalidRegexPasswordError, "Invalid Regex for Password"},
                    { StringType.LoginTooLongError, "Login too long"},
                    { StringType.InvalidRegexEmail, "Invalid Regex for email"},
                    { StringType.InvalidDateFormatError, "Invalid Date format"},
                    { StringType.InvlaidCountryError, "Invalid Country"},
                    // Lobby
                    { StringType.CreationLobbyFailed, "Lobby Creation Failed"},
                    { StringType.LobbyFull, "Lobby Full"},
                    { StringType.AlreadyInALobby, "Already in Lobby"},
                    { StringType.PlayerNotInALobby, "Player not in a lobby"},
                    { StringType.LobbyNotFound,"Lobby not found"},
                    // Chat
                    { StringType.UserAlreadyConnectedToChat,"User already connected to chat"}
                }
            },
            { "es", new Dictionary<StringType, string>
                {
                    { StringType.EmailFormatError, "Debe estar en el formato +@+.##(#)" },
                    { StringType.PasswordMatchError, "Las contraseñas deben coincidir" },
                    { StringType.BirthdayFormatError, "La fecha de naicmiento debe estar en el formato dd/mm/aaaa" },
                    { StringType.BirthdayAgeError, "Debe tener al menos 7 años" },
                    { StringType.SuccessfulConnectionMessage, "Conexion correcta" },
                    { StringType.SuccessfulInscriptionMessage, "registro con exito"},
                    { StringType.NonSuccessfulInscriptionMessage, "error de registro "},
                    // User
                    { StringType.UserAlreadyExistsError, "Usuario ya existente"},
                    { StringType.WrongLoggingOrPasswordError,"usuario o contrasena incorrectos"},
                    { StringType.UserAlreadyLoggedInError, "Usuario ya conectado"},
                    { StringType.UserAlreadyLoggedOutError, "Usuario ya desconectado"},
                    { StringType.UserNotFoundError, "Usuario no encontrado"},
                    { StringType.InvalidRegexPasswordError, "Regex no valido para contrasena"},
                    { StringType.LoginTooLongError, "Login demasiado largo"},
                    { StringType.InvalidRegexEmail, "Regex no valido para email"},
                    { StringType.InvalidDateFormatError, "Formato de fecha no valido"},
                    { StringType.InvlaidCountryError, "Pais no valido"},
                    // Lobby
                    { StringType.CreationLobbyFailed, "Creacion de lobby fallida"},
                    { StringType.LobbyFull, "Lobby lleno"},
                    { StringType.AlreadyInALobby, "Ya esta en el Lobby"},
                    { StringType.PlayerNotInALobby, "Jugador no esta en lobby"},
                    { StringType.LobbyNotFound,"Lobby no encontrado"},
                    // Chat
                    { StringType.UserAlreadyConnectedToChat,"Usuario ya conectado a un chat"}
                 }
            },
            { "fr-FR", new Dictionary<StringType, string>
                {
                    { StringType.EmailFormatError, "Doit être au format +@+.##(#)" },
                    { StringType.PasswordMatchError, "Les mots de passe doivent être identiques" },
                    { StringType.BirthdayFormatError, "La date de naissance doit être au format jj/mm/aaaa" },
                    { StringType.BirthdayAgeError, "Il faut avoir au moins 7 ans" },
                    { StringType.SuccessfulConnectionMessage, "Connexion réussie" },
                    { StringType.SuccessfulInscriptionMessage, "inscription réussie"},
                    { StringType.NonSuccessfulInscriptionMessage, "erreur d'inscription "},
                    // User
                    { StringType.UserAlreadyExistsError, "L'utilisateur existe déjà"},
                    { StringType.WrongLoggingOrPasswordError,"Mauvais login ou mot de passe"},
                    { StringType.UserAlreadyLoggedInError, "Utilisateur déjà connecté"},
                    { StringType.UserAlreadyLoggedOutError, "Utilisateur déjà déconnecté"},
                    { StringType.UserNotFoundError, "Utilisateur non trouvé"},
                    { StringType.InvalidRegexPasswordError, "Regex non valide pour le mot de passe"},
                    { StringType.LoginTooLongError, "Login trop long"},
                    { StringType.InvalidRegexEmail, "Regex non valide pour mail"},
                    { StringType.InvalidDateFormatError, "Format de date non valide"},
                    { StringType.InvlaidCountryError, "Pays non valide"},
                    // Lobby
                    { StringType.CreationLobbyFailed, "Échec dans la création du lobby"},
                    { StringType.LobbyFull, "Salon plein"},
                    { StringType.AlreadyInALobby, "Déjà dans le salon"},
                    { StringType.PlayerNotInALobby, "Joueur ne se trouve pas dans un salon"},
                    { StringType.LobbyNotFound,"Salon non trouvé"},
                    { StringType.UserAlreadyConnectedToChat, "Utilisateur déjà connecté au chat"}
                }
            },
            { "de", new Dictionary<StringType, string>
                {
                    { StringType.EmailFormatError, "Muss im Format +@+.##(#) sein" },
                    { StringType.PasswordMatchError, "Passwörter müssen übereinstimmen" },
                    { StringType.BirthdayFormatError, "Geburtsdatum muss im Format tt/mm/jjjj sein" },
                    { StringType.BirthdayAgeError, "Muss mindestens 7 Jahre alt sein" },
                    { StringType.SuccessfulConnectionMessage, "erfolgreiche verbindung" },
                    { StringType.SuccessfulInscriptionMessage, "erfolgreiche Anmeldung"},
                    { StringType.NonSuccessfulInscriptionMessage, "Anmeldefehler "},
                    // User
                    { StringType.UserAlreadyExistsError, "Benutzer existiert bereits"},
                    { StringType.WrongLoggingOrPasswordError,"Falsches Login oder Passwort"},
                    { StringType.UserAlreadyLoggedInError, "Benutzer bereits eingeloggt"},
                    { StringType.UserAlreadyLoggedOutError, "Benutzer bereits ausgeloggt"},
                    { StringType.UserNotFoundError, "Benutzer nicht gefunden"},
                    { StringType.InvalidRegexPasswordError, "Ungueltige Regex fuer Passwort"},
                    { StringType.LoginTooLongError, "Login zu lang"},
                    { StringType.InvalidRegexEmail, "Ungueltige Regex fuer E-Mail"},
                    { StringType.InvalidDateFormatError, "Ungueltiges Datumsformat"},
                    { StringType.InvlaidCountryError, "Ungueltiges Land"},
                    // Lobby
                    { StringType.CreationLobbyFailed, "Lobby-Erstellung fehlgeschlagen"},
                    { StringType.LobbyFull, "Lobby voll"},
                    { StringType.AlreadyInALobby, "Bereits in der Lobby"},
                    { StringType.PlayerNotInALobby, "Spieler nicht in einer Lobby"},
                    { StringType.LobbyNotFound,"Lobby nicht gefunden"},
                    { StringType.UserAlreadyConnectedToChat, "Benutzer ist bereits mit dem Chat verbunden"}
                }
            }
        };

    public static string GetTranslation(StringType key)
    {
        string currentLanguageCode = LocalizationSettings.SelectedLocale.Identifier.Code;
        if (Messages.ContainsKey(currentLanguageCode) && Messages[currentLanguageCode].ContainsKey(key))
        {
            return Messages[currentLanguageCode][key];
        }

        return key.ToString();
    }
}
