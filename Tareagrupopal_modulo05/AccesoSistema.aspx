<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AccesoSistema.aspx.cs" Inherits="Tareagrupopal_modulo05.AccesoSistema" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Acceso al Sistema - IESTP Argentina (Sesión 11)</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
    <style>
        body {
            background: linear-gradient(135deg, #0a2540 0%, #1d4ed8 100%);
            min-height: 100vh;
        }
        .login-card {
            border: none;
            border-radius: 1rem;
            overflow: hidden;
        }
        .asp-login-table {
            width: 100%;
        }
        .asp-login-table td {
            padding: 4px 0;
        }
    </style>
</head>
<body class="d-flex align-items-center justify-content-center py-4">
    <form id="formAccesoSistema" runat="server" class="container">
        <div class="row justify-content-center">
            <div class="col-md-10 col-lg-8">
                <div class="card shadow-lg login-card">
                    <div class="row g-0">
                        <!-- Panel lateral informativo con cuentas de prueba -->
                        <div class="col-md-5 bg-dark text-white p-4 d-flex flex-column justify-content-between">
                            <div>
                                <div class="d-flex align-items-center mb-3">
                                    <i class="fa-solid fa-building-columns fa-2x text-info me-2"></i>
                                    <div>
                                        <h5 class="mb-0 fw-bold">IESTP Argentina</h5>
                                        <small class="text-info">Sistema Integrado N-Capas</small>
                                    </div>
                                </div>
                                <p class="small text-light opacity-75">
                                    Autenticación centralizada con controles de inicio de sesión <code>&lt;asp:Login&gt;</code>, LINQ to SQL, SqlHelper y Seguridad Basada en Formularios (Sesiones 08–11).
                                </p>
                                <div class="bg-secondary bg-opacity-25 rounded p-3 mt-3">
                                    <h6 class="text-warning small fw-bold mb-2">
                                        <i class="fa-solid fa-key me-1"></i> Cuentas de Prueba (BD)
                                    </h6>
                                    <ul class="list-unstyled small mb-0">
                                        <li class="mb-1"><strong>Admin:</strong> <code>00000001</code> / <code>123456</code></li>
                                        <li class="mb-1"><strong>Backup (.bak):</strong> <code>12345678</code> / <code>123456</code></li>
                                        <li class="mb-1"><strong>Tópico:</strong> <code>09876543</code> / <code>123456</code></li>
                                        <li class="mb-1"><strong>Psicología:</strong> <code>45612378</code> / <code>123456</code></li>
                                        <li class="mb-0"><strong>Docente:</strong> <code>10203040</code> / <code>123456</code></li>
                                    </ul>
                                </div>
                            </div>
                            <div class="mt-3 pt-2 border-top border-secondary small">
                                <div class="d-flex justify-content-between">
                                    <a href="Login.aspx" class="text-info text-decoration-none">
                                        <i class="fa-solid fa-shield-halved me-1"></i>Login Sesión 10
                                    </a>
                                    <a href="RecuperarPassword.aspx" class="text-warning text-decoration-none">
                                        <i class="fa-solid fa-envelope-open-text me-1"></i>Recuperar Clave
                                    </a>
                                </div>
                            </div>
                        </div>

                        <!-- Panel principal con Control Nativo <asp:Login> (Sesión 11) -->
                        <div class="col-md-7 p-4 bg-white">
                            <div class="text-center mb-3">
                                <span class="badge bg-primary-subtle text-primary px-3 py-2 rounded-pill mb-2">
                                    <i class="fa-solid fa-user-shield me-1"></i>Sesión 11: Control Nativo ASP.NET Login
                                </span>
                                <h4 class="fw-bold text-dark mb-0">Portal de Identidad</h4>
                                <small class="text-muted">Ingrese con su DNI o correo institucional</small>
                            </div>

                            <asp:Login ID="loginIESTPA" runat="server"
                                CssClass="asp-login-table"
                                TitleText=""
                                UserNameLabelText="DNI o Correo Institucional:"
                                PasswordLabelText="Contraseña de Acceso:"
                                RememberMeText="Mantener mi sesión iniciada en este equipo"
                                LoginButtonText="Ingresar al Sistema"
                                FailureText="Credenciales incorrectas o cuenta inactiva. Verifique su DNI/correo y contraseña."
                                OnAuthenticate="loginIESTPA_Authenticate"
                                Orientation="Vertical"
                                RenderOuterTable="true">
                                <TextBoxStyle CssClass="form-control mb-2" />
                                <LoginButtonStyle CssClass="btn btn-primary w-100 fw-bold py-2 mt-2" />
                                <LabelStyle CssClass="form-label fw-semibold text-secondary small mb-1" />
                                <CheckBoxStyle CssClass="form-check-input me-2" />
                                <FailureTextStyle CssClass="alert alert-danger d-block small py-2 px-3 my-2" />
                            </asp:Login>

                            <div class="form-check mt-2">
                                <asp:CheckBox ID="chkNotificarCorreo" runat="server" CssClass="form-check-input" />
                                <label class="form-check-label small text-muted" for="<%= chkNotificarCorreo.ClientID %>">
                                    Enviar alerta de seguridad por correo SMTP al iniciar sesión (Sesión 10)
                                </label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
