using UnityEngine;
using System.Collections;

public class Domino : MonoBehaviour
{
    private bool DominoOnMouse = false;

    void Update()
    {
        // Vérifier si le domino suit la souris
        if (DominoOnMouse)
        {
            Vector3 mousePosition = Input.mousePosition;
            Debug.Log(mousePosition.x + " " + mousePosition.y + " " + transform.position.z);
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
            transform.position = new Vector3(mousePosition.x, mousePosition.y, transform.position.z);
            if (Input.GetMouseButtonDown(0))
            {
                DominoOnMouse = false;
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
            Collider2D collider = GetComponent<Collider2D>();
            if (collider == Physics2D.OverlapPoint(mousePosition))
            {
                DominoOnMouse = true;
            }
        }
    }
}
