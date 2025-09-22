Imports System.Data.OleDb

Public Class Formulario_012

    Dim reser_Tipo As Byte = 0
    Public Sub New(ByVal v_Id As Byte)
        InitializeComponent()
        reser_Tipo = v_Id
    End Sub
    Private Sub Formulario_012_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        If reser_Tipo = 1 Then
            Label1.Text = "Rubros"
        Else
            Label1.Text = "SubRubros"
        End If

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
                .GridLines = False
                .FullRowSelect = True
                ' añadir los nombres de columnas 
                .Columns.Add("Codigo", 80, HorizontalAlignment.Left)
                .Columns.Add("Detalle", 380, HorizontalAlignment.Left)
                .Refresh()
            End With


            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select * from Express_Rubros WHERE Estado=0 Order by Detalle "

            If reser_Tipo = 2 Then
                InsSql = "Select * from Express_SubRubros WHERE Estado=0 Order by Detalle "
            End If

            Dim cmdRecordSet As New OleDbCommand(InsSql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    Dim Grilla As New ListViewItem(drRecordSet("Id").ToString)
                    Grilla.SubItems.Add(drRecordSet("Detalle").ToString)
                    ListView1.Items.Add(Grilla)
                Loop
            End If
            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try


    End Sub
    Private Sub ListView1_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles ListView1.MouseDoubleClick
        Call Boton_Modificar()
    End Sub

    Private Sub Boton_Modificar()
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then
            rsv_Seleccion_String = Val(ListView1.SelectedItems.Item(0).Text)
            Me.Close()
        Else
            MessageBox.Show("Debe seleccionar un Código para esta acción !!!  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
    End Sub
    Private Sub Formulario_000_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_Salir()
        End If
    End Sub
    Private Sub boton_Salir()
        Me.Close()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub ListView1_KeyDown(sender As Object, e As KeyEventArgs) Handles ListView1.KeyDown
        If e.KeyCode = Keys.Enter Then
            Call Boton_Modificar()
        End If
    End Sub

End Class