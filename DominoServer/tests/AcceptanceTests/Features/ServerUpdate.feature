Feature: ServerUpdate

Scenario: Les clients reçoivent l'expiration du timer du lobby
	Given Le serveur est en écoute sur le port 12000
	And Deux clients d'id 1 et 9 sont connectés et logged in
	And Le client 1 a déjà un lobby avec 2 places
	And Le client 9 a rejoint le lobby
	And Les clients 1 et 9 sont prêts
	When Le timer d'avant partie arrive à terme
	Then Les clients reçoivent l'information du début de partie
	And Le lobby est convertit en game

Scenario: La game commence
	Given Le serveur est en écoute sur le port 12000
	And Deux clients d'id 1 et 2 sont connectés et logged in
    And Il existe une game avec le client 1 et 2 pour 2 joueurs
    And Les clients 1 et 2 sont prêt dans la game
	And Le timer de la game a débuté
    When Le timer du début de partie est arrivé à expiration
    Then Chaque joueur reçoit une liste de ses domino
	And Un premier domino est placé automatiquement
    And Chaque joueur savent qui commence à jouer
	And Le client qui commence à jouer reçoit la liste des mouvements possibles


#Scenario: Un joueur place un domino
	#Given Le serveur est en écoute sur le port 12000
	#And Deux clients d'id 1 et 2 sont connectés et logged in
    #And Il existe une game avec le client 1 et 2 pour 2 joueurs
    #And Les clients 1 et 2 sont prêt dans la game
	#And Le timer de la game a débuté
	#When Le timer du début de partie est arrivé à expiration
	#And Le client place un domino
	#Then Le domino est placé et les autres joueurs reçoivent l'information