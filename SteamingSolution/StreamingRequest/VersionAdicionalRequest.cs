using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamingRequest
{
    public class VersionAdicionalRequest
    {
        [Required(ErrorMessage = "El tipo de version es obligatorio")]
        [StringLength(200,ErrorMessage ="El tipo de version no puede contener mas de 200 letras")]
        public string NombreVersion { get; set; }
        [Required(ErrorMessage = "El idioma es obligatorio")]
        [StringLength(200, ErrorMessage = "El idioma no puede contener mas de 200 letras")]
        public string Idioma { get; set; }
        [Required(ErrorMessage = "La fecha es obligatorio")]
        public DateOnly FechaLimite { get; set; }
    }
}
