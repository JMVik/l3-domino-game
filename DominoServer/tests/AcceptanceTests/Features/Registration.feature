Feature: Registration

Scenario: Un client veut s'inscrire avec les bons champs
	Given Un client d'id 1 connecté au serveur
	When Le client 1 demande à s inscrire avec l email "user2@user", le login "login2" et le mdp "password"
	Then Le client est inscrit
	And Le client 1 reçoit une confirmation

Scenario: Un client veut s'inscrire avec un email déjà pris
	Given Un client d'id 1 connecté au serveur
	And Un client déjà inscrit avec l'email "user@user"
	When Le client 1 demande à s inscrire avec l email "user@user", le login "login" et le mdp "password"
	Then Le client 1 reçoit une erreur de type "UserAlreadyExist"
