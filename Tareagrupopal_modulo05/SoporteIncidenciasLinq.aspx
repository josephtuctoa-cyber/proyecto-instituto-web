<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SoporteIncidenciasLinq.aspx.cs" Inherits="Tareagrupopal_modulo05.SoporteIncidenciasLinq" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Inventario Patrimonial, Incidencias y Ambientes (LINQ to SQL) - IESTP Argentina</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="formSoporte" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="index.aspx"><i class="fa-solid fa-graduation-cap text-info me-2"></i>IESTP Argentina</a>
                <div class="collapse navbar-collapse show">
                    <ul class="navbar-nav me-auto">
                        <li class="nav-item"><a class="nav-link" href="index.aspx"><i class="fa-solid fa-house me-1"></i>Portal</a></li>
                        <li class="nav-item"><a class="nav-link" href="Topico.aspx"><i class="fa-solid fa-user-nurse me-1"></i>Tópico</a></li>
                        <li class="nav-item"><a class="nav-link" href="BoticaLinq.aspx"><i class="fa-solid fa-pills me-1"></i>Botica (LINQ/SqlHelper)</a></li>
                        <li class="nav-item"><a class="nav-link" href="PsicologiaLinq.aspx"><i class="fa-solid fa-brain me-1"></i>Psicología (LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link active" href="SoporteIncidenciasLinq.aspx"><i class="fa-solid fa-screwdriver-wrench me-1"></i>Inventario y Soporte</a></li>
                        <li class="nav-item"><a class="nav-link" href="UsuariosRolesLinq.aspx"><i class="fa-solid fa-users-gear me-1"></i>Usuarios y Roles</a></li>
                    </ul>
                    <span class="navbar-text text-light small">
                        <i class="fa-solid fa-user-check text-success me-1"></i>
                        <asp:LoginName ID="loginNameSoporte" runat="server" CssClass="fw-bold text-warning" />
                    </span>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="mb-3">
                <span class="badge bg-warning text-dark mb-1">Sesiones 08 y 09: LINQ to SQL Multitabla</span>
                <h3 class="fw-bold text-dark mb-0">
                    <i class="fa-solid fa-screwdriver-wrench text-warning me-2"></i>Gestión de Bienes Patrimoniales, Incidencias y Requerimientos
                </h3>
                <small class="text-muted">Tablas: <code>dbo.especialidad</code>, <code>dbo.almacen</code>, <code>dbo.ambiente</code>, <code>dbo.bien</code>, <code>dbo.incidencias</code> y <code>dbo.requerimientos</code></small>
            </div>

            <asp:Label ID="lblAlerta" runat="server" Visible="false"></asp:Label>

            <!-- Formularios de Registro de Bienes e Incidencias -->
            <div class="row g-4 mb-4">
                <div class="col-md-6">
                    <div class="card shadow-sm border-0 rounded-4 h-100">
                        <div class="card-header bg-warning text-dark py-2 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-computer me-2"></i>Registrar Bien Patrimonial (<code>dbo.bien</code>)</h6>
                        </div>
                        <div class="card-body">
                            <div class="row g-2">
                                <div class="col-md-4">
                                    <label class="form-label small fw-bold">Código CBI</label>
                                    <asp:TextBox ID="txtCbi" runat="server" CssClass="form-control form-control-sm" placeholder="CBI-2026-0010"></asp:TextBox>
                                </div>
                                <div class="col-md-8">
                                    <label class="form-label small fw-bold">Descripción del Bien</label>
                                    <asp:TextBox ID="txtDescripcionBien" runat="server" CssClass="form-control form-control-sm" placeholder="Ej. Switch Administrable 24 Puertos"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label small fw-bold">Tipo de Bien</label>
                                    <asp:TextBox ID="txtTipoBien" runat="server" CssClass="form-control form-control-sm" Text="Equipo de Cómputo"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label small fw-bold">Marca / Modelo</label>
                                    <asp:TextBox ID="txtMarca" runat="server" CssClass="form-control form-control-sm" placeholder="Cisco / Catalyst"></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <label class="form-label small fw-bold">Estado Físico</label>
                                    <asp:DropDownList ID="ddlEstadoBien" runat="server" CssClass="form-select form-select-sm">
                                        <asp:ListItem Text="Bueno" Value="Bueno" />
                                        <asp:ListItem Text="Regular" Value="Regular" />
                                        <asp:ListItem Text="Malo" Value="Malo" />
                                        <asp:ListItem Text="En reparación" Value="En reparación" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-12">
                                    <label class="form-label small fw-bold">Observación / Ubicación</label>
                                    <asp:TextBox ID="txtObsBien" runat="server" CssClass="form-control form-control-sm" placeholder="Asignado a Laboratorio de Redes"></asp:TextBox>
                                </div>
                            </div>
                            <asp:Button ID="btnRegistrarBien" runat="server" Text="Guardar Bien con LINQ" CssClass="btn btn-warning btn-sm w-100 fw-bold mt-3" OnClick="btnRegistrarBien_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-md-6">
                    <div class="card shadow-sm border-0 rounded-4 h-100">
                        <div class="card-header bg-danger text-white py-2 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-triangle-exclamation me-2"></i>Reportar Incidencia Técnica (<code>dbo.incidencias</code>)</h6>
                        </div>
                        <div class="card-body">
                            <div class="row g-2">
                                <div class="col-md-6">
                                    <label class="form-label small fw-bold">Bien Patrimonial Afectado</label>
                                    <asp:DropDownList ID="ddlBienIncidencia" runat="server" CssClass="form-select form-select-sm"></asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label small fw-bold">Gravedad</label>
                                    <asp:DropDownList ID="ddlGravedad" runat="server" CssClass="form-select form-select-sm">
                                        <asp:ListItem Text="Baja" Value="Baja" />
                                        <asp:ListItem Text="Media" Value="Media" Selected="True" />
                                        <asp:ListItem Text="Alta" Value="Alta" />
                                        <asp:ListItem Text="Crítica" Value="Crítica" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3">
                                    <label class="form-label small fw-bold">Estado</label>
                                    <asp:DropDownList ID="ddlEstadoInc" runat="server" CssClass="form-select form-select-sm">
                                        <asp:ListItem Text="Abierta" Value="Abierta" />
                                        <asp:ListItem Text="En diagnóstico" Value="En diagnóstico" />
                                        <asp:ListItem Text="Reparado" Value="Reparado" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-12">
                                    <label class="form-label small fw-bold">Tipo de Falla</label>
                                    <asp:TextBox ID="txtTipoFalla" runat="server" CssClass="form-control form-control-sm" placeholder="Ej. Falla de fuente de poder / Sin conexión de red"></asp:TextBox>
                                </div>
                                <div class="col-md-12">
                                    <label class="form-label small fw-bold">Descripción Detallada</label>
                                    <asp:TextBox ID="txtDescIncidencia" runat="server" CssClass="form-control form-control-sm" placeholder="Detalle el síntoma detectado en el equipo..."></asp:TextBox>
                                </div>
                            </div>
                            <asp:Button ID="btnRegistrarIncidencia" runat="server" Text="Registrar Incidencia con LINQ" CssClass="btn btn-danger btn-sm w-100 fw-bold mt-3" OnClick="btnRegistrarIncidencia_Click" />
                        </div>
                    </div>
                </div>
            </div>

            <!-- Listado de Bienes Patrimoniales (LINQ JOIN bien + almacen + especialidad) -->
            <div class="card shadow-sm border-0 rounded-4 mb-4">
                <div class="card-header bg-dark text-white py-2 rounded-top-4 d-flex justify-content-between align-items-center">
                    <h6 class="mb-0 fw-bold"><i class="fa-solid fa-boxes-stacked me-2"></i>Inventario de Bienes (LINQ JOIN: <code>bien</code> + <code>almacen</code> + <code>especialidad</code>)</h6>
                </div>
                <div class="card-body table-responsive">
                    <asp:GridView ID="gvBienes" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-sm table-hover table-bordered align-middle mb-0">
                        <HeaderStyle CssClass="table-light" />
                        <Columns>
                            <asp:BoundField DataField="IdBien" HeaderText="ID" />
                            <asp:BoundField DataField="Cbi" HeaderText="Código CBI" />
                            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
                            <asp:BoundField DataField="TipoBien" HeaderText="Tipo" />
                            <asp:BoundField DataField="Marca" HeaderText="Marca" />
                            <asp:BoundField DataField="NombreAlmacen" HeaderText="Almacén" />
                            <asp:BoundField DataField="Especialidad" HeaderText="Especialidad" />
                            <asp:BoundField DataField="Estado" HeaderText="Estado" />
                            <asp:BoundField DataField="Observacion" HeaderText="Observación" />
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

            <!-- Listado de Incidencias y Requerimientos -->
            <div class="row g-4">
                <div class="col-lg-6">
                    <div class="card shadow-sm border-0 rounded-4 h-100">
                        <div class="card-header bg-secondary text-white py-2 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-bug me-2"></i>Incidencias Reportadas (<code>dbo.incidencias</code>)</h6>
                        </div>
                        <div class="card-body table-responsive">
                            <asp:GridView ID="gvIncidencias" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-sm table-striped align-middle mb-0">
                                <Columns>
                                    <asp:BoundField DataField="IdIncidencia" HeaderText="#" />
                                    <asp:BoundField DataField="CbiBien" HeaderText="CBI" />
                                    <asp:BoundField DataField="TipoFalla" HeaderText="Falla" />
                                    <asp:BoundField DataField="Gravedad" HeaderText="Gravedad" />
                                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                    <asp:BoundField DataField="NombreReportador" HeaderText="Reportado Por" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
                <div class="col-lg-6">
                    <div class="card shadow-sm border-0 rounded-4 h-100">
                        <div class="card-header bg-primary text-white py-2 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-building-circle-check me-2"></i>Requerimientos por Ambiente (<code>dbo.requerimientos</code>)</h6>
                        </div>
                        <div class="card-body table-responsive">
                            <asp:GridView ID="gvRequerimientos" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-sm table-striped align-middle mb-0">
                                <Columns>
                                    <asp:BoundField DataField="IdRequerimiento" HeaderText="#" />
                                    <asp:BoundField DataField="NombreAmbiente" HeaderText="Ambiente" />
                                    <asp:BoundField DataField="TipoServicio" HeaderText="Servicio" />
                                    <asp:BoundField DataField="Prioridad" HeaderText="Prioridad" />
                                    <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                    <asp:BoundField DataField="NombreSolicitante" HeaderText="Solicitante" />
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
