using System;
using System.Collections.Generic;
using System.Text;
using UyCommerce.Domain.Entities;

namespace UyCommerce.Application.DTOs.Usuarios
{
    public class GetUsuariosClientesResponse
    {
        public List<GetUsuariosClientesDto> Usuarios { get; set; } = [];
    }

    public class GetUsuariosClientesDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool Activo { get; set; }
        public int Productos{ get; set; }
        public int OrdenesTotal { get; set; }
        public int Ordenes { get; set; }
        public int Preguntas { get; set; }
        public int Reviews { get; set; }
    }
}
