<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Topico.aspx.cs" Inherits="Tareagrupopal_modulo05.Topico" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml" lang="es">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Módulo de Atención de Tópico - IESTP Argentina</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
    <style>
        .wizard-table { width: 100%; }
        .wizard-sidebar {
            background-color: #f8f9fa;
            border-right: 1px solid #dee2e6;
            padding: 16px;
            vertical-align: top;
            width: 220px;
        }
        .wizard-sidebar a {
            display: block;
            padding: 8px 12px;
            margin-bottom: 6px;
            border-radius: 6px;
            text-decoration: none;
            color: #334155;
            font-weight: 500;
        }
        .wizard-content { padding: 20px; vertical-align: top; }
    </style>
</head>
<body class="bg-light">
    <form id="form1" runat="server">
        <!-- Barra de Navegación Institucional -->
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="index.aspx">
                    <i class="fa-solid fa-graduation-cap text-info me-2"></i>IESTP Argentina
                </a>
                <div class="collapse navbar-collapse show">
                    <ul class="navbar-nav me-auto">
                        <li class="nav-item"><a class="nav-link" href="index.aspx"><i class="fa-solid fa-house me-1"></i>Portal</a></li>
                        <li class="nav-item"><a class="nav-link active" href="Topico.aspx"><i class="fa-solid fa-user-nurse me-1"></i>Tópico</a></li>
                        <li class="nav-item"><a class="nav-link" href="BoticaLinq.aspx"><i class="fa-solid fa-pills me-1"></i>Botica (LINQ/SqlHelper)</a></li>
                        <li class="nav-item"><a class="nav-link" href="PsicologiaLinq.aspx"><i class="fa-solid fa-brain me-1"></i>Psicología (LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link" href="SoporteIncidenciasLinq.aspx"><i class="fa-solid fa-screwdriver-wrench me-1"></i>Inventario y Soporte</a></li>
                        <li class="nav-item"><a class="nav-link" href="UsuariosRolesLinq.aspx"><i class="fa-solid fa-users-gear me-1"></i>Usuarios y Roles</a></li>
                    </ul>
                    <span class="navbar-text text-light small">
                        <i class="fa-solid fa-user-check text-success me-1"></i>
                        <asp:LoginName ID="loginNameTopico" runat="server" CssClass="fw-bold text-warning" />
                    </span>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="d-flex justify-content-between align-items-center mb-3">
                <div>
                    <h3 class="fw-bold text-primary mb-0">
                        <i class="fa-solid fa-kit-medical me-2"></i>Módulo de Registro y Consulta de Atención de Tópico
                    </h3>
                    <small class="text-muted">Integrado con LINQ to SQL y SqlHelper sobre <code>dbo.atenciones_topico</code>, <code>dbo.personas</code> y <code>dbo.botica_medicamentos</code></small>
                </div>
                <a href="BoticaLinq.aspx" class="btn btn-outline-success btn-sm">
                    <i class="fa-solid fa-capsules me-1"></i>Ver Stock de Botica
                </a>
            </div>

            <asp:Label ID="lblMensaje" runat="server" Font-Bold="true" CssClass="d-block mb-3"></asp:Label>

            <!-- SECCIÓN 1: REGISTRO CON CONTROL WIZARD -->
            <div class="card shadow-sm border-0 rounded-4 mb-4">
                <div class="card-header bg-primary text-white py-3 rounded-top-4">
                    <h5 class="mb-0 fw-bold"><i class="fa-solid fa-list-check me-2"></i>1. Registro de Atención en Tópico (Control Wizard)</h5>
                </div>
                <div class="card-body p-0">
                    <asp:Wizard ID="wzdTopico" runat="server" ActiveStepIndex="0" CssClass="wizard-table"
                        StartNextButtonText="Siguiente &gt;"
                        StepNextButtonText="Siguiente &gt;"
                        StepPreviousButtonText="&lt; Anterior"
                        FinishPreviousButtonText="&lt; Anterior"
                        FinishCompleteButtonText="Guardar Atención"
                        OnActiveStepChanged="wzdTopico_ActiveStepChanged"
                        OnFinishButtonClick="wzdTopico_FinishButtonClick">
                        <SideBarStyle CssClass="wizard-sidebar" />
                        <StepStyle CssClass="wizard-content" />
                        <NavigationButtonStyle CssClass="btn btn-primary btn-sm mx-1 my-2" />
                        <WizardSteps>
                            <asp:WizardStep ID="wsEstudiante" runat="server" Title="Paso 1: Estudiante" StepType="Start">
                                <h5 class="fw-bold text-secondary mb-3"><i class="fa-solid fa-id-card me-2 text-primary"></i>Datos del Estudiante</h5>
                                <div class="row g-3">
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">DNI (8 dígitos):</label>
                                        <div class="input-group">
                                            <asp:TextBox ID="txtDni" runat="server" MaxLength="8" CssClass="form-control" placeholder="Ej. 72345678"></asp:TextBox>
                                            <asp:Button ID="btnBuscarDni" runat="server" Text="Buscar DNI" CssClass="btn btn-outline-primary" CausesValidation="false" OnClick="btnBuscarDni_Click" />
                                        </div>
                                        <asp:RequiredFieldValidator ID="rfvDni" runat="server" ControlToValidate="txtDni"
                                            ErrorMessage="* El DNI es obligatorio." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                        <asp:RegularExpressionValidator ID="revDni" runat="server" ControlToValidate="txtDni"
                                            ValidationExpression="^\d{8}$" ErrorMessage="* El DNI debe tener 8 dígitos." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Programa de Estudios / Especialidad:</label>
                                        <asp:DropDownList ID="ddlCarrera" runat="server" CssClass="form-select"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvCarrera" runat="server" ControlToValidate="ddlCarrera"
                                            InitialValue="0" ErrorMessage="* Seleccione una especialidad." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Nombres:</label>
                                        <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvNombres" runat="server" ControlToValidate="txtNombres"
                                            ErrorMessage="* Los nombres son obligatorios." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Apellidos:</label>
                                        <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvApellidos" runat="server" ControlToValidate="txtApellidos"
                                            ErrorMessage="* Los apellidos son obligatorios." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Ciclo:</label>
                                        <asp:DropDownList ID="ddlCiclo" runat="server" CssClass="form-select"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvCiclo" runat="server" ControlToValidate="ddlCiclo"
                                            InitialValue="0" ErrorMessage="* Seleccione un ciclo." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Sección:</label>
                                        <asp:DropDownList ID="ddlSeccion" runat="server" CssClass="form-select"></asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfvSeccion" runat="server" ControlToValidate="ddlSeccion"
                                            InitialValue="" ErrorMessage="* Seleccione una sección." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                </div>
                            </asp:WizardStep>

                            <asp:WizardStep ID="wsTriaje" runat="server" Title="Paso 2: Triaje" StepType="Step">
                                <h5 class="fw-bold text-secondary mb-3"><i class="fa-solid fa-stethoscope me-2 text-primary"></i>Datos de la Atención y Triaje</h5>
                                <div class="row g-3">
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Motivo de consulta:</label>
                                        <asp:TextBox ID="txtMotivo" runat="server" CssClass="form-control" placeholder="Ej. Cefalea, malestar general, curación..."></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvMotivo" runat="server" ControlToValidate="txtMotivo"
                                            ErrorMessage="* El motivo es obligatorio." ForeColor="Red" Display="Dynamic" CssClass="small" />
                                    </div>
                                    <div class="col-md-6">
                                        <label class="form-label fw-bold">Medicamento suministrado (descuenta de Botica):</label>
                                        <asp:TextBox ID="txtMedicamento" runat="server" CssClass="form-control" placeholder="Ej. Paracetamol 500mg"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label fw-bold d-block">¿Presenta alergias?</label>
                                        <div class="form-check mt-2">
                                            <asp:CheckBox ID="chkEsAlergico" runat="server" Text="Sí, presenta alergia a medicamentos"
                                                AutoPostBack="true" OnCheckedChanged="chkEsAlergico_CheckedChanged" />
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label fw-bold">Detalle de alergia:</label>
                                        <asp:TextBox ID="txtDetalleAlergia" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                    </div>
                                    <div class="col-md-4">
                                        <label class="form-label fw-bold">Seguro de salud:</label>
                                        <asp:DropDownList ID="ddlSeguroSalud" runat="server" CssClass="form-select">
                                            <asp:ListItem Text="NINGUNO" Value="NINGUNO" />
                                            <asp:ListItem Text="SIS" Value="SIS" />
                                            <asp:ListItem Text="ESSALUD" Value="ESSALUD" />
                                            <asp:ListItem Text="EPS" Value="EPS" />
                                        </asp:DropDownList>
                                    </div>
                                    <div class="col-12">
                                        <label class="form-label fw-bold">Observaciones clínicas:</label>
                                        <asp:TextBox ID="txtObservacion" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                                    </div>
                                </div>
                            </asp:WizardStep>

                            <asp:WizardStep ID="wsConfirmar" runat="server" Title="Paso 3: Confirmación" StepType="Finish">
                                <h5 class="fw-bold text-secondary mb-3"><i class="fa-solid fa-clipboard-check me-2 text-success"></i>Confirmación de Datos antes de Guardar</h5>
                                <table class="table table-bordered table-sm">
                                    <tr><th class="bg-light w-25">DNI:</th><td><asp:Label ID="lblConfDni" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Estudiante:</th><td><asp:Label ID="lblConfEstudiante" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Especialidad:</th><td><asp:Label ID="lblConfCarrera" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Ciclo y Sección:</th><td><asp:Label ID="lblConfCicloSeccion" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Motivo:</th><td><asp:Label ID="lblConfMotivo" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Medicamento:</th><td><asp:Label ID="lblConfMedicamento" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Alergia:</th><td><asp:Label ID="lblConfAlergia" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Seguro de Salud:</th><td><asp:Label ID="lblConfSeguro" runat="server" /></td></tr>
                                    <tr><th class="bg-light">Observaciones:</th><td><asp:Label ID="lblConfObservacion" runat="server" /></td></tr>
                                </table>
                            </asp:WizardStep>

                            <asp:WizardStep ID="wsCompletado" runat="server" Title="Completado" StepType="Complete">
                                <div class="alert alert-success">
                                    <h5 class="fw-bold"><i class="fa-solid fa-circle-check me-2"></i>Atención Registrada</h5>
                                    <p class="mb-2">La atención de tópico ha sido guardada correctamente en la base de datos mediante LINQ to SQL.</p>
                                    <asp:LinkButton ID="lnkRegistrarOtra" runat="server" CssClass="btn btn-success btn-sm" CausesValidation="false" OnClick="lnkRegistrarOtra_Click">
                                        <i class="fa-solid fa-rotate-right me-1"></i>Registrar otra atención
                                    </asp:LinkButton>
                                </div>
                            </asp:WizardStep>
                        </WizardSteps>
                    </asp:Wizard>
                </div>
            </div>

            <!-- SECCIÓN 2: FILTRO Y BÚSQUEDA -->
            <div class="card shadow-sm border-0 rounded-4 mb-4">
                <div class="card-body d-flex flex-wrap align-items-center gap-2">
                    <span class="fw-bold text-secondary me-2"><i class="fa-solid fa-magnifying-glass me-1 text-primary"></i>2. Filtrar Atenciones por DNI:</span>
                    <asp:TextBox ID="txtFiltroDni" runat="server" MaxLength="8" CssClass="form-control w-auto" placeholder="Ingrese DNI..."></asp:TextBox>
                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar con LINQ" CssClass="btn btn-primary" CausesValidation="false" OnClick="btnFiltrar_Click" />
                    <asp:Button ID="btnVerTodo" runat="server" Text="Mostrar Todos" CssClass="btn btn-outline-secondary" CausesValidation="false" OnClick="btnVerTodo_Click" />
                </div>
            </div>

            <!-- SECCIÓN 3: GRIDVIEW EDITABLE -->
            <div class="card shadow-sm border-0 rounded-4 mb-4">
                <div class="card-header bg-dark text-white py-2 rounded-top-4">
                    <h6 class="mb-0 fw-bold"><i class="fa-solid fa-table me-2"></i>3. Listado General de Atenciones (Control GridView con Edición y Eliminación LINQ)</h6>
                </div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvAtenciones" runat="server" AutoGenerateColumns="False" DataKeyNames="IdAtencion"
                        CssClass="table table-striped table-hover align-middle mb-0"
                        AllowPaging="True" PageSize="5" EmptyDataText="No existen atenciones registradas."
                        OnPageIndexChanging="gvAtenciones_PageIndexChanging"
                        OnRowEditing="gvAtenciones_RowEditing"
                        OnRowCancelingEdit="gvAtenciones_RowCancelingEdit"
                        OnRowUpdating="gvAtenciones_RowUpdating"
                        OnRowDeleting="gvAtenciones_RowDeleting">
                        <Columns>
                            <asp:BoundField DataField="IdAtencion" HeaderText="ID" ReadOnly="True" />
                            <asp:BoundField DataField="Dni" HeaderText="DNI" ReadOnly="True" />
                            <asp:BoundField DataField="NombreCompleto" HeaderText="Estudiante" ReadOnly="True" />
                            <asp:BoundField DataField="Carrera" HeaderText="Especialidad" ReadOnly="True" />
                            <asp:BoundField DataField="Ciclo" HeaderText="Ciclo" ReadOnly="True" />
                            <asp:BoundField DataField="Seccion" HeaderText="Sec." ReadOnly="True" />
                            <asp:BoundField DataField="FechaHora" HeaderText="Fecha/Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" ReadOnly="True" />
                            <asp:TemplateField HeaderText="Motivo">
                                <ItemTemplate><%# Eval("Motivo") %></ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtEditMotivo" runat="server" CssClass="form-control form-control-sm" Text='<%# Bind("Motivo") %>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Medicamento">
                                <ItemTemplate><%# Eval("Medicamento") %></ItemTemplate>
                                <EditItemTemplate>
                                    <asp:TextBox ID="txtEditMedicamento" runat="server" CssClass="form-control form-control-sm" Text='<%# Bind("Medicamento") %>'></asp:TextBox>
                                </EditItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="SeguroSalud" HeaderText="Seguro" ReadOnly="True" />
                            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" EditText="Editar" UpdateText="Guardar" CancelText="Cancelar" DeleteText="Eliminar" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- SECCIÓN 4 Y 5: REPEATER Y DATALIST -->
            <div class="row g-4">
                <div class="col-lg-6">
                    <div class="card shadow-sm border-0 rounded-4 h-100">
                        <div class="card-header bg-secondary text-white py-2 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-bars-staggered me-2"></i>4. Vista Resumen (Control Repeater)</h6>
                        </div>
                        <div class="card-body">
                            <asp:Repeater ID="rptAtenciones" runat="server">
                                <HeaderTemplate>
                                    <div class="table-responsive">
                                        <table class="table table-sm table-bordered mb-0">
                                            <thead class="table-light">
                                                <tr>
                                                    <th>Fecha/Hora</th>
                                                    <th>DNI</th>
                                                    <th>Estudiante</th>
                                                    <th>Motivo</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <tr>
                                        <td><%# Eval("FechaHora", "{0:dd/MM/yyyy HH:mm}") %></td>
                                        <td><span class="badge bg-secondary"><%# Eval("Dni") %></span></td>
                                        <td><%# Eval("NombreCompleto") %></td>
                                        <td><%# Eval("Motivo") %></td>
                                    </tr>
                                </ItemTemplate>
                                <FooterTemplate>
                                            </tbody>
                                        </table>
                                    </div>
                                </FooterTemplate>
                            </asp:Repeater>
                        </div>
                    </div>
                </div>

                <div class="col-lg-6">
                    <div class="card shadow-sm border-0 rounded-4 h-100">
                        <div class="card-header bg-info text-white py-2 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-address-card me-2"></i>5. Fichas de Atención (Control DataList)</h6>
                        </div>
                        <div class="card-body">
                            <asp:DataList ID="dlAtenciones" runat="server" RepeatColumns="1" RepeatDirection="Horizontal" Width="100%">
                                <ItemTemplate>
                                    <div class="border rounded-3 p-3 mb-2 bg-white shadow-sm">
                                        <div class="d-flex justify-content-between">
                                            <strong>Ficha #<%# Eval("IdAtencion") %> - <%# Eval("NombreCompleto") %></strong>
                                            <span class="badge bg-primary"><%# Eval("SeguroSalud") %></span>
                                        </div>
                                        <div class="small text-muted mt-1">
                                            DNI: <%# Eval("Dni") %> | <%# Eval("Carrera") %> (<%# Eval("Ciclo") %> - <%# Eval("Seccion") %>)
                                        </div>
                                        <div class="small mt-2">
                                            <strong>Motivo:</strong> <%# Eval("Motivo") %> |
                                            <strong>Medicación:</strong> <%# string.IsNullOrEmpty(Convert.ToString(Eval("Medicamento"))) ? "Ninguno" : Eval("Medicamento") %>
                                        </div>
                                        <div class="small text-secondary mt-1">
                                            <strong>Alergias:</strong> <%# Convert.ToBoolean(Eval("EsAlergico")) ? ("SÍ (" + Eval("DetalleAlergia") + ")") : "NO" %> |
                                            <strong>Obs.:</strong> <%# Eval("Observacion") %>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:DataList>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
