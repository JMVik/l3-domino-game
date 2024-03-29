Feature: Lobby

Scenario: Un client crée un lobby
	Given Un client d'id 1 connecté au serveur
	When Le client 1 envoie une requête pour créer un lobby
	Then Un nouveau lobby pour le client 1 est créé 

Scenario: Un client crée un lobby alors qu'il est dans un lobby
	Given Un client d'id 1 connecté au serveur
	And Le client 1 a déjà un lobby
	When Le client 1 envoie une requête pour créer un lobby
	Then Une erreur de création de lobby est envoyée au client 1

Scenario: Un client rejoint un lobby créé par un autre client
	Given Un client d'id 1 connecté au serveur
	And Un client d'id 9 connecté au serveur
	And Le client 1 a déjà un lobby
	When Le client 9 envoie une requête pour rejoindre le lobby
	Then Le client 9 rejoint le lobby

Scenario: Un client essaye de rejoindre un lobby complet
	Given Un client d'id 1 connecté au serveur
	And Un client d'id 9 connecté au serveur
	And Le client 1 a déjà un lobby
	And Le lobby est complet
	When Le client 9 envoie une requête pour rejoindre le lobby
	Then Une erreur de rejoignement est envoyée au client 9

Scenario: Un client essaye de rejoindre un lobby alors qu'il est dans un lobby
	Given Un client d'id 1 connecté au serveur
	And Un client d'id 9 connecté au serveur
	And Le client 1 a déjà un lobby
	And Le client 9 a rejoint le lobby
	When Le client 9 envoie une requête pour rejoindre le lobby
	Then Une erreur de rejoignement est envoyée au client 9

Scenario: Un client quitte un lobby et il y a au moins un autre client
	Given Un client d'id 1 connecté au serveur
	And Un client d'id 9 connecté au serveur
	And Le client 1 a déjà un lobby
	And Le client 9 a rejoint le lobby
	When Le client 9 envoie une requête pour quitter le lobby
	Then Le client 9 quitte le lobby

Scenario: Un client quitte un lobby et il n'y avait que lui dans ce lobby
	Given Un client d'id 1 connecté au serveur
	And Le client 1 a déjà un lobby
	When Le client 1 envoie une requête pour quitter le lobby
	Then Le lobby est supprimé
	And Le client 1 reçoit une confirmation

Scenario: Un client souhaite quitter un lobby mais il n'est pas dans un lobby
	Given Un client d'id 1 connecté au serveur
	And Un client d'id 9 connecté au serveur
	And Le client 1 a déjà un lobby
	When Le client 9 envoie une requête pour quitter le lobby
	Then Une erreur de départ du lobby est envoyée au client 9

Scenario: Un client souhaite quitter un lobby mais ce lobby n'existe pas
	Given Un client d'id 1 connecté au serveur
	And Le client 1 a déjà un lobby
	When Le client 1 envoie une requête pour quitter le lobby 60
	Then Une erreur de départ du lobby est envoyée au client 1

Scenario: Un client souhaite obtenir la liste des lobby et il existe au moins un lobby
	Given Un client d'id 1 connecté au serveur
	And Un client d'id 9 connecté au serveur
	And Le client 9 a déjà un lobby
	When Le client 1 envoie une requête pour obtenir la liste des lobby
	Then La liste des lobby est retourné au client 1

Scenario: Un client souhaite obtenir la liste des lobby et il n'existe aucun lobby
	Given Un client d'id 1 connecté au serveur
	When Le client 1 envoie une requête pour obtenir la liste des lobby
	Then La liste vide des lobby est retourné au client 1
