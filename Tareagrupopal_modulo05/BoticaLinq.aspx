<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BoticaLinq.aspx.cs" Inherits="Tareagrupopal_modulo05.BoticaLinq" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Botica y Medicamentos (LINQ to SQL & SqlHelper) - IESTP Argentina</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="formBotica" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="index.aspx"><i class="fa-solid fa-graduation-cap text-info me-2"></i>IESTP Argentina</a>
                <div class="collapse navbar-collapse show">
                    <ul class="navbar-nav me-auto">
                        <li class="nav-item"><a class="nav-link" href="index.aspx"><i class="fa-solid fa-house me-1"></i>Portal</a></li>
                        <li class="nav-item"><a class="nav-link" href="Topico.aspx"><i class="fa-solid fa-user-nurse me-1"></i>Tópico</a></li>
                        <li class="nav-item"><a class="nav-link active" href="BoticaLinq.aspx"><i class="fa-solid fa-pills me-1"></i>Botica (LINQ/SqlHelper)</a></li>
                        <li class="nav-item"><a class="nav-link" href="PsicologiaLinq.aspx"><i class="fa-solid fa-brain me-1"></i>Psicología (LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link" href="SoporteIncidenciasLinq.aspx"><i class="fa-solid fa-screwdriver-wrench me-1"></i>Inventario y Soporte</a></li>
                        <li class="nav-item"><a class="nav-link" href="UsuariosRolesLinq.aspx"><i class="fa-solid fa-users-gear me-1"></i>Usuarios y Roles</a></li>
                    </ul>
                    <span class="navbar-text text-light small">
                        <i class="fa-solid fa-user-check text-success me-1"></i>
                        <asp:LoginName ID="loginNameBotica" runat="server" CssClass="fw-bold text-warning" />
                    </span>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="mb-3">
                <span class="badge bg-success mb-1">Sesiones 08 y 09: LINQ to SQL + EnterpriseDatabaseHelper / SqlHelper</span>
                <h3 class="fw-bold text-dark mb-0"><i class="fa-solid fa-prescription-bottle-medical text-success me-2"></i>Gestión de Botica y Medicamentos (<code>dbo.botica_medicamentos</code>)</h3>
            </div>

            <asp:Label ID="lblAlerta" runat="server" Visible="false"></asp:Label>

            <div class="row g-4">
                <!-- Formulario de Alta con LINQ to SQL -->
                <div class="col-lg-4">
                    <div class="card shadow-sm border-0 rounded-4 mb-4">
                        <div class="card-header bg-success text-white py-3 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-plus-circle me-2"></i>Registrar Medicamento (LINQ to SQL)</h6>
                        </div>
                        <div class="card-body">
                            <div class="mb-3">
                                <label class="form-label fw-bold small">Nombre del Medicamento</label>
                                <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" placeholder="Ej. Amoxicilina 500mg"></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold small">Presentación</label>
                                <asp:TextBox ID="txtPresentacion" runat="server" CssClass="form-control" placeholder="Ej. Cápsula Blíster x 10"></asp:TextBox>
                            </div>
                            <div class="row g-2 mb-3">
                                <div class="col-6">
                                    <label class="form-label fw-bold small">Stock Inicial</label>
                                    <asp:TextBox ID="txtStock" runat="server" CssClass="form-control" TextMode="Number" Text="50"></asp:TextBox>
                                </div>
                                <div class="col-6">
                                    <label class="form-label fw-bold small">Estado</label>
                                    <asp:DropDownList ID="ddlEstado" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="Disponible" Value="Disponible" />
                                        <asp:ListItem Text="Por vencer" Value="Por vencer" />
                                        <asp:ListItem Text="Agotado" Value="Agotado" />
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="mb-3">
                                <label class="form-label fw-bold small">Fecha de Vencimiento</label>
                                <asp:TextBox ID="txtFechaVencimiento" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnRegistrar" runat="server" Text="Guardar con LINQ (InsertOnSubmit)" CssClass="btn btn-success w-100 fw-bold" OnClick="btnRegistrar_Click" />
                        </div>
                    </div>

                    <!-- Actualización Rápida de Stock con EnterpriseDatabaseHelper / SqlHelper (Sesión 08) -->
                    <div class="card shadow-sm border-0 rounded-4 border-start border-4 border-primary">
                        <div class="card-body">
                            <h6 class="fw-bold text-primary"><i class="fa-solid fa-database me-2"></i>Actualizar Stock (Enterprise Library / SqlHelper)</h6>
                            <p class="small text-muted mb-2">Ejecuta <code>EnterpriseDatabaseHelper.ExecuteNonQuery</code> sobre el ID indicado.</p>
                            <div class="row g-2 mb-2">
                                <div class="col-4">
                                    <asp:TextBox ID="txtIdMedSqlHelper" runat="server" CssClass="form-control form-control-sm" placeholder="ID Med."></asp:TextBox>
                                </div>
                                <div class="col-4">
                                    <asp:TextBox ID="txtNuevoStockSqlHelper" runat="server" CssClass="form-control form-control-sm" placeholder="Stock"></asp:TextBox>
                                </div>
                                <div class="col-4">
                                    <asp:DropDownList ID="ddlNuevoEstadoSqlHelper" runat="server" CssClass="form-select form-select-sm">
                                        <asp:ListItem Text="Disponible" Value="Disponible" />
                                        <asp:ListItem Text="Por vencer" Value="Por vencer" />
                                        <asp:ListItem Text="Agotado" Value="Agotado" />
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <asp:Button ID="btnActualizarSqlHelper" runat="server" Text="Actualizar con SqlHelper / DAAB" CssClass="btn btn-outline-primary btn-sm w-100 fw-semibold" OnClick="btnActualizarSqlHelper_Click" />
                        </div>
                    </div>
                </div>

                <!-- Listado y Filtrado Dinámico con LINQ -->
                <div class="col-lg-8">
                    <div class="card shadow-sm border-0 rounded-4">
                        <div class="card-header bg-dark text-white py-3 rounded-top-4 d-flex justify-content-between align-items-center">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-filter me-2"></i>Consulta y Filtrado Dinámico con LINQ (Where + OrderBy)</h6>
                        </div>
                        <div class="card-body">
                            <div class="row g-2 mb-3">
                                <div class="col-md-5">
                                    <asp:TextBox ID="txtFiltroTexto" runat="server" CssClass="form-control" placeholder="Buscar por nombre o presentación..."></asp:TextBox>
                                </div>
                                <div class="col-md-4">
                                    <asp:DropDownList ID="ddlFiltroEstado" runat="server" CssClass="form-select">
                                        <asp:ListItem Text="-- Todos los Estados --" Value="TODOS" />
                                        <asp:ListItem Text="Disponible" Value="Disponible" />
                                        <asp:ListItem Text="Por vencer" Value="Por vencer" />
                                        <asp:ListItem Text="Agotado" Value="Agotado" />
                                    </asp:DropDownList>
                                </div>
                                <div class="col-md-3 d-flex gap-1">
                                    <asp:Button ID="btnFiltrar" runat="server" Text="Filtrar" CssClass="btn btn-primary w-100" OnClick="btnFiltrar_Click" />
                                    <asp:Button ID="btnLimpiar" runat="server" Text="Todos" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" />
                                </div>
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvMedicamentos" runat="server" AutoGenerateColumns="False" DataKeyNames="IdMedicamento"
                                    CssClass="table table-hover table-bordered align-middle mb-0"
                                    EmptyDataText="No se encontraron medicamentos con los criterios aplicados."
                                    OnRowDeleting="gvMedicamentos_RowDeleting">
                                    <HeaderStyle CssClass="table-light" />
                                    <Columns>
                                        <asp:BoundField DataField="IdMedicamento" HeaderText="ID" />
                                        <asp:BoundField DataField="Nombre" HeaderText="Medicamento" />
                                        <asp:BoundField DataField="Presentacion" HeaderText="Presentación" />
                                        <asp:BoundField DataField="StockActual" HeaderText="Stock Actual" />
                                        <asp:BoundField DataField="FechaVencimiento" HeaderText="Vencimiento" DataFormatString="{0:dd/MM/yyyy}" />
                                        <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                        <asp:CommandField ShowDeleteButton="True" DeleteText="Eliminar" ControlStyle-CssClass="btn btn-outline-danger btn-sm" />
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
