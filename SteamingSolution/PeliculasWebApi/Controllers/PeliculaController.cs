using StreamingService;
using StreamingRequest;
using StreamingResponse;
using Microsoft.AspNetCore.Mvc;

namespace PeliculasWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PeliculaController : ControllerBase
    {
        private PeliculaService peliculaService = new PeliculaService();

        [HttpPost]
        public ActionResult AgregarPelicula(AgregarPeliculaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = peliculaService.AgregarPelicula(request, false);
            if ( !response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
        [HttpPut("{id}")]
        public ActionResult ActualizarPelicula(int id, [FromBody]ActualizarPeliculaRequest request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = peliculaService.ModificarDatosPelicula(request, id, false);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
        [HttpDelete("{id}")]
        public ActionResult EliminarPelicula(int id, [FromBody] string motivo)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var response = peliculaService.DarDeBajaPelicula(id, motivo, false);
            if (!response.Success)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }
    }
}
