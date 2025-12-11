
using System.ComponentModel.DataAnnotations;

namespace StreamingRequest
{
    public class AgregarPeliculaRequest
    {
        [Required(ErrorMessage ="El nombre es obligatorio")]
        public string TituloPElicula { get; set; }
        [Required(ErrorMessage = "El genero es obligatorio")]
        public string Genero { get; set; }
        [Required(ErrorMessage = "El año es obligatorio")]
        [Range(2,4,ErrorMessage ="El año no puede ser mayor a 4 digitos")]
        public int AnioEstreno { get; set; }

        [Required(ErrorMessage = "El precio es obligatorio")]
        public double Precio { get; set; }
        [Required(ErrorMessage = "La duracion es obligatoria")]
        public int Duracion { get; set; }
        [Required(ErrorMessage = "El Director es obligatorio")]
        public string Director { get; set; }
        [Required(ErrorMessage = "La fecha es obligatoria")]
        public DateOnly FechaIncorporacion { get; set; }
        
        public bool VersionAdicional { get; set; }
        public VersionAdicionalRequest? Version { get; set; }
    }
}

