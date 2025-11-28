using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese la cantidad de filas: ");
            int filas = int.Parse(Console.ReadLine());
            Console.Write("Ingrese la cantidad de columnas: ");
            int colum = int.Parse(Console.ReadLine());

            int[,] matriz = new int[filas, colum];
            int[] suma = new int[colum];
            Random rnd = new Random();

            Console.WriteLine("\nMATRIZ ALEATORIA: ");
            for (int i = 0; i < matriz.GetLength(0); i++) //si es 0 va a contar espacio de la fila y si es 1 va a contar de la colummna
            {
                for (int j = 0; j < matriz.GetLength(1); j++)
                {
                    matriz[i, j] = rnd.Next(20, 31);
                    suma[j] += matriz[i, j];
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.Yellow;
            for (int i = 0; i < colum; i++) 
            {
                Console.Write(suma[i]+"\t");
            }
            Console.ResetColor();
        }
    }
}
