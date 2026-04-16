using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;
using Microsoft.SqlServer.Server;

namespace Ejecucion
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int op = 0;
            Lista l=new Lista();

            do
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.WriteLine("---MUSICA---");
                Console.ResetColor();
                Console.WriteLine("1.Insertar Musica");
                Console.WriteLine("2.Mostrar Primero - Ultimo");
                //Console.WriteLine("3.Mostrar Ultimo - Primero");
                Console.WriteLine("3.Buscar Musica");
                Console.WriteLine("4.Eliminar Musica");
                Console.WriteLine("0.Salir");
                Console.ForegroundColor = ConsoleColor.DarkYellow;
                Console.Write("INGRESE UNA OPCION: ");
                Console.ResetColor();
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("CHAU :3");
                        break;
                    case 1:

                        Musica M = new Musica();
                        string cancion, artista;
                        int lan;
                        Console.Write("INGRESE EL NOMBRE DE LA CANCION: ");
                        M.cancion = Console.ReadLine();
                        Console.Write("INGRESE EL AÑO DE LANZAMIENTO: ");
                        M.lanzamiento=double.Parse(Console.ReadLine());
                        Console.Write("INGRESE EL NOMBRE DEL ARTISTA: ");
                        M.artista = Console.ReadLine();
                        Console.Write("INGRESE EL NOMBRE DEL ALBUM: ");
                        M.album = Console.ReadLine();
                        l.insertar(M);
                        break;
                    case 2:
                        l.MostrarPU();
                        break;
                    case 3:
                        string art;
                        Console.WriteLine("INGRESE EL NOMBRE DEL ARTISTA: ");
                        art = Console.ReadLine();
                        l.Buscar(art);
                        break;
                }
                Console.ReadKey();
            }
            while (op != 0);
        }
    }
}
