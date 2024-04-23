namespace NewModels
{
    /// <summary>
    /// The MoveValidator is responsible for checking if a particular move is valid within the game's rules.
    /// </summary>
    public class MoveValidator
    {
        private readonly Grid grid;

        /// <summary>
        /// Initializes a new instance of the MoveValidator class.
        /// </summary>
        /// <param name="grid">The grid on which the game is played and needs to be validated against.</param>
        public MoveValidator(Grid grid)
        {
            this.grid = grid;
        }

        /// <summary>
        /// Determines whether a horizontal placement is valid.
        /// </summary>
        /// <param name="domino">The domino to place.</param>
        /// <param name="row">The row position to check.</param>
        /// <param name="col">The column position to check.</param>
        /// <param name="previousDominoOnLeft">Whether the placement is left to right or right to left.</param>
        /// <returns>true if the move is valid; otherwise, false.</returns>
        public bool CanPlaceHorizontal(NDomino domino, int row, int col, bool previousDominoOnLeft)
        {
            // TODO: extract it // vérifie que les cases autour sont libres
            if ((grid.grid[row - 1][col - 1] != null && grid.grid[row - 1][col + 1] != null) || (grid.grid[row + 1][col - 1] != null && grid.grid[row + 1][col + 1] != null)) return false;

            if (previousDominoOnLeft) // previous domino is on the left
            {
                if (col + 1 > grid.Col - 1) return false; // vérifie que la deuxième case ne dépasse pas la bordure droite

                if (grid.grid[row][col] != null || grid.grid[row][col + 1] != null) return false; // vérifie que les cellules où le domino sera posé sont libres

                if ((grid.grid[row][col - 1] != domino.Side1 && grid.grid[row][col - 1] != domino.Side2) // vérifie si le domino de gauche a un chiffre commun
                        && (grid.grid[row - 1][col] != domino.Side2 && grid.grid[row - 1][col] != domino.Side1) // vérifie si le domino de dessous a un chiffre commun
                        && (grid.grid[row + 1][col] != domino.Side2 && grid.grid[row + 1][col] != domino.Side1)) // vérifie si le domino de dessus a un chiffre commun
                    return false;

                if (col + 2 > grid.Col - 1 || col + 3 > grid.Col - 1) return false; // vérifie qu'en posant le domino, nous n'atteignons pas la bordure droite

                if (grid.grid[row][col + 2] != null || grid.grid[row][col + 3] != null) return false; // vérifie si l'on ne boucle pas
            }
            else // previous domino is on the right
            {
                if (col - 1 <= 0) return false; // vérifie que la deuxième case ne dépasse pas la bordure gauche

                if (grid.grid[row][col] != null || grid.grid[row][col - 1] != null) return false; // vérifie que les cellules où le domino sera posé sont libres

                if ((grid.grid[row][col + 1] != domino.Side1 && grid.grid[row][col + 1] != domino.Side2) // vérifie si le domino de droite a un chiffre commun
                        && (grid.grid[row - 1][col] != domino.Side2 && grid.grid[row - 1][col] != domino.Side1) // vérifie si le domino de dessous a un chiffre commun
                        && (grid.grid[row + 1][col] != domino.Side2 && grid.grid[row + 1][col] != domino.Side1)) // vérifie si le domino de dessus a un chiffre commun
                    return false;

                if (col - 2 <= 0 || col - 3 <= 0) return false; // vérifie qu'en posant le domino, nous n'atteignons pas la bordure gauche

                if (grid.grid[row][col - 2] != null || grid.grid[row][col - 3] != null) return false; // vérifie si l'on ne boucle pas
            }
            return true;
        }

        /// <summary>
        /// Determines whether a vertical placement is valid.
        /// </summary>
        /// <param name="domino">The domino to place.</param>
        /// <param name="row">The row position to check.</param>
        /// <param name="col">The column position to check.</param>
        /// <param name="previousDominoAtTop">Whether the placement is top to bottom or bottom to top.</param>
        /// <returns>true if the move is valid; otherwise, false.</returns>
        public bool CanPlaceVertical(NDomino domino, int row, int col, bool previousDominoAtTop)
        {
            // vérifie que les cases autour sont libres
            if ((grid.grid[row - 1][col - 1] != null && grid.grid[row + 1][col - 1] != null) || (grid.grid[row - 1][col + 1] != null && grid.grid[row + 1][col + 1] != null)) return false;

            if (previousDominoAtTop) // previous domino is at the bottom
            {
                if (row + 1 > grid.Row - 1) return false; // vérifie que la deuxième case ne dépasse pas la bordure basse

                if (grid.grid[row][col] != null || grid.grid[row + 1][col] != null) return false; // vérifie que les cellules où le domino sera posé sont libres

                if ((grid.grid[row - 1][col] != domino.Side2 && grid.grid[row - 1][col] != domino.Side1) // vérifie si le domino du dessus a un chiffre commun
                        && (grid.grid[row][col - 1] != domino.Side1 && grid.grid[row][col - 1] != domino.Side2) // vérifie si le domino de gauche a un chiffre commun
                        && (grid.grid[row][col + 1] != domino.Side1 && grid.grid[row][col + 1] != domino.Side2)) // vérifie si le domino de droite a un chiffre commun
                    return false;

                if (row + 2 > grid.Row - 1 || row + 3 > grid.Row - 1) return false; // vérifie qu'en posant le domino, nous n'atteignons pas la bordure basse

                if (grid.grid[row + 2][col] != null || grid.grid[row + 3][col] != null) return false;
            }
            else // previous domino is at the top
            {
                if (row - 1 <= 0) return false; // vérifie que la deuxième case ne dépasse pas la bordure haute

                if (grid.grid[row][col] != null || grid.grid[row - 1][col] != null) return false; // vérifie que les cellules où le domino sera posé sont libres

                if ((grid.grid[row + 1][col] != domino.Side1 && grid.grid[row + 1][col] != domino.Side2) // vérifie si le domino du dessous a un chiffre commun
                        && (grid.grid[row][col - 1] != domino.Side1 && grid.grid[row][col - 1] != domino.Side2) // vérifie si le domino de gauche a un chiffre commun
                        && (grid.grid[row][col + 1] != domino.Side1 && grid.grid[row][col + 1] != domino.Side2)) // vérifie si le domino de droite a un chiffre commun
                    return false;

                if (row - 2 <= 0 || row - 3 <= 0) return false; // vérifie qu'en posant le domino, nous n'atteignons pas la bordure haute

                if (grid.grid[row - 2][col] != null || grid.grid[row - 3][col] != null) return false; // vérifie si l'on ne boucle pas
            }
            return true;
        }

        /// <summary>
        /// Determines whether a double domino can be placed horizontally, considering additional criteria for double placement.
        /// </summary>
        /// <param name="domino">The domino to place, which must be a double.</param>
        /// <param name="row">The row position to check for placement.</param>
        /// <param name="col">The column position to check for placement.</param>
        /// <param name="previousDominoUp">Indicates whether the previous domino's placement is above this one.</param>
        /// <returns>true if the move is valid, otherwise false. Validation is based on the orientation and proximity to other dominos.</returns>
        public bool CanPlaceDoubleHorizontal(NDomino domino, int row, int col, bool previousDominoUp)
        { // TODO: ajouter vérification
            if (row < 0 || col < 0 || row > grid.Row - 1 || col > grid.Col - 1) return false; // vérifie que la cellule principale est dans la grille

            if (row + 1 > grid.Row - 1 || row - 1 < 0 || col + 1 > grid.Col - 1 || col - 1 < 0) return false; // vérifie que les deux autres cellules sont dans la grille

            if (previousDominoUp) // previous domino is at the top
            {
                if (grid.grid[row - 1][col] != domino.Side1) return false; // vérifie si le domino du dessus a un chiffre commun
            }
            else // previous domino is at the bottom
            {
                if (grid.grid[row + 1][col] != domino.Side1) return false; // vérifie si le domino du dessous a un chiffre commun
            }

            return grid.grid[row][col + 1] == null && grid.grid[row][col - 1] == null; // vérifie que les cellules où le domino sera posé sont libres
        }

        /// <summary>
        /// Determines whether a double domino can be placed vertically, tailored to handle cases where dominos are perpendicular to the main line.
        /// </summary>
        /// <param name="domino">The domino to place, expected to be a double.</param>
        /// <param name="row">The row position to check.</param>
        /// <param name="col">The column position to check.</param>
        /// <param name="previousDominoLeft">Indicates whether the previous connected domino is left of the current position.</param>
        /// <returns>true if the move is valid, otherwise false. Checks include orientation and valid connections to adjacent dominos.</returns>
        public bool CanPlaceDoubleVertical(NDomino domino, int row, int col, bool previousDominoLeft)
        { // TODO: ajouter vérification
            if (row < 0 || col < 0 || row > grid.Row - 1 || col > grid.Col - 1) return false; // vérifie que la cellule principale est dans la grille

            if (row + 1 > grid.Row - 1 || row - 1 < 0 || col + 1 > grid.Col - 1 || col - 1 < 0) return false; // vérifie que les deux autres cellules sont dans la grille

            if (previousDominoLeft) // previous domino is on the left
            {
                if (grid.grid[row][col - 1] != domino.Side1) return false; // vérifie si le domino de gauche a un chiffre commun
            }
            else // previous domino is on the right
            {
                if (grid.grid[row][col + 1] != domino.Side1) return false; // vérifie si le domino de droite a un chiffre commun
            }

            return grid.grid[row + 1][col] == null && grid.grid[row - 1][col] == null; // vérifie que les cellules où le domino sera posé sont libres
        }
    }
}
