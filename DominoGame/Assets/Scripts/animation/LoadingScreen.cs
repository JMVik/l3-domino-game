using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadingScreen : MonoBehaviour 
{

    public Animator transition;
    public void LoadingScreenFunction()
    {
        StartCoroutine(LoadingScreenToGame());
    }
    IEnumerator LoadingScreenToGame()
    {
        // Déclenche l'animation de transition
        transition.SetTrigger("Start");

        // Charge la nouvelle scène de manière asynchrone
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(2);
        asyncLoad.allowSceneActivation = false;

        // Attendez que l'animation soit terminée
        while (transition.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }

        // Activez la nouvelle scène et désactivez la scène actuelle
        asyncLoad.allowSceneActivation = true;
    }
}
