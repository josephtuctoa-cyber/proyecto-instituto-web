using System;
using System.Net.Mail;
using Entidades;

namespace Logica_Negocio
{
    /// <summary>
    /// SESIÓN 10: Servicio de envío de correos electrónicos mediante SmtpClient y MailMessage.
    /// Consume automáticamente la sección <system.net><mailSettings><smtp> configurada en el archivo Web.config.
    /// </summary>
    public class ServicioCorreoBLL
    {
        public RespuestaTransaccion EnviarNotificacionAcceso(string correoDestino, string nombreUsuario, string rolUsuario)
        {
            if (string.IsNullOrWhiteSpace(correoDestino))
            {
                return new RespuestaTransaccion(false, "El correo de destino no es válido.");
            }

            try
            {
                using (MailMessage mensaje = new MailMessage())
                {
                    mensaje.From = new MailAddress("seguridad@istpargentina.edu.pe", "Seguridad Informática - IESTP Argentina");
                    mensaje.To.Add(correoDestino.Trim());
                    mensaje.Subject = "Alerta de Seguridad: Nuevo Inicio de Sesión en el Sistema Institucional";
                    mensaje.IsBodyHtml = true;

                    string cuerpoHtml = $@"
                        <div style='font-family: Segoe UI, Arial, sans-serif; padding: 24px; border: 1px solid #dee2e6; border-radius: 8px; max-width: 600px;'>
                            <h2 style='color: #0d6efd; margin-top: 0;'>IESTP Argentina - Notificación de Acceso</h2>
                            <p>Estimado(a) <strong>{nombreUsuario}</strong>,</p>
                            <p>Se ha registrado un nuevo inicio de sesión exitoso en el <strong>Sistema Integrado de Gestión Institucional</strong>.</p>
                            <ul>
                                <li><strong>Fecha y Hora de Acceso:</strong> {DateTime.Now:dd/MM/yyyy HH:mm:ss}</li>
                                <li><strong>Rol de Autorización:</strong> {rolUsuario}</li>
                                <li><strong>Correo de Cuenta:</strong> {correoDestino}</li>
                            </ul>
                            <p style='color: #6c757d; font-size: 12px; margin-top: 20px;'>
                                Si usted no reconoce esta actividad, comuníquese de inmediato con la Unidad de Soporte e Infraestructura Tecnológica del IESTP Argentina.
                            </p>
                        </div>";

                    mensaje.Body = cuerpoHtml;

                    using (SmtpClient clienteSmtp = new SmtpClient())
                    {
                        clienteSmtp.Timeout = 7000;
                        clienteSmtp.Send(mensaje);
                    }
                }

                return new RespuestaTransaccion(true, "Notificación de seguridad enviada al correo " + correoDestino + ".");
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(false, "Aviso SMTP (verifique credenciales de aplicación Gmail en Web.config): " + ex.Message);
            }
        }

        public RespuestaTransaccion EnviarRecuperacionCredenciales(Usuario usuario)
        {
            if (usuario == null || string.IsNullOrWhiteSpace(usuario.Correo))
            {
                return new RespuestaTransaccion(false, "No se encontró un usuario válido con ese correo o DNI.");
            }

            try
            {
                using (MailMessage mensaje = new MailMessage())
                {
                    mensaje.From = new MailAddress("seguridad@istpargentina.edu.pe", "Mesa de Ayuda - IESTP Argentina");
                    mensaje.To.Add(usuario.Correo.Trim());
                    mensaje.Subject = "Recuperación de Credenciales - Portal Institucional IESTP Argentina";
                    mensaje.IsBodyHtml = true;

                    string cuerpoHtml = $@"
                        <div style='font-family: Segoe UI, Arial, sans-serif; padding: 24px; border: 1px solid #dee2e6; border-radius: 8px; max-width: 600px;'>
                            <h2 style='color: #198754; margin-top: 0;'>Recuperación de Acceso - IESTP Argentina</h2>
                            <p>Hola <strong>{usuario.NombreCompleto}</strong>,</p>
                            <p>Recibimos tu solicitud de recordatorio de credenciales para el Portal Institucional:</p>
                            <div style='background-color: #f8f9fa; padding: 15px; border-left: 4px solid #198754; margin: 15px 0;'>
                                <p style='margin: 4px 0;'><strong>DNI de Acceso:</strong> {usuario.DniLogin}</p>
                                <p style='margin: 4px 0;'><strong>Correo Institucional:</strong> {usuario.Correo}</p>
                                <p style='margin: 4px 0;'><strong>Rol Asignado:</strong> {usuario.Rol}</p>
                                <p style='margin: 4px 0;'><strong>Contraseña Temporal / Registrada:</strong> {usuario.ClaveCifrada}</p>
                            </div>
                            <p style='color: #6c757d; font-size: 12px;'>Atentamente,<br/>Oficina de Tecnologías de la Información - IESTP Argentina</p>
                        </div>";

                    mensaje.Body = cuerpoHtml;

                    using (SmtpClient clienteSmtp = new SmtpClient())
                    {
                        clienteSmtp.Timeout = 7000;
                        clienteSmtp.Send(mensaje);
                    }
                }

                return new RespuestaTransaccion(true, "Se enviaron las instrucciones de recuperación al correo " + usuario.Correo + ".");
            }
            catch (Exception ex)
            {
                return new RespuestaTransaccion(
                    false,
                    "Cuenta verificada para " + usuario.NombreCompleto + " (" + usuario.Correo + ", Rol: " + usuario.Rol + "). Para el despacho SMTP en vivo, actualice su Contraseña de Aplicación de Gmail en Web.config. Detalle técnico: " + ex.Message);
            }
        }
    }
}
