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

Public Class Formulario_203

    Private Sub Formulario_203_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        TextBox2.Text = "A"
        TextBox4.Text = "B"

        TextBox3.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        TextBox7.Text = ""
        TextBox8.Text = ""
        TextBox9.Text = ""

        Label6.Text = ""

        cargar_puntos_venta()

        rsv_Afip_Homolog = 1

        Call cargar_configuracion_afip()

        If CheckBox1.Checked = True Then
            rsv_Afip_Homolog = 1
        Else
            rsv_Afip_Homolog = 0
        End If

    End Sub
    Private Sub cargar_puntos_venta()
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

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

            End If
        End If

        drRecordSet.Close()

    End Sub
    Private Sub Boton_f1()

        Dim Pto As Byte = CType(ComboBox1.SelectedItem, ValueDescriptionPair).Value


        Dim Path_Cert As String = ""
        Dim Path_Tickets As String = ""
        Dim Path_Envios As String = ""
        Dim Path_Respuestas As String = ""
        Dim Path_Consultas As String = ""
        Dim Llave As String = ""

        Call configuracion_factura_electronica(Path_Cert, Path_Tickets, Path_Envios, Path_Respuestas, Path_Consultas, Llave)

        Path_Cert = Path_Cert.Trim & "\" & Pto & "\certificado.p12 -p "
        Path_Tickets = Path_Tickets.Trim & "\" & Pto

        Dim r As String = ""

        Dim Tipo As String = ""
        Dim cod_err As Byte = 0
        Dim msg_err As String = ""
        Dim num As String = ""

        Label6.Text = ""

        'Factura A 
        r = consulta_ultimo_comprobante_afip(Pto, "01", cod_err, msg_err, Path_Tickets)
        If msg_err.Trim <> "" Then
            Label6.Text = msg_err
            Exit Sub
        End If
        num = Formatea_Numero_Comprobante(Pto, r)
        TextBox3.Text = num

        'Nota de Debito A 
        r = consulta_ultimo_comprobante_afip(Pto, "02", cod_err, msg_err, Path_Tickets)
        If msg_err.Trim <> "" Then
            Label6.Text = msg_err
            Exit Sub
        End If
        num = Formatea_Numero_Comprobante(Pto, r)
        TextBox5.Text = num

        'Nota de Credito A 
        r = consulta_ultimo_comprobante_afip(Pto, "03", cod_err, msg_err, Path_Tickets)
        If msg_err.Trim <> "" Then
            Label6.Text = msg_err
            Exit Sub
        End If
        num = Formatea_Numero_Comprobante(Pto, r)
        TextBox6.Text = num


        'Factura B 
        r = consulta_ultimo_comprobante_afip(Pto, "06", cod_err, msg_err, Path_Tickets)
        If msg_err.Trim <> "" Then
            Label6.Text = msg_err
            Exit Sub
        End If
        num = Formatea_Numero_Comprobante(Pto, r)
        TextBox7.Text = num

        'Nota de Debito B
        r = consulta_ultimo_comprobante_afip(Pto, "07", cod_err, msg_err, Path_Tickets)
        If msg_err.Trim <> "" Then
            Label6.Text = msg_err
            Exit Sub
        End If
        num = Formatea_Numero_Comprobante(Pto, r)
        TextBox8.Text = num

        'Nota de Credito B
        r = consulta_ultimo_comprobante_afip(Pto, "08", cod_err, msg_err, Path_Tickets)
        If msg_err.Trim <> "" Then
            Label6.Text = msg_err
            Exit Sub
        End If
        num = Formatea_Numero_Comprobante(Pto, r)
        TextBox9.Text = num


    End Sub


    Private Sub Formulario_203_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_f1()
        End If

        If e.KeyCode = Keys.F12 Then
            Call Boton_f12()
        End If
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
End Class