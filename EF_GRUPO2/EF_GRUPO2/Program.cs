using EF_GRUPO2;
using System;

namespace EF_GRUPO2
{
    class Program
    {
        static void Main(string[] args)
        {
            ArbolRojoNegro arbol = new ArbolRojoNegro();
            int opcion;
            int dato;

            do
            {
                Console.Clear();
                Console.WriteLine("---------------------------------");
                Console.WriteLine("        ÁRBOL ROJO-NEGRO");
                Console.WriteLine("--------------------------------");
                Console.WriteLine("1. Insertar nodo");
                Console.WriteLine("2. Buscar nodo");
                Console.WriteLine("3. Mostrar árbol");
                Console.WriteLine("4. Recorrido InOrden");
                Console.WriteLine("5. Recorrido PreOrden");
                Console.WriteLine("6. Recorrido PostOrden");
                Console.WriteLine("7. Salir");
                Console.WriteLine("---------------------------------");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("\nIngrese el dato: ");
                        dato = int.Parse(Console.ReadLine());
                        arbol.Insertar(dato);
                        Console.ReadKey();
                        break;

                    case 2:
                        Console.Write("\nIngrese el dato a buscar: ");
                        dato = int.Parse(Console.ReadLine());
                        arbol.BuscarNodo(dato);
                        Console.ReadKey();
                        break;

                    case 3:
                        arbol.Mostrar();
                        Console.ReadKey();
                        break;

                    case 4:
                        arbol.InOrden();
                        Console.ReadKey();
                        break;

                    case 5:
                        arbol.PreOrden();
                        Console.ReadKey();
                        break;

                    case 6:
                        arbol.PostOrden();
                        Console.ReadKey();
                        break;

                    case 7:
                        Console.WriteLine("\nGracias por usar el programa.");
                        break;

                    default:
                        Console.WriteLine("\nOpción incorrecta.");
                        Console.ReadKey();
                        break;
                }

            } while (opcion != 7);
        }
    }
}
