using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejer4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conti;

            do
            {
                Console.Clear();
                Console.WriteLine("SISTEMA DE REGISTRO DE PRODUCTOS\n");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Modificar");
                Console.WriteLine("0. Salir");

                Console.Write("\nIngrese una opción: ");
                int opc = int.Parse(Console.ReadLine());

                switch (opc)
                {
                    case 0:
                        return;
                    case 1:
                        registrar();
                        break;
                    case 2:
                        mostrar();
                        break;
                    case 3:
                        modificar();
                        break;
                }

                Console.Write("\tPara regrasar al menú(si): ");
                conti = Console.ReadLine();

            } while (conti == "si");
        }

        static string[,] productos = new string[0, 3];
        static int cant = 0;

        static void redimensionar(int t) 
        {
            string[,] nuevo = new string[t, 3];
            for (int i = 0; i < cant; i++) 
            {
                for (int j = 0; j < productos.GetLength(1); j++) 
                {
                    nuevo[i,j] = productos[i,j];
                }
            }
            productos = nuevo;
        }
        static void registrar() 
        {
            redimensionar(cant + 1);
            Console.Write("\nNombre de producto: ");
            productos[cant,0] = Console.ReadLine();
            Console.Write("Stock de producto: ");
            productos[cant, 1] = Console.ReadLine();
            Console.Write("Precio de producto: ");
            productos[cant, 2] = Console.ReadLine();
            cant++;
            Console.WriteLine("\nProducto registrado.");
        }
        static void mostrar() 
        {
            for (int i = 0; i < cant; i++) 
            {
                Console.WriteLine("\nProducto N° " + (i + i));
                Console.WriteLine("Nombre: " + productos[i, 0]);
                Console.WriteLine("Stock: " + productos[i, 1]);
                Console.WriteLine("Precio: "+productos[i, 2]);
            }
        }

        static void modificar() 
        {
            Console.Write("\nIngrese en número de producto: ");
            int indice = int.Parse(Console.ReadLine())-1;

            if (indice >= 0 && indice < cant)
            {
                
                Console.WriteLine("\n nuevo Nombre: " );
                productos[indice,0]= Console.ReadLine();
                Console.WriteLine("nuevo Stock: " );
                productos[indice, 1] = Console.ReadLine();
                Console.WriteLine("nuevo Precio: ");
                productos[indice, 2] = Console.ReadLine();
            }
            else Console.WriteLine("No existe");
        }
    }
}
