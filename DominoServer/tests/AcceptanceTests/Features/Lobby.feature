Feature: Lobby

Scenario: Un client crée un lobby
	When Un client envoie une requête pour créer un lobby
	Then Un nouveau lobby est créé 
