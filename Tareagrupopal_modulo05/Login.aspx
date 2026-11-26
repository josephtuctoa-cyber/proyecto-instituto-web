<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Tareagrupopal_modulo05.Login" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Autenticación y Correo SMTP - IESTP Argentina (Sesión 10)</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-dark d-flex align-items-center justify-content-center" style="min-height: 100vh;">
    <form id="formLogin" runat="server" class="w-100" style="max-width: 440px;">
        <div class="card shadow-lg border-0 rounded-4">
            <div class="card-header bg-primary text-white text-center py-3 rounded-top-4">
                <h4 class="mb-0 fw-bold"><i class="fa-solid fa-user-lock me-2"></i>IESTP Argentina</h4>
                <small>Sesión 10: Autenticación Forms y Notificación SMTP</small>
            </div>
            <div class="card-body p-4">
                <asp:Label ID="lblMensajeError" runat="server" CssClass="alert alert-danger d-block small" Visible="false"></asp:Label>

                <div class="mb-3">
                    <label class="form-label fw-bold"><i class="fa-solid fa-id-card me-1 text-primary"></i>DNI o Correo Institucional</label>
                    <asp:TextBox ID="txtCorreo" runat="server" CssClass="form-control" placeholder="Ej. 00000001 o admin@istpargentina.edu.pe"></asp:TextBox>
                </div>

                <div class="mb-3">
                    <label class="form-label fw-bold"><i class="fa-solid fa-lock me-1 text-primary"></i>Contraseña</label>
                    <asp:TextBox ID="txtClave" runat="server" CssClass="form-control" TextMode="Password" placeholder="Contraseña (Ej. 123456)"></asp:TextBox>
                </div>

                <div class="mb-3 form-check">
                    <asp:CheckBox ID="chkRecordarme" runat="server" CssClass="form-check-input" />
                    <label class="form-check-label small text-secondary" for="<%= chkRecordarme.ClientID %>">Recordar sesión en este navegador</label>
                </div>

                <asp:Button ID="btnIngresar" runat="server" Text="Iniciar Sesión y Notificar por Correo" CssClass="btn btn-primary w-100 fw-bold py-2" OnClick="btnIngresar_Click" />

                <div class="d-flex justify-content-between mt-3 pt-3 border-top small">
                    <a href="AccesoSistema.aspx" class="text-decoration-none">
                        <i class="fa-solid fa-arrow-left me-1"></i>Ir a Control &lt;asp:Login&gt;
                    </a>
                    <a href="RecuperarPassword.aspx" class="text-decoration-none text-success fw-semibold">
                        <i class="fa-solid fa-key me-1"></i>¿Olvidó su clave?
                    </a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
