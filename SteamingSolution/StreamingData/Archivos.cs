using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace StreamingData
{
    public static  class Archivos
    {
        private static readonly string DirectorioBase = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../../../StreamingData/ArchivosJson"));
        private static readonly string DirectorioTesting = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"../../../../StreamingTesting/ArchivosPruebaJson"));
        private static readonly string ArchivoPeliculas = "peliculas.json";
        public static string ObtenerRutaCompleta(string nombrearchivo, bool test)
        {
            var directorio= test? DirectorioTesting:DirectorioBase;
            if (!Directory.Exists(directorio))
            {
                Directory.CreateDirectory(directorio);
            }
            return Path.Combine(directorio, nombrearchivo);
        }

        public  static List<PeliculaEntities> LeerPeliculasDesdeJson(bool test)
        {
            var ruta=ObtenerRutaCompleta(ArchivoPeliculas, test);
            if (File.Exists(ruta))
            {
                var json=File.ReadAllText(ruta);
                return JsonConvert.DeserializeObject<List<PeliculaEntities>>(json) ?? new List<PeliculaEntities>();
            }
            return new List<PeliculaEntities>();
        }
        public static PeliculaEntities GuardarPeliculaJson(PeliculaEntities pelicula,bool test)
        {
            var peliculas= LeerPeliculasDesdeJson(test);
            if (pelicula.CodigoPelicula == 0)
            {
                pelicula.CodigoPelicula = peliculas.Any() ? peliculas.Max(x => x.CodigoPelicula) + 1 : 1;
            }
            else
            {
                 peliculas.RemoveAll(x=>x.CodigoPelicula==pelicula.CodigoPelicula);
            }
            peliculas.Add(pelicula);
            var ruta = ObtenerRutaCompleta(ArchivoPeliculas, test);
            var json = JsonConvert.SerializeObject(peliculas, Formatting.Indented);
            File.WriteAllText(ruta, json);
            return pelicula;
        }
    }
}
