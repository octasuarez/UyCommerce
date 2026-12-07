using MapsterMapper;
using UyCommerce.Application.Contracts.Persistance;
using UyCommerce.Application.Contracts.ServicesAbstractions;
using UyCommerce.Application.DTOs.Carritos;
using UyCommerce.Domain.Entities;
using UyCommerce.Domain.Exceptions;

namespace UyCommerce.Application.Services
{
    public class CarritoService : ICarritoService
    {
        private readonly ICarritoRepository _carritoRepository;
        private readonly ISkuRepository _skuRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;

        public CarritoService(
            ICarritoRepository carritoRepository
            , ISkuRepository skuRepository
            , IUsuarioRepository usuarioRepository
            , IMapper mapper)
        {
            _carritoRepository = carritoRepository;
            this._skuRepository = skuRepository;
            this._usuarioRepository = usuarioRepository;
            this._mapper = mapper;
        }

        public async Task<int> AddProductoCarrito(int userId, int skuId, int quantity)
        {
            ProductoCarrito newProductoCarrito = new();

            var sku = await _skuRepository.GetByIdAsync(skuId)
                ?? throw new NotFoundException(nameof(Sku), skuId);

            var carrito = await _carritoRepository.GetCarritoByUserIdAsync(userId)
                ?? throw new NotFoundException(nameof(Carrito), userId);

            var productoCarrito = carrito.Productos.FirstOrDefault(p => p.SkuId == skuId);
            int productQty = productoCarrito != null ? productoCarrito.Cantidad + quantity : quantity;

            if (productQty > sku.Stock)
                throw new ArgumentOutOfRangeException($"quantity {productQty} is higher than available stock.");

            if (productoCarrito != null && productQty <= 0)
                carrito.Productos.Remove(productoCarrito);

            if (productoCarrito != null && productQty > 0)
                productoCarrito.Cantidad = productQty;

            if (productoCarrito == null && productQty > 0)
            {
                newProductoCarrito.SkuId = sku.Id;
                newProductoCarrito.Cantidad = productQty;
                carrito.Productos.Add(newProductoCarrito);
            }

            await _carritoRepository.UpdateAsync(carrito);
            return carrito.Productos.Count;
        }

        public async Task<int> DeleteProductoCarrito(int userId, int skuId)
        {
            var carrito = await _carritoRepository.GetCarritoByUserIdAsync(userId)
                ?? throw new NotFoundException(nameof(Carrito), userId);

            var productoCarrito = carrito.Productos?.FirstOrDefault(p => p.SkuId == skuId)
                ?? throw new NotFoundException(nameof(Carrito), skuId);

            carrito.Productos.Remove(productoCarrito);
            await _carritoRepository.UpdateAsync(carrito);
            return carrito.Productos.Count;
        }

        public async Task<GetCarritoCompleteByUserIdResponse> GetCarritoCompleteByUserId(int userId)
        {
            var carrito = await _carritoRepository.GetCarritoCompleteByUserIdAsync(userId)
                ?? throw new NotFoundException(nameof(Carrito), userId);
            return _mapper.Map<GetCarritoCompleteByUserIdResponse>(carrito);
        }

    }
}
