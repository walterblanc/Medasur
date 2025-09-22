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
Public Class Formulario_015

    Private Sub Formulario_015_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
        TextBox11.Text = ""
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

    Private Sub Boton_f9()
        rsv_Seleccion_String = ""
        Dim Formulario_open1 As New Formulario_016(1)
        Formulario_open1.ShowDialog()
        TextBox11.Text = rsv_Seleccion_String
    End Sub

    Private Sub Formulario_015_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_f1()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_f2()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_f3()
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_f4()
        End If


        If e.KeyCode = Keys.F9 Then
            Call Boton_f9()
        End If
        If e.KeyCode = Keys.F5 Then
            Call Boton_f5()
        End If

        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call Boton_f12()
        End If

    End Sub
    Private Sub Boton_f1()
        Dim Formulario_open1 As New Formulario_016(0)
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f2()
        If TextBox11.Text.Trim = "" Then
            Exit Sub
        End If

        Dim xCliente As Double = Val(TextBox11.Text.Trim)
        Dim xF1 As String = "01/01/2020"

        Dim fecha_calculada As String = ultimos_x_registros_cuentaCorriente(xCliente, 20)
        If fecha_calculada <> "" Then
            xF1 = fecha_calculada
            Dim fec As Date = CDate(xF1)
            fec = fec.AddDays(1)
            xF1 = FormatDateTime(fec, DateFormat.ShortDate)
        End If

        Dim xF2 As String = FormatDateTime(Now.Date, DateFormat.ShortDate)
        Dim xImpresora As String = rsv_Impresora_Termica.Trim

        If CDate(xF1) > CDate(xF2) Then
            xF1 = xF2
        End If

        Call Reporte_Resumen_Reducido(xCliente, xF1, xF2, xImpresora)
    End Sub
    Private Sub Boton_f3()
        If TextBox11.Text.Trim = "" Then
            Exit Sub
        End If

        Dim xCliente As Double = Val(TextBox11.Text.Trim)
        Dim xF1 As String = "01/01/2020"

        Dim xMes As String = Date.Now.Month
        xMes = xMes.PadLeft(2)
        xMes = xMes.Replace(" ", "0")


        xF1 = "01/" & xMes & "/" & Year(Date.Now)

        Dim xF2 As String = FormatDateTime(Now.Date, DateFormat.ShortDate)
        Dim xImpresora As String = rsv_Impresora_Termica.Trim

        If CDate(xF1) > CDate(xF2) Then
            xF1 = xF2
        End If

        Call Reporte_Resumen_Reducido(xCliente, xF1, xF2, xImpresora)
    End Sub

    Private Sub Boton_f4()
        If TextBox11.Text.Trim = "" Then
            Exit Sub
        End If

        Dim xCliente As Double = Val(TextBox11.Text.Trim)
        Dim xF1 As String = "01/01/2020"

        Dim x1_Mes As Byte = Date.Now.Month - 1
        Dim x1_Anio As Integer = Year(Date.Now)

        If x1_Mes = 0 Then
            x1_Mes = 12
            x1_Anio = x1_Anio - 1
        End If

        Dim xMes As String = x1_Mes
        xMes = xMes.PadLeft(2)
        xMes = xMes.Replace(" ", "0")


        xF1 = "01/" & xMes & "/" & x1_Anio.ToString

        Dim xF2 As String = FormatDateTime(Now.Date, DateFormat.ShortDate)
        Dim xImpresora As String = rsv_Impresora_Termica.Trim

        If CDate(xF1) > CDate(xF2) Then
            xF1 = xF2
        End If

        Call Reporte_Resumen_Reducido(xCliente, xF1, xF2, xImpresora)
    End Sub

    'Private Function ultimos_x_registros_cuentaCorriente(ByVal xCliente As Double, ByVal xCanReg As Integer) As String
    '    Dim r As String = ""
    '    Try
    '        Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
    '        Dim ConSql As New OleDbConnection(Conexion)

    '        If ConSql.State = ConnectionState.Closed Then
    '            ConSql.Open()
    '        End If

    '        Dim InsSql As String = "Select TOP " & xCanReg.ToString.Trim & " * from Express_CuentaCorriente_Clientes Where Cliente=" & xCliente & " And Estado=0 order by Fecha desc "

    '        Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
    '        Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


    '        If drBuscar.HasRows Then 'Tiene filas
    '            Do While drBuscar.Read
    '                r = FormatDateTime(drBuscar("Fecha").ToString, DateFormat.ShortDate)
    '            Loop
    '        End If

    '        drBuscar.Close()

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    Finally
    '        ultimos_x_registros_cuentaCorriente = r
    '    End Try

    'End Function
    Private Sub Boton_f5()
        Dim Formulario_open1 As New Formulario_017()
        Formulario_open1.ShowDialog()
    End Sub

    Private Sub Boton_f12()
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_f12()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Boton_f1()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_f2()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call Boton_f5()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call Boton_f3()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call Boton_f4()
    End Sub
End Class