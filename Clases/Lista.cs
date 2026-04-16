using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Lista
    {
        public Nodo primero = null;
        public Nodo ultimo = null;

        public void insertar(Musica d)
        {
            Nodo nuevo = new Nodo();
            nuevo.dato = d;

            if (primero == null)
            {
                primero = nuevo;
                ultimo = nuevo;
            }
            else
            {
                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                ultimo = nuevo;
            }
        }

        public void MostrarPU()
        {
            Nodo temporal = primero;
            while (temporal != null)
            {
                Console.WriteLine(temporal.dato);
                temporal = temporal.siguiente;
            }
        }

        public void MostrarUP()
        {
            Nodo temporal = ultimo;
            while (temporal != null)
            {
                Console.WriteLine(temporal.dato);
                temporal = temporal.anterior;
            }
        }
        public void Buscar(string artista)
        {
            Nodo temporal = primero;
            while (temporal != null)
            {
                if (temporal.dato.artista.ToLower()== artista.ToLower())
                {
                    Console.WriteLine(temporal.dato);
                }
                temporal = temporal.siguiente;
            }
            Console.WriteLine("Cancion no encontrada");
        }
        public void Eliminar(string cancion)
        {
            Nodo temporal = primero;
            while (temporal != null)
            {
                if (temporal.dato.cancion.ToLower() == cancion.ToLower())
                {
                    if (temporal == primero)
                    {
                        primero = temporal.siguiente;
                        if (primero != null)
                            primero.anterior = null;
                    }
                    else if (temporal == ultimo)
                    {
                        ultimo = temporal.anterior;
                        if (ultimo != null)
                            ultimo.siguiente = null;
                    }
                    else
                    {
                        temporal.anterior.siguiente = temporal.siguiente;
                        temporal.siguiente.anterior = temporal.anterior;
                    }
                    Console.WriteLine("Cancion eliminada");
                    return;
                }
                temporal = temporal.siguiente;
            }
            Console.WriteLine("Cancion no encontrada");
        }
    }

}
