Imports System.Data.OleDb


Public Class Formulario_006
    Dim reser_Producto As String
    Public Sub New(ByVal v_Producto As String)
        InitializeComponent()
        reser_Producto = v_Producto
    End Sub

    Private Sub Formulario_006_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
        inicializar_formulario()
    End Sub

    Private Sub inicializar_formulario()
        TextBox1.Text = reser_Producto
        Call inicializar_grilla()
    End Sub
    Private Sub inicializar_grilla()
        Try
            With ListView1
                .Items.Clear()
                .Columns.Clear()
                .Refresh()
                .View = View.Details
                .GridLines = False
                .FullRowSelect = True
                ' añadir los nombres de columnas 
                .Columns.Add("Codigo", 80, HorizontalAlignment.Left)
                .Columns.Add("Codigo", 120, HorizontalAlignment.Left)
                .Columns.Add("Detalle", 380, HorizontalAlignment.Left)
                .Columns.Add("Rubro", 200, HorizontalAlignment.Left)
                .Columns.Add("SubRubro", 200, HorizontalAlignment.Left)
                .Columns.Add("Alicuota", 120, HorizontalAlignment.Right)
                .Columns.Add("Precio", 120, HorizontalAlignment.Right)
                .Refresh()
            End With

            If TextBox1.Text.Trim = "" Then
                Exit Sub
            End If

            Dim x As String = TextBox1.Text.Trim

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select * from Consulta_Productos WHERE Detalle like '%" & x & "%'Order by Detalle "

            Dim cmdRecordSet As New OleDbCommand(InsSql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    Dim Grilla As New ListViewItem(drRecordSet("Id").ToString)
                    Grilla.SubItems.Add(drRecordSet("CodBarr").ToString)
                    Grilla.SubItems.Add(drRecordSet("Detalle").ToString)
                    Grilla.SubItems.Add(drRecordSet("DetalleRubro").ToString)
                    Grilla.SubItems.Add(drRecordSet("DetalleSubRubro").ToString)
                    Grilla.SubItems.Add(FormatNumber(drRecordSet("Alicuota").ToString, 2))
                    Grilla.SubItems.Add(FormatNumber(drRecordSet("Precio").ToString, 2))
                    ListView1.Items.Add(Grilla)
                Loop
            End If
            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try


    End Sub
    Private Sub ListView1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ListView1.MouseDoubleClick
        Call Accion_Seleccionar()
    End Sub
    Private Sub Accion_Seleccionar()
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then
            rsv_Seleccion_String = ListView1.SelectedItems.Item(0).SubItems(1).Text
            Me.Close()
        Else
            MessageBox.Show("Debe seleccionar un Código para esta acción !!!  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
    End Sub
    Private Sub Formulario_000_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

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
            Call Accion_Seleccionar()
        End If
    End Sub
End Class