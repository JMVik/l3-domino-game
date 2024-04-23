using System;
using System.Collections.Generic;

namespace NewModels
{
    public class DominoStack
    {
        private List<NDomino> dominos;

        public DominoStack(int nDomino)
        {
            dominos = new List<NDomino>();
            for (int i = 0; i < nDomino; i++)
                for (int j = i; j < nDomino; j++)
                    dominos.Add(new NDomino(i, j));
        }

        public NDomino Draw()
        {
            if (dominos.Count == 0)
                return null;

            Random rmd = new Random();
            int index = rmd.Next(0, dominos.Count);
            NDomino domino = dominos[index];
            dominos.RemoveAt(index);
            return domino;
        }

        public bool IsEmpty()
        {
            return dominos.Count == 0;
        }
    }
}
