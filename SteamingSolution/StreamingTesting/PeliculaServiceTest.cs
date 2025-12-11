using StreamingService;
using StreamingRequest;
using StreamingResponse;
namespace StreamingTesting
{
    public class PeliculaServiceTest
    {
        private PeliculaService service;
        [SetUp]
        public void Setup()
        {
            service = new PeliculaService();
        }

        [Test]
        public void AgregarPelicula_Ok()
        {
            var request = new AgregarPeliculaRequest()
            {
                TituloPElicula = "Iron man",
                Genero = "accion",
                AnioEstreno = 2020,
                Precio = 125,
                Director = "Avengers",
                Duracion = 145,
                FechaIncorporacion = new DateOnly(2020, 10, 15),
                VersionAdicional = false,
                Version = new VersionAdicionalRequest()
                {
                    NombreVersion = "doblada",
                    FechaLimite = new DateOnly(2020, 10, 13),
                    Idioma="ingles"
                }

            };
            
            var response = service.AgregarPelicula(request, true);
            Assert.IsNotNull(response.Data);
        }
        [Test]
        public void DarDeBajaPelicula_Ok()
        {
            var id =1;
            var motivo = "expiracion licencia";
            var response = service.DarDeBajaPelicula(id, motivo, true);
            Assert.That(response.Success, Is.True);

        }
            
    }
}