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

Public Class Formulario_009

    Dim reser_Id As Long = 0
    Public Sub New(ByVal v_Id As Long)
        InitializeComponent()
        reser_Id = v_Id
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
    Private Sub TextBox11_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox11.KeyPress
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
    Private Sub TextBox6_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox6.KeyPress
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
    Private Sub TextBox8_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox8.KeyPress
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
    Private Sub Formulario_009_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        inicializo_campos_pantalla()

        TextBox3.Visible = True
        Label18.Visible = True
        Button3.Visible = True

        If reser_Id = 0 Then
            Button1.Visible = False
            Label10.Text = "Modalidad Alta de productos."
        Else
            TextBox3.Text = reser_Id
            Label10.Text = "Modalidad Modificación de productos."
        End If


        If reser_Id <> 0 Then
            Call lectura(1)
        End If

    End Sub
    Private Sub lectura(ByVal x As Byte)
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If
            Dim InsSql As String = ""
            Dim xCodigoBar As String = ""
            If x = 1 Then
                InsSql = "Select * from Express_Productos Where Id=" & reser_Id & " "
            End If
            If x = 2 Then
                xCodigoBar = TextBox10.Text.Trim
                InsSql = "Select * from Express_Productos Where CodBarr='" & xCodigoBar & "' "
            End If

            Dim xExiste As Boolean = False

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader

            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox3.Text = drBuscar("Id").ToString
                    TextBox10.Text = drBuscar("CodBarr").ToString
                    TextBox17.Text = drBuscar("Detalle").ToString
                    TextBox1.Text = FormatNumber(drBuscar("Alicuota").ToString, 2)
                    TextBox2.Text = FormatNumber(drBuscar("Costo").ToString, 2)
                    TextBox4.Text = FormatNumber(drBuscar("Ganan").ToString, 2)
                    TextBox5.Text = FormatNumber(drBuscar("Precio").ToString, 2)
                    TextBox11.Text = FormatNumber(drBuscar("Cantidad").ToString, 2)
                    TextBox6.Text = drBuscar("Rubro").ToString
                    TextBox8.Text = drBuscar("Autor").ToString
                    xExiste = True
                End If
            End If
            drBuscar.Close()

            If TextBox6.Text.Trim <> "" Then
                TextBox7.Text = Retorna_Nombre_Autor(Val(TextBox6.Text))
            End If
            If TextBox8.Text.Trim <> "" Then
                TextBox9.Text = Retorna_Nombre_Rubro(Val(TextBox8.Text.Trim))
            End If

            If xExiste = True And xCodigoBar <> "" Then
                reser_Id = Val(TextBox3.Text.Trim)
            End If

            If xExiste = True Then
                Label10.Text = "Modalidad Modificación de productos."
            End If
            If xExiste = False Then
                Label10.Text = "Modalidad Alta de productos."
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub inicializo_campos_pantalla()
        TextBox3.Text = ""
        TextBox10.Text = ""
        TextBox17.Text = ""
        TextBox1.Text = "0.00"
        TextBox2.Text = "0.00"
        TextBox4.Text = "0.00"
        TextBox5.Text = "0.00"
        TextBox11.Text = "0.00"
        TextBox6.Text = ""
        TextBox8.Text = ""
        TextBox7.Text = ""
        TextBox9.Text = ""
    End Sub

    Private Sub Button5_Click(sender As System.Object, e As System.EventArgs)
        Me.Close()
    End Sub
    Private Function Retornar_Numero_String(ByVal xTexto) As Double
        Dim x As Double = 0
        If xTexto.trim <> "" Then
            x = CDbl(xTexto.trim)
        End If
        Retornar_Numero_String = x
    End Function
    Private Function Retornar_Numero_String_Entero(ByVal xTexto) As Integer
        Dim x As Integer = 0
        If xTexto.trim <> "" Then
            x = Val(xTexto.trim)
        End If
        Retornar_Numero_String_Entero = x
    End Function
    Private Sub Actualizar_Registro()

        If TextBox17.Text.Trim = "" Then
            MessageBox.Show("Debe especificar detalle del Código !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If
        If TextBox10.Text.Trim = "" Then
            MessageBox.Show("Debe especificar Código de Barras !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If reser_Id = 0 Then
            If Existe_Codigo_Barras(TextBox10.Text.Trim) = True Then
                MessageBox.Show("Código de Barras existente en Base !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If
        End If

        Dim j1 As Integer
        Dim j2 As String
        Dim j3 As String

        j1 = Val(rsv_Usuario)
        Dim fechaHoy As String
        fechaHoy = Today.ToString
        j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
        j3 = TimeOfDay.ToString("hh:mm:ss")

        Dim v_1 As String = TextBox10.Text.Trim
        Dim v_2 As String = TextBox17.Text.Trim
        Dim v_3 As Double = 0
        Dim v_4 As Byte = 0
        Dim v_5 As Double = Retornar_Numero_String(TextBox1.Text.Trim)

        If v_5 = 0 Then
            v_4 = 1
        End If

        Dim v_6 As Double = Retornar_Numero_String(TextBox2.Text.Trim)
        Dim v_7 As Double = Retornar_Numero_String(TextBox4.Text.Trim)
        Dim v_8 As Double = Retornar_Numero_String(TextBox5.Text.Trim)

        Dim v_9 As Integer = 1
        Dim v_10 As Integer = 1
        Dim v_11 As Double = Retornar_Numero_String(TextBox11.Text.Trim)

        If TextBox6.Text.Trim <> "" Then
            v_9 = Retornar_Numero_String_Entero(TextBox6.Text.Trim)
        End If
        If TextBox8.Text.Trim <> "" Then
            v_10 = Retornar_Numero_String_Entero(TextBox8.Text.Trim)
        End If


        Dim InsSql As String = ""

        If reser_Id = 0 Then

            rsv_Seleccion_String = v_2

            InsSql = "Insert Into Express_Productos (CodBarr,Detalle,Proveedor,Exento,Alicuota,Costo,Ganan,Precio,Autor,Rubro,Cantidad,"
            InsSql = InsSql & "UsuarioAlta,HoraAlta,FechaAlta) VALUES "
            InsSql = InsSql & "('" & v_1 & "','" & v_2 & "'," & v_3 & "," & v_4 & "," & v_5 & "," & v_6 & "," & v_7 & "," & v_8 & "," & v_9 & "," & v_10 & "," & v_11 & ","
            InsSql = InsSql & "" & j1 & ",'" & j3 & "','" & j2 & "')"
        Else
            InsSql = "Update Express_Productos SET  CodBarr='" & v_1 & "',Detalle='" & v_2 & "',Proveedor=" & v_3 & ",Exento=" & v_4 & ","
            InsSql = InsSql & "Alicuota=" & v_5 & ",Costo=" & v_6 & ",Ganan=" & v_7 & ",Precio=" & v_8 & ",Autor=" & v_9 & ",Rubro=" & v_10 & ",Cantidad=" & v_11 & ","
            InsSql = InsSql & "UsuarioAlta=" & j1 & ",HoraAlta='" & j3 & "',FechaAlta='" & j2 & "' WHERE Id=" & reser_Id & " "
        End If

        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If reser_Id = 0 Then
            MessageBox.Show("Producto Ingresado !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Else
            MessageBox.Show("Producto Actualizado !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        'Quedo en Alta de Producto 
        TextBox3.Text = ""
        TextBox10.Text = ""
        TextBox17.Text = ""

        reser_Id = 0
        Button1.Visible = False
        TextBox10.Select()


    End Sub
    Private Sub TextBox5_Validated(sender As Object, e As EventArgs) Handles TextBox5.Validated
        TextBox5.Text = Retorna_Numero_Formateado(TextBox5.Text.Trim)
    End Sub
    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        TextBox1.Text = Retorna_Numero_Formateado(TextBox1.Text.Trim)

        If Val(TextBox1.Text.Trim) <> 0 And Val(TextBox1.Text.Trim) <> 21 And Val(TextBox1.Text.Trim) <> 10.5 Then
            TextBox1.Text = "0.00"
        End If
    End Sub
    Private Sub TextBox11_Validated(sender As Object, e As EventArgs) Handles TextBox11.Validated
        TextBox11.Text = Retorna_Numero_Formateado(TextBox11.Text.Trim)
    End Sub
    Private Sub TextBox2_Validated(sender As Object, e As EventArgs) Handles TextBox2.Validated
        TextBox2.Text = Retorna_Numero_Formateado(TextBox2.Text.Trim)
    End Sub
    Private Sub TextBox4_Validated(sender As Object, e As EventArgs) Handles TextBox4.Validated
        TextBox4.Text = Retorna_Numero_Formateado(TextBox4.Text.Trim)

        Dim Aux1 As Double = CDbl(Retorna_Numero_Formateado(TextBox2.Text.Trim))
        Dim Aux2 As Double = CDbl(Retorna_Numero_Formateado(TextBox4.Text.Trim))
        Dim Aux3 As Double = Math.Round(Aux1 + (Aux1 * Aux2 / 100), 2)

        TextBox5.Text = FormatNumber(Aux3, 2)

    End Sub
    Private Sub Eliminar_Registro()


        Dim xTit1 As String = "Confirmación de Eliminación de Producto."
        Dim xMsg1 As String = "Confirme con Seguridad la baja del producto !!!"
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

        InsSql = "UPDATE Express_Productos SET Estado=9,"
        InsSql = InsSql & "UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "',FechaBaja='" & j2 & "' WHERE Id=" & reser_Id & " "

        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Eliminar Parámetro !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If


        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Actualizar_Registro()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Eliminar_Registro()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call Boton_Salir
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub
    Private Sub Formulario_009_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Actualizar_Registro()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Eliminar_Registro()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_Rubros()
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_Autores()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub
    Private Function Retorna_Nombre_Rubro(ByVal X As Integer) As String
        Dim r As String = ""
        If X = 0 Then
            Retorna_Nombre_Rubro = r
            Exit Function
        End If
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * From Express_Rubros WHERE Id= " & X & ""

            Dim cmdTemp As New OleDbCommand(Sql, ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    r = drTemp("Detalle").ToString()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            Retorna_Nombre_Rubro = r
        End Try

    End Function

    Private Sub TextBox6_Validated(sender As Object, e As EventArgs) Handles TextBox6.Validated
        If TextBox6.Text.Trim = "" Then
            rsv_Seleccion_String = ""
            Dim Formulario_open1 As New Formulario_031(1)
            Formulario_open1.ShowDialog()
            TextBox6.Text = rsv_Seleccion_String
            TextBox7.Text = Retorna_Nombre_Autor(Val(TextBox6.Text))
        Else
            TextBox7.Text = Retorna_Nombre_Autor(Val(TextBox6.Text))
        End If

    End Sub


    Private Sub TextBox8_Validated(sender As Object, e As EventArgs) Handles TextBox8.Validated
        If TextBox8.Text.Trim = "" Then
            rsv_Seleccion_String = ""
            Dim Formulario_open1 As New Formulario_012()
            Formulario_open1.ShowDialog()
            TextBox8.Text = rsv_Seleccion_String
            TextBox9.Text = Retorna_Nombre_Rubro(Val(TextBox8.Text))
        Else
            TextBox9.Text = Retorna_Nombre_Rubro(Val(TextBox8.Text))
        End If
    End Sub

    Private Sub Boton_Rubros()
        rsv_Tmp_Var = ""
        Dim Formulario_open1 As New Formulario_010(1)
        Formulario_open1.ShowDialog()
        TextBox8.Text = rsv_Tmp_Var
        TextBox8.Select()
    End Sub

    Private Sub TextBox8_LostFocus(sender As Object, e As EventArgs) Handles TextBox8.LostFocus
        TextBox8.Text = TextBox8.Text.Trim.ToUpper
    End Sub

    Private Sub Boton_Autores()
        rsv_Seleccion_String = ""
        Dim Formulario_open1 As New Formulario_031(1)
        Formulario_open1.ShowDialog()
        TextBox6.Text = rsv_Seleccion_String
        TextBox6.Select()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call Boton_Autores()
    End Sub

    Private Sub Button5_Click_1(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_Rubros()
    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Function Existe_Codigo_Barras(ByVal xCod As String) As Boolean
        Dim r As Boolean = False
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select Detalle from Express_Productos Where CodBarr='" & xCod & "' And Estado=0 "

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
            Existe_Codigo_Barras = r
        End Try

    End Function

    Private Sub TextBox10_TextChanged(sender As Object, e As EventArgs) Handles TextBox10.TextChanged

    End Sub

    Private Sub TextBox10_Validated(sender As Object, e As EventArgs) Handles TextBox10.Validated
        Call lectura(2)
    End Sub
    Private Function Retorna_Nombre_Autor(ByVal X As Long) As String
        Dim r As String = ""
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * From Express_Autores WHERE Numero= " & X & " And Estado = 0 "
            Dim cmdTemp As New OleDbCommand(Sql, ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    r = drTemp("Nombre").ToString()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            Retorna_Nombre_Autor = r
        End Try

    End Function
End Class