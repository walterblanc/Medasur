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

Public Class Formulario_013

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
    Private Sub Formulario_013_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
        inicializo_campos_pantalla()
    End Sub
    Private Sub inicializo_campos_pantalla()
        TextBox1.Text = "0.00"
        TextBox6.Text = ""
        TextBox8.Text = ""
        TextBox7.Text = ""
        TextBox9.Text = ""
        RadioButton2.Checked = True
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

        If CDbl(TextBox1.Text.Trim) = 0 Then
            MessageBox.Show("Debe especificar Importe de incremento !!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If TextBox6.Text.Trim = "" And TextBox8.Text.Trim = "" Then
            MessageBox.Show("Debe especificar Rubro o SubRubro  !!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If


        Dim v1 As Integer = Retornar_Numero_String_Entero(TextBox6.Text.Trim)
        Dim v2 As Integer = Retornar_Numero_String_Entero(TextBox8.Text.Trim)

        Dim v3 As Double = CDbl(TextBox1.Text.Trim)

        Dim j2 As String

        Dim Sql As String = ""

        Dim fechaHoy As String
        fechaHoy = Today.ToString
        j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009


        If RadioButton1.Checked = True Then
            If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim <> "" Then
                Sql = "Update Express_Productos SET Costo = (Costo + (Costo * " & v3 & "/100)) "
                Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " AND SubRubro=" & v2 & ""
            End If
            If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim = "" Then
                Sql = "Update Express_Productos SET Costo = (Costo + (Costo * " & v3 & "/100)) "
                Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " "
            End If
            If TextBox6.Text.Trim = "" And TextBox8.Text.Trim <> "" Then
                Sql = "Update Express_Productos SET Costo = (Costo + (Costo * " & v3 & "/100)) "
                Sql = Sql & "WHERE Estado=0 AND SubRubro=" & v2 & ""
            End If

            If ejecucion_comando_sql(Sql) = 0 Then
                MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim <> "" Then
                Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = (Costo + (Costo * Ganan/100))  "
                Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " AND SubRubro=" & v2 & ""
            End If
            If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim = "" Then
                Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = (Costo + (Costo * Ganan/100))  "
                Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " "
            End If
            If TextBox6.Text.Trim = "" And TextBox8.Text.Trim <> "" Then
                Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = (Costo + (Costo * Ganan/100))   "
                Sql = Sql & "WHERE Estado=0 AND SubRubro=" & v2 & ""
            End If

            If ejecucion_comando_sql(Sql) = 0 Then
                MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        End If

        If RadioButton2.Checked = True Then
            If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim <> "" Then
                Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = (Precio + (Precio * " & v3 & "/100)) "
                Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " AND SubRubro=" & v2 & ""
            End If
            If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim = "" Then
                Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = (Precio + (Precio * " & v3 & "/100)) "
                Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " "
            End If
            If TextBox6.Text.Trim = "" And TextBox8.Text.Trim <> "" Then
                Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = (Precio + (Precio * " & v3 & "/100)) "
                Sql = Sql & "WHERE Estado=0 AND SubRubro=" & v2 & ""
            End If

            If ejecucion_comando_sql(Sql) = 0 Then
                MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

        End If


        'If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim <> "" Then
        '    Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = ((Costo + (Costo * Ganan/100))  + ((Costo + (Costo * Ganan/100))  * " & v3 & "/100)) "
        '    Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " AND SubRubro=" & v2 & ""
        'End If
        'If TextBox6.Text.Trim <> "" And TextBox8.Text.Trim = "" Then
        '    Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = ((Costo + (Costo * Ganan/100))  + ((Costo + (Costo * Ganan/100))  * " & v3 & "/100)) "
        '    Sql = Sql & "WHERE Estado=0 AND Rubro=" & v1 & " "
        'End If
        'If TextBox6.Text.Trim = "" And TextBox8.Text.Trim <> "" Then
        '    Sql = "Update Express_Productos SET PrecioAnterior=Precio,UltPrecio='" & j2 & "',Precio = ((Costo + (Costo * Ganan/100))  + ((Costo + (Costo * Ganan/100))  * " & v3 & "/100)) "
        '    Sql = Sql & "WHERE Estado=0 AND SubRubro=" & v2 & ""
        'End If

        'If ejecucion_comando_sql(Sql) = 0 Then
        '    MessageBox.Show("Ha ocurrido un error al intentar Actualizar Productos !!! ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        '    Exit Sub
        'End If

        MessageBox.Show("Procedimiento finalizado ... ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)


        Me.Close()

    End Sub

    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        TextBox1.Text = Retorna_Numero_Formateado(TextBox1.Text.Trim)
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Actualizar_Registro()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call boton_salir()
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub
    Private Sub Formulario_013_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Actualizar_Registro()
        End If
        If e.KeyCode = Keys.F3 Then
            Call ConsultaRubro()
        End If
        If e.KeyCode = Keys.F4 Then
            Call ConsultaSubRubro()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub
    Private Function Retorna_Nombre_Rubro(ByVal X As Integer, ByVal T As Byte) As String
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

            Dim Sql As String = ""
            If T = 1 Then
                Sql = "Select * From Express_Rubros WHERE Id= " & X & ""
            End If
            If T = 2 Then
                Sql = "Select * From Express_SubRubros WHERE Id= " & X & ""
            End If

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

        If TextBox6.Text.Trim <> "" Then
            TextBox7.Text = Retorna_Nombre_Rubro(Val(TextBox6.Text), 1)
        End If

    End Sub


    Private Sub TextBox8_Validated(sender As Object, e As EventArgs) Handles TextBox8.Validated
        If TextBox8.Text.Trim <> "" Then
            TextBox9.Text = Retorna_Nombre_Rubro(Val(TextBox8.Text), 2)
        End If
    End Sub



    Private Sub TextBox8_LostFocus(sender As Object, e As EventArgs) Handles TextBox8.LostFocus
        TextBox8.Text = TextBox8.Text.Trim.ToUpper
    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call ConsultaRubro()
    End Sub

    Private Sub ConsultaRubro()
        rsv_Seleccion_String = ""
        Dim Formulario_open1 As New Formulario_012(1)
        Formulario_open1.ShowDialog()
        TextBox6.Text = rsv_Seleccion_String
        TextBox7.Text = Retorna_Nombre_Rubro(Val(TextBox6.Text), 1)
    End Sub
    Private Sub ConsultaSubRubro()
        rsv_Seleccion_String = ""
        Dim Formulario_open1 As New Formulario_012(2)
        Formulario_open1.ShowDialog()
        TextBox8.Text = rsv_Seleccion_String
        TextBox9.Text = Retorna_Nombre_Rubro(Val(TextBox8.Text), 2)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call ConsultaSubRubro()
    End Sub
End Class