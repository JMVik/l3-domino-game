Feature: Registration

Scenario: Un client veut s'inscrire avec les bons champs
	Given Un client qui veut s'inscrire
	When Le client demande à s inscrire avec l email "user@user", le login "login" et le mdp "password"
	Then Le client est inscrit

Scenario: Un client veut s'inscrire avec un email déjà pris
	Given Un client déjà inscrit avec l'email "user@user"
	When Le client demande à s inscrire avec l email "user@user", le login "login" et le mdp "password"
	Then Le client n'est pas inscrit
	
