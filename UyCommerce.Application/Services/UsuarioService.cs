using MapsterMapper;
using System;
using System.Collections.Generic;
using System.Text;
using UyCommerce.Application.Contracts.Persistance;
using UyCommerce.Application.Contracts.ServicesAbstractions;
using UyCommerce.Application.DTOs.Usuarios;
using UyCommerce.Domain.Entities;
using UyCommerce.Domain.Exceptions;

namespace UyCommerce.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ISkuRepository _skuRepository;
        private readonly IMapper _mapper;

        public UsuarioService(IUsuarioRepository usuarioRepository
            , IProductoRepository productoRepository
            , ISkuRepository skuRepository
            , IReviewRepository reviewRepository
            , IOrdenRepository ordenRepository
            , IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            this._skuRepository = skuRepository;
            this._mapper = mapper;
        }

        public async Task<GetUsuariosClientesResponse> GetUsuariosClientes()
        {
            GetUsuariosClientesResponse response = new();
            var usuarios = await _usuarioRepository.GetUsuariosClientesAsync();
            if(usuarios != null && usuarios.Count > 0)
                response.Usuarios = _mapper.Map<List<GetUsuariosClientesDto>>(usuarios);
            return response;
        }

        private async Task<Usuario> GetUsuarioFavoritosById(int id)
        {
            var usuario = await _usuarioRepository.GetUsuarioAndFavoritos(id);
            if (usuario is null)
            {
                throw new NotFoundException(nameof(Usuario), id);
            }

            return usuario;
        }

        private async Task<Usuario?> GetUsuarioByEmail(string email)
        {
            return await _usuarioRepository.GetUsuarioByEmailAsync(email);
        }

        private async Task<Usuario> GetUsuarioById(int id)
        {
            var usuario = await _usuarioRepository.GetUsuarioByIdNoTracking(id)
                ?? throw new NotFoundException(nameof(Usuario), id);
            return usuario;
        }

        public async Task<GetFavoritosByUsuarioIdResponse> GetFavoritosByUsuarioId(int id)
        {
            GetFavoritosByUsuarioIdResponse response = new();
            var usuario = await GetUsuarioById(id);
            response.Favoritos = _mapper.Map<List<GetFavoritosSkuDto>>(usuario.Favoritos);
            response.Favoritos.ForEach(f => f.IsInCart = usuario.Carrito.Productos.Any(p => p.SkuId == f.Id));
            return response;
        }

        public async Task<string> AddToFavoritos(int skuId, int userId)
        {
            var usuario = await _usuarioRepository.GetUsuarioAndFavoritos(userId)
                ?? throw new NotFoundException(nameof(Usuario), userId);
            var sku = await _skuRepository.GetByIdAsync(skuId)
                ?? throw new NotFoundException(nameof(Sku), skuId);
            if (!usuario.Favoritos.Remove(sku)) { usuario.Favoritos.Add(sku); }
            await _usuarioRepository.UpdateAsync(usuario);
            return (usuario.Favoritos.Contains(sku) ? "Se agrego a favoritos" : "Se elimino de favoritos");
        }
    }
}
