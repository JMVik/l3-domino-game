using NewModels;
using UnityEngine;

namespace Assets.Scripts.src
{
    public class Stack : MonoBehaviour
    {
        public void Draw() //probleme car on peux cliquer pour les 2 joueurs. Le setInteractable est faux
        {
            if (GameSetUp.gameManager.PlayerBlocked(GameSetUp.gameManager.CurrentPlayer))
            { 
                //on pioche et ajoute le domino a la main du joueur
                Domino drawnDomino = GameSetUp.gameManager.stack.Draw();
                if (drawnDomino == null) // ajouter un affichage si null afficher la pioche est vide une fois et apres passer automatiquement les tours
                {
                    Debug.Log("PIOCHE VIDE");
                    GameSetUp.gameManager.NextTurn();// passe au joeuur suivant necessaire ? 
                    return;
                }

                GameSetUp.gameManager.CurrentPlayer.AddDominoToHand(drawnDomino);
                //event domino pour rafraichir l'affichage
                GameSetUp.gameManager.CallDisplayHandMethodEvent();

                //si le joueur est bloque on passe au tour suivant sinon il naura que ce domino a jouer
                if (GameSetUp.gameManager.PlayerBlocked(GameSetUp.gameManager.CurrentPlayer))
                {
                    //TODO : PopUP
                    Debug.Log("Joueur toujours bloqué");
                    GameSetUp.gameManager.NextTurn();
                }
            }
            else
            {
                //Pop UP
               Debug.Log("Vous pouvez déjà jouer");
            }

        }
    }
}
