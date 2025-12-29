Public Class confirmacionUser
    Inherits System.Web.UI.Page
    Dim ObjConsulta As New CapaNegocioWEB.claseNegocio()
    Dim objQuery As New CapaNegocioWEB.claseNegocio()
    Dim TblDet As DataTable
    Dim Tbl As DataTable

    Public Function ValUsuario()
        TblDet = objQuery.MostraDatos("sp_Consulta_usuario", Me.UserName.Text).Tables(0)
        For Each datarow In TblDet.Rows
            If datarow.item(0) >= 1 Then
                Return True
            End If
        Next
        Return False
    End Function
    Public Function ValRegistro()
        TblDet = objQuery.MostraDatos("sp_Consulta_validacion_usuario", Me.UserName.Text).Tables(0)
        For Each datarow In TblDet.Rows
            If datarow.item(1) >= 1 Then
                Return True
            End If
        Next
        Return False
    End Function

    Protected Sub ALERTAS_DESACTIVADOS()
        AlertaDIV.Visible = False
        AlertaErrorDIV.Visible = False
        AlertaCorrectoDIV.Visible = False
    End Sub

    Protected Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try

            AlertaErrorDIV.Visible = False

            Dim validado As Boolean


            ValUsuario()
            TblDet = objQuery.MostraDatos("sp_Consulta_validacion_usuario", Me.UserName.Text).Tables(0)
            validado = (TblDet.Rows(0).Item("Estado"))

            If validado = True Then
                etiquietaG.Visible = False
                VerificacionUsuario.Visible = False
                Panel1.Visible = False
                Panel2.Visible = False
                H1ERROR.InnerText = "El usuario " + UserName.Text + " Ya fue validado"
            Else
                If ValUsuario() = True Then
                    Condicion.InnerText = "Usuario Existente"
                    Panel1.Visible = True
                    UserName.Enabled = False
                Else
                    Condicion.InnerText = "Usuario  Inexistente"
                    Panel1.Visible = False
                    UserName.Enabled = True
                End If
            End If

        Catch ex As Exception
            AlertaErrorDIV.Visible = True
        End Try

    End Sub

    Protected Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        If Page.IsPostBack Then


            If Contraseña.Text = RepetirContraseña.Text And CheckBox1.Checked = True Then
                objQuery.AgregarDatos("SP_UPDATE_usuario_Para_Validar", UserName.Text,
                                        Funciones.SHA1(RepetirContraseña.Text))
                objQuery.AgregarDatos("SP_UPDATE_VALIDACION_USUARIOS", UserName.Text, CheckBox1.Checked)
                AlertaCorrectoDIV.Visible = True
                AlertaAFcorrecto.InnerText = "¡Actualizado Correctamente!"
                etiquietaG.Visible = False
                VerificacionUsuario.Visible = False
                Panel1.Visible = False
                Panel2.Visible = False
                AlertaDIV.Visible = False
                BienvenidaMensaje.InnerText = "Bienvenida Al Sistema de Soporte Técnico de Veraguas " + UserName.Text
                Panel2.Visible = True
            ElseIf CheckBox1.Checked = False Then
                AlertaDIV.Visible = True
                sjServert.InnerText = "Por favor Aceptar Condiciones"
            Else
                AlertaErrorDIV.Visible = False
                AlertaAFError.InnerText = "La contraseña no es igual"
            End If
        End If
    End Sub

    Protected Sub Redireccion_Click(sender As Object, e As EventArgs) Handles Redireccion.Click
        Response.Redirect("Http://10.9.7.240", True)
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not IsPostBack Then
            Panel1.Visible = False
            ALERTAS_DESACTIVADOS()
            Panel2.Visible = False
        End If
    End Sub
End Class