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
Imports System.Drawing.Printing


Public Class Formulario_030
    Private m_SortingColumn As ColumnHeader
    Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
    Dim ConSql As New OleDbConnection(Conexion)

    Dim reser_TipoRemito As Byte = 0
    Dim reser_remito As Long = 0
    Public Sub New(ByVal v_TipoRemito As Byte, ByVal v_Remito As Long)
        InitializeComponent()
        reser_TipoRemito = v_TipoRemito
        reser_remito = v_Remito
    End Sub
    Private Sub Formulario_030_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If reser_TipoRemito = 1 Then
            Me.Text = "Remitos de Entrada"
        End If
        If reser_TipoRemito = 2 Then
            Me.Text = "Remitos de Salida"
        End If

        Inicializo_Grid()

        If reser_remito <> 0 Then
            TextBox1.Text = reser_remito
            Cargar_Grid()
        Else
            TextBox1.Text = Ultimo_Numero_Remito()
            DateTimePicker1.Value = Now.Date.ToShortDateString
        End If

        TextBox2.Select()

    End Sub
    Private Sub Inicializo_Grid()
        With ListView1
            .Items.Clear()
            .Columns.Clear()
            .Refresh()
            .View = View.Details
            .GridLines = True
            .FullRowSelect = True
            ' añadir los nombres de columnas 
            .Columns.Add("Codigo", 120, HorizontalAlignment.Left)
            .Columns.Add("Detalle", 200, HorizontalAlignment.Left)
            .Columns.Add("Cantidad", 120, HorizontalAlignment.Right)
            .Refresh()
        End With
    End Sub
    Private Sub Cargar_Grid()
        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = ""
            Dim p As Boolean = True
            If reser_TipoRemito = 1 Then
                Sql = Sql & " Select * From Express_RemitoEntrada  WHERE (Estado = 0) And (Remito = " & reser_remito & ") "
                Sql = Sql & " ORDER BY Orden"
            Else
                Sql = Sql & " Select * From Express_RemitoSalida  WHERE (Estado = 0) And (Remito = " & reser_remito & ") "
                Sql = Sql & " ORDER BY Orden"
            End If

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read

                    If p = True Then
                        DateTimePicker1.Value = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                        p = False
                    End If

                    Dim Grilla As New ListViewItem(drRecordSet("Codigo").ToString)
                    Grilla.SubItems.Add(drRecordSet("Detalle").ToString)
                    Grilla.SubItems.Add(drRecordSet("Cantidad").ToString)
                    ListView1.Items.Add(Grilla)
                Loop
            End If
            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
            ConSql.Close()

        End Try
    End Sub


    Private Function Ultimo_Numero_Remito() As Long
        Dim r As Long = 0
        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If
            Dim Sql As String = ""
            If reser_TipoRemito = 1 Then
                Sql = "Select TOP 1 * From Express_RemitoEntrada "
                Sql = Sql & " ORDER BY Remito DESC"
            End If
            If reser_TipoRemito = 2 Then
                Sql = "Select TOP 1 * From Express_RemitoSalida "
                Sql = Sql & " ORDER BY Remito DESC"
            End If

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    r = Val(drRecordSet("Remito").ToString)
                End If
            End If

            r = r + 1

            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            Ultimo_Numero_Remito = r
        End Try
    End Function


    Private Sub Boton_Cancelar_Linea()
        TextBox2.Text = ""
        TextBox10.Text = ""
        TextBox5.Text = ""

        TextBox2.Select()

    End Sub
    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox5.KeyPress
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
    Private Sub TextBox10_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox10.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub validacion_producto()
        Try
            Dim p As String = TextBox2.Text.Trim.ToUpper

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select * from Express_Productos Where CodBarr='" & p & "' And Estado=0  "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox10.Text = drBuscar("Detalle").ToString
                End If
            End If

            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Private Sub TextBox2_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox2.Validated
        If TextBox2.Text.Trim = "" Then
            Exit Sub
        End If
        validacion_producto()

        If TextBox10.Text = "" Then
            rsv_Seleccion_String = ""
            Dim Formulario_open1 As New Formulario_009(0)
            Formulario_open1.ShowDialog()

            TextBox2.Select()

            Exit Sub
        End If

        TextBox5.Select()

    End Sub


    Private Sub Boton_NuevoItem()
        If TextBox2.Text.Trim = "" Then
            MessageBox.Show("No se ha especifico Producto  !!!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If TextBox10.Text.Trim = "" Then
            MessageBox.Show("No se ha especifico Producto  !!!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If TextBox5.Text.Trim = "" Then
            MessageBox.Show("No se ha especifico Cantidad  !!!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If Val(TextBox5.Text.Trim) = 0 Then
            MessageBox.Show("No se ha especifico Cantidad  !!!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        Dim Grilla As New ListViewItem(TextBox2.Text.Trim)
        Grilla.SubItems.Add(TextBox10.Text.Trim)
        Grilla.SubItems.Add(TextBox5.Text.Trim)
        ListView1.Items.Add(Grilla)

        Boton_Cancelar_Linea()

        TextBox2.Select()
    End Sub

    Private Sub ListView1_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ListView1.DoubleClick
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count > 0 Then
            ListView1.SelectedItems.Item(0).Remove()
        End If

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Boton_NuevoItem()
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Boton_Alta()
    End Sub
    Private Sub Boton_Alta()
        Dim ok As Byte = 0
        ok = MessageBox.Show("Confirma la registración del siguiente Remito !!!! ", rsv_NombreModulo, MessageBoxButtons.YesNo, MessageBoxIcon.Information)

        If ok <> 6 Then
            Exit Sub
        End If

        If reser_remito <> 0 Then
            Call Eliminar_Remito(reser_TipoRemito, reser_remito)
        End If

        Dim j1 As Integer
        Dim j2 As String
        Dim j3 As String

        j1 = m2_nro_usuario

        Dim fechaHoy As String
        fechaHoy = Today.ToString
        j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
        j3 = TimeOfDay.ToString("hh:mm:ss")


        Dim x1 As Long = Val(TextBox1.Text.Trim)
        Dim x2 As String = DateTimePicker1.Value.ToShortDateString
        Dim x3 As String = ""
        Dim x4 As String = ""
        Dim x5 As Long = 0
        Dim x6 As Integer = 1

        Dim Sql As String = ""

        Dim i As Integer = 0
        For i = 0 To ListView1.Items.Count - 1
            x3 = ListView1.Items(i).Text
            x4 = ListView1.Items(i).SubItems(1).Text.Trim
            x5 = Val(ListView1.Items(i).SubItems(2).Text.Trim)

            If reser_TipoRemito = 1 Then
                Sql = "Insert Into Express_RemitoEntrada (Remito,Fecha,Codigo,Detalle,Cantidad,Orden,"
                Sql = Sql & "Estado,FechaAlta,UsuarioAlta,HoraAlta) "
                Sql = Sql & " VALUES ('" & x1 & "','" & x2 & "','" & x3 & "','" & x4 & "'," & x5 & "," & x6 & ",0,'" & j2 & "'," & j1 & ",'" & j3 & "')"
            End If
            If reser_TipoRemito = 2 Then
                Sql = "Insert Into Express_RemitoSalida (Remito,Fecha,Codigo,Detalle,Cantidad,Orden,"
                Sql = Sql & "Estado,FechaAlta,UsuarioAlta,HoraAlta) "
                Sql = Sql & " VALUES ('" & x1 & "','" & x2 & "','" & x3 & "','" & x4 & "'," & x5 & "," & x6 & ",0,'" & j2 & "'," & j1 & ",'" & j3 & "')"
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

            x6 = x6 + 1
        Next

        Me.Close()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Boton_Salir
    End Sub
    Private Sub Boton_Salir()
        Me.Close()
    End Sub
    Private Sub Formulario_030_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F4 Then
            Boton_NuevoItem()
        End If
        If e.KeyCode = Keys.F5 Then
            Boton_Cancelar_Linea()
        End If
        If e.KeyCode = Keys.F10 Then
            Boton_Alta()
        End If

        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call Boton_Salir()
        End If
    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Boton_Cancelar_Linea()
    End Sub
End Class