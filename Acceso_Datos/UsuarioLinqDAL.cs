using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Entidades;

namespace Acceso_Datos
{
    /// <summary>
    /// SESIONES 10 y 11: Acceso a Datos con LINQ to SQL para Autenticación, Autorización por Roles y Sesiones
    /// (tablas dbo.usuarios, dbo.personas, dbo.roles, dbo.usuarios_roles y dbo.sesiones_login).
    /// </summary>
    public class UsuarioLinqDAL
    {
        public Usuario ValidarCredenciales(string identificador, string clavePlano, string ipOrigen = "127.0.0.1")
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            string idLimpio = (identificador ?? string.Empty).Trim();
            string claveLimpia = (clavePlano ?? string.Empty).Trim();
            string hashSha256 = CalcularSha256(claveLimpia);

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var usr = dc.usuarios.FirstOrDefault(u =>
                    (u.dni_login == idLimpio || u.correo.ToLower() == idLimpio.ToLower()) &&
                    u.estado == "Activo");

                if (usr == null) return null;

                // Soporta clave en texto plano de laboratorio ('123456'), hash SHA-256 o clave inicial nula del backup para 12345678
                bool claveValida = false;
                if (string.IsNullOrEmpty(usr.clave_cifrada))
                {
                    claveValida = (claveLimpia == "123456" || claveLimpia == usr.dni_login);
                }
                else
                {
                    claveValida = (usr.clave_cifrada == claveLimpia ||
                                   string.Equals(usr.clave_cifrada, hashSha256, StringComparison.OrdinalIgnoreCase));
                }

                if (!claveValida) return null;

                var per = dc.personas.FirstOrDefault(p => p.id_persona == usr.id_persona);

                // Obtener el rol principal activo (priorizando Administrador/Docente/Enfermería/Psicología)
                var rolesUsuario = (from ur in dc.usuarios_roles
                                    join r in dc.roles on ur.id_rol equals r.id_rol
                                    where ur.id_usuario == usr.id_usuario && ur.estado == "Activo" && r.estado == "Activo"
                                    select r.nombre).ToList();

                string rolPrincipal = rolesUsuario.FirstOrDefault(r => r == "Administrador")
                                      ?? rolesUsuario.FirstOrDefault()
                                      ?? "Alumno";

                // Actualizar último acceso y registrar sesión en dbo.sesiones_login
                usr.ultimo_acceso = DateTime.Now;
                sesiones_login sesion = new sesiones_login
                {
                    id_sesion = Guid.NewGuid(),
                    id_usuario = usr.id_usuario,
                    metodo_autenticacion = "DNI_LOCAL",
                    ip_origen = string.IsNullOrWhiteSpace(ipOrigen) ? "127.0.0.1" : ipOrigen,
                    fecha_inicio = DateTime.Now,
                    fecha_expiracion = DateTime.Now.AddMinutes(30),
                    estado = "Activa"
                };
                dc.sesiones_login.InsertOnSubmit(sesion);
                dc.SubmitChanges();

