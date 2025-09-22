Imports System.Data.OleDb

Public Class Formulario_010
    Dim p_inicio As Boolean = True
    Dim reser_Tipo As Byte = 0
    Dim reser_TipoConsul As Byte = 0

    Public Sub New(ByVal v_Id As Byte, ByVal v_TipoConsul As Byte)
        InitializeComponent()
        reser_Tipo = v_Id
        reser_TipoConsul = v_TipoConsul
    End Sub
    Private Sub Formulario_010_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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

            If TextBox1.Text.Trim = "" And p_inicio = False Then
                Exit Sub
            End If

            Dim x As String = TextBox1.Text.Trim

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            'Dim InsSql As String = "Select * from Express_Rubros WHERE Estado=0 Order by Detalle "

            'If reser_Tipo = 2 Then
            '    InsSql = "Select * from Express_SubRubros WHERE Estado=0 Order by Detalle "
            'End If

            'Dim InsSql As String = "Select * from Consulta_Productos WHERE Detalle like '%" & x & "%' Order by Detalle "

            'If p_inicio = True Then
            '    p_inicio = False
            '    InsSql = "Select top 200 * from Consulta_Productos Order by id desc "
            'End If

            Dim InsSql As String = ""

            If reser_Tipo = 1 Then
                InsSql = "Select * from Express_Rubros WHERE Estado=0 And Detalle like '%" & x & "%' Order by Detalle"
                If p_inicio = True Then
                    p_inicio = False
                    InsSql = "Select * from Express_Rubros WHERE Estado=0 Order by Detalle"
                End If
            End If

            If reser_Tipo = 2 Then
                InsSql = "Select * from Express_SubRubros WHERE Estado=0 And Detalle like '%" & x & "%' Order by Detalle"
                If p_inicio = True Then
                    p_inicio = False
                    InsSql = "Select * from Express_SubRubros WHERE Estado=0 Order by Detalle"
                End If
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
            If reser_TipoConsul = 0 Then
                Dim x As Long = Val(ListView1.SelectedItems.Item(0).Text)
                Dim Formulario_open1 As New Formulario_011(x, reser_Tipo)
                Formulario_open1.ShowDialog()
                inicializar_grilla()
            Else
                rsv_Tmp_Var = Val(ListView1.SelectedItems.Item(0).Text)
                Exit Sub
            End If
        Else
            MessageBox.Show("Debe seleccionar un Código para esta acción !!!  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
    End Sub
    Private Sub Formulario_000_KeyDown(sender As Object, e As KeyEventArgs) Handles MyBase.KeyDown

        If e.KeyCode = Keys.F1 Then
            Call Boton_Alta()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_Eliminar()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_Modificar()
        End If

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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Boton_Alta()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_Eliminar()
    End Sub
    Private Sub Boton_Alta()
        Dim Formulario_open1 As New Formulario_011(0, reser_Tipo)
        Formulario_open1.ShowDialog()
        Call inicializar_grilla()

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

        Dim xTit1 As String = "Confirmación de Eliminación del Item."
        Dim xMsg1 As String = "Confirme con Seguridad la baja del registro !!!"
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
            InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Id=" & x & " "
        Else
            InsSql = "UPDATE Express_SubRubros SET Estado=9,"
            InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Id=" & x & " "
        End If

        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Eliminar Registro !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        inicializar_grilla()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_Modificar()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call boton_limpiar()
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
    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        If TextBox1.Text.Trim = "" Then
            Exit Sub
        End If
        Call inicializar_grilla()
    End Sub
End Class