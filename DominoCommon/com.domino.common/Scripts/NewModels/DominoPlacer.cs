using System;
using System.Collections.Generic;
using Unity.VisualScripting.YamlDotNet.Serialization;
using UnityEngine;


namespace NewModels
{
    public class DominoPlacer
    {
        public Grid grid;
        private MoveValidator validator;
        public List<GridCell> endPositions = new List<GridCell>();
        public MoveRecorder moveHistory = new MoveRecorder();

        public DominoPlacer(Grid grid)
        {
            this.grid = grid;
            validator = new MoveValidator(this.grid);
        }

        public void PlaceFirstDomino(Player currentPlayer, Move move)
        {
            if (currentPlayer.Hand.Contains(move.Domino))
            {
                AddFirstDomino(move);
                currentPlayer.Hand.Remove(move.Domino);

            }
            else
            {// Temp: need to change exception
                throw new Exception("Unexpected error on placing first domino");
            }
        }

        public void PlaceDomino(Player currentPlayer, Move move, bool Left)
        {
            if (Left)
                Debug.Log("Left");
            if (CanPlaceDomino(move) && currentPlayer.Hand.Contains(move.Domino))
            {
                AddDomino(move, Left);
                currentPlayer.Hand.Remove(move.Domino);
            }
            else
            {// Temp: print in the console
                Console.WriteLine("Invalid move.");
            }
        }


        private bool CanPlaceDomino(Move move)
        {
            if (move.Row < 0 || move.Col < 0 || move.Row > grid.Row - 1 || move.Col > grid.Col - 1) return false;

            switch (move.Orientation)
            {
                case Orientation.HorizontalLeft:
                    return validator.CanPlaceHorizontal(move.Domino, move.Row, move.Col, previousDominoOnLeft: false);
                case Orientation.HorizontalRight:
                    return validator.CanPlaceHorizontal(move.Domino, move.Row, move.Col, previousDominoOnLeft: true);
                case Orientation.VerticalUp:
                    return validator.CanPlaceVertical(move.Domino, move.Row, move.Col, previousDominoAtTop: false);
                case Orientation.VerticalDown:
                    return validator.CanPlaceVertical(move.Domino, move.Row, move.Col, previousDominoAtTop: true);
                case Orientation.PerpendicularHorizontalFromBottom:
                    return validator.CanPlaceDoubleHorizontal(move.Domino, move.Row, move.Col, previousDominoUp: false);
                case Orientation.PerpendicularHorizontalFromTop:
                    return validator.CanPlaceDoubleHorizontal(move.Domino, move.Row, move.Col, previousDominoUp: true);
                case Orientation.PerpendicularVerticalFromLeft:
                    return validator.CanPlaceDoubleVertical(move.Domino, move.Row, move.Col, previousDominoLeft: true);
                case Orientation.PerpendicularVerticalFromRight:
                    return validator.CanPlaceDoubleVertical(move.Domino, move.Row, move.Col, previousDominoLeft: false);
                default:
                    return false;
            }
        }

        //version JM
        /*public List<Move> GetDominoPossibleMoves(NDomino domino, int mock)
        {
            List<Move> possibleMoves = new List<Move>();

            foreach (var endPos in endPositions)
            {
                if (domino.Side1 == domino.Side2)
                {
                    Orientation[] perpendicularOrientations = { Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop, Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight };
                    foreach (Orientation orientation in perpendicularOrientations)
                        if (CanPlaceDomino(new Move(domino, endPos.Row, endPos.Col, orientation)))
                        {
                            possibleMoves.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                        }
                    continue;
                }
                Orientation[] normalOrientations = { Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown, Orientation.VerticalUp };
                foreach (Orientation orientation in normalOrientations)
                    if (CanPlaceDomino(new Move(domino, endPos.Row, endPos.Col, orientation)))
                        possibleMoves.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
            }

            return possibleMoves;
        }*/

