using System;
using System.Collections.Generic;
using System.Linq;

using DominoCommon.com.domino.common.Scripts.Networking;
using DominoCommon.com.domino.common.Scripts.Networking.Dto.Game;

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

    [Header("Grid max placement")] 
    public float MaxGridX = 160f;
    public float MaxGridY = 190f;

    public event Action<MoveDto> PossibleMoveSelectedEvent;
    private GameGridPlacer gridPlacer;
    private GameGridPossiblesMoves gridPossiblesMoves;
    private readonly GameGridDto gridIndex = new(60, 60);
    private readonly GameGridDto gridValue = new(60, 60);
    private readonly List<DominoBoard> dominoes = new();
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
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 6, Side2 = 6 }, Row = 60 / 2, Col = 60 / 2, Orientation = Orientation.PerpendicularVerticalFromLeft });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 6 }, Row = 30, Col = 29, Orientation = Orientation.HorizontalLeft });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 2, Side2 = 6 }, Row = 30, Col = 31, Orientation = Orientation.HorizontalRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 0 }, Row = 30, Col = 27, Orientation = Orientation.PerpendicularVerticalFromRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 2 }, Row = 30, Col = 33, Orientation = Orientation.VerticalUp });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 3 }, Row = 28, Col = 33, Orientation = Orientation.HorizontalRight });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 2, Side2 = 3 }, Row = 28, Col = 35, Orientation = Orientation.VerticalDown });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 2, Side2 = 2 }, Row = 30, Col = 35, Orientation = Orientation.PerpendicularHorizontalFromTop });
        PlaceDomino(new MoveDto { Domino = new DominoDto { Side1 = 0, Side2 = 1 }, Row = 30, Col = 26, Orientation = Orientation.HorizontalLeft });
        CachePossiblesMoves(new PossibleMovesDto
        {
            Moves = new List<MoveDto>
            {
                new()
                {
                    Domino = new DominoDto { Side1 = 1, Side2 = 3 }, Row = 30, Col = 24, Orientation = Orientation.HorizontalLeft,
                },
                new()
                {
                    Domino = new DominoDto { Side1 = 1, Side2 = 3 }, Row = 30, Col = 24, Orientation = Orientation.VerticalDown,
                },
                new()
                {
                    Domino = new DominoDto { Side1 = 1, Side2 = 3 }, Row = 30, Col = 24, Orientation = Orientation.VerticalUp,
                }
            }
        });
        ShowPossiblesMovesForDomino(new DominoDto { Side1 = 1, Side2 = 3 });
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

        CheckForMovingGrid();
        CheckForScroll();
    }

    private void CheckForMovingGrid()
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
            float scrollFactor = Math.Min( 
                Math.Max( (1f + scroll * 0.1f) * GridContainer.transform.localScale.x, MinGridScale), 
                MaxGridScale
            ) / GridContainer.transform.localScale.x;
            GridContainer.transform.localScale *= scrollFactor;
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
                    y -= halfWidthAndHeight + Gap;
                }
                else // DominoRelativePosition.Bottom
                {
                    x -= halfWidth;
                    y += halfWidthAndHeight + Gap;
                }
                break;

            case Orientation.VerticalUp:
                if (nearestDomino.RelativePosition == DominoRelativePosition.Top)
                {
                    y -= nearestDomino.Domino.Alignement == DominoAlignement.Horizontal ? halfWidthAndHeight + Gap : dominoHeight + Gap;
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
                    y += nearestDomino.Domino.Alignement == DominoAlignement.Horizontal ? halfWidthAndHeight + Gap : dominoHeight + Gap;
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
