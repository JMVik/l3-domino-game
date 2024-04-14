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
        yield return new WaitForSeconds(12.9f);
        SceneManager.LoadScene(2);
    }
}
