<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UsuariosRolesLinq.aspx.cs" Inherits="Tareagrupopal_modulo05.UsuariosRolesLinq" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Gestión de Usuarios y Roles (LINQ to SQL) - IESTP Argentina</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-light">
    <form id="formUsuarios" runat="server">
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm mb-4">
            <div class="container">
                <a class="navbar-brand fw-bold" href="index.aspx"><i class="fa-solid fa-graduation-cap text-info me-2"></i>IESTP Argentina</a>
                <div class="collapse navbar-collapse show">
                    <ul class="navbar-nav me-auto">
                        <li class="nav-item"><a class="nav-link" href="index.aspx"><i class="fa-solid fa-house me-1"></i>Portal</a></li>
                        <li class="nav-item"><a class="nav-link" href="Topico.aspx"><i class="fa-solid fa-user-nurse me-1"></i>Tópico</a></li>
                        <li class="nav-item"><a class="nav-link" href="BoticaLinq.aspx"><i class="fa-solid fa-pills me-1"></i>Botica (LINQ/SqlHelper)</a></li>
                        <li class="nav-item"><a class="nav-link" href="PsicologiaLinq.aspx"><i class="fa-solid fa-brain me-1"></i>Psicología (LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link" href="SoporteIncidenciasLinq.aspx"><i class="fa-solid fa-screwdriver-wrench me-1"></i>Inventario y Soporte</a></li>
                        <li class="nav-item"><a class="nav-link active" href="UsuariosRolesLinq.aspx"><i class="fa-solid fa-users-gear me-1"></i>Usuarios y Roles</a></li>
                    </ul>
                    <span class="navbar-text text-light small">
                        <i class="fa-solid fa-user-check text-success me-1"></i>
                        <asp:LoginName ID="loginNameUsuarios" runat="server" CssClass="fw-bold text-warning" />
                    </span>
                </div>
            </div>
        </nav>

        <div class="container pb-5">
            <div class="mb-3">
                <span class="badge bg-danger mb-1">Sesiones 09, 10 y 11: Identidades, Roles y Auditoría con LINQ to SQL</span>
                <h3 class="fw-bold text-dark mb-0"><i class="fa-solid fa-users-gear text-danger me-2"></i>Administración de Usuarios, Personas y Roles (<code>dbo.usuarios</code> / <code>dbo.roles</code>)</h3>
            </div>

            <asp:Label ID="lblAlerta" runat="server" Visible="false"></asp:Label>

            <div class="row g-4">
                <div class="col-lg-4">
                    <div class="card shadow-sm border-0 rounded-4">
                        <div class="card-header bg-danger text-white py-3 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-user-shield me-2"></i>Registrar Nuevo Usuario y Rol</h6>
                        </div>
                        <div class="card-body">
                            <div class="mb-2">
                                <label class="form-label small fw-bold">DNI (8 dígitos)</label>
                                <asp:TextBox ID="txtDni" runat="server" MaxLength="8" CssClass="form-control" placeholder="Ej. 75123456"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-bold">Nombres</label>
                                <asp:TextBox ID="txtNombres" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-bold">Apellidos</label>
                                <asp:TextBox ID="txtApellidos" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-bold">Correo Institucional</label>
                                <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" placeholder="usuario@istpargentina.edu.pe"></asp:TextBox>
                            </div>
                            <div class="mb-2">
                                <label class="form-label small fw-bold">Contraseña de Acceso</label>
                                <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" Text="123456"></asp:TextBox>
                            </div>
                            <div class="mb-3">
                                <label class="form-label small fw-bold">Rol Institucional (<code>dbo.roles</code>)</label>
                                <asp:DropDownList ID="ddlRol" runat="server" CssClass="form-select"></asp:DropDownList>
                            </div>
                            <asp:Button ID="btnRegistrarUsuario" runat="server" Text="Registrar Usuario con LINQ" CssClass="btn btn-danger w-100 fw-bold" OnClick="btnRegistrarUsuario_Click" />
                        </div>
                    </div>
                </div>

                <div class="col-lg-8">
                    <div class="card shadow-sm border-0 rounded-4">
                        <div class="card-header bg-dark text-white py-3 rounded-top-4">
                            <h6 class="mb-0 fw-bold"><i class="fa-solid fa-id-card-clip me-2"></i>Directorio de Usuarios y Roles Activos</h6>
                        </div>
                        <div class="card-body">
                            <div class="input-group mb-3">
                                <asp:TextBox ID="txtFiltro" runat="server" CssClass="form-control" placeholder="Buscar por DNI, nombre, correo o rol..."></asp:TextBox>
                                <asp:Button ID="btnBuscar" runat="server" Text="Buscar con LINQ" CssClass="btn btn-primary" OnClick="btnBuscar_Click" />
                                <asp:Button ID="btnLimpiar" runat="server" Text="Ver Todos" CssClass="btn btn-outline-secondary" OnClick="btnLimpiar_Click" />
                            </div>

                            <div class="table-responsive">
                                <asp:GridView ID="gvUsuarios" runat="server" AutoGenerateColumns="False"
                                    CssClass="table table-hover table-bordered align-middle mb-0">
                                    <HeaderStyle CssClass="table-light" />
                                    <Columns>
                                        <asp:BoundField DataField="IdUsuario" HeaderText="ID" />
                                        <asp:BoundField DataField="DniLogin" HeaderText="DNI Login" />
                                        <asp:BoundField DataField="NombreCompleto" HeaderText="Usuario (Persona)" />
                                        <asp:BoundField DataField="Correo" HeaderText="Correo Institucional" />
                                        <asp:BoundField DataField="Rol" HeaderText="Rol Asignado" />
                                        <asp:BoundField DataField="Estado" HeaderText="Estado" />
                                        <asp:BoundField DataField="UltimoAcceso" HeaderText="Último Acceso" DataFormatString="{0:dd/MM/yyyy HH:mm}" />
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
