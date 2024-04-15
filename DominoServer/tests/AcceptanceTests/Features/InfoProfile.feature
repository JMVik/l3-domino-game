Feature: InfoProfile

Scenario: Un client veut accéder à ses informations et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à accéder à ses informations
	Then Le client 1 reçoit bien ses informations
	
Scenario: Un client veut accéder à ses informations mais n'est pas logged in 
	Given Un client d'id 9 connecté au serveur 
	When Le client 9 demande à accéder à ses informations
	Then Le client 9 reçoit une erreur de type "ClientNotLoggedInYet"