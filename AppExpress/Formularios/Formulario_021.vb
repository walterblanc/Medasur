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

Public Class Formulario_021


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


    Private Sub Formulario_021_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        inicializo_campos_pantalla()

    End Sub
    Private Sub lectura()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If
            Dim InsSql As String = ""
            Dim xCodigoBar As String = ""

            xCodigoBar = TextBox10.Text.Trim
            InsSql = "Select * from Express_Productos Where CodBarr='" & xCodigoBar & "' "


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
                    xExiste = True
                End If
            End If
            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub inicializo_campos_pantalla()
        TextBox3.Text = ""
        TextBox10.Text = ""
        TextBox17.Text = ""
        TextBox1.Text = "21.00"
        TextBox2.Text = "0.00"
        TextBox4.Text = "0.00"
        TextBox5.Text = "0.00"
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
        Dim v_9 As Long = Val(TextBox3.Text.Trim)


        Dim InsSql As String = ""

        InsSql = "Update Express_Productos SET  Exento=" & v_4 & ","
        InsSql = InsSql & "Alicuota=" & v_5 & ",Costo=" & v_6 & ",Ganan=" & v_7 & ",Precio=" & v_8 & ","
        InsSql = InsSql & "UsuarioAlta=" & j1 & ",HoraAlta='" & j3 & "',FechaAlta='" & j2 & "' WHERE Id=" & v_9 & " "


        If ejecucion_comando_sql(InsSql) = 0 Then
            MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Call inicializo_campos_pantalla()
        TextBox10.Select()


    End Sub
    Private Sub TextBox5_Validated(sender As Object, e As EventArgs) Handles TextBox5.Validated
        TextBox5.Text = Retorna_Numero_Formateado(TextBox5.Text.Trim)
    End Sub
    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        TextBox1.Text = Retorna_Numero_Formateado(TextBox1.Text.Trim)

        If Val(TextBox1.Text.Trim) <> 0 And Val(TextBox1.Text.Trim) <> 21 And Val(TextBox1.Text.Trim) <> 10.5 Then
            TextBox1.Text = "21.00"
        End If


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

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Actualizar_Registro()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call boton_cencelar()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call boton_salir()
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub
    Private Sub Formulario_009_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Actualizar_Registro()
        End If
        If e.KeyCode = Keys.F4 Then
            Call boton_cencelar()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub

    Private Sub TextBox10_Validated(sender As Object, e As EventArgs) Handles TextBox10.Validated
        Call lectura()
    End Sub
    Private Sub boton_cencelar()
        Call inicializo_campos_pantalla()
        TextBox10.Select()
    End Sub
End Class