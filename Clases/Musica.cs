using System;

namespace Clases
{
    public class Musica
    {
        public string cancion;
        public double lanzamiento;
        public string artista;
        public string album;

        public override string ToString()
        {
            Console.WriteLine("---------------------");
            return $"Cancion: {cancion}\n" +
               $"Año: {lanzamiento}\n" +
               $"Artista: {artista}\n" +
               $"Album: {album}";
        }
    }
}