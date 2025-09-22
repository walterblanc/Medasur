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

Public Class Formulario_201

    Private Sub Boton_Consultar_Servicios()

        Dim s As Boolean = state_service_afip()
        If s = True Then
            MessageBox.Show("Todos los Servicios Funcionando", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            MessageBox.Show("Problemas en Servicios Afip", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If
    End Sub

    Private Sub Formulario_201_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""

        RadioButton1.Checked = True

        rsv_Afip_Homolog = 1

        Call cargar_configuracion_afip()

        If CheckBox1.Checked = True Then
            rsv_Afip_Homolog = 1
        Else
            rsv_Afip_Homolog = 0
        End If

        If TextBox4.Text.Trim = "" Then
            MessageBox.Show("Problemas en Archivo Configuración Afip", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Button2.Enabled = False
            Button3.Enabled = False
            Button5.Enabled = False
        End If

    End Sub
    Private Sub cargar_configuracion_afip()
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If

        Dim Sql As String = "Select * from Express_Configuracion_Afip WHERE Id=1"

        Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
        Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
        If drRecordSet.HasRows Then 'Tiene filas
            If drRecordSet.Read Then

                If Val(drRecordSet("Homologacion").ToString) = 1 Then
                    CheckBox1.Checked = True
                Else
                    CheckBox1.Checked = False
                End If

                TextBox4.Text = drRecordSet("Certificados").ToString
                TextBox5.Text = drRecordSet("Tickets").ToString
                TextBox6.Text = drRecordSet("EnviosXml").ToString
                TextBox7.Text = drRecordSet("RespuestasXml").ToString
                TextBox8.Text = drRecordSet("ConsultasXml").ToString

            End If
        End If

        drRecordSet.Close()

    End Sub
    Private Sub Boton_Consultar()


        If TextBox1.Text.Trim = "" Then
            MessageBox.Show("Debe especificar punto de venta", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim r As String = ""
        TextBox3.Text = ""

        Dim Tipo As String = ""
        Dim cod_err As Byte = 0
        Dim msg_err As String = ""

        If TextBox2.Text.Trim.ToUpper = "A" Then
            If RadioButton1.Checked = True Then
                Tipo = "01"
            End If
            If RadioButton2.Checked = True Then
                Tipo = "02"
            End If
            If RadioButton3.Checked = True Then
                Tipo = "03"
            End If
        Else
            If RadioButton1.Checked = True Then
                Tipo = "06"
            End If
            If RadioButton2.Checked = True Then
                Tipo = "07"
            End If
            If RadioButton3.Checked = True Then
                Tipo = "08"
            End If
        End If

        Dim Pto As Byte = Val(TextBox1.Text)

        Dim Path_Cert As String = ""
        Dim Path_Tickets As String = ""
        Dim Path_Envios As String = ""
        Dim Path_Respuestas As String = ""
        Dim Path_Consultas As String = ""
        Dim Llave As String = ""

        Call configuracion_factura_electronica(Path_Cert, Path_Tickets, Path_Envios, Path_Respuestas, Path_Consultas, Llave)

        Path_Cert = Path_Cert.Trim & "\" & TextBox1.Text.Trim & "\certificado.p12 -p "
        Path_Tickets = Path_Tickets.Trim & "\" & TextBox1.Text.Trim

        r = consulta_ultimo_comprobante_afip(Pto, Tipo, cod_err, msg_err, Path_Tickets)

        If msg_err.Trim <> "" Then
            MessageBox.Show("Mensaje de Afip: " & msg_err, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        If cod_err = 0 Then
            Dim num As String = Formatea_Numero_Comprobante(Pto, r)
            TextBox3.Text = r
        Else
            TextBox3.Text = "err"
        End If

    End Sub
    Private Sub Boton_Eliminar()


        If TextBox1.Text.Trim = "" Then
            MessageBox.Show("Debe especificar punto de venta", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If

        Dim Path_Cert As String = ""
        Dim Path_Tickets As String = ""
        Dim Path_Envios As String = ""
        Dim Path_Respuestas As String = ""
        Dim Path_Consultas As String = ""
        Dim Llave As String = ""

        Call configuracion_factura_electronica(Path_Cert, Path_Tickets, Path_Envios, Path_Respuestas, Path_Consultas, Llave)

        Path_Cert = Path_Cert.Trim & "\" & TextBox1.Text.Trim & "\certificado.p12 -p "
        Path_Tickets = Path_Tickets.Trim & "\" & TextBox1.Text.Trim

        Dim sPath As String = Path_Tickets & "\ta.xml"

        If System.IO.File.Exists(sPath) Then

            My.Computer.FileSystem.DeleteFile(
                            sPath,
                            FileIO.UIOption.AllDialogs,
                            FileIO.RecycleOption.SendToRecycleBin,
                            FileIO.UICancelOption.DoNothing)

        End If
    End Sub
    Private Sub Boton_Salir()
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_Consultar
    End Sub

    Private Sub Formulario_201_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_Consultar()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_Eliminar()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_Consultar_Servicios()
        End If
        If e.KeyCode = Keys.F12 Then
            Call Boton_Salir
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Boton_Eliminar()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call Boton_Consultar_Servicios()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_Salir()
    End Sub
End Class