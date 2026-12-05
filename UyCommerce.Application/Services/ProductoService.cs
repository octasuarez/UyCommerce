using MapsterMapper;
using UyCommerce.Application.Common.Enums;
using UyCommerce.Application.Contracts.Persistance;
using UyCommerce.Application.Contracts.Persistance.Services;
using UyCommerce.Application.Contracts.ServicesAbstractions;
using UyCommerce.Application.DTOs;
using UyCommerce.Application.DTOs.Productos;
using UyCommerce.Domain.Entities;
using UyCommerce.Domain.Exceptions;

namespace UyCommerce.Application.Services
{
    public class ProductoService : IProductoService
    {
        private readonly string _imgFilesPath;
        private readonly IProductoRepository _productoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly IMarcaRepository _marcaRepository;
        private readonly IImagesService _imagesService;
        private readonly IFileService _fileService;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ISkuRepository _skuRepository;
        private readonly IOrdenRepository _ordenRepository;
        private readonly ICarritoService _carritoService;
        private readonly IMapper _mapper;
        private readonly ICarritoRepository _carritoRepository;

        public ProductoService(IProductoRepository productoRepository
            , ICategoriaRepository categoriaRepository
            , IMarcaRepository marcaRepository
            , IImagesService imagesService
            , IFileService fileService
            , IUsuarioRepository usuarioRepository
            , ISkuRepository skuRepository
            , IOrdenRepository ordenRepository
            , ICarritoService carritoService
            , IMapper mapper
            , ICarritoRepository carritoRepository)
        {
            _productoRepository = productoRepository;
            this._categoriaRepository = categoriaRepository;
            this._marcaRepository = marcaRepository;
            this._imagesService = imagesService;
            this._fileService = fileService;
            this._usuarioRepository = usuarioRepository;
            this._skuRepository = skuRepository;
            this._ordenRepository = ordenRepository;
            this._carritoService = carritoService;
            this._mapper = mapper;
            this._carritoRepository = carritoRepository;
            this._imgFilesPath = "Imagenes/Productos";
        }

        #region Productos

        public async Task AddProducto(AddProductoRequest addProductoDto)
        {
            Producto newProducto = new();
            var productoDb = await _productoRepository.GetProductoByNombreAsync(addProductoDto.Nombre);
            if (productoDb != null)
                throw new ArgumentOutOfRangeException("", $"{nameof(Producto)} con nombre {addProductoDto.Nombre} ya existe.");

            var categoria = await _categoriaRepository.GetCategoriaByIdCompleteAsync(addProductoDto.CategoriaId)
                ?? throw new NotFoundException(nameof(Categoria), addProductoDto.CategoriaId);

            var marca = await _marcaRepository.GetByIdAsync(addProductoDto.MarcaId)
                ?? throw new NotFoundException(nameof(Marca), addProductoDto.MarcaId);

            var atributos = categoria?.Atributos?.Where(a => addProductoDto.Atributos.Contains(a.Id)).ToList();
            var nombreClave = addProductoDto.Nombre.ToLower().Replace(" ", "-");
            var imgFileNames = addProductoDto.Imagenes.Select(i => i.ImageName).ToList();

            newProducto.Nombre = addProductoDto.Nombre;
            newProducto.NombreClave = nombreClave;
            newProducto.Descripcion = addProductoDto.Descripcion;
            newProducto.Categoria = categoria;
            newProducto.Marca = marca;
            newProducto.Atributos = atributos;
            newProducto.Imagenes = [];

            foreach (var img in addProductoDto.Imagenes)
            {
                if (img.Stream != null && img.Stream.Length > 0)
                {
                    await _imagesService.SaveImageFile(img.ImageName, img.Stream, _imgFilesPath);
                    var newProductoImagen = new ProductoImagen { ImagenNombre = img.ImageName };
                    newProducto.Imagenes.Add(newProductoImagen);
                }
            }
            await _productoRepository.CreateAsync(newProducto);
        }

        public async Task FeatureProduct(int id, bool feature)
        {
            var producto = await _productoRepository.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(Producto), id);
            producto.Featured = feature;
            await _productoRepository.UpdateAsync(producto);
        }

