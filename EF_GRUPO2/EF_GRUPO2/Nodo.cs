using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_GRUPO2
{
    internal class Nodo
    {
        public int Dato;
        public bool EsRojo;
        public Nodo Padre;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int dato)
        {
            Dato = dato;
            EsRojo = true;
            Padre = null;
            Izquierdo = null;
            Derecho = null;
        }

        public string Color()
        {
            return EsRojo ? "Rojo" : "Negro";
        }

        public void Mostrar()
        {
            Console.WriteLine("---------------------------------");
            Console.WriteLine("Dato   : " + Dato);
            Console.WriteLine("Color  : " + Color());
            Console.WriteLine("Padre  : " + (Padre != null ? Padre.Dato.ToString() : "Ninguno"));
            Console.WriteLine("Izq.   : " + (Izquierdo != null ? Izquierdo.Dato.ToString() : "Ninguno"));
            Console.WriteLine("Der.   : " + (Derecho != null ? Derecho.Dato.ToString() : "Ninguno"));
            Console.WriteLine("---------------------------------");
        }
    }
}

