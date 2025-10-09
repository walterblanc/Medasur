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

Public Class Formulario_042

    Dim Conexion = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
    Dim ConSql As New OleDbConnection(Conexion)

    Dim v_Opcion As Byte = 0
    Dim v_KeyNode As Long = 0
    Dim v_modif_clave As Boolean = False


    Private Sub Formulario_042_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        GroupBox2.Visible = False
        TextBox1.Text = ""
        cargar_tree_view()

    End Sub

    Private Sub cargar_tree_view()
        TreeView1.BeginUpdate()

        TreeView1.Nodes.Clear()

        Dim nodeX As TreeNode = TreeView1.Nodes.Add("Usuarios", "Usuarios")


        Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If

        Dim Sql As String = "Select * from Express_Usuarios WHERE Estado=0 Order By NombreUsuario "

        Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
        Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
        If drRecordSet.HasRows Then 'Tiene filas
            Do While drRecordSet.Read
                Dim NodeY As TreeNode = AddNode(nodeX, drRecordSet("CodigoUsuario").ToString, drRecordSet("NombreUsuario").ToString)
            Loop
        End If


        TreeView1.EndUpdate()

        TreeView1.ExpandAll()

        drRecordSet.Close()
    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox3.KeyPress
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
    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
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
    Private Function AddNode(ByVal node As TreeNode, ByVal cve As String, ByVal desc As String) As TreeNode
        Return node.Nodes.Add(cve, desc)
    End Function
    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        v_Opcion = 1
        GroupBox1.Enabled = False
        GroupBox2.Visible = True
        CheckBox1.Checked = True
        CheckBox4.Checked = False
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = "060000"
        TextBox4.Text = "240000"
        TextBox5.Text = "60"
        TextBox6.Text = ""
        v_modif_clave = False
        TextBox2.Enabled = True
        Label9.Visible = True
        TextBox6.Visible = True
        TextBox1.Focus()
    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click

        v_modif_clave = False

        TextBox2.Enabled = False
        Label9.Visible = False
        TextBox6.Visible = False

        boton_modificar_usuario()
    End Sub
    Private Sub boton_modificar_usuario()
        Dim node As TreeNode = TreeView1.SelectedNode

        If (Not (node Is Nothing)) Then

            If node.Text.Trim.ToUpper = "USUARIOS" Then
                Exit Sub
            End If

            v_Opcion = 2
            v_KeyNode = Val(node.Name)

            GroupBox1.Enabled = False
            GroupBox2.Visible = True


            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * from Express_Usuarios WHERE (CodigoUsuario=" & v_KeyNode & ") And (Estado=0) Order By CodigoUsuario"

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    TextBox1.Text = drRecordSet("NombreUsuario").ToString
                    TextBox2.Text = ""
                    TextBox6.Text = ""
                    TextBox3.Text = drRecordSet("HoraDesde").ToString
                    TextBox4.Text = drRecordSet("HoraHasta").ToString
                    TextBox5.Text = drRecordSet("DiasDeCambio").ToString

                    If Val(drRecordSet("Activo").ToString) = 1 Then
                        CheckBox1.Checked = True
                    Else
                        CheckBox1.Checked = False
                    End If
                    If Val(drRecordSet("CambioInicial").ToString) = 1 Then
                        CheckBox2.Checked = True
                    Else
                        CheckBox2.Checked = False
                    End If
                    If Val(drRecordSet("Cambio").ToString) = 1 Then
                        CheckBox3.Checked = True
                    Else
                        CheckBox3.Checked = False
                    End If
                    If Val(drRecordSet("JefeSeccion").ToString) = 1 Then
                        CheckBox4.Checked = True
                    Else
                        CheckBox4.Checked = False
                    End If
                End If
            End If

            drRecordSet.Close()

            TextBox1.Focus()

            If v_modif_clave = False Then
                TextBox2.Enabled = False
                TextBox6.Visible = False
            Else
                TextBox2.Enabled = True
                TextBox6.Visible = True
            End If

        End If

    End Sub
    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        cancelar_vista_actualizacion()
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If TextBox1.Text.Trim = "" Then
            Exit Sub
        End If
        If v_Opcion = 1 Then
            nuevo_usuario()
        End If
        If v_Opcion = 2 Then
            modificar_usuario()
        End If


    End Sub
    Private Sub nuevo_usuario()
        If TextBox2.Text.Trim = "" Then
            MessageBox.Show(Me, "Debe especificar clave de ingreso.", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Try
            Dim x1 As String = TextBox1.Text.Trim
            Dim x2 As String = encriptarDesencriptar(TextBox2.Text.Trim, "ad2et41fTbh389rTO", False)
            Dim x3 As Byte = 0
            Dim x4 As Byte = 0
            Dim x5 As Integer = Val(TextBox5.Text.Trim)
            Dim x6 As Long = Val(TextBox3.Text.Trim)
            Dim x7 As Long = Val(TextBox4.Text.Trim)
            Dim x9 As String = " "
            Dim x10 As Byte = 0

            If CheckBox2.Checked = True Then
                x3 = 1
            End If
            If CheckBox3.Checked = True Then
                x4 = 1
            End If
            If CheckBox4.Checked = True Then
                x10 = 1
            End If

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")

            Dim InsSql As String = ""
            InsSql = "Insert into Express_Usuarios (NombreUsuario,PassWord,Activo,Estado,Cambio,CambioInicial,DiasDeCambio,HoraDesde,HoraHasta,JefeSeccion,UsuarioDeAlta,FechaDeAlta,HoraDeAlta,FechaDeModificacion) Values ("
            InsSql = InsSql & "'" & x1 & "','" & x2 & "',1,0," & x4 & "," & x3 & "," & x5 & "," & x6 & "," & x7 & "," & x10 & "," & j1 & ",'" & j2 & "','" & j3 & "','" & j2 & "') "
            InsSql = InsSql & "SELECT SCOPE_IDENTITY()"

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            Dim Numero_Usuario As Integer = cmdActualizar.ExecuteScalar
            cmdActualizar.Dispose()

            cancelar_vista_actualizacion()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Private Sub modificar_usuario()

        If v_modif_clave = True Then
            If TextBox2.Text.Trim <> TextBox6.Text.Trim Then
                MessageBox.Show(Me, "Las claves informadas no son iguales", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
            If TextBox2.Text.Trim = "" Then
                MessageBox.Show(Me, "Debe especificar palabra clave", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If
        End If

        Try
            Dim cod_ID As Long = v_KeyNode

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim x1 As String = TextBox1.Text.Trim
            Dim x2 As String = encriptarDesencriptar(TextBox2.Text.Trim, "ad2et41fTbh389rTO", False)
            Dim x3 As Byte = 0
            Dim x4 As Byte = 0
            Dim x5 As Integer = Val(TextBox5.Text.Trim)
            Dim x6 As Long = Val(TextBox3.Text.Trim)
            Dim x7 As Long = Val(TextBox4.Text.Trim)
            Dim x9 As Byte = 0
            Dim x10 As Byte = 0

            If CheckBox2.Checked = True Then
                x3 = 1
            End If
            If CheckBox3.Checked = True Then
                x4 = 1
            End If
            If CheckBox1.Checked = True Then
                x9 = 1
            End If
            If CheckBox4.Checked = True Then
                x10 = 1
            End If

            Dim InsSql As String = ""
            If v_modif_clave = True Then
                InsSql = "Update Express_Usuarios Set NombreUsuario='" & x1 & "',PassWord='" & x2 & "',JefeSeccion=" & x10 & ",Activo=" & x9 & ",Estado=0,Cambio=" & x4 & ",CambioInicial=" & x3 & ",DiasDeCambio=" & x5 & ",HoraDesde=" & x6 & ",HoraHasta=" & x7 & ","
                InsSql = InsSql & "UsuarioDeModificacion=" & j1 & ",FechaDeModificacion='" & j2 & "',HoraDeModificacion='" & j3 & "'  WHERE CodigoUsuario= " & cod_ID & " "
            Else
                InsSql = "Update Express_Usuarios Set NombreUsuario='" & x1 & "',Activo=" & x9 & ",JefeSeccion=" & x10 & ",Estado=0,Cambio=" & x4 & ",CambioInicial=" & x3 & ",DiasDeCambio=" & x5 & ",HoraDesde=" & x6 & ",HoraHasta=" & x7 & ","
                InsSql = InsSql & "UsuarioDeModificacion=" & j1 & ",FechaDeModificacion='" & j2 & "',HoraDeModificacion='" & j3 & "'  WHERE CodigoUsuario= " & cod_ID & " "
            End If

            If ejecucion_comando_sql(InsSql) = False Then
                MessageBox.Show("Error al intentar actualizar usuario ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If

            cancelar_vista_actualizacion()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Private Sub cancelar_vista_actualizacion()

        v_modif_clave = False

        GroupBox2.Visible = False
        GroupBox1.Enabled = True

        cargar_tree_view()

    End Sub



    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        v_modif_clave = False

        Dim ok As Byte = 0
        ok = MessageBox.Show(Me, "Confirma que desea eliminar Usuario", rsv_NombreModulo, MessageBoxButtons.YesNo, MessageBoxIcon.Information)

        If ok <> 6 Then
            Exit Sub
        End If

        Dim node As TreeNode = TreeView1.SelectedNode

        If (Not (node Is Nothing)) Then

            If node.Text.Trim.ToUpper = "USUARIOS" Then
                Exit Sub
            End If

            v_KeyNode = Val(node.Name)

            Call Eliminar_nodo(v_KeyNode)

            cargar_tree_view()

        End If

    End Sub


    Private Sub Eliminar_nodo(ByVal x As Integer)
        Try

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")

            Dim InsSql As String = ""
            InsSql = "Update Express_Usuarios SET  Estado=9,UsuarioDeBaja=" & j1 & ",FechaDeBaja='" & j2 & "',HoraDeBaja='" & j3 & "' WHERE CodigoUsuario= " & x & "  "

            If ejecucion_comando_sql(InsSql) = False Then
                MessageBox.Show("Error al intentar eliminar usuario ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub


    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        v_modif_clave = True
        TextBox2.Enabled = True
        Label9.Visible = True
        TextBox6.Visible = True

        boton_modificar_usuario()
    End Sub
End Class