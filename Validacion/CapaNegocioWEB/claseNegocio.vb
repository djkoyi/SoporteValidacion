Imports CapaConexionWEB
Public Class claseNegocio
    Dim objData As New gDatos
    Dim conexion As New CapaConexionWEB.gDatos()
    Public Function AgregarDatos(ByVal Procedure As String, ByVal ParamArray Argumentos() As System.Object) As Integer
        AgregarDatos = objData.Ejecutar(Procedure, Argumentos)
    End Function
    Public Function MostraDatos(ByVal Procedure As String, ByVal ParamArray Argumentos() As System.Object) As DataSet
        ' aqui extrae datos para la consulta 
        MostraDatos = objData.TraerDataset(Procedure, Argumentos)
    End Function
End Class
