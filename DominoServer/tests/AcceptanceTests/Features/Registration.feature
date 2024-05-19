Feature: Registration

Scenario: Un client veut s'inscrire avec les bons champs
	Given Un client d'id 1 connecté au serveur
	When Le client 1 demande à s inscrire avec l email "user2@user.fr", le login "login2" et le mdp "password8"
	Then Le client est inscrit
	And Le client 1 reçoit une confirmation

Scenario: Un client veut s'inscrire avec un email déjà pris
	Given Un client d'id 1 connecté au serveur
	And Un client déjà inscrit avec l'email "user@user.fr"
	When Le client 1 demande à s inscrire avec l email "user@user.fr", le login "login" et le mdp "password8"
	Then Le client 1 reçoit une erreur de type "UserAlreadyExist"

Scenario: Un client veut s'inscrire avec un email avec un format incorrect
	Given Un client d'id 1 connecté au serveur
	When Le client 1 demande à s inscrire avec l email "user@user", le login "login" et le mdp "password8"
	Then Le client 1 reçoit une erreur de type "InvalidRegexEmail"

Scenario: Un client veut s'inscrire avec un login déjà pris
	Given Un client d'id 1 connecté au serveur
	And Un client déjà inscrit avec le login "guigs"
	When Le client 1 demande à s inscrire avec l email "guigs@user.fr", le login "guigs" et le mdp "password8"
	Then Le client 1 reçoit une erreur de type "UserAlreadyExist"

Scenario: Un client veut s'inscrire avec un login trop long
	Given Un client d'id 1 connecté au serveur
	When Le client 1 demande à s inscrire avec l email "user@user.fr", le login "abcdefghjklmnopqrstuvxyz" et le mdp "password8"
	Then Le client 1 reçoit une erreur de type "LoginTooLong"

Scenario: Un client veut s'inscrire avec un mot de passe incorrect
	Given Un client d'id 1 connecté au serveur
	When Le client 1 demande à s inscrire avec l email "user@user.fr", le login "login2" et le mdp "pass"
	Then Le client 1 reçoit une erreur de type "InvalidRegexPassword"