                return new Usuario
                {
                    IdUsuario = usr.id_usuario,
                    IdPersona = usr.id_persona,
                    TipoDocumento = per != null ? per.tipo_documento : "DNI",
                    DniLogin = usr.dni_login,
                    Nombres = per != null ? per.nombres : "Usuario",
                    Apellidos = per != null ? per.apellidos : "Institucional",
                    Correo = usr.correo,
                    Rol = rolPrincipal,
                    Estado = usr.estado,
                    UltimoAcceso = usr.ultimo_acceso,
                    CreadoEl = usr.creado_el
                };
            }
        }

        public Usuario BuscarPorCorreoODni(string correoODni)
        {
            DatabaseInitializer.AsegurarDatosIniciales();
            string valor = (correoODni ?? string.Empty).Trim();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var query = from u in dc.usuarios
                            join p in dc.personas on u.id_persona equals p.id_persona
                            where u.correo.ToLower() == valor.ToLower() || u.dni_login == valor
                            select new { u, p };

                var item = query.FirstOrDefault();
                if (item == null) return null;

                string rol = (from ur in dc.usuarios_roles
                              join r in dc.roles on ur.id_rol equals r.id_rol
                              where ur.id_usuario == item.u.id_usuario && ur.estado == "Activo"
                              select r.nombre).FirstOrDefault() ?? "Alumno";

                return new Usuario
                {
                    IdUsuario = item.u.id_usuario,
                    IdPersona = item.u.id_persona,
                    DniLogin = item.u.dni_login,
                    Nombres = item.p.nombres,
                    Apellidos = item.p.apellidos,
                    Correo = item.u.correo,
                    ClaveCifrada = string.IsNullOrEmpty(item.u.clave_cifrada) ? "123456" : item.u.clave_cifrada,
                    Rol = rol,
                    Estado = item.u.estado,
                    UltimoAcceso = item.u.ultimo_acceso
                };
            }
        }

        public List<Usuario> ListarUsuariosConRoles(string filtroTexto = null)
        {
            DatabaseInitializer.AsegurarDatosIniciales();

            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                var usuariosLista = (from u in dc.usuarios
                                     join p in dc.personas on u.id_persona equals p.id_persona
                                     orderby u.id_usuario ascending
                                     select new
                                     {
                                         u.id_usuario,
                                         u.id_persona,
                                         p.tipo_documento,
                                         u.dni_login,
                                         p.nombres,
                                         p.apellidos,
                                         u.correo,
                                         u.estado,
                                         u.ultimo_acceso,
                                         u.creado_el
                                     }).ToList();

                List<Usuario> resultado = new List<Usuario>();
                foreach (var item in usuariosLista)
                {
                    var roles = (from ur in dc.usuarios_roles
                                 join r in dc.roles on ur.id_rol equals r.id_rol
                                 where ur.id_usuario == item.id_usuario && ur.estado == "Activo"
                                 select r.nombre).ToList();

                    resultado.Add(new Usuario
                    {
                        IdUsuario = item.id_usuario,
                        IdPersona = item.id_persona,
                        TipoDocumento = item.tipo_documento,
                        DniLogin = item.dni_login,
                        Nombres = item.nombres,
                        Apellidos = item.apellidos,
                        Correo = item.correo,
                        Rol = roles.Any() ? string.Join(", ", roles) : "Alumno",
                        Estado = item.estado,
                        UltimoAcceso = item.ultimo_acceso,
                        CreadoEl = item.creado_el
                    });
                }

                if (!string.IsNullOrWhiteSpace(filtroTexto))
                {
                    string txt = filtroTexto.Trim().ToLower();
                    resultado = resultado.Where(x =>
                        x.DniLogin.ToLower().Contains(txt) ||
                        x.NombreCompleto.ToLower().Contains(txt) ||
                        x.Correo.ToLower().Contains(txt) ||
                        x.Rol.ToLower().Contains(txt)).ToList();
                }

                return resultado;
            }
        }

        public List<string> ListarNombresRoles()
        {
            DatabaseInitializer.AsegurarDatosIniciales();
            using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
            {
                return dc.roles.Where(r => r.estado == "Activo").OrderBy(r => r.nombre).Select(r => r.nombre).ToList();
            }
        }

        public RespuestaTransaccion RegistrarUsuarioConRolLinq(string dni, string nombres, string apellidos, string correo, string clave, string nombreRol)
        {
            try
            {
                DatabaseInitializer.AsegurarDatosIniciales();
                using (BD_InstitutoDataContext dc = new BD_InstitutoDataContext())
                {
                    string dniLimpio = dni.Trim();
                    string correoLimpio = correo.Trim();

                    if (dc.usuarios.Any(u => u.dni_login == dniLimpio || u.correo == correoLimpio))
                    {
                        return new RespuestaTransaccion(false, "Ya existe un usuario registrado con ese DNI o correo institucional.");
                    }

                    var persona = dc.personas.FirstOrDefault(p => p.numero_documento == dniLimpio);
                    if (persona == null)
                    {
                        persona = new personas
                        {
                            tipo_documento = "DNI",
                            numero_documento = dniLimpio,
                            nombres = nombres.Trim(),
                            apellidos = apellidos.Trim()
                        };
                        dc.personas.InsertOnSubmit(persona);
                        dc.SubmitChanges();
                    }

                    usuarios nuevoUsuario = new usuarios
                    {
                        id_persona = persona.id_persona,
                        dni_login = dniLimpio,
                        correo = correoLimpio,
                        clave_cifrada = clave.Trim(),
                        estado = "Activo",
                        creado_el = DateTime.Now,
                        actualizado_el = DateTime.Now
                    };
                    dc.usuarios.InsertOnSubmit(nuevoUsuario);
                    dc.SubmitChanges();

                    var rol = dc.roles.FirstOrDefault(r => r.nombre == nombreRol) ?? dc.roles.First();
                    dc.usuarios_roles.InsertOnSubmit(new usuarios_roles
                    {
                        id_usuario = nuevoUsuario.id_usuario,
                        id_rol = rol.id_rol,
                        estado = "Activo",
                        fecha_asignacion = DateTime.Now
                    });
                    dc.SubmitChanges();

                    return new RespuestaTransaccion(true, "Usuario '" + nombres + " " + apellidos + "' registrado con el rol '" + rol.nombre + "' mediante LINQ to SQL.");
                }
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Error al registrar usuario: " + ex.Message);
            }
        }

        private static string CalcularSha256(string texto)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }
    }
}
