<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PsicologiaLinq.aspx.cs" Inherits="Tareagrupopal_modulo05.PsicologiaLinq" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Bienestar y Psicología (LINQ to SQL) - IESTP Argentina</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="formPsicologia" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="index.aspx"><i class="fa-solid fa-graduation-cap text-info me-2"></i>IESTP Argentina</a>
                <div class="collapse navbar-collapse show">
                    <ul class="navbar-nav me-auto">
                        <li class="nav-item"><a class="nav-link" href="index.aspx"><i class="fa-solid fa-house me-1"></i>Portal</a></li>
                        <li class="nav-item"><a class="nav-link" href="Topico.aspx"><i class="fa-solid fa-user-nurse me-1"></i>Tópico</a></li>
                        <li class="nav-item"><a class="nav-link" href="BoticaLinq.aspx"><i class="fa-solid fa-pills me-1"></i>Botica (LINQ/SqlHelper)</a></li>
                        <li class="nav-item"><a class="nav-link active" href="PsicologiaLinq.aspx"><i class="fa-solid fa-brain me-1"></i>Psicología (LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link" href="SoporteIncidenciasLinq.aspx"><i class="fa-solid fa-screwdriver-wrench me-1"></i>Inventario y Soporte</a></li>
                        <li class="nav-item"><a class="nav-link" href="UsuariosRolesLinq.aspx"><i class="fa-solid fa-users-gear me-1"></i>Usuarios y Roles</a></li>
                    </ul>
                    <span class="navbar-text text-light small">
                        <i class="fa-solid fa-user-check text-success me-1"></i>
                        <asp:LoginName ID="loginNamePsico" runat="server" CssClass="fw-bold text-warning" />
                    </span>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="mb-3">
                <span class="badge bg-info text-dark mb-1">Sesiones 08 y 09: Consultas Relacionales JOIN con LINQ to SQL</span>
                <h3 class="fw-bold text-dark mb-0"><i class="fa-solid fa-brain text-info me-2"></i>Módulo de Bienestar y Atención Psicológica (<code>dbo.atenciones_psicologia</code>)</h3>
            </div>

            <asp:Label ID="lblAlerta" runat="server" Visible="false"></asp:Label>

            <div class="row g-4">
                <!-- Registro de Atención Psicológica -->
                <div class="col-lg-4">
                    <div class="card shadow-sm border-0 rounded-4">
                        <div class="card-header bg-info text-dark py-3 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-user-plus me-2"></i>Registrar Atención Psicológica</h6>
                        </div>
                        <div class="card-body">
                            <div class="mb-2">
                                <label class="form-label fw-bold small">DNI del Estudiante (8 dígitos)</label>
                                <div class="input-group">
                                    <asp:TextBox ID="txtDni" runat="server" MaxLength="8" CssClass="form-control" placeholder="Ej. 72345678"></asp:TextBox>
                                    <asp:Button ID="btnBuscarDni" runat="server" Text="Autocompletar" CssClass="btn btn-outline-secondary btn-sm" OnClick="btnBuscarDni_Click" />
                                </div>
                            </div>
                            <div class="mb-2">
                                <label class="form-label fw-bold small">Nombres del Estudiante</label>
                                <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label fw-bold small">Apellidos del Estudiante</label>
                                <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label fw-bold small">Motivo de la Consulta</label>
                                <asp:TextBox ID="txtMotivo" runat="server" CssClass="form-control" placeholder="Ej. Orientación vocacional, manejo de ansiedad..."></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label fw-bold small">Estado de Atención</label>
                                <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                    <asp:ListItem Text="Pendiente" Value="Pendiente" />
                                    <asp:ListItem Text="En proceso" Value="En proceso" Selected="True" />
                                    <asp:ListItem Text="Dado de Alta" Value="Dado de Alta" />
                                    <asp:ListItem Text="Derivado externamente" Value="Derivado externamente" />
                                </asp:DropDownList>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold small">Notas y Recomendaciones Psicopedagógicas</label>
                                <asp:TextBox ID="txtNotas" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnGuardar" runat="server" Text="Registrar Atención con LINQ" CssClass="btn btn-info w-100 fw-bold" OnClick="btnGuardar_Click" />
                        </div>
                    </div>
                </div>

                <!-- Consulta Relacional con JOIN en LINQ -->
                <div class="col-lg-8">
                    <div class="card shadow-sm border-0 rounded-4">
                        <div class="card-header bg-dark text-white py-3 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-table-list me-2"></i>Historial de Atenciones Psicológicas (LINQ JOIN: Pacientes + Psicólogos)</h6>
                        </div>
                        <div class="card-body">
                            <div class="row g-2 mb-3">
                                <div class="col-md-5">
                                    <asp:TextBox ID="txtFiltroDni" runat="server" CssClass="form-control" placeholder="Filtrar por DNI o apellidos..."></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="-- Todos los Estados --" Value="TODOS" />
                                        <asp:ListItem Text="Pendiente" Value="Pendiente" />
                                        <asp:ListItem Text="En proceso" Value="En proceso" />
                                        <asp:ListItem Text="Dado de Alta" Value="Dado de Alta" />
                                        <asp:ListItem Text="Derivado externamente" Value="Derivado externamente" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3 d-flex gap-1">
                                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary w-100" OnClick="btnFiltrar_Click" />
                                    <asp:Button ID="btnTodos" runat="server" Text="Todos" CssClass="btn btn-outline-secondary" OnClick="btnTodos_Click" />
                                </div>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvPsicologia" runat="server" AutoGenerateColumns="False"
                                    CssClass="table table-hover table-bordered align-middle mb-0"
                                    EmptyDataText="No existen atenciones psicológicas para el filtro seleccionado.">
                                    <HeaderStyle CssClass="table-light" />
                                    <Columns>
                                        <asp:BoundField DataField="IdAtencionPsico" HeaderText="ID" />
                                        <asp:BoundField DataField="DniPaciente" HeaderText="DNI" />
                                        <asp:BoundField DataField="NombrePaciente" HeaderText="Paciente" />
                                        <asp:BoundField DataField="NombrePsicologo" HeaderText="Psicólogo Responsable" />
                                        <asp:BoundField DataField="FechaHora" HeaderText="Fecha/Hora" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
                                        <asp:BoundField DataField="MotivoConsulta" HeaderText="Motivo" />
                                        <asp:BoundField DataField="EstadoAtencion" HeaderText="Estado" />
                                        <asp:BoundField DataField="ObservacionNotas" HeaderText="Notas" />
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
