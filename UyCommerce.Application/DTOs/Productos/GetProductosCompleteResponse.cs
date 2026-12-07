
namespace UyCommerce.Application.DTOs.Productos
{
    public class GetProductosCompleteResponse
    {
        public List<GetProductosCompleteProductoDto> Productos { get; set; } = [];
    }

    public class GetProductosCompleteProductoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string NombreClave { get; set; } = string.Empty;
        public int VecesComprado { get; set; }
        public GetProductosCompleteCategoriaDto Categoria { get; set; } = new();
        public GetProductosCompleteMarcaDto? Marca { get; set; }
        public int PreguntasCount { get; set; }
        public List<GetProductosCompleteProductoImagenDto> Imagenes { get; set; } = [];
        public List<GetProductosCompleteSkuDto> Skus { get; set; } = [];
        public List<GetProductosCompleteReviewDto> Reviews { get; set; } = [];
        public bool Featured { get; set; } = false;
        public double GetPuntuacionPromedio() => Reviews.Count > 0 ? Reviews.Average(r => r.Puntuacion) : 0;
    }

    public class GetProductosCompleteSkuDto
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Key { get; set; } = string.Empty;
        public int Stock { get; set; }
        public double Precio { get; set; }
        public List<GetProductosCompleteAtributoValorDto> AtributosValores { get; set; } = [];
        public List<GetProductosCompleteProductoImagenDto> Imagenes { get; set; } = [];
    }

    public class GetProductosCompleteAtributoValorDto
    {
        public GetProductosCompleteAtributoDto Atributo { get; set; } = new();
        public string Valor { get; set; } = string.Empty;
    }

    public class GetProductosCompleteAtributoDto
    {
        public string Nombre { get; set; } = string.Empty;
    }

    public class GetProductosCompleteProductoImagenDto
    {
        public string ImagenNombre { get; set; } = string.Empty;
    }

    public class GetProductosCompleteReviewDto
    {
        public int Puntuacion { get; set; }
    }

    public class GetProductosCompleteCategoriaDto
    {
        public string Nombre { get; set; } = string.Empty;
    }

    public class GetProductosCompleteMarcaDto
    {
        public string Nombre { get; set; } = string.Empty;
    }

}
