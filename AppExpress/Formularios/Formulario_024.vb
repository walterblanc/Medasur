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
Public Class Formulario_024
    Private Sub Formulario_024_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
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
        Dim Sql As String = ""
        Dim Aux As Double = 0
        Dim f1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate)
        Dim f2 As String = FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate)

        Sql = "Select * from Express_Movimientos Where (Estado = 0) AND (Orden=1) AND (Fecha>='" & f1 & "') AND (Fecha<='" & f2 & "') "
        Sql = Sql & "ORDER BY Fecha,id"


        With ListView1
            .Items.Clear()
            .Columns.Clear()
            .Refresh()
            .View = View.Details
            .GridLines = True
            .FullRowSelect = True
            ' añadir los nombres de columnas 
            .Columns.Add("Fecha", 70, HorizontalAlignment.Left)
            .Columns.Add("Letra", 40, HorizontalAlignment.Left)
            .Columns.Add("Nro.", 120, HorizontalAlignment.Left)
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
            Aux = Aux + Convert.ToDouble(drRecordSet("Total").ToString)
            Do While drRecordSet.Read
                Dim Grilla As New ListViewItem(FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate))
                Grilla.SubItems.Add(drRecordSet("LetraComprobante").ToString)
                Grilla.SubItems.Add(drRecordSet("NumeroComprobante").ToString)
                Grilla.SubItems.Add(drRecordSet("Cliente").ToString)
                Grilla.SubItems.Add(drRecordSet("Nombre").ToString)
                Grilla.SubItems.Add(FormatNumber(Convert.ToDouble(drRecordSet("ImporteTotal").ToString), 2))
                ListView1.Items.Add(Grilla)
            Loop
        End If

        drRecordSet.Close()

        TextBox1.Text = FormatNumber(Aux, 2)

    End Sub


    Private Sub Formulario_024_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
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



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        boton_salir()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call cargar_datagrid()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count < 1 Then
            Exit Sub
        End If

        Call Impresion_Ticket(891, "V", ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim, 1, 2, rsv_Impresora_Termica)

    End Sub

End Class