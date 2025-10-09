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


Public Class Formulario_029
    Private m_SortingColumn As ColumnHeader
    Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
    Dim ConSql As New OleDbConnection(Conexion)

    Dim reser_TipoRemito As Byte = 0
    Public Sub New(ByVal v_TipoRemito As Byte)
        InitializeComponent()
        reser_TipoRemito = v_TipoRemito
    End Sub


    Private Sub Form_037_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load

        If reser_TipoRemito = 1 Then
            Me.Text = "Remitos de Entrada"
        End If
        If reser_TipoRemito = 2 Then
            Me.Text = "Remitos de Salida"
        End If

        DateTimePicker1.Value = FormatDateTime(Now.Date, DateFormat.ShortDate)
        DateTimePicker2.Value = FormatDateTime(Now.Date, DateFormat.ShortDate)
        cargarGrid()
    End Sub
    
    Private Sub cargarGrid()
        Try
            Dim xFecha1 As Date = DateTimePicker1.Text
            Dim xFecha2 As Date = DateTimePicker2.Text

            Dim xFecha As String = ""
            xFecha = FormatDateTime(DateTimePicker1.Text, DateFormat.ShortDate) '10/01/2009
            xFecha = String.Format("{0:yyyyMMdd}", Convert.ToDateTime(xFecha))

            Dim xFechaDesde As String = ""
            Dim xFechaHasta As String = ""

            xFechaDesde = xFecha

            xFecha = FormatDateTime(DateTimePicker2.Text, DateFormat.ShortDate) '10/01/2009
            xFecha = String.Format("{0:yyyyMMdd}", Convert.ToDateTime(xFecha))

            xFechaHasta = xFecha

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = ""

            If reser_TipoRemito = 1 Then
                Sql = Sql & "Select * From Express_RemitoEntrada  WHERE (Fecha >= '" & xFechaDesde & "') And (Fecha <= '" & xFechaHasta & "') And (Estado = 0) And (Orden = 1) "
                Sql = Sql & " ORDER BY Fecha"
            End If
            If reser_TipoRemito = 2 Then
                Sql = Sql & "Select * From Express_RemitoSalida  WHERE (Fecha >= '" & xFechaDesde & "') And (Fecha <= '" & xFechaHasta & "') And (Estado = 0) And (Orden = 1) "
                Sql = Sql & " ORDER BY Fecha"
            End If

            With ListView1
                .Items.Clear()
                .Columns.Clear()
                .Refresh()
                .View = View.Details
                .GridLines = True
                .FullRowSelect = True
                ' añadir los nombres de columnas 
                .Columns.Add("Remito", 120, HorizontalAlignment.Left)
                .Columns.Add("Fecha", 120, HorizontalAlignment.Left)
                .Columns.Add("Estado", 120, HorizontalAlignment.Left)
                .Refresh()
            End With

            Dim colour As Boolean
            colour = True


            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    Dim Grilla As New ListViewItem(drRecordSet("Remito").ToString)
                    Grilla.SubItems.Add(FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate))

                    If Val(drRecordSet("Cerrado").ToString) = 1 Then
                        Grilla.SubItems.Add("CERRADO")
                    Else
                        Grilla.SubItems.Add("")
                    End If

                    If colour = True Then
                        Grilla.BackColor = Color.AliceBlue
                        '                        ListView1.Items(0).BackColor = Color.AliceBlue
                        colour = False
                    Else
                        '                       ListView1.Items(100).BackColor = Color.White
                        Grilla.BackColor = Color.White
                        colour = True
                    End If
                    ListView1.Items.Add(Grilla)
                Loop
            End If
            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
            ConSql.Close()

        End Try


    End Sub


    Private Sub ListView1_ColumnClick(ByVal sender As System.Object, ByVal e As System.Windows.Forms.ColumnClickEventArgs) Handles ListView1.ColumnClick
        ' Get the new sorting column.
        Dim new_sorting_column As ColumnHeader =
            ListView1.Columns(e.Column)

        ' Figure out the new sorting order.
        Dim sort_order As System.Windows.Forms.SortOrder
        If m_SortingColumn Is Nothing Then
            ' New column. Sort ascending.
            sort_order = SortOrder.Ascending
        Else
            ' See if this is the same column.
            If new_sorting_column.Equals(m_SortingColumn) Then
                ' Same column. Switch the sort order.
                If m_SortingColumn.Text.StartsWith("> ") Then
                    sort_order = SortOrder.Descending
                Else
                    sort_order = SortOrder.Ascending
                End If
            Else
                ' New column. Sort ascending.
                sort_order = SortOrder.Ascending
            End If

            ' Remove the old sort indicator.
            m_SortingColumn.Text = m_SortingColumn.Text.Substring(2)
        End If

        ' Display the new sort order.
        m_SortingColumn = new_sorting_column
        If sort_order = SortOrder.Ascending Then
            m_SortingColumn.Text = "> " & m_SortingColumn.Text
        Else
            m_SortingColumn.Text = "< " & m_SortingColumn.Text
        End If

        ' Create a comparer.
        ListView1.ListViewItemSorter = New ListViewComparer(e.Column, sort_order)

        ' Sort.
        ListView1.Sort()
    End Sub



    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Boton_Nuevo()
    End Sub
    Private Sub Boton_Nuevo()
        Dim Formulario_open As New Formulario_030(reser_TipoRemito, 0)
        Formulario_open.ShowDialog()
        cargarGrid()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Boton_Modificar
    End Sub
    Private Sub Boton_Modificar()
        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then

            If ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim <> "" Then
                MessageBox.Show("El Remito se encuentra Cerrado !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim x As Long = Val(ListView1.SelectedItems.Item(0).Text.Trim)
            Dim Formulario_open As New Formulario_030(reser_TipoRemito, x)
            Formulario_open.ShowDialog()
            cargarGrid()
        End If
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Boton_Eliminar
    End Sub
    Private Sub Boton_Eliminar()
        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then

            If ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim <> "" Then
                MessageBox.Show("El Remito se encuentra Cerrado !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim x As Double = Convert.ToInt32(ListView1.SelectedItems.Item(0).Text.Trim)
            Call Eliminar_Remito(reser_TipoRemito, x)
            cargarGrid()
        End If
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Boton_imprimir
    End Sub
    Private Sub Boton_imprimir()
        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then
            Dim x As Long = Val(ListView1.SelectedItems.Item(0).Text.Trim)
            Call Impresion_Remito(x, reser_TipoRemito.ToString)
        End If
    End Sub
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Boton_Actualizar
    End Sub
    Private Sub Boton_Actualizar()
        cargarGrid()
    End Sub
    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Boton_Cerrar()
    End Sub
    Private Sub Boton_Cerrar()
        Dim ok As Byte = 0
        ok = MessageBox.Show("Confirma que desea cerrar este Remito !!!! ", rsv_NombreModulo, MessageBoxButtons.YesNo, MessageBoxIcon.Information)

        If ok <> 6 Then
            Exit Sub
        End If

        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then

            If ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim <> "" Then
                MessageBox.Show("El Remito se encuentra Cerrado !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim x As Double = Convert.ToInt32(ListView1.SelectedItems.Item(0).Text.Trim)
            Call Cerrar_Remito_Entrada(reser_TipoRemito, x)
            cargarGrid()
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Boton_Salir
    End Sub
    Private Sub Boton_Salir()
        Me.Close()
    End Sub
    Private Sub Formulario_029_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.KeyCode = Keys.F4 Then
            Boton_Actualizar()
        End If
        If e.KeyCode = Keys.F5 Then
            Boton_Nuevo()
        End If
        If e.KeyCode = Keys.F6 Then
            Boton_Modificar()
        End If
        If e.KeyCode = Keys.F7 Then
            Boton_Eliminar()
        End If
        If e.KeyCode = Keys.F8 Then
            Boton_Cerrar()
        End If
        If e.KeyCode = Keys.F9 Then
            Boton_imprimir()
        End If

        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call Boton_Salir()
        End If
    End Sub

End Class