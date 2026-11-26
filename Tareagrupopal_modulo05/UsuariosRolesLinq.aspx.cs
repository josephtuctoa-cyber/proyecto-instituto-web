using System;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class UsuariosRolesLinq : System.Web.UI.Page
    {
        private readonly UsuarioBLL _usuarioBll = new UsuarioBLL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ddlRol.DataSource = _usuarioBll.ListarNombresRoles();
                ddlRol.DataBind();
                CargarUsuarios();
            }
        }

        private void CargarUsuarios()
        {
            gvUsuarios.DataSource = _usuarioBll.ListarUsuariosConRoles(txtFiltro.Text);
            gvUsuarios.DataBind();
        }

        protected void btnRegistrarUsuario_Click(object sender, EventArgs e)
        {
            RespuestaTransaccion rpta = _usuarioBll.RegistrarUsuarioConRol(
                txtDni.Text,
                txtNombres.Text,
                txtApellidos.Text,
                txtCorreo.Text,
                txtClave.Text,
                ddlRol.SelectedValue);

            MostrarAlerta(rpta.EsExitosa, rpta.Mensaje);
            if (rpta.EsExitosa)
            {
                txtDni.Text = string.Empty;
                txtNombres.Text = string.Empty;
                txtApellidos.Text = string.Empty;
                txtCorreo.Text = string.Empty;
                CargarUsuarios();
            }
        }

        protected void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarUsuarios();
        }

        protected void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtFiltro.Text = string.Empty;
            CargarUsuarios();
        }

        private void MostrarAlerta(bool exito, string mensaje)
        {
            lblAlerta.Text = mensaje;
            lblAlerta.CssClass = exito ? "alert alert-success d-block shadow-sm" : "alert alert-danger d-block shadow-sm";
            lblAlerta.Visible = true;
        }
    }
}
