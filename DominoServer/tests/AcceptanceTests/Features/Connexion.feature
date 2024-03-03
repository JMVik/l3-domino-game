Feature: Connexion

Scenario: Connexion d'un utilisateur quand il y a de place
	Given Le serveur est en écoute sur le port 12000
	And Le serveur a encore de la place
	When Un utilisateur se connecte
	Then Le serveur accepte sa connexion

Scenario: Connexion d'un utilisateur quand il n'y a plus de place
	Given Le serveur est en écoute sur le port 12000
	And Le serveur n'a plus de place
	When Un utilisateur se connecte
	Then Le serveur refuse sa connexion
