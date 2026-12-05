using UyCommerce.Application.DTOs;
using UyCommerce.Application.DTOs.Preguntas;

namespace UyCommerce.Application.Contracts.ServicesAbstractions
{
    public interface IPreguntaService
    {
        Task<GetPreguntasResponse> GetPreguntas(bool? answered);
        Task UpdatePreguntaRespuesta(RespuestaDTO respuesta);
        Task CreatePregunta(CreatePreguntaRequest preguntaDto, int userId);
    }
}
