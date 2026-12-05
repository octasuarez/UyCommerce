using UyCommerce.Application.DTOs.Usuarios;

namespace UyCommerce.Application.Contracts.ServicesAbstractions
{
    public interface IUsuarioService
    {
        Task<GetUsuariosClientesResponse> GetUsuariosClientes();
        Task<GetFavoritosByUsuarioIdResponse> GetFavoritosByUsuarioId(int id);
        Task<string> AddToFavoritos(int skuId, int userId);
    }
}
