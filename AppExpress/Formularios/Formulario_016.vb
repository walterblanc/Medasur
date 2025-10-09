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

Public Class Formulario_016
    Dim reser_Retorno As Byte = 0
    Public Sub New(ByVal v_Retorno As Byte)
        InitializeComponent()
        reser_Retorno = v_Retorno
    End Sub
    Private Sub Formulario_016_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
        inicializar_formulario()
    End Sub

    Private Sub inicializar_formulario()
        Call inicializar_grilla()
    End Sub
    Private Sub inicializar_grilla()
        Try
            With ListView1
                .Items.Clear()
                .Columns.Clear()
                .Refresh()
                .View = View.Details
                .GridLines = True
                .FullRowSelect = True
                ' añadir los nombres de columnas 
                .Columns.Add("Numero", 80, HorizontalAlignment.Left)
                .Columns.Add("Nombre", 220, HorizontalAlignment.Left)
                .Columns.Add("NombreFantasia", 220, HorizontalAlignment.Left)
                .Columns.Add("Domicilio", 120, HorizontalAlignment.Left)
                .Columns.Add("Ciudad", 150, HorizontalAlignment.Left)
                .Columns.Add("Telefono", 120, HorizontalAlignment.Left)
                .Columns.Add("Responsable", 160, HorizontalAlignment.Left)
                .Columns.Add("Cuit", 140, HorizontalAlignment.Left)
                .Refresh()
            End With


            Dim dt As New DataTable

            'If x = 1 Then
            '    Dim xPar1 As String = "%" & TextBox1.Text.Trim & "%"
            '    Call Sp_Consulta_clientes(dt, xPar1, "1")
            'End If
            'If x = 2 Then
            '    Call Sp_Consulta_clientes(dt, " ", "2")
            'End If
            'If x = 3 Then
            '    Call Sp_Consulta_clientes(dt, " ", "3")
            'End If

            If TextBox1.Text.Trim <> "" Then
                Dim xPar1 As String = "%" & TextBox1.Text.Trim & "%"
                Call Sp_Consulta_clientes(dt, xPar1, "1")
            Else
                Call Sp_Consulta_clientes(dt, " ", "2")
            End If


            Dim lvItem As ListViewItem
            For y = 0 To dt.Rows.Count - 1
                lvItem = ListView1.Items.Add(dt.Rows(y)(0))
                'FILA DESCRIPCIÓN
                lvItem.SubItems.Add(dt.Rows(y)(1))
                lvItem.SubItems.Add(dt.Rows(y)(2))
                lvItem.SubItems.Add(dt.Rows(y)(3))
                lvItem.SubItems.Add(dt.Rows(y)(4))
                lvItem.SubItems.Add(dt.Rows(y)(5))
                lvItem.SubItems.Add(dt.Rows(y)(6))
                lvItem.SubItems.Add(dt.Rows(y)(7))
            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try

    End Sub
    Private Sub ListView1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ListView1.MouseDoubleClick

        If reser_Retorno = 1 Then
            If ListView1.Items.Count < 1 Then
                MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
            If ListView1.SelectedItems.Count <> 1 Then
                Exit Sub
            End If

            rsv_Seleccion_String = Val(ListView1.SelectedItems.Item(0).Text)
            Me.Close()

        Else
            Call Boton_Modificar()
        End If


    End Sub

    Private Sub Boton_Modificar()
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then
            Dim x As Long = Val(ListView1.SelectedItems.Item(0).Text)
            Dim Formulario_open1 As New Formulario_014(x)
            Formulario_open1.ShowDialog()
            inicializar_grilla()
        Else
            MessageBox.Show("Debe seleccionar un Código para esta acción !!!  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
    End Sub
    Private Sub Formulario_000_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F1 Then
            Call Boton_Alta()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_Eliminar()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_Modificar()
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_Resumen()
        End If
        If e.KeyCode = Keys.F11 Then
            Call boton_limpiar()
        End If

        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_Salir()
        End If
    End Sub

    Private Sub boton_Salir()
        Me.Close()
    End Sub
    Private Sub boton_limpiar()
        TextBox1.Text = ""
        TextBox1.Select()
    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call boton_limpiar()
    End Sub

    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        Call inicializar_grilla()
    End Sub

    Private Sub ListView1_KeyDown(sender As Object, e As KeyEventArgs) Handles ListView1.KeyDown
        If e.KeyCode = Keys.Enter Then
            If reser_Retorno = 0 Then
                Call Boton_Modificar()
            End If
            If reser_Retorno = 1 Then
                If ListView1.Items.Count < 1 Then
                    MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    Exit Sub
                End If
                If ListView1.SelectedItems.Count <> 1 Then
                    Exit Sub
                End If

                rsv_Seleccion_String = Val(ListView1.SelectedItems.Item(0).Text)
                Me.Close()

            End If
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Boton_Alta()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_Eliminar()
    End Sub
    Private Sub Boton_Alta()

        rsv_Seleccion_String = ""

        Dim Formulario_open1 As New Formulario_014(0)
        Formulario_open1.ShowDialog()

        If rsv_Seleccion_String <> "" Then
            TextBox1.Text = rsv_Seleccion_String
            Call inicializar_grilla()
        End If

    End Sub

    Private Sub Boton_Eliminar()

        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count <> 1 Then
            MessageBox.Show("Debe seleccionar un Código para esta acción !!!  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Dim x As Long = Val(ListView1.SelectedItems.Item(0).Text)

        Dim xTit1 As String = "Confirmación de Eliminación del Cliente."
        Dim xMsg1 As String = "Confirme con Seguridad la baja del Cliente !!!"
        Dim FormularioX_open As New Formulario_019(xTit1, xMsg1)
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

        InsSql = "UPDATE Express_Clientes SET Estado=9,"
        InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Numero=" & x & " "

        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Eliminar el Cliente !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        inicializar_grilla()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_Modificar()
    End Sub
    Private Sub Sp_Consulta_clientes(ByRef dt As DataTable, ByVal xParam1 As String, ByVal xParam2 As String)

        Try
            Using conn As New SqlConnection("data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'UsuarioDb'; password = '12345678'")

                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If

                Dim da As New SqlDataAdapter("sp_express_clientes_vista", conn)
                da.SelectCommand.CommandType = CommandType.StoredProcedure
                da.SelectCommand.Parameters.Add("@Param1", SqlDbType.NVarChar)
                da.SelectCommand.Parameters("@Param1").Value = xParam1
                da.SelectCommand.Parameters.Add("@Param2", SqlDbType.Char)
                da.SelectCommand.Parameters("@Param2").Value = xParam2
                da.Fill(dt)

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call Boton_Resumen
    End Sub
    Private Sub Boton_Resumen()
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then
            Dim x As Long = Val(ListView1.SelectedItems.Item(0).Text)
            Dim Formulario_open1 As New Formulario_020(x)
            Formulario_open1.ShowDialog()
            inicializar_grilla()
        Else
            MessageBox.Show("Debe seleccionar un Código para esta acción !!!  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
    End Sub

    Private Sub ListView1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged

    End Sub
End Class