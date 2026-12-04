using System;
using System.Collections.Generic;
using System.Text;
using UyCommerce.Application.DTOs;
using UyCommerce.Application.DTOs.Usuarios;
using UyCommerce.Domain.Entities;

namespace UyCommerce.Application.Contracts.ServicesAbstractions
{
    public interface IUsuarioService
    {
        Task<Usuario?> GetUsuarioByEmail(string email);
        Task<Usuario> GetUsuarioFavoritosById(int id);
        Task<GetUsuariosClientesResponse> GetUsuariosClientes();
        Task<Usuario> GetUsuarioById(int id);
        Task<List<SkuFavoritoDto>> GetFavoritosByUsuarioId(int id);
        Task<string> AddToFavoritos(int skuId, int userId);
        
    }
}
