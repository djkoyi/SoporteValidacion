<%@ Page Language="vb" AutoEventWireup="false" CodeBehind="confirmacionUser.aspx.vb" Inherits="Validacion.confirmacionUser" %>

<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1, shrink-to-fit=no">
    <meta name="description" content="">
    <meta name="author" content="">
    <link rel="icon" href="../../../../favicon.ico">

    <title>¡Bienvenido!</title>

    <!-- Bootstrap core CSS -->
    <link href="css/bootstrap.min.css" rel="stylesheet" />
    <link href="font-awesome-4.3.0/css/font-awesome.min.css" rel="stylesheet" />

    <link href="bootstrap/min/bootstrap.min.css" rel="stylesheet" />

    <!-- Custom styles for this template -->
    <link href="bootstrap/css/4.0/floating-labels.css" rel="stylesheet">
    <style type="text/css">
        .auto-style1 {
            margin-bottom: 1.5rem;
            width: 193px;
            height: 193px;
        }

        .auto-style2 {
            width: 100%;
            float: left;
        }
    </style>
</head>
<body>
    <div class="container" />
    <div class="row" />
    <div class="auto-style3" />
    <form id="form1" runat="server" class="form-signin">
        <div class="text-center mb-4">
            &nbsp;<h1 runat="server" class="h3 mb-3 font-weight-normal text-uppercase text-center text-info" id="Condicion"><strong></strong></h1>
        </div>
        <div class="text-center mb-4">
            <img class="auto-style1" src="imagenes/PDR-Soporte-300x297.png" alt="" />
            &nbsp;<h1 class="h3 mb-3 font-weight-normal text-uppercase text-center text-info"><strong>Servidor Soporte Técnico Veraguas</strong></h1>
        </div>
        <div id="AlertaDIV" runat="server">
            <div class="alert alert-warning">
                <a href="#" class="close" data-dismiss="alert">&times;</a>
                <strong>Alerta!</strong>
                <af id="sjServert" runat="server"></af>
            </div>
        </div>
        <div id="AlertaCorrectoDIV" runat="server">
            <div class="alert alert-success">
                <a href="#" class="close" data-dismiss="alert">&times;</a>
                <strong>Mensaje!</strong>
                <af id="AlertaAFcorrecto" runat="server"></af>
            </div>
        </div>
        <div id="AlertaErrorDIV" runat="server">
            <div class="alert alert-danger">
                <a href="#" class="close" data-dismiss="alert">&times;</a>
                <strong>Error!</strong>
                <af id="AlertaAFError" runat="server"></af>
            </div>
        </div>
        <p runat="server" id="etiquietaG">Datos Generales:</p>
        <div class="form-group">
            <div>
                <table runat="server" class="auto-style2" id="VerificacionUsuario">
                    <tr>
                        <td>
                            <asp:TextBox ID="UserName" runat="server" required="" placeholder="Usuario" CssClass="form-control"></asp:TextBox>
                        </td>
                        <td>
                            <asp:Button ID="Button1" runat="server" AutoPostBack="True" Text="Verificar" class="btn btn-info btn-block" />
                        </td>
                    </tr>
                </table>
                <p style="color: Red">
                    &nbsp;
                </p>
            </div>
        </div>
        <asp:Panel ID="Panel1" runat="server">

            <div class="form-group">
                <asp:TextBox ID="Contraseña" runat="server" placeholder="Contraseña" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:TextBox ID="RepetirContraseña" runat="server" placeholder="Repetir Contraseña" required="" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="form-group">
                <asp:TextBox ID="Privilegios" runat="server" placeholder="Privilegios" CssClass="form-control" Enabled="False">Usuario</asp:TextBox>
            </div>
            <asp:CheckBox ID="CheckBox1" required="" runat="server" Text="He activado mi validación de Usuario" />
            <p></p>
            <asp:Button ID="LoginButton" runat="server" Text="Validar Usuario" AutoPostBack="True" CssClass="btn btn-lg btn-primary btn-block" />
        </asp:Panel>
        <asp:Panel ID="Panel2" runat="server">
            &nbsp;<h1 runat="server" class="h3 mb-3 font-weight-normal text-uppercase text-center text-info" id="BienvenidaMensaje"><strong></strong></h1>
            <asp:Button ID="Redireccion" runat="server" Text="Iniciar Sesión" CssClass="btn btn-lg btn-primary btn-block" />
        </asp:Panel>
        <h1 runat="server" class="h3 mb-3 font-weight-normal text-uppercase text-center text-info" id="H1ERROR"><strong></strong></h1>
    </form>
</body>
</html>
