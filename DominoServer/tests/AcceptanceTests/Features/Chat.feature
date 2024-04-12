Feature: Chat

Scenario: Un client logged in veut se connecter au chat global
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client d'id 1 demande à se connecter au chat global
	Then Le client 1 est bien connecté au chat global

Scenario: Un client non logged in veut se connecter au chat global
	Given Un client d'id 1 connecté au serveur
	When Le client d'id 1 demande à se connecter au chat global
	Then Le client 1 reçoit une erreur de type "UserNotLoggedIn"

Scenario: Un Client logged in veut se connecter deux fois au chat global
	Given Un client d'id 1 connecté au serveur et logged in
	And Le client 1 est connecté au chat global
	When Le client d'id 1 demande à se connecter au chat global
	Then Le client 1 reçoit une erreur de type "UserAlreadyConnectedToChat"