using System;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class RecuperarPassword : System.Web.UI.Page
    {
        private readonly UsuarioBLL _usuarioBll = new UsuarioBLL();
        private readonly ServicioCorreoBLL _correoBll = new ServicioCorreoBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnEnviarCorreo_Click(object sender, EventArgs e)
        {
            string id = txtIdentificador.Text.Trim();
            if (string.IsNullOrWhiteSpace(id))
            {
                lblResultado.Text = "Por favor ingrese su DNI o correo institucional.";
                lblResultado.CssClass = "alert alert-warning d-block small";
                lblResultado.Visible = true;
                return;
            }

            Usuario usr = _usuarioBll.BuscarPorCorreoODni(id);
            if (usr == null)
            {
                lblResultado.Text = "No se encontró ninguna cuenta asociada al dato ingresado.";
                lblResultado.CssClass = "alert alert-danger d-block small";
                lblResultado.Visible = true;
                return;
            }

            RespuestaTransaccion rpta = _correoBll.EnviarRecuperacionCredenciales(usr);
            lblResultado.Text = rpta.Mensaje;
            lblResultado.CssClass = rpta.EsExitosa ? "alert alert-success d-block small" : "alert alert-info d-block small";
            lblResultado.Visible = true;
        }
    }
}
