Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.IO.File
Imports System.Data.Common
Imports System
Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Windows.Forms.Binding
Imports System.Data.OleDb.OleDbDataReader
Imports System.Data.OleDb.OleDbDataAdapter
Imports Microsoft.VisualBasic.FileSystem
Imports Microsoft.VisualBasic
Imports System.Drawing

Public Class Formulario_011

    Dim reser_Id As Long = 0
    Dim reser_Tipo As Byte = 0
    Public Sub New(ByVal v_Id As Long, ByVal v_Tipo As Byte)
        InitializeComponent()
        reser_Id = v_Id
        reser_Tipo = v_Tipo
    End Sub

    Private Sub TextBox17_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox17.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub Formulario_011_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        inicializo_campos_pantalla()

        TextBox3.Visible = True
        Label18.Visible = True
        Button3.Visible = True

        If reser_Id = 0 Then
            Button1.Visible = False
        Else
            TextBox3.Text = reser_Id
        End If
        Call lectura()

    End Sub
    Private Sub lectura()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""

            If reser_Tipo = 1 Then
                InsSql = "Select * from Express_Rubros Where Id=" & reser_Id & " "
            Else
                InsSql = "Select * from Express_SubRubros Where Id=" & reser_Id & " "
            End If

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader

            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox3.Text = drBuscar("Id").ToString
                    TextBox17.Text = drBuscar("Detalle").ToString
                End If
            End If
            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub inicializo_campos_pantalla()
        TextBox3.Text = ""
        TextBox17.Text = ""
    End Sub

    Private Sub Actualizar_Registro()

        If TextBox17.Text.Trim = "" Then
            MessageBox.Show("Debe especificar detalle del Código !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim j1 As Integer
        Dim j2 As String
        Dim j3 As String

        j1 = Val(rsv_Usuario)
        Dim fechaHoy As String
        fechaHoy = Today.ToString
        j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
        j3 = TimeOfDay.ToString("hh:mm:ss")

        Dim v_1 As String = TextBox17.Text.Trim

        Dim InsSql As String = ""

        If reser_Tipo = 1 Then
            If reser_Id = 0 Then
                InsSql = "Insert Into Express_Rubros (Detalle,"
                InsSql = InsSql & "UsuarioAlta,HoraAlta,FechaAlta) VALUES "
                InsSql = InsSql & "('" & v_1 & "',"
                InsSql = InsSql & "" & j1 & ",'" & j3 & "','" & j2 & "')"
            Else
                InsSql = "Update Express_Rubros SET  Detalle='" & v_1 & "',"
                InsSql = InsSql & "UsuarioAlta=" & j1 & ",HoraAlta='" & j3 & "',FechaAlta='" & j2 & "' WHERE Id=" & reser_Id & " "
            End If
        End If

        If reser_Tipo = 2 Then
            If reser_Id = 0 Then
                InsSql = "Insert Into Express_SubRubros (Detalle,"
                InsSql = InsSql & "UsuarioAlta,HoraAlta,FechaAlta) VALUES "
                InsSql = InsSql & "('" & v_1 & "',"
                InsSql = InsSql & "" & j1 & ",'" & j3 & "','" & j2 & "')"
            Else
                InsSql = "Update Express_SubRubros SET  Detalle='" & v_1 & "',"
                InsSql = InsSql & "UsuarioAlta=" & j1 & ",HoraAlta='" & j3 & "',FechaAlta='" & j2 & "' WHERE Id=" & reser_Id & " "
            End If
        End If


        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Me.Close()

    End Sub

    Private Sub Eliminar_Registro()

        Dim xTit1 As String = "Confirmación de Eliminación del Registro."
        Dim xMsg1 As String = "Confirme con Seguridad la baja del Registro !!!"
        Dim FormularioX_open As New Formulario_003(xTit1, xMsg1)
        FormularioX_open.ShowDialog()
        If rsv_Io_dialog = 0 Then
            Exit Sub
        End If

        Dim j1 As Integer
        Dim j2 As String
        Dim j3 As String

        j1 = Val(rsv_Usuario)
        Dim fechaHoy As String
        fechaHoy = Today.ToString
        j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
        j3 = TimeOfDay.ToString("hh:mm:ss")

        Dim InsSql As String = ""

        If reser_Tipo = 1 Then
            InsSql = "UPDATE Express_Rubros SET Estado=9,"
            InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Id=" & reser_Id & " "
        End If
        If reser_Tipo = 2 Then
            InsSql = "UPDATE Express_SubRubros SET Estado=9,"
            InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Id=" & reser_Id & " "
        End If

        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Eliminar Parámetro !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Actualizar_Registro()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Eliminar_Registro()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call boton_salir()
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub
    Private Sub Formulario_009_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Actualizar_Registro()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Eliminar_Registro()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub


End Class