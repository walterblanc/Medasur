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

Public Class Formulario_014
    Dim io_form As Byte = 0
    Dim reser_Numero As Double = 0
    Public Sub New(ByVal v_Numero As Double)
        InitializeComponent()
        reser_Numero = v_Numero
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
    End Sub
    Private Sub TextBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox5.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox6_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox6.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox7_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox7.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox8_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox8.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox9_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox9.KeyPress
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

        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBox14_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox14.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox15_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox15.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub

    Private Sub TextBox16_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox16.KeyPress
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
    Private Sub TextBox17_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox17.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub


    Private Sub Formulario_004_Load(sender As Object, e As System.EventArgs) Handles Me.Load

        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        inicializo_campos_pantalla()

        Call cargar_combobox_con_parametros(ComboBox5, 1)
        Call cargar_combobox_con_parametros(ComboBox3, 2)

        If reser_Numero = 0 Then
            io_form = 1
            Button2.Visible = False

            ultimo_numero()
        Else
            io_form = 2
            Call lectura_cliente(reser_Numero)
        End If

    End Sub
    Private Sub inicializo_campos_pantalla()
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = "VILLA MAZA"
        TextBox8.Text = "BUENOS AIRES"
        TextBox9.Text = ""
        TextBox10.Text = ""
        TextBox14.Text = ""
        TextBox15.Text = ""
        TextBox16.Text = "6343"
        TextBox17.Text = ""
        CheckBox3.Checked = False
        Label15.Text = ""

    End Sub

    Private Sub actualizar_registro()
        Dim v_1 As Double = 0
        Dim v_2 As String = ""
        Dim v_3 As String = ""
        Dim v_4 As String = ""
        Dim v_5 As String = ""
        Dim v_6 As Integer = 0
        Dim v_8 As Integer = 0
        Dim v_9 As Double = 0
        Dim v_10 As Integer = 0
        Dim v_11 As Double = 0
        Dim v_16 As String = ""
        Dim v_17 As String = ""
        Dim v_19 As String = ""
        Dim v_23 As String = " "
        Dim v_24 As String = " "
        Dim v_25 As Byte = 0
        Dim v_26 As Byte = 0

        If TextBox1.Text.Trim = "" Then
            MessageBox.Show("Código de Cliente Inválido", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ComboBox5.SelectedValue <> 2 Then
            If TextBox10.Text.Trim = "" Then
                MessageBox.Show("Debe especificar número de Cuit", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If Val(TextBox10.Text.Trim) = 0 Then
                MessageBox.Show("Debe especificar número de Cuit", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
            If validacion_de_cuit(Val(TextBox10.Text.Trim)) = False Then
                MessageBox.Show("Número de Cuit especificado inválido", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If



        If io_form = 1 Then
            If ComboBox5.SelectedValue <> 2 Then
                If existe_cliente(Convert.ToDouble(TextBox10.Text.Trim), 1) = True Then
                    MessageBox.Show("Existe un Cliente con ese Número de Cuit !!!. Es un aviso. ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            Else
                If TextBox9.Text.Trim <> "" Then
                    If existe_cliente(Convert.ToDouble(TextBox9.Text.Trim), 2) = True Then
                        MessageBox.Show("Existe un Cliente con ese Número de Documento !!!. Es un Aviso.  ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                    End If
                End If
            End If
        End If

        v_1 = Convert.ToDouble(TextBox1.Text.Trim)

        If TextBox2.Text.Trim <> "" Then
            v_2 = TextBox2.Text.Trim
        End If

        If TextBox4.Text.Trim <> "" Then
            v_3 = TextBox4.Text.Trim
        End If

        If TextBox5.Text.Trim <> "" Then
            v_4 = TextBox5.Text.Trim
        End If

        If TextBox6.Text.Trim <> "" Then
            v_5 = TextBox6.Text.Trim
        End If

        If TextBox16.Text.Trim = "" Then
            v_6 = 0
        Else
            v_6 = Convert.ToInt16(TextBox16.Text.Trim)
        End If

        v_8 = ComboBox3.SelectedValue

        If TextBox9.Text.Trim = "" Then
            v_9 = 0
        Else
            v_9 = Convert.ToDouble(TextBox9.Text.Trim)
        End If

        v_10 = ComboBox5.SelectedValue


        If TextBox10.Text.Trim = "" Then
            v_11 = 0
        Else
            v_11 = Convert.ToDouble(TextBox10.Text.Trim)
        End If

        If TextBox14.Text.Trim <> "" Then
            v_16 = TextBox14.Text.Trim
        End If

        If TextBox15.Text.Trim <> "" Then
            v_17 = TextBox15.Text.Trim
        End If


        v_19 = TextBox17.Text.Trim



        If TextBox7.Text.Trim <> "" Then
            v_23 = TextBox7.Text.Trim
        End If

        If TextBox8.Text.Trim <> "" Then
            v_24 = TextBox8.Text.Trim
        End If

        If CheckBox3.Checked = True Then
            v_25 = 1
        End If

        If TextBox3.Text.Trim <> "" Then
            v_26 = Val(TextBox3.Text.Trim)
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

        If io_form = 1 Then
            InsSql = "INSERT INTO Express_Clientes (Numero,Nombre,NombreFantasia,Telefono,Domicilio,CodigoPostal,"
            InsSql = InsSql & "TipoDocumento,NumeroDocumento,TipoResponsable,Cuit,"
            InsSql = InsSql & "Web,Observacion,Mail,Ciudad,Provincia,Alerta,Lista,"
            InsSql = InsSql & "UsuarioAlta,HoraAlta,FechaAlta) VALUES "
            InsSql = InsSql & "(" & v_1 & ",'" & v_2 & "','" & v_3 & "','" & v_4 & "','" & v_5 & "'," & v_6 & ","
            InsSql = InsSql & "" & v_8 & "," & v_9 & "," & v_10 & "," & v_11 & ","
            InsSql = InsSql & "'" & v_16 & "','" & v_17 & "','" & v_19 & "','" & v_23 & "','" & v_24 & "'," & v_25 & "," & v_26 & ","
            InsSql = InsSql & "" & j1 & ",'" & j3 & "','" & j2 & "')"
        End If
        If io_form = 2 Then
            InsSql = "UPDATE Express_Clientes SET  Nombre='" & v_2 & "',NombreFantasia='" & v_3 & "',Telefono='" & v_4 & "',Domicilio='" & v_5 & "',CodigoPostal=" & v_6 & ","
            InsSql = InsSql & "TipoDocumento=" & v_8 & ",NumeroDocumento=" & v_9 & ",TipoResponsable=" & v_10 & ",Cuit=" & v_11 & ","
            InsSql = InsSql & "Web='" & v_16 & "',Observacion='" & v_17 & "',Mail='" & v_19 & "',Ciudad='" & v_23 & "',Provincia='" & v_24 & "',Alerta=" & v_25 & ",Lista=" & v_26 & ","
            InsSql = InsSql & "UsuarioAlta=" & j1 & ",HoraAlta='" & j3 & "',FechaAlta='" & j2 & "' WHERE Numero=" & v_1 & " "
        End If

        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If

        Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
        cmdActualizar.ExecuteNonQuery()
        cmdActualizar.Dispose()

        Me.Close()

    End Sub
    Private Function existe_cliente(ByVal x As Double, ByVal t As Byte) As Boolean
        Dim r As Boolean = False
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""
            If t = 1 Then
                InsSql = "Select * from Express_Clientes Where Cuit=" & x & " And Estado=0 "
            End If
            If t = 2 Then
                InsSql = "Select * from Express_Clientes Where NumeroDocumento=" & x & " And Estado=0 "
            End If

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    r = True
                End If
            End If

            drBuscar.Close()



        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            existe_cliente = r
        End Try

    End Function
    Private Sub Eliminar_Registro()
        If io_form = 1 Then
            Exit Sub
        End If
        Dim v_1 As Double = Convert.ToDouble(TextBox1.Text.Trim)

        Dim j1 As Integer
        Dim j2 As String
        Dim j3 As String

        j1 = Val(rsv_Usuario)
        Dim fechaHoy As String
        fechaHoy = Today.ToString
        j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
        j3 = TimeOfDay.ToString("hh:mm:ss")

        Dim InsSql As String = ""

        InsSql = "UPDATE Express_Clientes SET  Estado=9,"
        InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Numero=" & v_1 & " "

        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If

        Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
        cmdActualizar.ExecuteNonQuery()
        cmdActualizar.Dispose()

        Me.Close()
    End Sub



    Private Sub lectura_cliente(ByVal x As String)
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""

            If x.Trim.Length = 11 Then
                InsSql = "Select * from Express_Clientes Where Cuit=" & Convert.ToDouble(x) & " "
            Else
                InsSql = "Select * from Express_Clientes Where Numero=" & Convert.ToDouble(x) & " "
            End If


            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox1.Text = drBuscar("Numero").ToString
                    TextBox2.Text = drBuscar("Nombre").ToString
                    TextBox4.Text = drBuscar("NombreFantasia").ToString
                    TextBox5.Text = drBuscar("Telefono").ToString
                    TextBox6.Text = drBuscar("Domicilio").ToString
                    TextBox16.Text = drBuscar("CodigoPostal").ToString
                    TextBox7.Text = drBuscar("Ciudad").ToString
                    TextBox8.Text = drBuscar("Provincia").ToString

                    If Val(drBuscar("NumeroDocumento").ToString) <> 0 Then
                        TextBox9.Text = drBuscar("NumeroDocumento").ToString
                    End If

                    If Val(drBuscar("Cuit").ToString) <> 0 Then
                        TextBox10.Text = drBuscar("Cuit").ToString
                    End If

                    If drBuscar("Web").ToString.Trim <> "" Then
                        TextBox14.Text = drBuscar("Web").ToString.Trim
                    End If

                    If drBuscar("Observacion").ToString.Trim <> "" Then
                        TextBox15.Text = drBuscar("Observacion").ToString.Trim
                    End If

                    If drBuscar("Mail").ToString.Trim <> "" Then
                        TextBox17.Text = drBuscar("Mail").ToString.Trim
                    End If

                    ComboBox3.SelectedValue = Val(drBuscar("TipoDocumento").ToString)
                    ComboBox5.SelectedValue = Val(drBuscar("TipoResponsable").ToString)
                    CheckBox3.Checked = False
                    If Val(drBuscar("Alerta").ToString.Trim) <> 0 Then
                        CheckBox3.Checked = True
                    End If

                    If Val(drBuscar("Lista").ToString) <> 0 Then
                        TextBox3.Text = drBuscar("Lista").ToString
                    End If

                End If

            End If

            drBuscar.Close()

            Call lectura_listas()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub


    Private Sub ultimo_numero()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            TextBox1.Text = 1

            Dim InsSql As String = "Select * from Express_Clientes Order By Numero DESC "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox1.Text = Val(drBuscar("Numero").ToString) + 1
                End If
            End If

            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

#Region "selecciondecontroles"
    Private Sub TextBox1_Click(sender As System.Object, e As System.EventArgs) Handles TextBox1.Click
        seleccion_contenido_textbox(TextBox1)
    End Sub
    Private Sub TextBox2_Click(sender As System.Object, e As System.EventArgs) Handles TextBox2.Click
        seleccion_contenido_textbox(TextBox2)
    End Sub
    Private Sub TextBox4_Click(sender As System.Object, e As System.EventArgs) Handles TextBox4.Click
        seleccion_contenido_textbox(TextBox4)
    End Sub
    Private Sub TextBox6_Click(sender As System.Object, e As System.EventArgs) Handles TextBox6.Click
        seleccion_contenido_textbox(TextBox6)
    End Sub
    Private Sub TextBox16_Click(sender As System.Object, e As System.EventArgs) Handles TextBox16.Click
        seleccion_contenido_textbox(TextBox16)
    End Sub
    Private Sub TextBox9_Click(sender As System.Object, e As System.EventArgs) Handles TextBox9.Click
        seleccion_contenido_textbox(TextBox9)
    End Sub
    Private Sub TextBox10_Click(sender As System.Object, e As System.EventArgs) Handles TextBox10.Click
        seleccion_contenido_textbox(TextBox10)
    End Sub
    Private Sub TextBox14_Click(sender As System.Object, e As System.EventArgs) Handles TextBox14.Click
        seleccion_contenido_textbox(TextBox14)
    End Sub
    Private Sub TextBox15_Click(sender As System.Object, e As System.EventArgs) Handles TextBox15.Click
        seleccion_contenido_textbox(TextBox15)
    End Sub
    Private Sub TextBox17_Click(sender As System.Object, e As System.EventArgs) Handles TextBox17.Click
        seleccion_contenido_textbox(TextBox17)
    End Sub
    Private Sub seleccion_contenido_textbox(ByRef txt As TextBox)
        If (Not String.IsNullOrEmpty(txt.Text)) Then
            txt.SelectAll()
        End If
    End Sub
    Private Sub TextBox7_Click(sender As System.Object, e As System.EventArgs) Handles TextBox7.Click
        seleccion_contenido_textbox(TextBox7)
    End Sub
    Private Sub TextBox8_Click(sender As System.Object, e As System.EventArgs) Handles TextBox8.Click
        seleccion_contenido_textbox(TextBox8)
    End Sub

#End Region
    Private Sub Formulario_014_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call actualizar_registro()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Eliminar_Registro()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call actualizar_registro()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Eliminar_Registro()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call boton_salir()
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub

    Private Sub lectura_listas()
        Label15.Text = ""
        If TextBox3.Text.Trim = "" Then
            Exit Sub
        End If
        If IsNumeric(TextBox3.Text.Trim) = False Then
            Exit Sub
        End If
        If Val(TextBox3.Text.Trim) = 0 Then
            Exit Sub
        End If

        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select * from Express_Listas Where Id=" & Val(TextBox3.Text.Trim) & " "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader

            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    Label15.Text = drBuscar("Detalle").ToString
                End If
            End If
            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub TextBox3_LostFocus(sender As Object, e As EventArgs) Handles TextBox3.LostFocus
        Call lectura_listas()
    End Sub
End Class