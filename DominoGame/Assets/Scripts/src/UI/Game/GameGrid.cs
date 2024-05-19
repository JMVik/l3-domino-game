using System;
using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;
using Newtonsoft.Json;
using UnityEngine;

public class GameGrid : MonoBehaviour
{
    public float Gap = 5f;
    public GameObject GridContainer;
    public DominoBoard DominoPrefab;
    public PossibleMove PossibleMovePrefab;
    public float FactorSpacePossibleMove = 4;
    public float GridMovementSpeed = 200;
    public float MaxGridScale = 2f;
    public float MinGridScale = 0.3f;
    private bool IsDragging = false;
    private Vector3 oldMousePosition;

    [Header("Grid max placement")] 
    public float MaxGridX = 160f;
    public float MaxGridY = 190f;

    public event Action<MoveDto> PossibleMoveSelectedEvent;
    private GameGridPlacer gridPlacer;
    private GameGridPossiblesMoves gridPossiblesMoves;
    public readonly GameGridDto gridIndex = new(60, 60);
    private readonly GameGridDto gridValue = new(60, 60);
    public readonly List<DominoBoard> dominoes = new();
    private float dominoWidth, dominoHeight;
    private float halfWidth, halfHeight, halfWidthAndHeight;
    private PossibleMovesDto possibleMoves;

    private readonly Vector3 initialGridPosition = new(0, 0, 0);
    private readonly Vector3 initialGridScale = new(1, 1, 1);

    private void Awake()
    {
        gridPlacer = GetComponent<GameGridPlacer>();
        gridPossiblesMoves = GetComponent<GameGridPossiblesMoves>();

        gridPlacer.SetGameGrid(this);
        gridPossiblesMoves.SetGameGrid(this);
        gridPossiblesMoves.PossibleMoveSelected += PossibleMoveSelected;

        dominoWidth = DominoPrefab.GetComponent<RectTransform>().rect.width;
        dominoHeight = DominoPrefab.GetComponent<RectTransform>().rect.height;
        halfHeight = dominoHeight / 2;
        halfWidth = dominoWidth / 2;
        halfWidthAndHeight = halfWidth + halfHeight;
    }

    private void Start()
    {
        /*PlayerPlayDto dto1 = JsonConvert.DeserializeObject<PlayerPlayDto>("{\"a\":0,\"i\":2,\"m\":{\"d\":{\"s1\":3,\"s2\":4},\"r\":36,\"c\":31,\"o\":1,\"p\":2}}");
        PlaceDomino(dto1.Moves);

        PlayerPlayDto dto2 = JsonConvert.DeserializeObject<PlayerPlayDto>("{\"a\":0,\"i\":2,\"m\":{\"d\":{\"s1\":4,\"s2\":5},\"r\":36,\"c\":33,\"o\":2,\"p\":2}}");
        PlaceDomino(dto2.Moves);

        PlayerPlayDto dto3 = JsonConvert.DeserializeObject<PlayerPlayDto>("{\"a\":0,\"i\":2,\"m\":{\"d\":{\"s1\":1,\"s2\":5},\"r\":34,\"c\":33,\"o\":0,\"p\":2}}");
        PlaceDomino(dto3.Moves);
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 6, Side2 = 6 }, Row = 30, Col = 30, Orientation = Orientation.PerpendicularVerticalFromLeft });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 6 }, Row = 30, Col = 31, Orientation = Orientation.HorizontalRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 4, Side2 = 6 }, Row = 30, Col = 29, Orientation = Orientation.HorizontalLeft });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 4 }, Row = 30, Col = 33, Orientation = Orientation.HorizontalRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 4, Side2 = 5 }, Row = 30, Col = 27, Orientation = Orientation.VerticalDown });
        CachePossiblesMoves(new PossibleMovesDto
        {
            Moves = new List<MoveDto>
            {
                new()
                {
                    Domino = new DominoDto { Side1 = 0, Side2 = 5 }, Row = 32, Col = 27, Orientation = Orientation.HorizontalLeft,
                },
                new()
                {
                    Domino = new DominoDto { Side1 = 0, Side2 = 5 }, Row = 32, Col = 27, Orientation = Orientation.HorizontalRight,
                },
                new()
                {
                    Domino = new DominoDto { Side1 = 0, Side2 = 5 }, Row = 32, Col = 27, Orientation = Orientation.VerticalDown,
                }
            }
        });
        ShowPossiblesMovesForDomino(new DominoDto { Side1 = 0, Side2 = 5 });*/
    }

