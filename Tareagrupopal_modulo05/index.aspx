<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="Tareagrupopal_modulo05.index" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Portal Institucional - IESTP Argentina (Sesiones 08 a 11)</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
    <style>
        .module-card {
            transition: transform 0.2s ease, box-shadow 0.2s ease;
            border-radius: 0.85rem;
        }
        .module-card:hover {
            transform: translateY(-4px);
            box-shadow: 0 0.75rem 1.5rem rgba(0, 0, 0, 0.12) !important;
        }
    </style>
</head>
<body class="bg-light">
    <form id="formPortal" runat="server">
        <!-- Barra de Navegación Institucional con <asp:LoginName> y <asp:LoginStatus> (Sesión 11) -->
        <nav class="navbar navbar-expand-lg navbar-dark bg-dark shadow-sm">
            <div class="container">
                <a class="navbar-brand fw-bold" href="index.aspx">
                    <i class="fa-solid fa-graduation-cap text-info me-2"></i>IESTP Argentina
                </a>
                <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarMain">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="collapse navbar-collapse" id="navbarMain">
                    <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                        <li class="nav-item"><a class="nav-link active" href="index.aspx"><i class="fa-solid fa-house me-1"></i>Inicio</a></li>
                        <li class="nav-item"><a class="nav-link" href="Topico.aspx"><i class="fa-solid fa-user-nurse me-1"></i>Tópico</a></li>
                        <li class="nav-item"><a class="nav-link" href="BoticaLinq.aspx"><i class="fa-solid fa-pills me-1"></i>Botica (SqlHelper/LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link" href="PsicologiaLinq.aspx"><i class="fa-solid fa-brain me-1"></i>Psicología (LINQ)</a></li>
                        <li class="nav-item"><a class="nav-link" href="SoporteIncidenciasLinq.aspx"><i class="fa-solid fa-screwdriver-wrench me-1"></i>Inventario y Soporte</a></li>
                        <li class="nav-item"><a class="nav-link" href="UsuariosRolesLinq.aspx"><i class="fa-solid fa-users-gear me-1"></i>Usuarios y Roles</a></li>
                    </ul>
                    <div class="d-flex align-items-center text-light">
                        <span class="me-3 small">
                            <i class="fa-solid fa-circle-user text-info me-1"></i>
                            Bienvenido(a):
                            <asp:LoginName ID="loginNameUsuario" runat="server" CssClass="fw-bold text-warning" />
                            (<asp:Label ID="lblRolActivo" runat="server" CssClass="text-info fw-semibold" Text="Usuario"></asp:Label>)
                        </span>
                        <asp:LoginStatus ID="loginStatusSesion" runat="server"
                            CssClass="btn btn-outline-danger btn-sm"
                            LoginText="Iniciar Sesión"
                            LogoutText="Cerrar Sesión"
                            LogoutAction="RedirectToLoginPage"
                            OnLoggingOut="loginStatusSesion_LoggingOut" />
                    </div>
                </div>
            </div>
        </nav>

        <div class="container py-4">
            <!-- Alerta de Estado de Correo SMTP (Sesión 10) -->
            <asp:Panel ID="pnlAlertaCorreo" runat="server" CssClass="alert alert-info d-flex align-items-center shadow-sm mb-4" Visible="false">
                <i class="fa-solid fa-envelope-circle-check fa-lg me-3 text-primary"></i>
                <div>
                    <strong>Estado de Seguridad y Correo SMTP (Sesión 10):</strong>
                    <asp:Label ID="lblEstadoCorreo" runat="server"></asp:Label>
                </div>
            </asp:Panel>

            <!-- Control <asp:LoginView> para Vistas Dinámicas según Autenticación (Sesión 11) -->
            <asp:LoginView ID="loginViewPortal" runat="server">
                <AnonymousTemplate>
                    <div class="alert alert-warning shadow-sm">
                        <h5 class="alert-heading"><i class="fa-solid fa-triangle-exclamation me-2"></i>Acceso Restringido</h5>
                        <p class="mb-0">Debe autenticarse mediante <a href="AccesoSistema.aspx" class="alert-link">Acceso al Sistema</a> para visualizar los módulos institucionales.</p>
                    </div>
                </AnonymousTemplate>
                <LoggedInTemplate>
                    <div class="p-4 mb-4 bg-white rounded-4 shadow-sm border-start border-5 border-primary">
                        <div class="row align-items-center">
                            <div class="col-md-8">
                                <span class="badge bg-primary mb-2">Sesiones 08, 09, 10 y 11 Integradas</span>
                                <h3 class="fw-bold text-dark mb-1">Sistema Integrado de Bienestar, Salud y Soporte Institucional</h3>
                                <p class="text-muted mb-0">
                                    Arquitectura en 4 Capas con <strong>SqlHelper / Enterprise Library</strong>, <strong>LINQ to SQL (BD_Instituto.dbml)</strong>, <strong>Autenticación Forms / SMTP</strong> y <strong>Controles Login ASP.NET</strong> sobre las 16 tablas de <code>bd_instituto</code>.
                                </p>
                            </div>
                            <div class="col-md-4 text-md-end mt-3 mt-md-0">
                                <a href="Topico.aspx" class="btn btn-primary me-2">
                                    <i class="fa-solid fa-plus-circle me-1"></i>Nueva Atención Tópico
                                </a>
                                <a href="BoticaLinq.aspx" class="btn btn-outline-success">
                                    <i class="fa-solid fa-capsules me-1"></i>Ver Botica
                                </a>
                            </div>
                        </div>
                    </div>
                </LoggedInTemplate>
            </asp:LoginView>

            <!-- Indicadores Resumen en Tiempo Real desde bd_instituto mediante LINQ to SQL -->
            <div class="row g-3 mb-4">
                <div class="col-sm-6 col-lg-3">
                    <div class="card border-0 shadow-sm h-100 border-bottom border-4 border-primary">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div>
                                <div class="text-muted small fw-semibold text-uppercase">Atenciones Tópico</div>
                                <h3 class="fw-bold mb-0 text-primary"><asp:Label ID="lblTotalTopico" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-secondary">dbo.atenciones_topico</small>
                            </div>
                            <div class="bg-primary bg-opacity-10 text-primary rounded-circle p-3">
                                <i class="fa-solid fa-user-nurse fa-2x"></i>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 col-lg-3">
                    <div class="card border-0 shadow-sm h-100 border-bottom border-4 border-success">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div>
                                <div class="text-muted small fw-semibold text-uppercase">Medicamentos Botica</div>
                                <h3 class="fw-bold mb-0 text-success"><asp:Label ID="lblTotalMedicamentos" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-secondary">dbo.botica_medicamentos</small>
                            </div>
                            <div class="bg-success bg-opacity-10 text-success rounded-circle p-3">
                                <i class="fa-solid fa-pills fa-2x"></i>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 col-lg-3">
                    <div class="card border-0 shadow-sm h-100 border-bottom border-4 border-info">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div>
                                <div class="text-muted small fw-semibold text-uppercase">Citas Psicología</div>
                                <h3 class="fw-bold mb-0 text-info"><asp:Label ID="lblTotalPsicologia" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-secondary">dbo.atenciones_psicologia</small>
                            </div>
                            <div class="bg-info bg-opacity-10 text-info rounded-circle p-3">
                                <i class="fa-solid fa-brain fa-2x"></i>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-sm-6 col-lg-3">
                    <div class="card border-0 shadow-sm h-100 border-bottom border-4 border-warning">
                        <div class="card-body d-flex align-items-center justify-content-between">
                            <div>
                                <div class="text-muted small fw-semibold text-uppercase">Bienes e Incidencias</div>
                                <h3 class="fw-bold mb-0 text-warning"><asp:Label ID="lblTotalBienes" runat="server" Text="0"></asp:Label></h3>
                                <small class="text-secondary">dbo.bien / dbo.incidencias</small>
                            </div>
                            <div class="bg-warning bg-opacity-10 text-warning rounded-circle p-3">
                                <i class="fa-solid fa-computer fa-2x"></i>
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Tarjetas de Módulos Funcionales -->
            <h5 class="fw-bold text-secondary mb-3"><i class="fa-solid fa-layer-group me-2"></i>Módulos Operativos con LINQ to SQL y SqlHelper</h5>
            <div class="row g-4 mb-4">
                <div class="col-md-6 col-lg-4">
                    <div class="card h-100 border-0 shadow-sm module-card">
                        <div class="card-body p-4 d-flex flex-column justify-content-between">
                            <div>
                                <div class="d-flex align-items-center mb-3">
                                    <span class="bg-primary text-white rounded-3 p-2 me-3"><i class="fa-solid fa-notes-medical fa-lg"></i></span>
                                    <h5 class="card-title mb-0 fw-bold">1. Atención de Tópico</h5>
                                </div>
                                <p class="card-text text-muted small">
                                    Registro paso a paso con control <code>Wizard</code>, búsqueda de estudiantes por DNI en <code>dbo.personas</code>, descuento automático de stock en botica y vistas con <code>GridView</code>, <code>Repeater</code> y <code>DataList</code>.
                                </p>
                            </div>
                            <a href="Topico.aspx" class="btn btn-outline-primary w-100 fw-semibold mt-3">
                                <i class="fa-solid fa-arrow-right-to-bracket me-1"></i>Abrir Módulo de Tópico
                            </a>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-lg-4">
                    <div class="card h-100 border-0 shadow-sm module-card">
                        <div class="card-body p-4 d-flex flex-column justify-content-between">
                            <div>
                                <div class="d-flex align-items-center mb-3">
                                    <span class="bg-success text-white rounded-3 p-2 me-3"><i class="fa-solid fa-prescription-bottle-medical fa-lg"></i></span>
                                    <h5 class="card-title mb-0 fw-bold">2. Botica y Medicamentos</h5>
                                </div>
                                <p class="card-text text-muted small">
                                    <strong>Sesiones 08 y 09:</strong> Registro y filtrado dinámico de <code>dbo.botica_medicamentos</code> con <strong>LINQ to SQL</strong> (<code>Where</code>, <code>OrderBy</code>, <code>InsertOnSubmit</code>) y actualización de stock con <strong>EnterpriseDatabaseHelper / SqlHelper</strong>.
                                </p>
                            </div>
                            <a href="BoticaLinq.aspx" class="btn btn-outline-success w-100 fw-semibold mt-3">
                                <i class="fa-solid fa-pills me-1"></i>Gestionar Botica (LINQ / SqlHelper)
                            </a>
                        </div>
                    </div>
                </div>

                <div class="col-md-6 col-lg-4">
                    <div class="card h-100 border-0 shadow-sm module-card">
                        <div class="card-body p-4 d-flex flex-column justify-content-between">
                            <div>
                                <div class="d-flex align-items-center mb-3">
                                    <span class="bg-info text-white rounded-3 p-2 me-3"><i class="fa-solid fa-comments fa-lg"></i></span>
                                    <h5 class="card-title mb-0 fw-bold">3. Bienestar y Psicología</h5>
                                </div>
                                <p class="card-text text-muted small">
                                    <strong>Sesiones 08 y 09:</strong> Gestión de consultas psicológicas en <code>dbo.atenciones_psicologia</code> con consultas relacionales <code>JOIN</code> en LINQ to SQL entre pacientes, psicólogos y estados de atención.
                                </p>
                            </div>
                            <a href="PsicologiaLinq.aspx" class="btn btn-outline-info w-100 fw-semibold mt-3">
                                <i class="fa-solid fa-brain me-1"></i>Gestionar Psicología (LINQ)
                            </a>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Panel Administrativo Condicional según Rol (Sesión 11) -->
            <asp:Panel ID="pnlModuloAdministrativo" runat="server" Visible="false">
                <h5 class="fw-bold text-danger mb-3">
                    <i class="fa-solid fa-user-shield me-2"></i>Zona de Autorización Administrativa y Soporte Técnico (Sesiones 10 y 11)
                </h5>
                <div class="row g-4">
                    <div class="col-md-6">
                        <div class="card border-0 shadow-sm module-card border-start border-4 border-warning h-100">
                            <div class="card-body p-4 d-flex flex-column justify-content-between">
                                <div>
                                    <h5 class="fw-bold text-dark">
                                        <i class="fa-solid fa-boxes-stacked text-warning me-2"></i>4. Inventario Patrimonial, Incidencias y Ambientes
                                    </h5>
                                    <p class="text-muted small mb-0">
                                        Consultas multitabla y alta con LINQ to SQL sobre <code>dbo.especialidad</code>, <code>dbo.almacen</code>, <code>dbo.ambiente</code>, <code>dbo.bien</code>, <code>dbo.incidencias</code> y <code>dbo.requerimientos</code>.
                                    </p>
                                </div>
                                <a href="SoporteIncidenciasLinq.aspx" class="btn btn-warning fw-semibold mt-3">
                                    <i class="fa-solid fa-screwdriver-wrench me-1"></i>Administrar Bienes e Incidencias (LINQ)
                                </a>
                            </div>
                        </div>
                    </div>

                    <div class="col-md-6">
                        <div class="card border-0 shadow-sm module-card border-start border-4 border-danger h-100">
                            <div class="card-body p-4 d-flex flex-column justify-content-between">
                                <div>
                                    <h5 class="fw-bold text-dark">
                                        <i class="fa-solid fa-users-gear text-danger me-2"></i>5. Usuarios, Roles y Auditoría de Sesiones
                                    </h5>
                                    <p class="text-muted small mb-0">
                                        Administración de identidades en <code>dbo.usuarios</code>, <code>dbo.personas</code>, <code>dbo.roles</code>, <code>dbo.usuarios_roles</code> y auditoría de accesos en <code>dbo.sesiones_login</code>.
                                    </p>
                                </div>
                                <a href="UsuariosRolesLinq.aspx" class="btn btn-danger fw-semibold mt-3">
                                    <i class="fa-solid fa-id-badge me-1"></i>Gestionar Usuarios y Roles (LINQ)
                                </a>
                            </div>
                        </div>
                    </div>
                </div>
            </asp:Panel>
        </div>
    </form>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/js/bootstrap.bundle.min.js"></script>
</body>
</html>
