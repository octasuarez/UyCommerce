namespace UyCommerce.Application.DTOs.Productos
{
    public class GetProductoAtributosReponse
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<GetProductoImageDto> Imagenes { get; set; } = [];
        public List<GetProductoAtributosDto> Atributos { get; set; } = [];
    }

    public class GetProductoImageDto
    {
        public string ImagenNombre { get; set; } = string.Empty;
    }

    public class GetProductoAtributosDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<GetProductoAtributosValorDto> Valores { get; set; } = [];
    }

    public class GetProductoAtributosValorDto
    {
        public int Id { get; set; }
        public string Valor { get; set; } = string.Empty;
    }
}
