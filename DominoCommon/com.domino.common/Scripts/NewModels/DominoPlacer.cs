using System;
using System.Collections.Generic;
using DominoCommon.com.domino.common.Scripts.Exceptions;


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
                throw new InvalidPieceException("Unexpected error on placing first domino");
            }
        }

        public void PlaceDomino(Player currentPlayer, Move move)
        {
            if (CanPlaceDomino(move) && currentPlayer.Hand.Contains(move.Domino))
            {
                AddDomino(move);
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
        /*public List<List<Move>> GetDominoPossibleMoves(Domino domino) /////////refactoring
        {
            List<List<Move>> possibleMoves = new List<List<Move>>();
            List<Move> possibleMovesRight = new List<Move>();
            List<Move> possibleMovesLeft = new List<Move>();
            List<Move> possibleMovesDown = new List<Move>();
            List<Move> possibleMovesUp = new List<Move>();


            foreach (var endPos in endPositions)
            {
                if (domino.isDouble())
                {
                    Orientation[] perpendicularOrientations = { Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop, Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight };
                    foreach (Orientation orientation in perpendicularOrientations)
                        if (CanPlaceDomino(new Move(domino, endPos.Row, endPos.Col, orientation)))
                        {
                            if (orientation == Orientation.PerpendicularHorizontalFromBottom)
                            {
                                possibleMovesUp.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                            }
                            else if (orientation == Orientation.PerpendicularHorizontalFromTop)
                            {
                                possibleMovesDown.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                            }
                            else if (orientation == Orientation.PerpendicularVerticalFromRight)
                            {
                                possibleMovesLeft.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                            }
                            else if (orientation == Orientation.PerpendicularVerticalFromLeft)
                            {
                                possibleMovesRight.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                            }
                        }
                    continue;
                }
                Orientation[] normalOrientations = { Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown, Orientation.VerticalUp };
                foreach (Orientation orientation in normalOrientations)
                    if (CanPlaceDomino(new Move(domino, endPos.Row, endPos.Col, orientation)))
                    {
                        if (orientation == Orientation.VerticalDown)
                        {
                            possibleMovesDown.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                        }
                        else if (orientation == Orientation.VerticalUp)
                        {
                            possibleMovesUp.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                        }
                        else if (orientation == Orientation.HorizontalRight)
                        {
                            possibleMovesRight.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                        }
                        else if (orientation == Orientation.HorizontalLeft)
                        {
                            possibleMovesLeft.Add(new Move(domino, endPos.Row, endPos.Col, orientation));
                        }
                    }

            }

            possibleMoves.Add(possibleMovesDown);// indice : 0
            possibleMoves.Add(possibleMovesUp);// indice : 1
            possibleMoves.Add(possibleMovesLeft);// indice : 2
            possibleMoves.Add(possibleMovesRight); // indice : 3

            return possibleMoves;
        }*/
        // Refactoring (version eric)
        public List<List<Move>> GetDominoPossibleMoves(Domino domino)
        {
            List<List<Move>> possibleMoves = new List<List<Move>>();

            List<Move> possibleMovesRight = new List<Move>();
            List<Move> possibleMovesLeft = new List<Move>();
            List<Move> possibleMovesDown = new List<Move>();
            List<Move> possibleMovesUp = new List<Move>();

            foreach (var endPos in endPositions)
            {
                var orientations = domino.isDouble()
                    ? new[]
                    {
                        Orientation.PerpendicularHorizontalFromBottom, Orientation.PerpendicularHorizontalFromTop,
                        Orientation.PerpendicularVerticalFromLeft, Orientation.PerpendicularVerticalFromRight
                    }
                    : new[]
                    {
                        Orientation.HorizontalLeft, Orientation.HorizontalRight, Orientation.VerticalDown,
                        Orientation.VerticalUp
                    };
                foreach (Orientation orientation in orientations)
                {
                    var move = new Move(domino, endPos.Row, endPos.Col, orientation);
                    if (CanPlaceDomino(move))
                    {
                        switch (orientation)
                        {
                            case Orientation.VerticalDown:
                                possibleMovesDown.Add(move);
                                break;
                            case Orientation.VerticalUp:
                                possibleMovesUp.Add(move);
                                break;
                            case Orientation.HorizontalRight:
                                possibleMovesRight.Add(move);
                                break;
                            case Orientation.HorizontalLeft:
                                possibleMovesLeft.Add(move);
                                break;
                            
                        }
                    }
                }
            }
            possibleMoves.Add(possibleMovesDown);
            possibleMoves.Add(possibleMovesUp);
            possibleMoves.Add(possibleMovesLeft);
            possibleMoves.Add(possibleMovesRight);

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
            UpdatePlacementPositions(move.Row, move.Col, move.Orientation);
            foreach (var endPos in endPositions)
                Console.WriteLine(endPos.ToString());
        }

        private void AddDomino(Move move)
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
            UpdatePlacementPositions(move.Row, move.Col, move.Orientation);
            foreach (var endPos in endPositions)
                Console.WriteLine(endPos.ToString());
        }

        private void UpdatePlacementPositions(int row, int col, Orientation orientation)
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

            endPositions.Clear();
            endPositions = newEndPos;
        }
    }
}
