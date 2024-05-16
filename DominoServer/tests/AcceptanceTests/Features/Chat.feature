Feature: Chat

Scenario: Un client logged in veut se connecter au chat global
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client d'id 1 demande à se connecter au chat global
	Then Le client 1 est bien connecté au chat global
	And Le client 1 reçoit une confirmation avec l'id du chat

Scenario: Un client non logged in veut se connecter au chat global
	Given Un client d'id 1 connecté au serveur
	When Le client d'id 1 demande à se connecter au chat global
	Then Le client 1 reçoit une erreur de type "UserNotLoggedIn"

Scenario: Un client logged in veut se connecter deux fois au chat global
	Given Un client d'id 1 connecté au serveur et logged in
	And Le client 1 est connecté au chat global
	When Le client d'id 1 demande à se connecter au chat global
	Then Le client 1 reçoit une erreur de type "UserAlreadyConnectedToChat"
	
Scenario: Un client envoie un message dans le chat global
	Given Trois clients d'id 1, 2 et 3 sont connectés et logged in
	And Trois clients d'id 1, 2 et 3 connectés au chat global
	When Le client d'id 1 envoie un message dans le chat global
	Then Tous les clients connectés au chat global le reçoivent sauf le client 1

Scenario: Un client se déconnecte du chat global
	Given Un client d'id 1 connecté au serveur et logged in
	And Le client 1 est connecté au chat global
	When Le client 1 demande à se déconnecter du chat global
	Then Le client 1 est bien déconnecté du chat global

Scenario: Un client se déconnecte du chat global alors qu'il n'y est pas connecté
	Given Un client d'id 1 connecté au serveur et logged in
	And Le client 1 n'est connecté pas au chat global
	When Le client 1 demande à se déconnecter du chat global
	Then Le client 1 reçoit une erreur de type "UserNotInChat"
