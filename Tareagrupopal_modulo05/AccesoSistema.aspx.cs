using System;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class AccesoSistema : System.Web.UI.Page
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

        protected void loginIESTPA_Authenticate(object sender, AuthenticateEventArgs e)
        {
            string usuarioInput = loginIESTPA.UserName.Trim();
            string claveInput = loginIESTPA.Password.Trim();
            string ipCliente = Request.UserHostAddress ?? "127.0.0.1";

            Usuario cuenta = _usuarioBll.AutenticarUsuario(usuarioInput, claveInput, ipCliente);

            if (cuenta != null)
            {
                e.Authenticated = true;

                // Almacenar datos en sesión para autorización basada en roles (Sesión 11)
                Session["UsuarioId"] = cuenta.IdUsuario;
                Session["DniUsuario"] = cuenta.DniLogin;
                Session["NombreCompleto"] = cuenta.NombreCompleto;
                Session["RolUsuario"] = cuenta.Rol;
                Session["CorreoUsuario"] = cuenta.Correo;

                if (chkNotificarCorreo.Checked)
                {
                    RespuestaTransaccion rpta = _correoBll.EnviarNotificacionAcceso(cuenta.Correo, cuenta.NombreCompleto, cuenta.Rol);
                    Session["EstadoNotificacionCorreo"] = rpta.Mensaje;
                }
                else
                {
                    Session["EstadoNotificacionCorreo"] = "Sesión autenticada correctamente mediante <asp:Login> y LINQ to SQL.";
                }

                // Emitir cookie cifrada .ASPXAUTH_IESTPA con el nombre completo del usuario
                FormsAuthentication.SetAuthCookie(cuenta.NombreCompleto, loginIESTPA.RememberMeSet);
                Response.Redirect("index.aspx");
            }
            else
            {
                e.Authenticated = false;
            }
        }
    }
}
