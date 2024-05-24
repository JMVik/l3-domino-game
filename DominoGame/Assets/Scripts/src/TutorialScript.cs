using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TutorialScript : MonoBehaviour
{
    // Start is called before the first frame update
    private Animator animator;
    private int textInd = 0;
    private TextMeshProUGUI Text1;
    void Start()
    {
        GameObject tutoText1 = Resources.FindObjectsOfTypeAll<GameObject>()
            .FirstOrDefault(go => go.name == "TutoText");
        Text1 = tutoText1.GetComponent<TextMeshProUGUI>();

        animator = GetComponent<Animator>();
        animator.Play("TutorialAnim");
    }
    public void ContinueAnimation()
    {
        if (animator != null)
        {
            animator.speed = 1;
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void StopAnimation()
    {
        if (animator != null)
        {
            animator.speed = 0;
        }
    }
    
    public void ChangeText()
    {
        switch ( textInd ) 
        {
            case 0:
                Text1.text = "nous demarrons";
                break;
            case 1:
                Text1.text = "vous allez jouer contre 2 adversaires pour vous familiariser avec le jeu";
                break;
            case 2:
                Text1.text = "c'est la scene du jeu, \nvous pouvez vous familiariser un peu avec elle, \ndites-nous quand vous etes pret a jouer";
                Text1.fontSize = 26;
                break;
            case 3:
                Text1.text = "on va maintenant vous guider a travers un jeu rapide";
                break;
            default:
                break;
        }
        textInd++;
    }

    // Function to continue the animation
    // Update is called once per frame
    void Update()
    {
        
    }
}
