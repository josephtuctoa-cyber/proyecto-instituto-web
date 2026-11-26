using System;
using System.Collections.Generic;
using Acceso_Datos;
using Entidades;

namespace Logica_Negocio
{
    /// <summary>
    /// SESIONES 10 y 11: Lógica de Negocio para Autenticación Basada en Formularios,
    /// Control Login de ASP.NET, Gestión de Usuarios y Roles con LINQ to SQL.
    /// </summary>
    public class UsuarioBLL
    {
        private readonly UsuarioLinqDAL _usuarioDal = new UsuarioLinqDAL();

        public Usuario AutenticarUsuario(string identificador, string clave, string ipOrigen = "127.0.0.1")
        {
            if (string.IsNullOrWhiteSpace(identificador) || string.IsNullOrWhiteSpace(clave))
            {
                return null;
            }
            return _usuarioDal.ValidarCredenciales(identificador.Trim(), clave.Trim(), ipOrigen);
        }

        public Usuario BuscarPorCorreoODni(string correoODni)
        {
            if (string.IsNullOrWhiteSpace(correoODni)) return null;
            return _usuarioDal.BuscarPorCorreoODni(correoODni);
        }

        public List<Usuario> ListarUsuariosConRoles(string filtro = null)
        {
            return _usuarioDal.ListarUsuariosConRoles(filtro);
        }

        public List<string> ListarNombresRoles()
        {
            return _usuarioDal.ListarNombresRoles();
        }

        public RespuestaTransaccion RegistrarUsuarioConRol(string dni, string nombres, string apellidos, string correo, string clave, string nombreRol)
        {
            if (string.IsNullOrWhiteSpace(dni) || dni.Trim().Length != 8)
            {
                return new RespuestaTransaccion(false, "El DNI de acceso debe tener exactamente 8 dígitos.");
            }
            if (string.IsNullOrWhiteSpace(nombres) || string.IsNullOrWhiteSpace(apellidos))
            {
                return new RespuestaTransaccion(false, "Los nombres y apellidos del usuario son obligatorios.");
            }
            if (string.IsNullOrWhiteSpace(correo) || !correo.Contains("@"))
            {
                return new RespuestaTransaccion(false, "Debe ingresar un correo electrónico institucional válido.");
            }
            if (string.IsNullOrWhiteSpace(clave) || clave.Trim().Length < 4)
            {
                return new RespuestaTransaccion(false, "La contraseña debe tener al menos 4 caracteres.");
            }

            return _usuarioDal.RegistrarUsuarioConRolLinq(dni, nombres, apellidos, correo, clave, nombreRol);
        }
    }
}
