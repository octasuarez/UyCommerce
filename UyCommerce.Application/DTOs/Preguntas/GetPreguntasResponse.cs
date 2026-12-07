namespace UyCommerce.Application.DTOs.Preguntas
{
    public class GetPreguntasResponse
    {
        public List<GetPreguntasPreguntaDto> Preguntas { get; set; } = [];
    }

    public class GetPreguntasPreguntaDto
    {
        public int Id { get; set; }
        public GetPreguntasProductoDto Producto { get; set; } = new();
        public required virtual GetPreguntasUsuarioDto Usuario { get; set; }
        public required string Contenido { get; set; }
        public DateTime Fecha { get; set; }
        public GetPreguntasRespuestaDto? Respuesta { get; set; }
    }

    public class GetPreguntasProductoDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string NombreClave { get; set; } = string.Empty;
        public List<GetPreguntasProductoImagenDto>? Imagenes { get; set; }
    }

    public class GetPreguntasProductoImagenDto
    {
        public string ImagenNombre { get; set; } = string.Empty;
    }

    public class GetPreguntasUsuarioDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }

    public class GetPreguntasRespuestaDto
    {
        public string Contenido { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}