        //version elias
        public List<List<List<Move>>> GetDominoPossibleMoves(Domino domino) // refactored
        {
            List<List<List<Move>>> possibleMoves = new List<List<List<Move>>>();
            List<List<Move>> possibleMovesLeftSide = new List<List<Move>>();
            List<Move> possibleMovesRightL = new List<Move>();
            List<Move> possibleMovesLeftL = new List<Move>();
            List<Move> possibleMovesDownL = new List<Move>();
            List<Move> possibleMovesUpL = new List<Move>();

            List<List<Move>> possibleMovesRightSide = new List<List<Move>>();
            List<Move> possibleMovesRightR = new List<Move>();
            List<Move> possibleMovesLeftR = new List<Move>();
            List<Move> possibleMovesDownR = new List<Move>();
            List<Move> possibleMovesUpR = new List<Move>();

            for (int yo = 0; yo < endPositions.Count; yo++)
            {
                if (yo == 0)
                {
                    if (domino.Side1 == domino.Side2)
                    {
                        Orientation[] perpendicularOrientations = { Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop, Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight };
                        foreach (Orientation orientation in perpendicularOrientations)
                            if (CanPlaceDomino(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation)))
                            {
                                if (orientation == Orientation.PerpendicularHorizontalFromBottom)
                                {
                                    possibleMovesUpL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                                else if (orientation == Orientation.PerpendicularHorizontalFromTop)
                                {
                                    possibleMovesDownL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                                else if (orientation == Orientation.PerpendicularVerticalFromRight)
                                {
                                    possibleMovesLeftL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                                else if (orientation == Orientation.PerpendicularVerticalFromLeft)
                                {
                                    possibleMovesRightL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                            }
                        continue;
                    }
                    Orientation[] normalOrientations = { Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown, Orientation.VerticalUp };
                    foreach (Orientation orientation in normalOrientations)
                        if (CanPlaceDomino(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation)))
                        {
                            if (orientation == Orientation.VerticalDown)
                            {
                                possibleMovesDownL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                            else if (orientation == Orientation.VerticalUp)
                            {
                                possibleMovesUpL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                            else if (orientation == Orientation.HorizontalRight)
                            {
                                possibleMovesRightL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                            else if (orientation == Orientation.HorizontalLeft)
                            {
                                possibleMovesLeftL.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                        }
                }
                else if (yo == 1)
                {
                    if (domino.Side1 == domino.Side2)
                    {
                        Orientation[] perpendicularOrientations = { Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop, Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight };
                        foreach (Orientation orientation in perpendicularOrientations)
                            if (CanPlaceDomino(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation)))
                            {
                                if (orientation == Orientation.PerpendicularHorizontalFromBottom)
                                {
                                    possibleMovesUpR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                                else if (orientation == Orientation.PerpendicularHorizontalFromTop)
                                {
                                    possibleMovesDownR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                                else if (orientation == Orientation.PerpendicularVerticalFromRight)
                                {
                                    possibleMovesLeftR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                                else if (orientation == Orientation.PerpendicularVerticalFromLeft)
                                {
                                    possibleMovesRightR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                                }
                            }
                        continue;
                    }
                    Orientation[] normalOrientations = { Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown, Orientation.VerticalUp };
                    foreach (Orientation orientation in normalOrientations)
                        if (CanPlaceDomino(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation)))
                        {
                            if (orientation == Orientation.VerticalDown)
                            {
                                possibleMovesDownR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                            else if (orientation == Orientation.VerticalUp)
                            {
                                possibleMovesUpR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                            else if (orientation == Orientation.HorizontalRight)
                            {
                                possibleMovesRightR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                            else if (orientation == Orientation.HorizontalLeft)
                            {
                                possibleMovesLeftR.Add(new Move(domino, endPositions[yo].Row, endPositions[yo].Col, orientation));
                            }
                        }

                }
            }

            possibleMovesLeftSide.Add(possibleMovesDownL);// indice : 0
            possibleMovesLeftSide.Add(possibleMovesUpL);// indice : 1
            possibleMovesLeftSide.Add(possibleMovesLeftL);// indice : 2
            possibleMovesLeftSide.Add(possibleMovesRightL); // indice : 3

            possibleMovesRightSide.Add(possibleMovesDownR);// indice : 0
            possibleMovesRightSide.Add(possibleMovesUpR);// indice : 1
            possibleMovesRightSide.Add(possibleMovesLeftR);// indice : 2
            possibleMovesRightSide.Add(possibleMovesRightR); // indice : 3

            possibleMoves.Add(possibleMovesLeftSide);
            possibleMoves.Add(possibleMovesRightSide);

            foreach (var move in possibleMoves)
            {
                foreach (var move2 in move)
                {
                    Debug.Log("Count : " + move2.Count);
                }
            }
            return possibleMoves;
        }

        /*public List<Move> GetPlayerPossibleMoves(Player player)
        {
            List<Move> possibleMoves = new List<Move>();

            foreach (Domino domino in player.Hand)
                foreach (Move possibleMove in GetDominoPossibleMoves(domino, 1))
                    possibleMoves.Add(possibleMove);
            return possibleMoves;
        }*/

        private void AddFirstDomino(Move move)
        {
            bool normalOrientation;

            switch (move.Orientation)
            {
                case Orientation.HorizontalLeft:
                    normalOrientation = (grid.grid[move.Row][move.Col + 1] == move.Domino.Side1) || (grid.grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.grid[move.Row + 1][move.Col] == move.Domino.Side1);
                    grid.grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                    grid.grid[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                    endPositions.Add(new GridCell { Row = move.Row, Col = move.Col + 1 });
                    break;
                case Orientation.PerpendicularVerticalFromLeft:
                    grid.grid[move.Row - 1][move.Col] = move.Domino.Side1;
                    grid.grid[move.Row][move.Col] = move.Domino.Side1;
                    grid.grid[move.Row + 1][move.Col] = move.Domino.Side1;
                    endPositions.Add(new GridCell { Row = move.Row, Col = move.Col - 1 });
                    break;
            }
            moveHistory.AddToHistory(move);
            UpdatePlacementPositions(move.Row, move.Col, move.Orientation, false);
            foreach (var endPos in endPositions)
                Console.WriteLine(endPos.ToString());
        }

        private void AddDomino(Move move, bool Left)
        {
            bool normalOrientation;

            switch (move.Orientation)
            {
                case Orientation.HorizontalLeft:
                    normalOrientation = (grid.grid[move.Row][move.Col + 1] == move.Domino.Side1) || (grid.grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.grid[move.Row + 1][move.Col] == move.Domino.Side1);
                    grid.grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                    grid.grid[move.Row][move.Col - 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                    break;
                case Orientation.HorizontalRight:
                    normalOrientation = (grid.grid[move.Row][move.Col - 1] == move.Domino.Side1) || (grid.grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.grid[move.Row + 1][move.Col] == move.Domino.Side1);
                    grid.grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                    grid.grid[move.Row][move.Col + 1] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                    break;
                case Orientation.VerticalUp:
                    normalOrientation = (grid.grid[move.Row + 1][move.Col] == move.Domino.Side1) || (grid.grid[move.Row][move.Col - 1] == move.Domino.Side1) || (grid.grid[move.Row][move.Col + 1] == move.Domino.Side1);
                    grid.grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                    grid.grid[move.Row - 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                    break;
                case Orientation.VerticalDown:
                    normalOrientation = (grid.grid[move.Row - 1][move.Col] == move.Domino.Side1) || (grid.grid[move.Row][move.Col - 1] == move.Domino.Side1) || (grid.grid[move.Row][move.Col + 1] == move.Domino.Side1);
                    grid.grid[move.Row][move.Col] = normalOrientation ? move.Domino.Side1 : move.Domino.Side2;
                    grid.grid[move.Row + 1][move.Col] = normalOrientation ? move.Domino.Side2 : move.Domino.Side1;
                    break;
                case Orientation.PerpendicularHorizontalFromBottom:
                case Orientation.PerpendicularHorizontalFromTop:
                    grid.grid[move.Row][move.Col - 1] = move.Domino.Side1;
                    grid.grid[move.Row][move.Col] = move.Domino.Side1;
                    grid.grid[move.Row][move.Col + 1] = move.Domino.Side1;
                    break;
                case Orientation.PerpendicularVerticalFromLeft:
                case Orientation.PerpendicularVerticalFromRight:
                    grid.grid[move.Row - 1][move.Col] = move.Domino.Side1;
                    grid.grid[move.Row][move.Col] = move.Domino.Side1;
                    grid.grid[move.Row + 1][move.Col] = move.Domino.Side1;
                    break;
            }
            moveHistory.AddToHistory(move);
            UpdatePlacementPositions(move.Row, move.Col, move.Orientation, Left);
            /*foreach (var endPos in endPositions)
                Console.WriteLine(endPos.ToString());*/
        }

        private void UpdatePlacementPositions(int row, int col, Orientation orientation, bool Left)
        {
            List<GridCell> newEndPos = new List<GridCell>();

            foreach (GridCell cell in endPositions)
                if (grid.grid[cell.Row][cell.Col] == null)
                    newEndPos.Add(cell);

            switch (orientation)
            {
                case Orientation.HorizontalLeft:
                    if (col - 2 > 0)
                        newEndPos.Add(new GridCell { Row = row, Col = col - 2 });
                    break;
                case Orientation.HorizontalRight:
                    if (col + 2 < grid.Row - 1)
                        newEndPos.Add(new GridCell { Row = row, Col = col + 2 });
                    break;
                case Orientation.VerticalUp:
                    if (row - 2 > 0)
                        newEndPos.Add(new GridCell { Row = row - 2, Col = col });
                    break;
                case Orientation.VerticalDown:
                    if (row + 2 < grid.Col - 1)
                        newEndPos.Add(new GridCell { Row = row + 2, Col = col });
                    break;
                case Orientation.PerpendicularHorizontalFromBottom:
                    if (row - 1 > 0)
                        newEndPos.Add(new GridCell { Row = row - 1, Col = col });
                    break;
                case Orientation.PerpendicularHorizontalFromTop:
                    if (row + 1 < grid.Row)
                        newEndPos.Add(new GridCell { Row = row + 1, Col = col });
                    break;
                case Orientation.PerpendicularVerticalFromLeft:
                    if (col + 1 < grid.Col - 1)
                        newEndPos.Add(new GridCell { Row = row, Col = col + 1 });
                    break;
                case Orientation.PerpendicularVerticalFromRight:
                    if (col - 1 > 0)
                        newEndPos.Add(new GridCell { Row = row, Col = col - 1 });
                    break;
            }

            if (Left)
            {
                GridCell temp = newEndPos[0];
                newEndPos[0] = newEndPos[1];
                newEndPos[1] = temp;
            }

            endPositions.Clear();
            endPositions = newEndPos;
        }
    }
}
