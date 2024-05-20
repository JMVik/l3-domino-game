Feature: InfoProfile

Scenario: Un client veut accéder à ses informations et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à accéder à ses informations
	Then Le client 1 reçoit bien ses informations
	
Scenario: Un client veut accéder à ses informations mais n'est pas logged in 
	Given Un client d'id 9 connecté au serveur 
	When Le client 9 demande à accéder à ses informations
	Then Le client 9 reçoit une erreur de type "UserNotLoggedIn"

Scenario: Un client veut modifier informations et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à modifier ses informations
	Then Le client 1 a bien modifié ses informations

Scenario: Un client veut modifier son mot de passe en renseignant son mot de passe actuel et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à modifier son mot de passe "GoodPassword8" par "GuigsLeGuigs1"
	Then Le client 1 a bien modifié son mot de passe

Scenario: Un client veut modifier son mot de passe en renseignant un mauvais mot de passe actuel et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à modifier son mot de passe "BadPassword8" par "GuigsLeGuigs1"
	Then Le client 1 reçoit une erreur de type "WrongLoggingOrPassword"

Scenario: Un client veut modifier son mot de passe en renseignant un mauvais nouveau mot de passe et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à modifier son mot de passe "GoodPassword8" par "Guigs"
	Then Le client 1 reçoit une erreur de type "InvalidRegexPassword"

Scenario: Un client veut accéder aux informations d'un autre joueur et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	And Un client d'id 2 connecté au serveur et logged in
	When Le client 1 demande à accéder aux informations du client "Client2"
	Then Le client 1 reçoit bien les informations du client 2

Scenario: Un client veut accéder aux informations d'un joueur inexistant et est logged in
	Given Un client d'id 1 connecté au serveur et logged in
	When Le client 1 demande à accéder aux informations du client "Client20"
	Then Le client 1 reçoit une erreur de type "UserNotFound"