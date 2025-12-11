using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamingResponse
{
    public class PeliculaResponse
    {
        public int CodigoPelicula { get; set; }
        public string TituloPElicula { get; set; }
        public string Genero { get; set; }
        public int AnioEstreno { get; set; }
        public double Precio { get; set; }
        public int Duracion { get; set; }
        public string Director { get; set; }
        public DateOnly FechaIncorporacion { get; set; }
        
        public bool VersionAdicional { get; set; }
        public VersionAdicionalResponse? Version { get; set; }
    }
}
