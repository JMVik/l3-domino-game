using UnityEngine;

public class Domino : MonoBehaviour
{
    private bool DominoOnMouse = false;
    public GameObject GameBoard;
    private Collider2D GameBoardCollider;

    void Start()
    {
        GameBoardCollider = GameBoard.GetComponent<Collider2D>();
    }
    void Update()
    {
        // Si le domino suit la souris
        if (DominoOnMouse)
        {
            Vector3 MousePosition = Input.mousePosition;
            transform.position = new Vector3(MousePosition.x, MousePosition.y, transform.position.z);
            if (Input.GetMouseButtonDown(0) && IsInsideGameBoard(transform.position))
            {
                DominoOnMouse = false;
            }
            if (Input.GetKeyDown(KeyCode.LeftArrow)) {
                transform.Rotate(0, 0, 90);
            }
            if (Input.GetKeyDown(KeyCode.RightArrow)) {
                transform.Rotate(0, 0, -90);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            Vector3 MousePosition = Input.mousePosition;
            Collider2D collider = GetComponent<Collider2D>();
            if (collider == Physics2D.OverlapPoint(MousePosition))
            {
                DominoOnMouse = true;
            }
        }
    }

    private bool IsInsideGameBoard(Vector3 dominoPosition)
    {
        Collider2D Collider = GetComponent<Collider2D>();

        if (Collider == null || GameBoardCollider == null)
            return false;

        Bounds dominoBounds = Collider.bounds;
        Bounds GameBoardBounds = GameBoardCollider.bounds;

        // Vérifie si les bords du domino sont entièrement contenus à l'intérieur des bords du plateau de jeu
        return GameBoardBounds.Contains(new Vector3(dominoBounds.min.x, dominoBounds.min.y, 0)) &&
               GameBoardBounds.Contains(new Vector3(dominoBounds.max.x, dominoBounds.min.y, 0)) &&
               GameBoardBounds.Contains(new Vector3(dominoBounds.min.x, dominoBounds.max.y, 0)) &&
               GameBoardBounds.Contains(new Vector3(dominoBounds.max.x, dominoBounds.max.y, 0));
    }
}
