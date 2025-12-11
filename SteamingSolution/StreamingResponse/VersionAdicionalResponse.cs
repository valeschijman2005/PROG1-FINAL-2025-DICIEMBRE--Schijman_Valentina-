using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamingResponse
{
    public class VersionAdicionalResponse
    {
        public string NombreVersion { get; set; }
        public string Idioma { get; set; }
        public DateOnly FechaLimite { get; set; }
    }
}