        public async Task<GetFeaturedProductsResponse> GetFeaturedProducts(int? userId)
        {
            GetFeaturedProductsResponse result = new();
            var productos = await _productoRepository.GetFeaturedProductsAsync();

            if (productos.Count > 0)
            {
                result.Skus = _mapper.Map<List<GetFeaturedProductsSkuDto>>(productos
                    .OrderByDescending(p => p.GetPuntuacionPromedio())
                    .Select(p => p.Skus!.First()).ToList());
            }

            if (userId != null)
            {
                var usuario = await _usuarioRepository.GetUsuarioAndFavoritos((int)userId);
                var favoritos = usuario != null && usuario.Favoritos != null ? (List<Sku>)usuario.Favoritos : [];
                result.Skus.ForEach(s => s.EsFavorito = favoritos.Exists(f => f.Id == s.Id));
            }

            var categorias = await _categoriaRepository.GetCategoriasInicioAsync();
            var carousel = await _imagesService.GetCarouselImages();

            result.Categorias = _mapper.Map<List<GetFeaturedProductsCategoriaDto>>(categorias);
            result.ImagenesCarousel = carousel.Images.Select(c => c.Name).ToList();

            return result;
        }

        public async Task<GetProductoAtributosReponse> GetProductoAtributos(int id)
        {
            var producto = await _productoRepository.GetProductoCompleteByIdNoTrackingAsync(id)
                ?? throw new NotFoundException(nameof(Producto), id);
            return _mapper.Map<GetProductoAtributosReponse>(producto);
        }

        public async Task<GetProductosResponse> GetProductosByQuery(string query, ProductsOrderBy orderBy, int pag, int qty, int? userId)
        {
            GetProductosResponse result = new();
            var skus = await _productoRepository.GetProductosByQueryAsync(query, orderBy, pag - 1, qty);
            result.Skus = _mapper.Map<List<GetProductosSkuDto>>(skus);
            result.TotalItems = skus.Count;
            var categorias = await _categoriaRepository.GetCategoriasPadreAsync();
            result.Categorias = _mapper.Map<List<GetProductosCategoriaDto>>(categorias);
            result.NumberOfPages = (result.TotalItems + qty - 1) / qty;
            result.Page = pag;
            if (userId != null)
            {
                var user = await _usuarioRepository.GetUsuarioAndFavoritos((int)userId);
                var favoritos = user != null && user.Favoritos != null ? (List<Sku>)user.Favoritos : [];
                result.Skus.ForEach(s => s.EsFavorito = favoritos.Exists(f => f.Id == s.Id));
            }
            return result;
        }

        public async Task<List<GetProductosByQueryNameResponse>> GetProductosByQueryName(string query)
        {
            var productos = await _productoRepository.GetProductosByQueryNameAsync(query);
            var result = productos.Select(p => new GetProductosByQueryNameResponse
            {
                Id = p.Id,
                Nombre = p.Nombre,
                NombreClave = p.NombreClave,
                ImagenNombre = p.Imagenes!.First().ImagenNombre
            }).ToList();

            return result ??= [];
        }

        public async Task<GetProductosCompleteResponse> GetProductosComplete()
        {
            GetProductosCompleteResponse response = new();
            var productos = await _productoRepository.GetProductosCompleteAsync();
            response.Productos = _mapper.Map<List<GetProductosCompleteProductoDto>>(productos);
            return response;
        }

        public async Task DeleteProducto(int id)
        {
            var producto = await _productoRepository.GetByIdAsync(id)
                ?? throw new NotFoundException(nameof(Producto), id);

            var ordenesWithProducto = await _ordenRepository.GetOrdenesByProductoIdAsync(id);
            if (ordenesWithProducto.Count > 0)
                throw new ArgumentOutOfRangeException("No se puede eliminar el producto porque existen ordenes con el");

            var productosCarrito = await _carritoRepository.GetProductosCarritoByProductoIdAsync(id);
            if (productosCarrito.Count > 0) await _carritoRepository.DeleteProductosCarritoAsync(productosCarrito);

            await _productoRepository.DeleteAsync(producto);
        }

