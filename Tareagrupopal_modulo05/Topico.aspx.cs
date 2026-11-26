using System;
using System.Collections.Generic;
using System.Drawing;
using System.Web.UI;
using System.Web.UI.WebControls;
using Entidades;
using Logica_Negocio;

namespace Tareagrupopal_modulo05
{
    public partial class Topico : System.Web.UI.Page
    {
        private CatalogoLN _catalogoLN = new CatalogoLN();
        private PersonaLN _personaLN = new PersonaLN();
        private AtencionTopicoLN _atencionLN = new AtencionTopicoLN();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarCatalogos();
                CargarListados();
            }
        }

        private void CargarCatalogos()
        {
            try
            {
                ddlCarrera.DataSource = _catalogoLN.ListarCarreras();
                ddlCarrera.DataTextField = "Nombre";
                ddlCarrera.DataValueField = "IdCarrera";
                ddlCarrera.DataBind();
                ddlCarrera.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                ddlCiclo.DataSource = _catalogoLN.ListarCiclos();
                ddlCiclo.DataTextField = "Nombre";
                ddlCiclo.DataValueField = "IdCiclo";
                ddlCiclo.DataBind();
                ddlCiclo.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                ddlSeccion.DataSource = _catalogoLN.ListarSecciones();
                ddlSeccion.DataTextField = "IdSeccion";
                ddlSeccion.DataValueField = "IdSeccion";
                ddlSeccion.DataBind();
                ddlSeccion.Items.Insert(0, new ListItem("-- Seleccione --", ""));
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar los catálogos: " + ex.Message);
            }
        }

        private void CargarListados(string filtroDni = null)
        {
            try
            {
                ViewState["FiltroDni"] = filtroDni;
                List<AtencionTopicoVista> lista = _atencionLN.ListarAtenciones(filtroDni);

                gvAtenciones.DataSource = lista;
                gvAtenciones.DataBind();

                rptAtenciones.DataSource = lista;
                rptAtenciones.DataBind();

                dlAtenciones.DataSource = lista;
                dlAtenciones.DataBind();
            }
            catch (Exception ex)
            {
                MostrarError("Error al listar las atenciones: " + ex.Message);
            }
        }

        protected void btnBuscarDni_Click(object sender, EventArgs e)
        {
            try
            {
                string dni = txtDni.Text.Trim();
                Persona p = _personaLN.ObtenerPorDni(dni);
                if (p != null)
                {
                    txtNombres.Text = p.Nombres;
                    txtApellidos.Text = p.Apellidos;

                    ListItem itemCarrera = ddlCarrera.Items.FindByValue(p.IdCarrera.ToString());
                    if (itemCarrera != null) ddlCarrera.SelectedValue = p.IdCarrera.ToString();

                    ListItem itemCiclo = ddlCiclo.Items.FindByValue(p.IdCiclo.ToString());
                    if (itemCiclo != null) ddlCiclo.SelectedValue = p.IdCiclo.ToString();

                    ListItem itemSeccion = ddlSeccion.Items.FindByValue(p.IdSeccion);
                    if (itemSeccion != null) ddlSeccion.SelectedValue = p.IdSeccion;

                    MostrarMensaje("Estudiante encontrado.");
                }
                else
                {
                    txtNombres.Text = string.Empty;
                    txtApellidos.Text = string.Empty;
                    ddlCarrera.SelectedIndex = 0;
                    ddlCiclo.SelectedIndex = 0;
                    ddlSeccion.SelectedIndex = 0;
                    MostrarMensaje("El DNI no está registrado.");
                }
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        protected void chkEsAlergico_CheckedChanged(object sender, EventArgs e)
        {
            txtDetalleAlergia.Enabled = chkEsAlergico.Checked;
            if (!chkEsAlergico.Checked)
            {
                txtDetalleAlergia.Text = string.Empty;
            }
        }

        protected void wzdTopico_ActiveStepChanged(object sender, EventArgs e)
        {
            if (wzdTopico.ActiveStep == wsConfirmar)
            {
                lblConfDni.Text = txtDni.Text.Trim();
                lblConfEstudiante.Text = txtNombres.Text.Trim() + " " + txtApellidos.Text.Trim();
                lblConfCarrera.Text = ddlCarrera.SelectedItem != null ? ddlCarrera.SelectedItem.Text : string.Empty;
                lblConfCicloSeccion.Text = (ddlCiclo.SelectedItem != null ? ddlCiclo.SelectedItem.Text : string.Empty) +
                                           " - " +
                                           (ddlSeccion.SelectedItem != null ? ddlSeccion.SelectedItem.Text : string.Empty);
                lblConfMotivo.Text = txtMotivo.Text.Trim();
                lblConfMedicamento.Text = string.IsNullOrWhiteSpace(txtMedicamento.Text) ? "Ninguno" : txtMedicamento.Text.Trim();
                lblConfAlergia.Text = chkEsAlergico.Checked ? ("Sí - " + txtDetalleAlergia.Text.Trim()) : "No";
                lblConfSeguro.Text = ddlSeguroSalud.SelectedItem != null ? ddlSeguroSalud.SelectedItem.Text : string.Empty;
                lblConfObservacion.Text = string.IsNullOrWhiteSpace(txtObservacion.Text) ? "Ninguna" : txtObservacion.Text.Trim();
            }
        }

        protected void wzdTopico_FinishButtonClick(object sender, WizardNavigationEventArgs e)
        {
            try
            {
                Persona persona = new Persona
                {
                    Dni = txtDni.Text.Trim(),
                    Nombres = txtNombres.Text.Trim(),
                    Apellidos = txtApellidos.Text.Trim(),
                    IdCarrera = int.Parse(ddlCarrera.SelectedValue),
                    IdCiclo = int.Parse(ddlCiclo.SelectedValue),
                    IdSeccion = ddlSeccion.SelectedValue
                };

                AtencionTopico atencion = new AtencionTopico
                {
                    Motivo = txtMotivo.Text.Trim(),
                    Medicamento = txtMedicamento.Text.Trim(),
                    EsAlergico = chkEsAlergico.Checked,
                    DetalleAlergia = chkEsAlergico.Checked ? txtDetalleAlergia.Text.Trim() : null,
                    SeguroSalud = ddlSeguroSalud.SelectedValue,
                    Observacion = txtObservacion.Text.Trim()
                };

                _atencionLN.RegistrarAtencion(persona, atencion);
                CargarListados(ViewState["FiltroDni"] as string);
                lblMensaje.Text = string.Empty;
            }
            catch (Exception ex)
            {
                MostrarError("Error al registrar la atención: " + ex.Message);
                e.Cancel = true;
            }
        }

        protected void lnkRegistrarOtra_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            wzdTopico.ActiveStepIndex = 0;
            lblMensaje.Text = string.Empty;
        }

        private void LimpiarFormulario()
        {
            txtDni.Text = string.Empty;
            txtNombres.Text = string.Empty;
            txtApellidos.Text = string.Empty;
            ddlCarrera.SelectedIndex = 0;
            ddlCiclo.SelectedIndex = 0;
            ddlSeccion.SelectedIndex = 0;

            txtMotivo.Text = string.Empty;
            txtMedicamento.Text = string.Empty;
            chkEsAlergico.Checked = false;
            txtDetalleAlergia.Text = string.Empty;
            txtDetalleAlergia.Enabled = false;
            ddlSeguroSalud.SelectedIndex = 0;
            txtObservacion.Text = string.Empty;
        }

        protected void btnFiltrar_Click(object sender, EventArgs e)
        {
            gvAtenciones.PageIndex = 0;
            CargarListados(txtFiltroDni.Text.Trim());
        }

        protected void btnVerTodo_Click(object sender, EventArgs e)
        {
            txtFiltroDni.Text = string.Empty;
            gvAtenciones.PageIndex = 0;
            CargarListados(null);
        }

        protected void gvAtenciones_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            gvAtenciones.PageIndex = e.NewPageIndex;
            CargarListados(ViewState["FiltroDni"] as string);
        }

        protected void gvAtenciones_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvAtenciones.EditIndex = e.NewEditIndex;
            CargarListados(ViewState["FiltroDni"] as string);
        }

        protected void gvAtenciones_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvAtenciones.EditIndex = -1;
            CargarListados(ViewState["FiltroDni"] as string);
        }

        protected void gvAtenciones_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            try
            {
                int idAtencion = Convert.ToInt32(gvAtenciones.DataKeys[e.RowIndex].Value);
                GridViewRow row = gvAtenciones.Rows[e.RowIndex];

                TextBox txtEditMotivo = (TextBox)row.FindControl("txtEditMotivo");
                TextBox txtEditMedicamento = (TextBox)row.FindControl("txtEditMedicamento");

                string motivo = txtEditMotivo != null ? txtEditMotivo.Text.Trim() : string.Empty;
                string medicamento = txtEditMedicamento != null ? txtEditMedicamento.Text.Trim() : string.Empty;

                _atencionLN.ActualizarAtencion(idAtencion, motivo, medicamento);

                gvAtenciones.EditIndex = -1;
                CargarListados(ViewState["FiltroDni"] as string);
                MostrarMensaje("Atención actualizada correctamente.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al actualizar la atención: " + ex.Message);
            }
        }

        protected void gvAtenciones_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int idAtencion = Convert.ToInt32(gvAtenciones.DataKeys[e.RowIndex].Value);
                _atencionLN.EliminarAtencion(idAtencion);

                gvAtenciones.EditIndex = -1;
                CargarListados(ViewState["FiltroDni"] as string);
                MostrarMensaje("Atención eliminada correctamente.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar la atención: " + ex.Message);
            }
        }

        private void MostrarMensaje(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.Blue;
        }

        private void MostrarError(string mensaje)
        {
            lblMensaje.Text = mensaje;
            lblMensaje.ForeColor = Color.Red;
        }
    }
}
