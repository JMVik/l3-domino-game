using System;
using System.Collections.Generic;

namespace NewModels
{
    public class DominoStack
    {
        private List<Domino> dominos;

        public DominoStack(int nDomino)
        {
            dominos = new List<Domino>();
            for (int i = 0; i < nDomino; i++)
                for (int j = i; j < nDomino; j++)
                    dominos.Add(new Domino(i, j));
        }

        public Domino Draw()
        {
            if (dominos.Count == 0)
                return null;

            Random rmd = new Random();
            int index = rmd.Next(0, dominos.Count);
            Domino domino = dominos[index];
            dominos.RemoveAt(index);
            return domino;
        }

        public bool IsEmpty()
        {
            return dominos.Count == 0;
        }
    }
}
