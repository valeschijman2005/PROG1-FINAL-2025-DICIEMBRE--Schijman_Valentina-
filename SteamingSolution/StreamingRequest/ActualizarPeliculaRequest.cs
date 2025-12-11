using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamingRequest
{
    public class ActualizarPeliculaRequest
    {

        
        public string? TituloPElicula { get; set; }
        public string? Genero { get; set; }
        public int? AnioEstreno { get; set; }
        public double? Precio { get; set; }
        public int? Duracion { get; set; }
        public string? Director { get; set; }
        public DateOnly? FechaIncorporacion { get; set; }
        public bool? VersionAdicional { get; set; }
        public VersionAdicionalRequest? Version { get; set; }
    }
}
