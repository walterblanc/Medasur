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
Imports System.Threading
Public Class Formulario_025
    Private Sub Formulario_025_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        inicializo_formulario()
        cargar_datagrid()
    End Sub

    Private Sub inicializo_formulario()
        DateTimePicker1.Value = Now.Date.AddDays(-10)
        DateTimePicker2.Value = Now.Date
        TextBox1.Text = "0.00"
    End Sub
    Private Sub cargar_datagrid()
        Dim h As Integer = 0
        Dim Aux As Double = 0
        Dim Sql As String = ""

        Dim f1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate)
        Dim f2 As String = FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate)

        Sql = "Select * from Express_Iva_Ventas Where (Estado = 0) AND (Fecha>='" & f1 & "') AND (Fecha<='" & f2 & "') "
        Sql = Sql & "ORDER BY Fecha,TipoComprobante,LetraComprobante,NumeroComprobante"


        With ListView1
            .Items.Clear()
            .Columns.Clear()
            .Refresh()
            .View = View.Details
            .GridLines = False
            .FullRowSelect = True
            ' añadir los nombres de columnas 
            .Columns.Add("Fecha", 70, HorizontalAlignment.Left)
            .Columns.Add("Tipo", 20, HorizontalAlignment.Left)
            .Columns.Add("Letra", 40, HorizontalAlignment.Left)
            .Columns.Add("Nro.", 120, HorizontalAlignment.Left)
            .Columns.Add("Pto", 40, HorizontalAlignment.Left)
            .Columns.Add("Cliente", 70, HorizontalAlignment.Left)
            .Columns.Add("Nombre", 500, HorizontalAlignment.Left)
            .Columns.Add("Importe", 120, HorizontalAlignment.Right)
            .Refresh()
        End With

        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If

        Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
        Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
        If drRecordSet.HasRows Then 'Tiene filas
            Do While drRecordSet.Read

                Aux = Aux + Convert.ToDouble(drRecordSet("Total").ToString)

                Dim Grilla As New ListViewItem(FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate))
                Grilla.SubItems.Add(drRecordSet("TipoComprobante").ToString)
                Grilla.SubItems.Add(drRecordSet("LetraComprobante").ToString)
                Grilla.SubItems.Add(drRecordSet("NumeroComprobante").ToString)
                Grilla.SubItems.Add(Microsoft.VisualBasic.Left(drRecordSet("NumeroComprobante").ToString, 4))

                If Val(drRecordSet("Cliente").ToString) = 0 Then
                    Grilla.SubItems.Add(" ")
                Else
                    Grilla.SubItems.Add(drRecordSet("Cliente").ToString)
                End If

                Grilla.SubItems.Add(drRecordSet("Nombre").ToString)
                Grilla.SubItems.Add(FormatNumber(Convert.ToDouble(drRecordSet("Total").ToString), 2))
                ListView1.Items.Add(Grilla)
            Loop
        End If

        drRecordSet.Close()

        TextBox1.Text = FormatNumber(Aux, 2)

    End Sub


    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count < 1 Then
            Exit Sub
        End If

        Dim pTo As String = Val(ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim)
        Dim tPo As Integer = 1
        Dim lTr As String = ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim
        Dim nRo As String = ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim
        Dim fEc As String = ListView1.SelectedItems.Item(0).Text.Trim

        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "FA" Then
            tPo = 1
        End If
        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "ND" Then
            tPo = 2
        End If
        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "NC" Then
            tPo = 3
        End If

        If lTr = "A" Then
            Call impresion_comprobante_a(pTo, tPo, lTr, nRo, fEc, 1, 0, "")
        End If
        If lTr = "B" Then
            Call impresion_comprobante_b(pTo, tPo, lTr, nRo, fEc, 1, 0, "")
        End If

    End Sub
    Private Sub Formulario_025_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call cargar_datagrid()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call cargar_datagrid()
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        boton_salir()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count < 1 Then
            Exit Sub
        End If

        Dim pTo As String = Val(ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim)
        Dim tPo As Integer = 1
        Dim lTr As String = ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim
        Dim nRo As String = ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim
        Dim fEc As String = ListView1.SelectedItems.Item(0).Text.Trim

        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "FA" Then
            tPo = 1
        End If
        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "ND" Then
            tPo = 2
        End If
        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "NC" Then
            tPo = 3
        End If

        If lTr = "A" Then
            Call impresion_comprobante_a(pTo, tPo, lTr, nRo, fEc, 1, 2, rsv_Impresora_Termica)
        End If
        If lTr = "B" Then
            Call impresion_comprobante_b(pTo, tPo, lTr, nRo, fEc, 1, 2, rsv_Impresora_Termica)
        End If
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim f1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate)
        Dim f2 As String = FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate)

        Call Reporte_Resumen_Ventas(f1, f2, rsv_Impresora_Termica, 0)

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim f1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate)
        Dim f2 As String = FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate)
        Call Reporte_Resumen_Ventas(f1, f2, rsv_Impresora_Termica, 1)
    End Sub
End Class