using System;
using System.Web.Security;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class Login : System.Web.UI.Page
    {
        private readonly UsuarioBLL _usuarioBll = new UsuarioBLL();
        private readonly ServicioCorreoBLL _correoBll = new ServicioCorreoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                Response.Redirect("index.aspx");
            }
        }

        protected void btnIngresar_Click(object sender, EventArgs e)
        {
            string correoODni = txtCorreo.Text.Trim();
            string clave = txtClave.Text.Trim();
            string ip = Request.UserHostAddress ?? "127.0.0.1";

            Usuario usuarioAutenticado = _usuarioBll.AutenticarUsuario(correoODni, clave, ip);

            if (usuarioAutenticado != null)
            {
                Session["UsuarioId"] = usuarioAutenticado.IdUsuario;
                Session["DniUsuario"] = usuarioAutenticado.DniLogin;
                Session["NombreCompleto"] = usuarioAutenticado.NombreCompleto;
                Session["RolUsuario"] = usuarioAutenticado.Rol;
                Session["CorreoUsuario"] = usuarioAutenticado.Correo;

                // Envío de alerta de seguridad por correo SMTP (Sesión 10)
                RespuestaTransaccion respuestaCorreo = _correoBll.EnviarNotificacionAcceso(
                    usuarioAutenticado.Correo,
                    usuarioAutenticado.NombreCompleto,
                    usuarioAutenticado.Rol);

                Session["EstadoNotificacionCorreo"] = respuestaCorreo.Mensaje;

                FormsAuthentication.RedirectFromLoginPage(usuarioAutenticado.NombreCompleto, chkRecordarme.Checked);
            }
            else
            {
                lblMensajeError.Text = "Credenciales inválidas o usuario inactivo. Pruebe con DNI 00000001 o 12345678 y clave 123456.";
                lblMensajeError.Visible = true;
            }
        }
    }
}
