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