        public async Task<GetProductosResponse> GetProductosByCategoria(string categoria, string[]? filtros, int? usuarioId, int orden, int pag, int qty)
        {
            GetProductosResponse result = new();
            var categoriaDb = await _categoriaRepository.GetCategoriaByNameAsync(categoria)
                ?? throw new NotFoundException(nameof(Categoria), categoria);
            var categoriasInicio = await _categoriaRepository.GetCategoriasInicioAsync();
            var skus = await _skuRepository.GetSkusByCategoriaOrCategoriaPadreIdAsync(categoriaDb.Id);
            List<Sku> productosFavUsuario = [];
            if (usuarioId != null)
            {
                var user = await _usuarioRepository.GetUsuarioAndFavoritos((int)usuarioId)
                    ?? throw new NotFoundException(nameof(Usuario), usuarioId);
                productosFavUsuario = [.. user.Favoritos];
            }

            List<KeyValuePair<string, string>> atributosValores = [];
            if (filtros != null && filtros.Count() > 0)
            {
                atributosValores = GetAtributosDeFiltros(filtros);
                skus = skus.Where(s => atributosValores.All(atr => s.AtributosValores!
                                                       .Any(av => av.Atributo!.Nombre!.ToLower() == atr.Key && av.Valor!.ToLower() == atr.Value)))
                                                       .ToList();
            }
            var filtrosGrp = skus.SelectMany(s => s.AtributosValores!).DistinctBy(a => a.Id).GroupBy(s => s.Atributo)!;
            if (atributosValores.Count == 0)
            {
                skus = [.. skus.DistinctBy(s => s.ProductoId)];
            }

            var numberOfPages = decimal.Divide(skus.Count, qty);
            var numPag = pag > 0 ? pag - 1 : 0;

            switch ((ProductsOrderBy)orden)
            {
                case ProductsOrderBy.PriceDesc:
                    skus = [.. skus.OrderByDescending(s => s.Precio)];
                    break;
                case ProductsOrderBy.PriceAsc:
                    skus = [.. skus.OrderBy(s => s.Precio)];
                    break;
                case ProductsOrderBy.RatingDesc:
                    skus = [.. skus.OrderByDescending(s => s.Producto.GetPuntuacionPromedio())];
                    break;
                default:
                    break;
            }

            result.Skus = _mapper.Map<List<GetProductosSkuDto>>(skus.Skip(numPag * qty).Take(qty));
            if (productosFavUsuario.Count > 0)
            {
                result.Skus.ForEach(s => s.EsFavorito = productosFavUsuario.Exists(f => f.Id == s.Id));
            }
            result.NumberOfPages = (skus.Count + qty - 1) / qty;
            result.Categoria = _mapper.Map<GetProductosCategoriaSelectedDto>(categoriaDb);
            result.Categorias = _mapper.Map<List<GetProductosCategoriaDto>>(categoriasInicio);
            result.Filtros = [.. filtrosGrp.Select(g => new GetProductosFiltrosDto() { Nombre = g.Key.Nombre, Valores = g.Select(av => av.Valor).ToList() })];
            result.Atributos = atributosValores;
            result.Page = numPag + 1;
            var subCategorias = categoriaDb.SubCategorias?.Count > 0 ? categoriaDb.SubCategorias.OrderBy(c => c.Id).ToList() :
                categoriaDb.CategoriaPadre?.SubCategorias?.OrderBy(c => c.Id).ToList();
            result.SubCategorias = _mapper.Map<List<GetProductosCategoriaDto>>(subCategorias);

            return result;
        }

        private static List<KeyValuePair<string, string>> GetAtributosDeFiltros(string[] filtros)
        {
            List<KeyValuePair<string, string>> atributosValores = new();

            for (int i = 0; i < filtros.Length; i++)
            {
                if (filtros[i].Contains('-'))
                {
                    var atributoValor = filtros[i].Split("-");
                    atributosValores.Add(new KeyValuePair<string, string>(atributoValor[0].ToLower(), atributoValor[1].ToLower()));
                }
            }
            return atributosValores;
        }

        #endregion Productos

        #region Skus

        public async Task<GetSkuByKeyResponse> GetSkuByKey(string key, int? usuarioId)
        {
            GetSkuByKeyResponse result = new();
            var sku = await _skuRepository.GetSkuByKeyAsync(key)
                ?? throw new NotFoundException(nameof(Sku), key);

            var skus = await _skuRepository.GetSkusByProductoIdAsync(sku.ProductoId);

            result.Sku = _mapper.Map<GetSkuByKeySkuDto>(sku);
            result.Categoria = _mapper.Map<GetSkuByKeyCategoriaDto>(sku.Producto.Categoria);
            var productosRelacionados = await _skuRepository.GetSkusByCategoriaOrCategoriaPadreIdAsync(sku.Producto.Categoria.Id);
            result.ProductosRelacionados = productosRelacionados.Count > 0 ? _mapper.Map<List<GetSkuByKeySkuDto>>(productosRelacionados) : [];

            if (usuarioId != null)
            {
                var usuario = await _usuarioRepository.GetUsuarioAndFavoritos((int)usuarioId)
                ?? throw new NotFoundException(nameof(Usuario), usuarioId);
                result.ProductosRelacionados.ForEach(p => p.EsFavorito = usuario.Favoritos.Any(f => f.Id == p.Id));
            }

            if (sku.AtributosValores != null && sku.AtributosValores.Count > 0)
            {
                List<AtributoValor> opciones = skus
                                               .SelectMany(s => s.AtributosValores)
                                               .Select(a => new AtributoValor()
                                               {
                                                   Id = a.Id,
                                                   Valor = a.Valor,
                                                   Atributo = new Atributo()
                                                   {
                                                       Id = a.Atributo.Id,
                                                       Nombre = a.Atributo.Nombre,
                                                   }
                                               }).ToList();

                opciones = [.. opciones.Distinct()];

                var opcionesPorAtributo = opciones.GroupBy(a => a.Atributo.Id)
                                                  .Select(g => new AtributoDto
                                                  {
                                                      Nombre = g.First(a => a.Atributo.Id == g.Key).Atributo.Nombre,
                                                      Valores = g.GroupBy(g => g.Id).Select(v => v.First().Valor).ToList()
                                                  }).ToList();
                result.Opciones = opcionesPorAtributo;
            }

            return result;
        }

