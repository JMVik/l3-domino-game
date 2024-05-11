Feature: Game

Scenario: Un joueur se met prêt dans la game
    Given Deux clients d'id 1 et 2 sont connectés et logged in
    And Il existe une game avec le client 1 et 2 pour 2 joueurs
    When Le client 1 se met prêt dans la game
    Then Le client 1 est prêt dans la game
    And Le client 1 reçoit une confirmation

Scenario: Chaque joueur est prêt dans la game
    Given Deux clients d'id 1 et 2 sont connectés et logged in
    And Il existe une game avec le client 1 et 2 pour 2 joueurs
    And Le client 1 est déjà prêt dans la game
    When Le client 2 se met prêt dans la game
    Then Un timer est envoyé aux clients pour indiquer que la game commence

Scenario: Un joueur place un domino
	Given Le serveur est en écoute sur le port 12000
	And Deux clients d'id 1 et 2 sont connectés et logged in
    And Il existe une game avec le client 1 et 2 pour 2 joueurs
    And Les clients 1 et 2 sont prêt dans la game
    And La partie a débuté
	When Le client place un domino
	Then Le domino est placé et les autres joueurs reçoivent les différentes informations

Scenario: Un joueur veut placer un domino mais le mouvement n'est pas autorisée
	Given Le serveur est en écoute sur le port 12000
	And Deux clients d'id 1 et 2 sont connectés et logged in
    And Il existe une game avec le client 1 et 2 pour 2 joueurs
    And Les clients 1 et 2 sont prêt dans la game
    And La partie a débuté
	When Le client souhaite placer un mauvais domino
	Then Le client est informé que le mouvement n'est pas autorisé
