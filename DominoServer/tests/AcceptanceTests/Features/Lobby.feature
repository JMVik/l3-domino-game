Feature: Lobby

Scenario: Un client crée un lobby
	When Un client envoie une requête pour créer un lobby
	Then Un nouveau lobby est créé 

Scenario: Un client crée un lobby alors qu'il est dans un lobby
	Given Le client a déjà un lobby
	When Un client envoie une requête pour créer un lobby
	Then Une erreur de création de lobby est envoyée au client