        public async Task AddSkuProducto(AddSkuAProductoRequest addSkuAProductoDto)
        {
            var producto = await _productoRepository.GetProductoCompleteByIdAsync(addSkuAProductoDto.ProductoId)
                ?? throw new NotFoundException(nameof(Producto), addSkuAProductoDto.ProductoId);

            if(producto.Skus?.Count > 0 && (producto.Atributos == null || producto.Atributos.Count == 0))
                throw new Exception("No se pueden crear mas Skus para este producto.");

            if (producto.Skus!.Any(s => s.Nombre.ToLower() == addSkuAProductoDto.Nombre.ToLower()))
                throw new Exception("Ya existe un sku con el mismo nombre.");

            if (producto.Atributos != null && producto.Atributos.Count > 0)
            {
                if (addSkuAProductoDto.AtributoValores == null || addSkuAProductoDto.AtributoValores.Count == 0)
                {
                    throw new Exception("Falta agregar los atributos.");
                }
                if (producto.Skus!.Any(s => s.AtributosValores!.All(a => addSkuAProductoDto.AtributoValores!.Any(av => av == a.Id))))
                {
                    throw new Exception("Atributos invalidos.");
                }
            }

            var key = producto.NombreClave!;
            List<AtributoValor> atributos = [];
            if (addSkuAProductoDto.AtributoValores.Count > 0 && producto.Atributos != null && producto.Atributos.Count > 0)
            {
                key += "_";
                atributos = producto.Atributos.SelectMany(a => a.Valores!)
                    .Where(a => addSkuAProductoDto.AtributoValores.Any(av => av == a.Id))
                    .ToList();
                key += string.Join("-", atributos.Select(atr => atr.Valor));
            }

            List<SkuImagen> skuImagenes = [];
            if (addSkuAProductoDto.Imagenes.Count > 0)
            {
                foreach (var img in addSkuAProductoDto.Imagenes)
                {
                    if (img.Stream != null && img.Stream.Length > 0)
                    {
                        await _imagesService.SaveImageFile(img.ImageName, img.Stream, _imgFilesPath);
                        var newSkuImagen = new SkuImagen { ImagenNombre = img.ImageName };
                        skuImagenes.Add(newSkuImagen);
                    }
                }
            }
            else if (producto.Imagenes != null)
            {
                skuImagenes = [.. producto.Imagenes.Select(i => new SkuImagen { ImagenNombre = i.ImagenNombre })];
            }

            Sku newSku = new()
            {
                ProductoId = producto.Id,
                Key = key.ToLower(),
                Nombre = addSkuAProductoDto.Nombre,
                Precio = addSkuAProductoDto.Precio,
                Imagenes = skuImagenes,
                AtributosValores = atributos,
                Stock = addSkuAProductoDto.Stock
            };

            producto.Skus ??= [];
            producto.Skus.Add(newSku);
            await _productoRepository.UpdateAsync(producto);
        }

        public async Task DeleteSku(int skuId)
        {
            var sku = await _skuRepository.GetByIdAsync(skuId)
                ?? throw new NotFoundException(nameof(Sku), skuId);

            var skuComplete = await _skuRepository.GetSkuByKeyAsync(sku.Key);
            if(skuComplete.Imagenes != null && skuComplete.Imagenes.Count > 0)
            {
                foreach(var image in skuComplete.Imagenes)
                {
                    await _skuRepository.DeleteSkuImage(image.Id);
                }
                var images = skuComplete.Imagenes.Select(i => i.ImagenNombre).ToList();
                _fileService.DeleteFile(images, this._imgFilesPath);
            }

            await _skuRepository.DeleteAsync(sku);
        }

        public async Task<string> FindSkuKeyMatch(string key)
        {
            var result = await _skuRepository.FindSkuKeyByKey(key);
            if (result is null)
            {
                var keyParts = key.Split('_');
                var lastPickedFilter = keyParts.Length > 1 ? keyParts[1].Split('-').LastOrDefault() : null;
                string[] filters = lastPickedFilter != null ? [keyParts[0], lastPickedFilter] : [keyParts[0]];
                result = await _skuRepository.FindSkuKeyByParts(filters) ?? string.Empty;
            }
            return result;
        }

        #endregion Skus

    }
}
