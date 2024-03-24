Feature: MessageHandlers

// TODO: client envoie bonnes infos ou mauvaise => retour positif ou negatif au client
Scenario: Un client veut s'inscrire
	When Le client envoie la requête d'inscription
	Then Le serveur gère sa requête
