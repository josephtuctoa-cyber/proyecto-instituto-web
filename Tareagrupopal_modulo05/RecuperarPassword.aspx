<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="RecuperarPassword.aspx.cs" Inherits="Tareagrupopal_modulo05.RecuperarPassword" %>

<!DOCTYPE html>
<html lang="es">
<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <title>Recuperación de Contraseña por SMTP - IESTP Argentina (Sesión 10)</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" rel="stylesheet" />
</head>
<body class="bg-light d-flex align-items-center justify-content-center" style="min-height: 100vh;">
    <form id="formRecuperar" runat="server" class="w-100" style="max-width: 480px;">
        <div class="card shadow border-0 rounded-4">
            <div class="card-header bg-success text-white py-3 text-center rounded-top-4">
                <h5 class="mb-0 fw-bold"><i class="fa-solid fa-envelope-circle-check me-2"></i>Recuperar Credenciales (SMTP)</h5>
                <small>Sesión 10: Zona Pública Autorizada mediante &lt;location&gt;</small>
            </div>
            <div class="card-body p-4">
                <p class="text-muted small">
                    Ingrese su <strong>DNI</strong> o <strong>Correo Institucional</strong> registrado en <code>dbo.usuarios</code> para enviar sus credenciales por correo electrónico mediante <code>SmtpClient</code>.
                </p>

                <asp:Label ID="lblResultado" runat="server" Visible="false"></asp:Label>

                <div class="mb-3">
                    <label class="form-label fw-bold">DNI o Correo Institucional</label>
                    <asp:TextBox ID="txtIdentificador" runat="server" CssClass="form-control" placeholder="Ej. 12345678 o admin@istpargentina.edu.pe"></asp:TextBox>
                </div>

                <asp:Button ID="btnEnviarCorreo" runat="server" Text="Enviar Credenciales por Correo" CssClass="btn btn-success w-100 fw-bold" OnClick="btnEnviarCorreo_Click" />

                <div class="text-center mt-3 pt-3 border-top">
                    <a href="AccesoSistema.aspx" class="btn btn-outline-secondary btn-sm">
                        <i class="fa-solid fa-arrow-left me-1"></i>Volver al Inicio de Sesión
                    </a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
