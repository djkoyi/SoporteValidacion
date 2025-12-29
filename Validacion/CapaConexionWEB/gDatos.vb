Imports System.Data.SqlClient
Imports System.Data
Public Class gDatos
    '10.18.60.156,1433
    '.\sqlexpress
    'Server=.\sqlexpress;Initial Catalog=informes;Persist Security Info=True;User ID=SoporteVeraguas;Password=sqlveraguas;Encrypt=False
#Region "Conexion Base de Datos"
    'Server=.\SQLEXPRESS;Initial Catalog=prueba1;Integrated Security=True;User ID=usuarioprueba;Password=123456
    Public Cn As New SqlConnection("Server=PC963446;Initial Catalog=informes;Persist Security Info=True;User ID=SoporteVeraguas;Password=sqlveraguas;Encrypt=False")
#End Region
#Region "Poner Parametros"
    Shared mColComandos As New System.Collections.Hashtable()
    Protected Function Comando(ByVal ProcedimientoAlmacenado As String) As System.Data.IDbCommand
        Dim mComando As System.Data.SqlClient.SqlCommand
        If mColComandos.Contains(ProcedimientoAlmacenado) Then
            mComando = CType(mColComandos.Item(ProcedimientoAlmacenado),
            System.Data.SqlClient.SqlCommand)
        Else
            Cn.Open()
            mComando = New System.Data.SqlClient.SqlCommand(ProcedimientoAlmacenado, Cn)
            Dim mContructor As New System.Data.SqlClient.SqlCommandBuilder()
            mComando.Connection = Cn
            mComando.CommandType = CommandType.StoredProcedure
            SqlCommandBuilder.DeriveParameters(mComando)
            Cn.Close()
            mColComandos.Add(ProcedimientoAlmacenado, mComando)
        End If
        Return mComando
    End Function
    Protected Sub CargarParametros(ByVal Comando As System.Data.IDbCommand, ByVal Args() As Object)
        Dim I As Integer
        With Comando
            For I = 0 To Args.GetUpperBound(0)
                Try
                    CType(.Parameters(I + 1), System.Data.SqlClient.SqlParameter).Value = Args(I)
                Catch Qex As Exception
                    Throw (Qex)
                End Try
            Next
        End With
    End Sub
#End Region
#Region "Devolver Parametros"
    Protected Function CrearDataAdapter(ByVal ProcedimientoAlmacenado As String, ByVal ParamArray Args() As Object) As System.Data.IDataAdapter
        Dim mCom As System.Data.SqlClient.SqlCommand = Comando(ProcedimientoAlmacenado)
        If Not Args Is Nothing Then
            CargarParametros(mCom, Args)
        End If
        Return New System.Data.SqlClient.SqlDataAdapter(mCom)
    End Function
    'En este caso trabajaremos con funciones sobrecargadas con la finalidad de poder llamar a la ‘misma function pero con diferentes parametros. 
    Public Overloads Function TraerDataset(ByVal ProcedimientoAlmacenado As String) As System.Data.DataSet
        Dim mDataset As New System.Data.DataSet()
        CrearDataAdapter(ProcedimientoAlmacenado).Fill(mDataset)
        Return mDataset
    End Function
    'Funcion Sobrecargada 
    Public Overloads Function TraerDataset(ByVal ProcedimientoAlmacenado As String, ByVal ParamArray Argumentos() As System.Object) As System.Data.DataSet
        Dim mDataset As New System.Data.DataSet()
        CrearDataAdapter(ProcedimientoAlmacenado, Argumentos).Fill(mDataset)
        Return mDataset
    End Function
#End Region
#Region "Acciones"
    Public Function Ejecutar(ByVal ProcedimientoAlmacenado As String, ByVal ParamArray Argumentos() As System.Object) As Integer
        Dim mCom As System.Data.SqlClient.SqlCommand = Comando(ProcedimientoAlmacenado)
        Dim Resp As Integer
        Cn.Open()
        mCom.Connection = Cn
        mCom.CommandType = CommandType.StoredProcedure
        CargarParametros(mCom, Argumentos)
        Resp = mCom.ExecuteNonQuery
        Cn.Close()
        Return Resp
    End Function
#End Region


End Class
