using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization.Settings;


        public static class Translation
        {
            private static Dictionary<string, Dictionary<string, string>> messages =
                new()
            {
                { "en", new Dictionary<string, string>
                    {
                        { "email_format_error", "Must be in the format +@+.##(#)" },
                        { "password_match_error", "Passwords must match" },
                        { "birthday_format_error", "Birthday must be in the format dd/mm/yyyy" },
                        { "birthday_age_error", "Must be at least 7 years old" },
                        { "SuccessfulConnectionMessage", "Successful Connection" },
                        { "SuccessfulInscriptionMessage", "successful registration"},
                        { "NonSuccessfulInscriptionMessage", "registration error "},
                        // User
                        { "UserAlreadyExistsError", "User already exists"},
                        { "WrongLoggingOrPasswordError","Wrong Login or Password"},
                        { "UserAlreadyLoggedInError", "User already logged in"},
                        { "UserNotFoundError", "User not found"},
                        { "InvalidRegexPasswordError", "Invalid Regex for Password"},
                        { "LoginTooLongError", "Login too long"},
                        { "InvalidRegexEmail", "Invalid Regex for email"},
                        // Lobby
                        { "CreationLobbyFailed", "Lobby Creation Failed"}
                    }
                },
                { "es", new Dictionary<string, string>
                    {
                        { "email_format_error", "Debe estar en el formato +@+.##(#)" },
                        { "password_match_error", "Las contraseñas deben coincidir" },
                        { "birthday_format_error", "La fecha de naicmiento debe estar en el formato dd/mm/aaaa" },
                        { "birthday_age_error", "Debe tener al menos 7 años" },
                        { "SuccessfulConnectionMessage", "Conexion correcta" },
                        { "SuccessfulInscriptionMessage", "registro con exito"},
                        { "NonSuccessfulInscriptionMessage", "error de registro "},
                        // User
                        { "UserAlreadyExistsError", "Usuario ya existente"},
                        { "WrongLoggingOrPasswordError","usuario o contrasena incorrectos"},
                        { "UserAlreadyLoggedInError", "Usuario ya conectado"},
                        { "UserAlreadyLoggedOut", "Usuario ya desconectado"},
                        { "UserNotFoundError", "Usuario no encontrado"},
                        { "InvalidRegexPasswordError", "Regex no valido para contrasena"},
                        { "LoginTooLongError", "Login demasiado largo"},
                        { "InvalidRegexEmail", "Regex no valido para email"},
                        // Lobby
                        { "CreationLobbyFailed", "Creacion de lobby fallida"}
                    }
                    
                },
                { "fr-FR", new Dictionary<string, string>
                    {
                        { "email_format_error", "Doit être au format +@+.##(#)" },
                        { "password_match_error", "Les mots de passe doivent être identiques" },
                        { "birthday_format_error", "La date de naissance doit être au format jj/mm/aaaa" },
                        { "birthday_age_error", "Il faut avoir au moins 7 ans" },
                        { "SuccessfulConnectionMessage", "Connexion réussie" },
                        { "SuccessfulInscriptionMessage", "inscription réussie"},
                        { "NonSuccessfulInscriptionMessage", "erreur d'inscription "},
                        // User
                        { "UserAlreadyExistsError", "L'utilisateur existe déjà"},
                        { "WrongLoggingOrPasswordError","Mauvais login ou mot de passe"},
                        { "UserAlreadyLoggedInError", "Utilisateur déjà connecté"},
                        { "UserAlreadyLoggedOut", "Utilisateur déjà déconnecté"},
                        { "UserNotFoundError", "Utilisateur non trouvé"},
                        { "InvalidRegexPasswordError", "Regex non valide pour le mot de passe"},
                        { "LoginTooLongError", "Login trop long"},
                        { "InvalidRegexEmail", "Regex non valide pour mail"},
                        // Lobby
                        {"CreationLobbyFailed", "Échec de la création d'un lobby"}
                    }
                },
                { "de", new Dictionary<string, string>
                    {
                        { "email_format_error", "Muss im Format +@+.##(#) sein" },
                        { "password_match_error", "Passwörter müssen übereinstimmen" },
                        { "birthday_format_error", "Geburtsdatum muss im Format tt/mm/jjjj sein" },
                        { "birthday_age_error", "Muss mindestens 7 Jahre alt sein" },
                        { "SuccessfulConnectionMessage", "erfolgreiche verbindung" },
                        { "SuccessfulInscriptionMessage", "erfolgreiche Anmeldung"},
                        { "NonSuccessfulInscriptionMessage", "Anmeldefehler "},
                        // User
                        { "UserAlreadyExistsError", "Benutzer existiert bereits"},
                        { "WrongLoggingOrPasswordError","Falsches Login oder Passwort"},
                        { "UserAlreadyLoggedInError", "Benutzer bereits eingeloggt"},
                        { "UserAlreadyLoggedOut", "Benutzer bereits ausgeloggt"},
                        { "UserNotFoundError", "Benutzer nicht gefunden"},
                        { "InvalidRegexPasswordError", "Ungueltige Regex fuer Passwort"},
                        { "LoginTooLongError", "Login zu lang"},
                        { "InvalidRegexEmail", "Ungueltige Regex fuer E-Mail"},
                        // Lobby
                        { "CreationLobbyFailed", "Lobby-Erstellung fehlgeschlagen"}
                        
                    }
                }
            };


        public static string GetTranslation(string key)
        {
            string currentLanguageCode = LocalizationSettings.SelectedLocale.Identifier.Code;
            if (messages.ContainsKey(currentLanguageCode) && messages[currentLanguageCode].ContainsKey(key))
            {
                return messages[currentLanguageCode][key];
            }

            return key;
        }
    }
