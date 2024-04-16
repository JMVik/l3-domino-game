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
        transition.SetTrigger("Start");
        while (transition.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }
        SceneManager.LoadScene(2);
    }
}
