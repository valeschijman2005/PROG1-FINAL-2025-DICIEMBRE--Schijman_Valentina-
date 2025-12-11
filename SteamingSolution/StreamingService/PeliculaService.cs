using StreamingData;
using StreamingRequest;
using StreamingResponse;
namespace StreamingService
{
    public class PeliculaService
    {
        public PeliculaEntities MapearResponseAEntities( PeliculaResponse response)
        {
            var entity = new PeliculaEntities()
            {
                TituloPElicula = response.TituloPElicula,
                AnioEstreno = response.AnioEstreno,
                Precio = response.Precio,
                Director = response.Director,
                Duracion = response.Duracion,
                FechaIncorporacion = response.FechaIncorporacion,
                Genero= response.Genero,

            };
            if (response.Version != null)
            {
                if (Enum.TryParse<TipoVersion>(response.Version.NombreVersion,true,out var version))
                {
                    entity.Version = new VersionAdicionalEntities()
                    {
                        NombreVersion = version,
                        Idioma = response.Version.Idioma,
                        FechaLimite = response.Version.FechaLimite
                    };
                }
                
            }
            return entity;
        }
        public PeliculaResponse MapearEntitiesAResponse(PeliculaEntities entity)
        {
            var response = new PeliculaResponse()
            {
                TituloPElicula = entity.TituloPElicula,
                AnioEstreno = entity.AnioEstreno,
                Precio = entity.Precio,
                Director = entity.Director,
                Duracion = entity.Duracion,
               CodigoPelicula = entity.CodigoPelicula,
                FechaIncorporacion = entity.FechaIncorporacion,
                Genero = entity.Genero,
            };
            if (entity.Version != null)
            {
               
                    response.Version = new VersionAdicionalResponse()
                    {
                        NombreVersion = entity.Version.NombreVersion.ToString(),
                        Idioma = entity.Version.Idioma,
                        FechaLimite =entity.Version.FechaLimite
                    };
            }
            return response;
        }
       
        public Response<PeliculaResponse> AgregarPelicula(AgregarPeliculaRequest request, bool test)
        {
            var peliculaigual=Archivos.LeerPeliculasDesdeJson(test).FirstOrDefault(x=>x.TituloPElicula==request.TituloPElicula);
            if (peliculaigual!=null && !peliculaigual.Eliminada)
            {
                return new Response<PeliculaResponse>
                {
                    Success = false,
                    Message = "Ya existe una pelicula con ese nombre",
                    Data = null
                };
            }
            else
            {
                var response=new Response<PeliculaResponse>();
                response.Data = new PeliculaResponse();
                if (request.VersionAdicional)
                {
                    if (request.Version == null)
                    {
                        return new Response<PeliculaResponse>
                        {
                            Success = false,
                            Message = "Debe ingresar la version adicional",
                            Data = null
                        };
                    }
                    else
                    {
                        if (!Enum.TryParse<TipoVersion>(request.Version.NombreVersion,true, out var versionvalida))
                        {
                            return new Response<PeliculaResponse>
                            {
                                Success = false,
                                Message = "Esa version no existe",
                                Data = null
                            };
                        }
                        else
                        {
                            response.Data.Version = new VersionAdicionalResponse()
                            {
                                NombreVersion = versionvalida.ToString(),
                                FechaLimite = request.Version.FechaLimite,
                                Idioma = request.Version.Idioma,

                            };
                           
                        }
                    }
                }
                response.Data.TituloPElicula=request.TituloPElicula;
                response.Data.Duracion=request.Duracion;
                response.Data.Director=request.Director;
                response.Data.Genero=request.Genero;
                response.Data.FechaIncorporacion=request.FechaIncorporacion;
                response.Data.Precio=request.Precio;
                response.Data.Duracion = request.Duracion;
                var entidad=MapearResponseAEntities(response.Data);
                var entidadguardada = Archivos.GuardarPeliculaJson(entidad, test);
                response.Data.CodigoPelicula=entidadguardada.CodigoPelicula;
                response.Success = true;
                response.Message = "Pelicula guardada con exito";
                return response;
            }
        }
        public Response<PeliculaResponse> DarDeBajaPelicula(int codigopelicula,string motivo, bool test)
        {
            var pelicula=Archivos.LeerPeliculasDesdeJson(test).FirstOrDefault(x=>x.CodigoPelicula==codigopelicula);
            if (pelicula==null)
            {
                return new Response<PeliculaResponse>
                {
                    Success = false,
                    Message = "No existe una pelicula con el codigo proporcionado",
                    Data = null
                };
            }
            else
            {
                if (pelicula.Eliminada)
                {
                    return new Response<PeliculaResponse>
                    {
                        Success = false,
                        Message = "La pelicula ya se encuentra eliminada",
                        Data = null
                    };
                }
                pelicula.MotivoEliminacion = motivo;
                pelicula.FechaEliminacion = DateTime.Now;
                pelicula.Eliminada = true;
                var peliculaguardada = Archivos.GuardarPeliculaJson(pelicula, test);

                return new Response<PeliculaResponse>
                {
                    Success = true,
                    Message = "Pelicula eliminada con exito",
                    Data = MapearEntitiesAResponse(peliculaguardada)
                };
            }
        }
        public Response<PeliculaResponse> ModificarDatosPelicula(ActualizarPeliculaRequest request, int id,bool test)
        {
            var pelicula = Archivos.LeerPeliculasDesdeJson(test).FirstOrDefault(x => x.CodigoPelicula == id);
                {
                if (pelicula == null)
                {
                    return new Response<PeliculaResponse>
                    {
                        Success = false,
                        Message = "No existe una pelicula con el codigo proporcionado",
                        Data = null
                    };
                }
                else
                {
                    if (request.TituloPElicula != null)
                    {
                        pelicula.TituloPElicula = request.TituloPElicula;
                    }
                    if (request.Duracion != null)
                    {
                        pelicula.Duracion = (int)request.Duracion;
                    }
                    if (request.Genero != null)
                    {
                        pelicula.Genero = request.Genero;
                    }
                    if (request.AnioEstreno != null)
                    {
                        pelicula.AnioEstreno = (int)request.AnioEstreno;
                    }
                    if (request.Precio != null)
                    {
                        pelicula.Precio = (double)request.Precio;
                    }
                    if (request.Director != null)
                    {
                        pelicula.Director = request.Director;
                    }
                    if (request.FechaIncorporacion != null)
                    {
                        pelicula.FechaIncorporacion = (DateOnly)request.FechaIncorporacion;
                    }
                    if (request.Version != null)
                    {
                        if (!Enum.TryParse<TipoVersion>(request.Version.NombreVersion, true, out var versionvalida))
                        {
                            return new Response<PeliculaResponse>
                            {
                                Success = false,
                                Message = "Debe ingresar la version adicional",
                                Data = null
                            };
                        }
                        pelicula.Version.NombreVersion = versionvalida;
                        pelicula.Version.Idioma = request.Version.Idioma;
                        pelicula.Version.FechaLimite = request.Version.FechaLimite;

                    }
                    var peliculaguardada = Archivos.GuardarPeliculaJson(pelicula, test);
                    return new Response<PeliculaResponse>()
                    {
                        Success = true,
                        Message = "Pelicula modificada con exito",
                        Data = MapearEntitiesAResponse(peliculaguardada)
                    };
                }
           
            }
        }
    }
}
