using System;

namespace Entidades
{
    /// <summary>
    /// Entidad de negocio que representa un usuario autenticado del sistema institucional (Sesiones 10 y 11).
    /// </summary>
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int IdPersona { get; set; }
        public string TipoDocumento { get; set; }
        public string DniLogin { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string NombreCompleto
        {
            get { return (Nombres + " " + Apellidos).Trim(); }
        }
        public string Correo { get; set; }
        public string ClaveCifrada { get; set; }
        public string Rol { get; set; }
        public string Estado { get; set; }
        public DateTime? UltimoAcceso { get; set; }
        public DateTime? CreadoEl { get; set; }
    }
}
