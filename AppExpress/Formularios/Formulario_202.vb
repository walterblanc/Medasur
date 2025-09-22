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

Public Class Formulario_202

    Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
    Dim ConSql As New OleDbConnection(Conexion)

    Private Sub Formulario_202_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cargar_puntos_venta()
    End Sub

    Private Sub cargar_puntos_venta()
        Try

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            ComboBox1.Items.Clear()

            Dim cmdCombo As New OleDbCommand("Select * from Express_Puntos_de_ventas where (Estado=0) AND (Electronica=1) order by Punto", ConSql)
            Dim drCombo As OleDbDataReader = cmdCombo.ExecuteReader
            If drCombo.HasRows Then 'Tiene filas
                Do While drCombo.Read
                    ComboBox1.Items.Add(New ValueDescriptionPair(Val(drCombo("Punto").ToString), drCombo("Detalle").ToString))
                Loop
            End If
            ComboBox1.SelectedIndex = 0
            drCombo.Close()
        Catch ex As Exception

            MessageBox.Show("Error al conectar o recuperar lo datos :" & vbCrLf &
                             ex.Message, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try


    End Sub

    Private Sub Boton_f1()
        Dim Pto As Byte = CType(ComboBox1.SelectedItem, ValueDescriptionPair).Value
        Dim arg1 As String = ""

        Dim Path_Cert As String = ""
        Dim Path_Tickets As String = ""
        Dim Path_Envios As String = ""
        Dim Path_Respuestas As String = ""
        Dim Path_Consultas As String = ""
        Dim Llave As String = ""

        Call configuracion_factura_electronica(Path_Cert, Path_Tickets, Path_Envios, Path_Respuestas, Path_Consultas, Llave)

        Path_Cert = Path_Cert.Trim & "\" & CType(ComboBox1.SelectedItem, ValueDescriptionPair).Value & "\certificado.p12 -p "

        Path_Tickets = Path_Tickets.Trim & "\" & CType(ComboBox1.SelectedItem, ValueDescriptionPair).Value


        '        Dim s As String = "-s wsfe -c C:\OpenSSL-Win32\bin\certificado_laarena.p12 -p laarena -v on"
        'Dim s As String = "-s wsfe -c C:\OpenSSL-Win32\bin\certificado.p12 -p laarena -v on"
        '        Dim s As String = "-s wsfe -c " & rsv_Afip_Certif & "\certificado.p12 -p laarena -v on"
        Dim s As String = "-s wsfe -c " & Path_Cert & Llave & " -v on"

        ' Split string based on spaces.
        Dim words As String() = s.Split(New Char() {" "c})


        Dim objObtener_Ticket_Afip As Obtener_Ticket_Afip = New Obtener_Ticket_Afip

        arg1 = Obtener_Ticket_Afip.Obtener_Ticket_Afip_Main(words, Pto, Path_Tickets)

        If Val(arg1) = 0 Then
            MessageBox.Show("Ticket satisfactorio !!!!!!", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            MessageBox.Show("Problemas en la Solicitud de Ticket", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        End If

        Button5.Enabled = False


        rsv_Afip_Homolog = 1
        rsv_Afip_Homolog = homologacion_afip()

    End Sub
    Private Sub Boton_f12()
        Me.Close()
    End Sub
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_f1()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_f12()
    End Sub

    Private Sub Formulario_202_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_f1()
        End If

        If e.KeyCode = Keys.F12 Then
            Call Boton_f12()
        End If
    End Sub
End Class