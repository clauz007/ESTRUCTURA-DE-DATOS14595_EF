using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_GRUPO2
{
    internal class ArbolRojoNegro
    {
        private Nodo raiz;

        public void Insertar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (raiz == null)
            {
                nuevo.EsRojo = false;
                raiz = nuevo;
                Console.WriteLine("\nNodo insertado correctamente.");
                nuevo.Mostrar();
                return;
            }

            Nodo actual = raiz;
            Nodo padre = null;

            while (actual != null)
            {
                padre = actual;

                if (dato < actual.Dato)
                    actual = actual.Izquierdo;
                else if (dato > actual.Dato)
                    actual = actual.Derecho;
                else
                {
                    Console.WriteLine("\nEse dato ya existe.");
                    return;
                }
            }

            nuevo.Padre = padre;

            if (dato < padre.Dato)
                padre.Izquierdo = nuevo;
            else
                padre.Derecho = nuevo;

            Balancear(nuevo);

            Console.WriteLine("\nNodo insertado correctamente.");
            nuevo.Mostrar();
        }

        private void Balancear(Nodo nodo)
        {
            while (nodo != raiz && nodo.Padre.EsRojo)
            {
                Nodo abuelo = nodo.Padre.Padre;

                if (nodo.Padre == abuelo.Izquierdo)
                {
                    Nodo tio = abuelo.Derecho;

                    if (tio != null && tio.EsRojo)
                    {
                        nodo.Padre.EsRojo = false;
                        tio.EsRojo = false;
                        abuelo.EsRojo = true;
                        nodo = abuelo;
                    }
                    else
                    {
                        if (nodo == nodo.Padre.Derecho)
                        {
                            nodo = nodo.Padre;
                            RotarIzquierda(nodo);
                        }

                        nodo.Padre.EsRojo = false;
                        abuelo.EsRojo = true;
                        RotarDerecha(abuelo);
                    }
                }
                else
                {
                    Nodo tio = abuelo.Izquierdo;

                    if (tio != null && tio.EsRojo)
                    {
                        nodo.Padre.EsRojo = false;
                        tio.EsRojo = false;
                        abuelo.EsRojo = true;
                        nodo = abuelo;
                    }
                    else
                    {
                        if (nodo == nodo.Padre.Izquierdo)
                        {
                            nodo = nodo.Padre;
                            RotarDerecha(nodo);
                        }

                        nodo.Padre.EsRojo = false;
                        abuelo.EsRojo = true;
                        RotarIzquierda(abuelo);
                    }
                }
            }

            raiz.EsRojo = false;
        }

        private void RotarIzquierda(Nodo x)
        {
            Nodo y = x.Derecho;
            x.Derecho = y.Izquierdo;

            if (y.Izquierdo != null)
                y.Izquierdo.Padre = x;

            y.Padre = x.Padre;

            if (x.Padre == null)
                raiz = y;
            else if (x == x.Padre.Izquierdo)
                x.Padre.Izquierdo = y;
            else
                x.Padre.Derecho = y;

            y.Izquierdo = x;
            x.Padre = y;
        }

        private void RotarDerecha(Nodo y)
        {
            Nodo x = y.Izquierdo;
            y.Izquierdo = x.Derecho;

            if (x.Derecho != null)
                x.Derecho.Padre = y;

            x.Padre = y.Padre;

            if (y.Padre == null)
                raiz = x;
            else if (y == y.Padre.Derecho)
                y.Padre.Derecho = x;
            else
                y.Padre.Izquierdo = x;

            x.Derecho = y;
            y.Padre = x;
        }

        public Nodo Buscar(int dato)
        {
            Nodo actual = raiz;

            while (actual != null)
            {
                if (dato == actual.Dato)
                    return actual;

                actual = dato < actual.Dato ? actual.Izquierdo : actual.Derecho;
            }

            return null;
        }

        public void BuscarNodo(int dato)
        {
            Nodo nodo = Buscar(dato);

            if (nodo == null)
                Console.WriteLine("\nNodo no encontrado.");
            else
                nodo.Mostrar();
        }

        public void Mostrar()
        {
            Console.WriteLine("\n-------- ÁRBOL --------\n");
            MostrarArbol(raiz, "", true);
            Console.WriteLine("\n-------------------------\n");
        }

        private void MostrarArbol(Nodo nodo, string espacio, bool ultimo)
        {
            if (nodo == null)
                return;

            Console.Write(espacio);

            if (ultimo)
            {
                Console.Write("└── ");
                espacio += "    ";
            }
            else
            {
                Console.Write("├── ");
                espacio += "│   ";
            }

            Console.WriteLine(nodo.Dato + " (" + nodo.Color() + ")");

            MostrarArbol(nodo.Izquierdo, espacio, false);
            MostrarArbol(nodo.Derecho, espacio, true);
        }

        public void InOrden()
        {
            Console.Write("\nInOrden: ");
            InOrden(raiz);
            Console.WriteLine();
        }

        private void InOrden(Nodo nodo)
        {
            if (nodo == null)
                return;

            InOrden(nodo.Izquierdo);
            Console.Write(nodo.Dato + " ");
            InOrden(nodo.Derecho);
        }

        public void PreOrden()
        {
            Console.Write("\nPreOrden: ");
            PreOrden(raiz);
            Console.WriteLine();
        }

        private void PreOrden(Nodo nodo)
        {
            if (nodo == null)
                return;

            Console.Write(nodo.Dato + " ");
            PreOrden(nodo.Izquierdo);
            PreOrden(nodo.Derecho);
        }

        public void PostOrden()
        {
            Console.Write("\nPostOrden: ");
            PostOrden(raiz);
            Console.WriteLine();
        }

        private void PostOrden(Nodo nodo)
        {
            if (nodo == null)
                return;

            PostOrden(nodo.Izquierdo);
            PostOrden(nodo.Derecho);
            Console.Write(nodo.Dato + " ");
        }
    }
}

