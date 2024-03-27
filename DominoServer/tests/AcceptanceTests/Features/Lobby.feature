Feature: Lobby

Scenario: Un client crée un lobby
	Given Un client d'id 1
	When Le client 1 envoie une requête pour créer un lobby
	Then Un nouveau lobby pour le client 1 est créé 

Scenario: Un client crée un lobby alors qu'il est dans un lobby
	Given Un client d'id 1
	And Le client 1 a déjà un lobby
	When Le client 1 envoie une requête pour créer un lobby
	Then Une erreur de création de lobby est envoyée au client

Scenario: Un client rejoint un lobby créé par un autre client
	Given Un client d'id 1
	And Un client d'id 9
	And Le client 1 a déjà un lobby
	When Le client 9 envoie une requête pour rejoindre le lobby
	Then Le client 9 rejoint le lobby

Scenario: Un client essaye de rejoindre un lobby complet
	Given Un client d'id 1
	And Un client d'id 9
	And Le client 1 a déjà un lobby
	And Le lobby est complet
	When Le client 9 envoie une requête pour rejoindre le lobby
	Then Une erreur de rejoignement est envoyée au client

Scenario: Un client essaye de rejoindre un lobby alors qu'il est dans un lobby
	Given Un client d'id 1
	And Un client d'id 9
	And Le client 1 a déjà un lobby
	And Le client 9 a rejoint le lobby
	When Le client 9 envoie une requête pour rejoindre le lobby
	Then Une erreur de rejoignement est envoyée au client
