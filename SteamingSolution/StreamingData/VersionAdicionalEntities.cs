using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StreamingData
{
    public class VersionAdicionalEntities
    {
        public TipoVersion NombreVersion { get; set; }
        public string Idioma { get; set; }
        public DateOnly FechaLimite { get; set; }
    }
}
