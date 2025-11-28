using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer1_bidimensionales
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matriz = new int[4, 4];

            for (int i = 0; i < matriz.GetLength(0); i++) //si es 0 va a contar espacio de la fila y si es 1 va a contar de la colummna
            {
                for (int j = 0; j < matriz.GetLength(1); j++) 
                {
                    if (i == j) matriz[i, j] = 0;
                    else matriz[i, j] = 5;
                    Console.Write(matriz[i, j] + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
