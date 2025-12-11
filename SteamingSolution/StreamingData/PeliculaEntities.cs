namespace StreamingData
{
    public class PeliculaEntities
    {
        public int CodigoPelicula {  get; set; }
        public string TituloPElicula { get; set; }
        public string Genero { get; set; }
        public int AnioEstreno { get; set; }
        public double Precio { get; set; }
        public int Duracion { get; set; }
        public string Director { get; set; }    
        public DateOnly FechaIncorporacion { get; set; }
        public DateTime? FechaEliminacion { get; set; }
        public string MotivoEliminacion { get;set; }
        public bool Eliminada { get; set; }=false;
        public bool VersionAdicional { get; set; }
        public VersionAdicionalEntities Version { get;set; }
    }
}
