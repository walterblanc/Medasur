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
'Imports vb = Microsoft.VisualBasic

Public Class Formulario_018
    
    Private Sub Formulario_040_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

        TextBox1.Text = "A"
        TextBox2.Text = ""
        TextBox3.Text = ""

        TextBox4.Text = "A"
        TextBox5.Text = ""
        TextBox6.Text = ""

        TextBox7.Text = "A"
        TextBox8.Text = ""
        TextBox9.Text = ""

        TextBox10.Text = "FA"
        TextBox11.Text = "FA"
        TextBox12.Text = "FA"


        If rsv_CpteAsoc_TipoRep = 1 Or rsv_CpteAsoc_TipoRep = 4 Then
            TextBox1.Text = "A"
            TextBox4.Text = "A"
            TextBox7.Text = "A"
        Else
            TextBox1.Text = "B"
            TextBox4.Text = "B"
            TextBox7.Text = "B"
        End If

        Call lectura_param()

        If rsv_CpteAsoc_Nro1 <> 0 Then
            TextBox10.Text = rsv_CpteAsoc_Tipo1
            TextBox1.Text = rsv_CpteAsoc_Letra1
            TextBox2.Text = rsv_CpteAsoc_Pto1
            TextBox3.Text = rsv_CpteAsoc_Nro1
        End If

        If rsv_CpteAsoc_Nro2 <> 0 Then
            TextBox11.Text = rsv_CpteAsoc_Tipo2
            TextBox4.Text = rsv_CpteAsoc_Letra2
            TextBox5.Text = rsv_CpteAsoc_Pto2
            TextBox6.Text = rsv_CpteAsoc_Nro2
        End If

        If rsv_CpteAsoc_Nro3 <> 0 Then
            TextBox12.Text = rsv_CpteAsoc_Tipo3
            TextBox7.Text = rsv_CpteAsoc_Letra3
            TextBox8.Text = rsv_CpteAsoc_Pto3
            TextBox9.Text = rsv_CpteAsoc_Nro3
        End If


    End Sub
    Private Sub lectura_param()

        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)

        Try
            If ConSql.State = ConnectionState.Open Then
                ConSql.Close()
            End If
            ConSql.Open()
            Dim cmdTemp As New OleDbCommand("Select TOP 1 * from Express_Puntos_de_ventas WHERE (Electronica=1)", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then

                    TextBox13.Text = drTemp("Cuit").ToString()
                    TextBox14.Text = drTemp("Cuit").ToString()
                    TextBox15.Text = drTemp("Cuit").ToString()

                    TextBox2.Text = drTemp("Punto").ToString()
                    TextBox5.Text = drTemp("Punto").ToString()
                    TextBox8.Text = drTemp("Punto").ToString()

                End If
            End If
            drTemp.Close()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
            ConSql.Close()

        End Try

    End Sub

    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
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
    End Sub
    Private Sub TextBox11_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox11.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox12_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox12.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox13_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox13.KeyPress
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

        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox15_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox15.KeyPress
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
    Private Sub TextBox1_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox1.Validated
        TextBox1.Text = validar_letra_entrada(TextBox1.Text)
    End Sub
    Private Sub TextBox4_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox4.Validated
        TextBox4.Text = validar_letra_entrada(TextBox4.Text)
    End Sub
    Private Sub TextBox7_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox7.Validated
        TextBox7.Text = validar_letra_entrada(TextBox7.Text)
    End Sub
    Private Sub TextBox10_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox10.Validated
        TextBox10.Text = validar_tipo_entrada(TextBox10.Text)
    End Sub
    Private Sub TextBox11_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox11.Validated
        TextBox11.Text = validar_tipo_entrada(TextBox11.Text)
    End Sub
    Private Sub TextBox12_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox12.Validated
        TextBox12.Text = validar_tipo_entrada(TextBox12.Text)
    End Sub
    Private Function validar_letra_entrada(ByVal xLetra As String) As String
        Dim r As String = xLetra.ToUpper.Trim
        If xLetra.Trim = "" Then
            r = "A"
        End If
        If xLetra.Trim.ToUpper <> "A" And xLetra.Trim.ToUpper <> "B" And xLetra.Trim.ToUpper <> "C" Then
            r = "A"
        End If
        validar_letra_entrada = r
    End Function
    Private Function validar_tipo_entrada(ByVal xTipo As String) As String
        Dim r As String = xTipo.ToUpper.Trim
        If xTipo.Trim = "" Then
            r = "FA"
        End If
        If xTipo.Trim.ToUpper <> "FA" And xTipo.Trim.ToUpper <> "ND" Then
            r = "FA"
        End If
        validar_tipo_entrada = r
    End Function

    Private Sub boton_confirmar()

        inicializar_variables()

        If TextBox10.Text.Trim = "" Then
            TextBox10.Text = "FA"
        End If
        If TextBox11.Text.Trim = "" Then
            TextBox11.Text = "FA"
        End If
        If TextBox12.Text.Trim = "" Then
            TextBox12.Text = "FA"
        End If

        If TextBox1.Text.Trim = "" Then
            TextBox1.Text = "A"
        End If
        If TextBox4.Text.Trim = "" Then
            TextBox4.Text = "A"
        End If
        If TextBox7.Text.Trim = "" Then
            TextBox7.Text = "A"
        End If

        If validacion_de_cuit(TextBox13.Text) = False Then
            MessageBox.Show("Número de Cuit Inválido para primer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If validacion_de_cuit(TextBox14.Text) = False Then
            MessageBox.Show("Número de Cuit Inválido para segundo Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If validacion_de_cuit(TextBox15.Text) = False Then
            MessageBox.Show("Número de Cuit Inválido para tercer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        'Primer Comprobante
        If TextBox10.Text.Trim <> "" Then
            If TextBox10.Text.Trim <> "FA" And TextBox10.Text.Trim <> "ND" Then
                MessageBox.Show("El Tipo de Comprobante es Inválido en primer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox1.Text.Trim <> "" Then
            If TextBox1.Text.Trim <> "A" And TextBox1.Text.Trim <> "B" And TextBox1.Text.Trim <> "C" Then
                MessageBox.Show("La Letra del Comprobante es Inválido en primer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox2.Text.Trim <> "" Then
            If Val(TextBox2.Text.Trim) = 0 Then
                MessageBox.Show("El Punto de Venta del Comprobante es Inválido en primer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox3.Text.Trim <> "" Then
            If Val(TextBox3.Text.Trim) = 0 Then
                MessageBox.Show("El Número del Comprobante es Inválido en primer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If

        'Segundo Comprobante
        If TextBox11.Text.Trim <> "" Then
            If TextBox11.Text.Trim <> "FA" And TextBox11.Text.Trim <> "ND" Then
                MessageBox.Show("El Tipo de Comprobante es Inválido en segundo Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox4.Text.Trim <> "" Then
            If TextBox4.Text.Trim <> "A" And TextBox4.Text.Trim <> "B" And TextBox4.Text.Trim <> "C" Then
                MessageBox.Show("La Letra del Comprobante es Inválido en segundo Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox5.Text.Trim <> "" Then
            If Val(TextBox5.Text.Trim) = 0 Then
                MessageBox.Show("El Punto de Venta del Comprobante es Inválido en segundo Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox6.Text.Trim <> "" Then
            If Val(TextBox6.Text.Trim) = 0 Then
                MessageBox.Show("El Número del Comprobante es Inválido en segundo Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If

        'Tercer Comprobante
        If TextBox12.Text.Trim <> "" Then
            If TextBox12.Text.Trim <> "FA" And TextBox12.Text.Trim <> "ND" Then
                MessageBox.Show("El Tipo de Comprobante es Inválido en segundo Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox7.Text.Trim <> "" Then
            If TextBox7.Text.Trim <> "A" And TextBox7.Text.Trim <> "B" And TextBox7.Text.Trim <> "C" Then
                MessageBox.Show("La Letra del Comprobante es Inválido en tercer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox8.Text.Trim <> "" Then
            If Val(TextBox8.Text.Trim) = 0 Then
                MessageBox.Show("El Punto de Venta del Comprobante es Inválido en tercer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If
        If TextBox9.Text.Trim <> "" Then
            If Val(TextBox9.Text.Trim) = 0 Then
                MessageBox.Show("El Número del Comprobante es Inválido en tercer Comprobante informado !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                Exit Sub
            End If
        End If

        If TextBox2.Text.Trim = "" And TextBox3.Text.Trim <> "" Then
            MessageBox.Show("Informó Número de Comprobante pero no ha informado Punto de Venta  en primer Comprobante !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox5.Text.Trim = "" And TextBox6.Text.Trim <> "" Then
            MessageBox.Show("Informó Número de Comprobante pero no ha informado Punto de Venta  en segundo Comprobante !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox8.Text.Trim = "" And TextBox9.Text.Trim <> "" Then
            MessageBox.Show("Informó Número de Comprobante pero no ha informado Punto de Venta  en tercer Comprobante !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If TextBox13.Text.Trim = "" And TextBox3.Text.Trim <> "" Then
            MessageBox.Show("Informó Número de Comprobante pero no ha informado Cuit en primer Comprobante !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox14.Text.Trim = "" And TextBox6.Text.Trim <> "" Then
            MessageBox.Show("Informó Número de Comprobante pero no ha informado Cuit en segundo Comprobante !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox15.Text.Trim = "" And TextBox9.Text.Trim <> "" Then
            MessageBox.Show("Informó Número de Comprobante pero no ha informado Cuit en tercer Comprobante !!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If


        If TextBox3.Text.Trim <> "" Then
            rsv_CpteAsoc_Cuit1 = TextBox13.Text.Trim.ToUpper
            rsv_CpteAsoc_Tipo1 = TextBox10.Text.Trim.ToUpper
            rsv_CpteAsoc_Letra1 = TextBox1.Text.Trim.ToUpper
            rsv_CpteAsoc_Pto1 = Val(TextBox2.Text.Trim)
            rsv_CpteAsoc_Nro1 = Val(TextBox3.Text.Trim)
        End If

        If TextBox6.Text.Trim <> "" Then
            rsv_CpteAsoc_Cuit2 = TextBox14.Text.Trim.ToUpper
            rsv_CpteAsoc_Tipo2 = TextBox11.Text.Trim.ToUpper
            rsv_CpteAsoc_Letra2 = TextBox4.Text.Trim.ToUpper
            rsv_CpteAsoc_Pto2 = Val(TextBox5.Text.Trim)
            rsv_CpteAsoc_Nro2 = Val(TextBox6.Text.Trim)
        End If

        If TextBox9.Text.Trim <> "" Then
            rsv_CpteAsoc_Cuit3 = TextBox15.Text.Trim.ToUpper
            rsv_CpteAsoc_Tipo3 = TextBox12.Text.Trim.ToUpper
            rsv_CpteAsoc_Letra3 = TextBox7.Text.Trim.ToUpper
            rsv_CpteAsoc_Pto3 = Val(TextBox8.Text.Trim)
            rsv_CpteAsoc_Nro3 = Val(TextBox9.Text.Trim)
        End If

        Me.Close()

    End Sub

    Private Sub boton_cancelar()
        inicializar_variables()
        Me.Close()
    End Sub

    Private Sub inicializar_variables()
        rsv_CpteAsoc_Tipo1 = "FA"
        rsv_CpteAsoc_Letra1 = "A"
        rsv_CpteAsoc_Pto1 = 0
        rsv_CpteAsoc_Nro1 = 0

        rsv_CpteAsoc_Tipo2 = "FA"
        rsv_CpteAsoc_Letra2 = "A"
        rsv_CpteAsoc_Pto2 = 0
        rsv_CpteAsoc_Nro2 = 0

        rsv_CpteAsoc_Tipo3 = "FA"
        rsv_CpteAsoc_Letra3 = "A"
        rsv_CpteAsoc_Pto3 = 0
        rsv_CpteAsoc_Nro3 = 0
    End Sub

    Private Sub Formulario_018_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call boton_confirmar()
        End If
        If e.KeyCode = Keys.F2 Then
            Call boton_cancelar()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call boton_salir()
    End Sub
    Private Sub boton_salir()
        inicializar_variables()
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call boton_confirmar()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call boton_cancelar()
    End Sub


End Class