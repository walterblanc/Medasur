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

Public Class Formulario_027

    Dim reser_Id As Long = 0
    Public Sub New(ByVal v_Id As Long)
        InitializeComponent()
        reser_Id = v_Id
    End Sub

    Private Sub TextBox17_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox17.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub Formulario_027_Load(sender As Object, e As System.EventArgs) Handles Me.Load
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

            Dim InsSql As String = "Select * from Express_Listas Where Id=" & reser_Id & " "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader

            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox3.Text = drBuscar("Id").ToString
                    TextBox17.Text = drBuscar("Detalle").ToString
                    TextBox1.Text = FormatNumber(drBuscar("Valor").ToString, 2)
                End If
            End If
            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub inicializo_campos_pantalla()
        TextBox3.Text = ""
        TextBox1.Text = "0.00"
        TextBox17.Text = ""
    End Sub

    Private Sub Actualizar_Registro()

        If TextBox17.Text.Trim = "" Then
            MessageBox.Show("Debe especificar detalle del Código !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        Dim v_1 As String = TextBox17.Text.Trim
        Dim v_2 As Double = CDbl(TextBox1.Text.Trim)

        Dim InsSql As String = ""

        If reser_Id = 0 Then
            InsSql = "Insert Into Express_Listas (Detalle,Valor) Values "
            InsSql = InsSql & "('" & v_1 & "'," & v_2 & ")"
        Else
            InsSql = "Update Express_Listas SET  Detalle='" & v_1 & "',Valor=" & v_2 & " "
            InsSql = InsSql & "WHERE Id=" & reser_Id & " "
        End If

        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Actualizar Listas !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Me.Close()

    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        TextBox1.Text = Retorna_Numero_Formateado(TextBox1.Text.Trim)
    End Sub
    Private Sub Eliminar_Registro()

        Dim xTit1 As String = "Confirmación de Eliminación del Registro."
        Dim xMsg1 As String = "Confirme con Seguridad la baja del Registro !!!"
        Dim FormularioX_open As New Formulario_019(xTit1, xMsg1)
        FormularioX_open.ShowDialog()
        If rsv_Io_dialog = 0 Then
            Exit Sub
        End If

        Dim InsSql As String = ""

        InsSql = "Delete From Express_Listas WHERE Id=" & reser_Id & " "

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