using Mapster;
using System;
using System.Collections.Generic;
using System.Text;
using UyCommerce.Application.DTOs.Atributos;
using UyCommerce.Application.DTOs.Carritos;
using UyCommerce.Application.DTOs.Categorias;
using UyCommerce.Application.DTOs.Images;
using UyCommerce.Application.DTOs.Marcas;
using UyCommerce.Application.DTOs.Ordenes;
using UyCommerce.Application.DTOs.Preguntas;
using UyCommerce.Application.DTOs.Productos;
using UyCommerce.Application.DTOs.Reviews;
using UyCommerce.Application.DTOs.Usuarios;
using UyCommerce.Domain.Entities;

namespace UyCommerce.Application.Mappings
{
    public class MappingProfiles : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<Sku, GetProductosSkuDto>()
                .Map(dest => dest.Id, src => src.Id)
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.Key, src => src.Key)
                .Map(dest => dest.Precio, src => src.Precio)
                .Map(dest => dest.PrecioAnterior, src => src.PrecioAnterior)
                .Map(dest => dest.Puntuacion, src => src.Producto.GetPuntuacionPromedio())
                .Map(dest => dest.Imagenes, src => src.Imagenes.Select(i => i.ImagenNombre));

            config.NewConfig<Categoria, GetProductosCategoriaDto>();
            config.NewConfig<Categoria, GetProductosCategoriaSelectedDto>();

            config.NewConfig<AtributoValor, GetSkuByKeyAtributoValorDto>()
                .Map(dest => dest.Atributo, src => src.Atributo.Nombre)
                .Map(dest => dest.Valor, src => src.Valor);

            config.NewConfig<Review, GetSkuByKeyReviewDto>()
                .Map(dest => dest.UsuarioNombre, src => src.Usuario.Nombre)
                .Map(dest => dest.Puntuacion, src => src.Puntuacion)
                .Map(dest => dest.Texto, src => src.Texto);

            config.NewConfig<Producto, GetSkuByKeyProductoDto>()
                .Map(dest => dest.Puntuacion, src => src.GetPuntuacionPromedio());

            config.NewConfig<Sku, GetSkuByKeySkuDto>()
                .Map(dest => dest.Imagenes, src => src.Imagenes.Select(i => i.ImagenNombre));

            config.NewConfig<Pregunta, GetSkuByKeyPreguntaDto>()
                .Map(dest => dest.NombreUsuario, src => src.Usuario.Nombre)
                .Map(dest => dest.Fecha, src => src.Fecha)
                .Map(dest => dest.Contenido, src => src.Contenido)
                .Map(dest => dest.Respuesta, src => src.Respuesta.Contenido);

            config.NewConfig<Categoria, GetSkuByKeyCategoriaDto>()
                .Map(dest => dest.Nombre, src => src.Nombre)
                .Map(dest => dest.CategoriaPadreNombre, src => src.CategoriaPadre != null ? src.CategoriaPadre.Nombre : string.Empty);

            config.NewConfig<Sku, GetFeaturedProductsSkuDto>()
                .Map(dest => dest.ProductoPuntuacion, src => src.Producto.GetPuntuacionPromedio())
                .Map(dest => dest.Imagenes, src => src.Imagenes.Select(i => i.ImagenNombre));

            config.NewConfig<Categoria, GetFeaturedProductsCategoriaDto>()
                .Map(dest => dest.Imagen, src => src.ImagenNombre);

            config.NewConfig<Orden, GetOrdenesByUsuarioIdResponse>();

            config.NewConfig<Orden, GetOrdenByIdResponse>();

            config.NewConfig<Orden, GetOrdenesUsuariosOrdenDto>();
            config.NewConfig<Usuario, GetOrdenesUsuariosUsuarioDto>();

            config.NewConfig<Atributo, GetAtributosAtributoDto>();

            config.NewConfig<Review, GetReviewDto>();
            config.NewConfig<Producto, GetReviewsProductoDto>();

            config.NewConfig<Usuario, AuthenticateUsuarioResponse>()
                .Map(dest => dest.Rol, src => (AuthenticateUsuarioRol)src.Rol.Id);

            config.NewConfig<ProductoCarrito, GetCarritoCompleteByUserIdProductoCarritoDto>()
                .Map(dest => dest.Total, src => src.GetTotalString());

            config.NewConfig<Carrito, GetCarritoCompleteByUserIdResponse>()
                .Map(dest => dest.Total, src => src.GetTotal());

            config.NewConfig<Categoria, GetCategoriasDto>();

            config.NewConfig<Marca, GetMarcasDto>();
            config.NewConfig<Marca, GetMarcasWithProductosMarcaDto>();

            config.NewConfig<Categoria, GetCategoriaByIdResponse>();
            config.NewConfig<Categoria, GetCategoriasCompleteDto>();

            config.NewConfig<Atributo, GetCategoriaAtributosAtributoDto>();

            config.NewConfig<Producto, GetProductoAtributosReponse>();

            config.NewConfig<Pregunta, GetPreguntasPreguntaDto>();

            config.NewConfig<Usuario, GetUsuariosClientesDto>()
                .Map(dest => dest.Ordenes, src => src.Ordenes != null ? src.Ordenes.Count : 0)
                .Map(dest => dest.OrdenesTotal, src => src.Ordenes != null ? src.Ordenes.Sum(o => o.Total) : 0)
                .Map(dest => dest.Preguntas, src => src.Preguntas != null ? src.Preguntas.Count : 0)
                .Map(dest => dest.Reviews, src => src.Reviews.Count)
                .Map(dest => dest.Productos , src => src.Carrito.Productos != null ? src.Carrito.Productos.Count : 0);

            config.NewConfig<Sku, GetFavoritosSkuDto>()
                .Map(dest => dest.Imagenes,src => src.Imagenes != null ? src.Imagenes.Select(i => i.ImagenNombre) : new List<string>());

            config.NewConfig<CarouselImage, GetCarouselImageDto>();

            config.NewConfig<Producto, GetProductosCompleteProductoDto>()
                .Map(dest => dest.PreguntasCount,src => src.Preguntas.Count);
        }



    }
}