    private void OnDestroy()
    {
        gridPossiblesMoves.PossibleMoveSelected -= PossibleMoveSelected;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.F))
        {
            GridContainer.transform.localPosition = initialGridPosition;
            GridContainer.transform.localScale = initialGridScale;
        }

        CheckForMovingGridArrows();
        CheckForScroll();
        CheckForMovingGridClick();

        /*if (Input.GetKey(KeyCode.T))
        {
            PlaceDomino(new()
            {
                Domino = new DominoDto { Side1 = 0, Side2 = 5 },
                Row = 32,
                Col = 27,
                Orientation = Orientation.HorizontalLeft,
            });
        }*/
    }

    private void CheckForMovingGridArrows()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            float newX = Math.Min(MaxGridX, GridContainer.transform.localPosition.x + GridMovementSpeed * Time.deltaTime);
            GridContainer.transform.localPosition = new Vector3(newX, GridContainer.transform.localPosition.y, 0);
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            float newX = Math.Max(-MaxGridX, GridContainer.transform.localPosition.x - GridMovementSpeed * Time.deltaTime);
            GridContainer.transform.localPosition = new Vector3(newX, GridContainer.transform.localPosition.y, 0);
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            float newY = Math.Min(MaxGridY, GridContainer.transform.localPosition.y + GridMovementSpeed * Time.deltaTime);
            GridContainer.transform.localPosition = new Vector3(GridContainer.transform.localPosition.x, newY, 0);
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            float newY = Math.Max(-MaxGridY, GridContainer.transform.localPosition.y - GridMovementSpeed * Time.deltaTime);
            GridContainer.transform.localPosition = new Vector3(GridContainer.transform.localPosition.x, newY, 0);
        }
    }

    private void CheckForScroll()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0)
        {
            Vector3 oldPosition = GridContainer.transform.localPosition;
            Vector3 MouseCenterBased = Input.mousePosition - new Vector3(Screen.width / 2, Screen.height / 2, 0);
            Vector3 move = MouseCenterBased - oldPosition;
            GridContainer.transform.localPosition += move;
            float scrollFactor = Math.Min( 
                Math.Max( (1f + scroll * 0.1f) * GridContainer.transform.localScale.x, MinGridScale), 
                MaxGridScale
            ) / GridContainer.transform.localScale.x;
            GridContainer.transform.localScale *= scrollFactor;
            GridContainer.transform.localPosition /= scrollFactor;
            GridContainer.transform.localPosition -= move;
            GridContainer.transform.localPosition = new Vector3(
                Mathf.Clamp(GridContainer.transform.localPosition.x, -MaxGridX, MaxGridX),
                Mathf.Clamp(GridContainer.transform.localPosition.y, -MaxGridY, MaxGridY),
                0
            );
        }
    }

    private void CheckForMovingGridClick()
    {
        if (Input.GetMouseButton(1))
        {
            if (!IsDragging)
            {
                IsDragging = true;
                oldMousePosition = Input.mousePosition;
                return;
            }
            Vector3 changingPosition = Input.mousePosition - oldMousePosition;
            GridContainer.transform.localPosition += changingPosition;
            // Check if the grid is out of the screen
            GridContainer.transform.localPosition = new Vector3(
                Mathf.Clamp(GridContainer.transform.localPosition.x, -MaxGridX, MaxGridX),
                Mathf.Clamp(GridContainer.transform.localPosition.y, -MaxGridY, MaxGridY),
                0
            );
            oldMousePosition = Input.mousePosition;
        }
        else if (IsDragging)
        {
            IsDragging = false;
        }
    }

    private void PossibleMoveSelected(MoveDto move)
    {
        PossibleMoveSelectedEvent?.Invoke(move);
    }

    public void PlaceDomino(MoveDto move)
    {
        gridPlacer.PlaceDomino(move, gridIndex, gridValue, dominoes);
    }

    public void ShowPossiblesMovesForDomino(DominoDto domino)
    {
        if (possibleMoves == null)
        {
            return;
        }

        List<MoveDto> possiblesMovesForDomino = possibleMoves.Moves.Where(d => d.Domino.Side1 == domino.Side1 && d.Domino.Side2 == domino.Side2).ToList();
        if (possiblesMovesForDomino.Count == 0)
        {
            //TODO: Afficher un message
            Debug.Log($"Pas de mouvements possibles pour ce domino {domino.Side1}:{domino.Side2}");
            return;
        }

        gridPossiblesMoves.ShowPossiblesMoves(possiblesMovesForDomino, gridIndex, dominoes);
    }

    public void CachePossiblesMoves(PossibleMovesDto dto)
    {
        possibleMoves = dto;
    }

    public void ClearPossiblesMoves()
    {
        gridPossiblesMoves.ClearPossibleMoves();
    }

    public Vector3 GetPositionOfNewDomino(MoveDto move, NearestDomino nearestDomino)
    {
        float x = nearestDomino.Domino.GetComponent<RectTransform>().localPosition.x;
        float y = nearestDomino.Domino.GetComponent<RectTransform>().localPosition.y;

        switch (move.Orientation)
        {
            case Orientation.HorizontalRight:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Right)
                {
                    x += nearestDomino.Domino.Alignement == DominoAlignement.Vertical ? halfWidthAndHeight + Gap : dominoHeight + Gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    x += halfWidth;
                    y += halfWidthAndHeight + Gap;
                }
                else // DominoRelativePosition.Bottom
                {
                    x += halfWidth;
                    y -= halfWidthAndHeight + Gap;
                }
                break;

            case Orientation.HorizontalLeft:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Left)
                {
                    x -= nearestDomino.Domino.Alignement == DominoAlignement.Vertical ? halfWidthAndHeight + Gap : dominoHeight + Gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    x -= halfWidth;
                    y += halfWidthAndHeight + Gap;
                }
                else // DominoRelativePosition.Bottom
                {
                    x -= halfWidth;
                    y -= halfWidthAndHeight + Gap;
                }
                break;

            case Orientation.VerticalUp:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    y += nearestDomino.Domino.Alignement == DominoAlignement.Horizontal ? halfWidthAndHeight + Gap : dominoHeight + Gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Right)
                {
                    x += halfWidthAndHeight + Gap;
                    y += halfWidth;
                }
                else // DominoRelativePosition.Left
                {
                    x -= halfWidthAndHeight + Gap;
                    y += halfWidth;
                }
                break;

            case Orientation.VerticalDown:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Bottom)
                {
                    y -= nearestDomino.Domino.Alignement == DominoAlignement.Horizontal ? halfWidthAndHeight + Gap : dominoHeight + Gap;
                }
                else if (nearestDomino.RelativePosition == DominoRelativePosition.Right)
                {
                    x += halfWidthAndHeight + Gap;
                    y -= halfWidth;
                }
                else // DominoRelativePosition.Left
                {
                    x -= halfWidthAndHeight + Gap;
                    y -= halfWidth;
                }
                break;

            case Orientation.PerpendicularVerticalFromRight:
                x -= halfWidthAndHeight + Gap;
                break;

            case Orientation.PerpendicularVerticalFromLeft:
                x += halfWidthAndHeight + Gap;
                break;

            case Orientation.PerpendicularHorizontalFromTop:
                y -= halfWidthAndHeight + Gap;
                break;

            case Orientation.PerpendicularHorizontalFromBottom:
                y += halfWidthAndHeight + Gap;
                break;
        }

        return new Vector3(x, y);
    }
}
