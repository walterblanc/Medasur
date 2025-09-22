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
Public Class Formulario_200

    Private Sub Button1_Click(sender As System.Object, e As System.EventArgs) Handles Button1.Click
        Try
            TextBox1.Text = ""
            With FolderBrowserDialog1

                .Reset() ' resetea
                .Description = " Seleccionar una carpeta para pasar la copia de seguridad "
                ' Path " Mis documentos " este es que estara seleccionado por defecto, puedes cambiarlo
                .SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                .ShowNewFolderButton = True
                '.RootFolder = Environment.SpecialFolder.Desktop
                '.RootFolder = Environment.SpecialFolder.StartMenu

                Dim ret As DialogResult = .ShowDialog ' abre el diálogo

                ' si se presionó el botón aceptar ...
                If ret = Windows.Forms.DialogResult.OK Then
                    'Dim ruta As ObjectModel.ReadOnlyCollection(Of String)
                    TextBox1.Text = .SelectedPath
                End If

                .Dispose()

            End With
        Catch oe As Exception
            MsgBox(oe.Message, MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub Button2_Click(sender As System.Object, e As System.EventArgs) Handles Button2.Click
        Try
            TextBox2.Text = ""
            With FolderBrowserDialog1

                .Reset() ' resetea
                .Description = " Seleccionar una carpeta para pasar la copia de seguridad "
                ' Path " Mis documentos " este es que estara seleccionado por defecto, puedes cambiarlo
                .SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                .ShowNewFolderButton = True
                '.RootFolder = Environment.SpecialFolder.Desktop
                '.RootFolder = Environment.SpecialFolder.StartMenu

                Dim ret As DialogResult = .ShowDialog ' abre el diálogo

                ' si se presionó el botón aceptar ...
                If ret = Windows.Forms.DialogResult.OK Then
                    'Dim ruta As ObjectModel.ReadOnlyCollection(Of String)
                    TextBox2.Text = .SelectedPath
                End If

                .Dispose()

            End With
        Catch oe As Exception
            MsgBox(oe.Message, MsgBoxStyle.Critical)
        End Try


    End Sub

    Private Sub Button3_Click(sender As System.Object, e As System.EventArgs) Handles Button3.Click
        Try
            TextBox3.Text = ""
            With FolderBrowserDialog1

                .Reset() ' resetea
                .Description = " Seleccionar una carpeta para pasar la copia de seguridad "
                ' Path " Mis documentos " este es que estara seleccionado por defecto, puedes cambiarlo
                .SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                .ShowNewFolderButton = True
                '.RootFolder = Environment.SpecialFolder.Desktop
                '.RootFolder = Environment.SpecialFolder.StartMenu

                Dim ret As DialogResult = .ShowDialog ' abre el diálogo

                ' si se presionó el botón aceptar ...
                If ret = Windows.Forms.DialogResult.OK Then
                    'Dim ruta As ObjectModel.ReadOnlyCollection(Of String)
                    TextBox3.Text = .SelectedPath
                End If

                .Dispose()

            End With
        Catch oe As Exception
            MsgBox(oe.Message, MsgBoxStyle.Critical)
        End Try


    End Sub
    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
  
    Private Sub Formulario_200_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
        TextBox4.Text = ""
        TextBox5.Text = ""
        TextBox6.Text = ""
        cargar_datos_iniciales()
    End Sub
    Private Sub cargar_datos_iniciales()
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Open Then
                ConSql.Close()
            End If
            ConSql.Open()


            Dim cmdTemp As New OleDbCommand("Select * from Express_Configuracion_Afip WHERE (Id = 1) ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    If Val(drTemp("Homologacion").ToString()) = 1 Then
                        CheckBox1.Checked = True
                    Else
                        CheckBox1.Checked = False
                    End If

                    TextBox1.Text = drTemp("Certificados").ToString()
                    TextBox2.Text = drTemp("Tickets").ToString()
                    TextBox3.Text = drTemp("EnviosXml").ToString()
                    TextBox4.Text = drTemp("Llave").ToString()
                    TextBox5.Text = drTemp("RespuestasXml").ToString()
                    TextBox6.Text = drTemp("ConsultasXml").ToString()
                End If
            End If
            drTemp.Close()
            ConSql.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try
    End Sub



    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        Try
            TextBox5.Text = ""
            With FolderBrowserDialog1

                .Reset() ' resetea
                .Description = " Seleccionar una carpeta para pasar la copia de seguridad "
                ' Path " Mis documentos " este es que estara seleccionado por defecto, puedes cambiarlo
                .SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                .ShowNewFolderButton = True
                '.RootFolder = Environment.SpecialFolder.Desktop
                '.RootFolder = Environment.SpecialFolder.StartMenu

                Dim ret As DialogResult = .ShowDialog ' abre el diálogo

                ' si se presionó el botón aceptar ...
                If ret = Windows.Forms.DialogResult.OK Then
                    'Dim ruta As ObjectModel.ReadOnlyCollection(Of String)
                    TextBox5.Text = .SelectedPath
                End If

                .Dispose()

            End With
        Catch oe As Exception
            MsgBox(oe.Message, MsgBoxStyle.Critical)
        End Try


    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        Try
            TextBox6.Text = ""
            With FolderBrowserDialog1

                .Reset() ' resetea
                .Description = " Seleccionar una carpeta para pasar la copia de seguridad "
                ' Path " Mis documentos " este es que estara seleccionado por defecto, puedes cambiarlo
                .SelectedPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
                .ShowNewFolderButton = True
                '.RootFolder = Environment.SpecialFolder.Desktop
                '.RootFolder = Environment.SpecialFolder.StartMenu

                Dim ret As DialogResult = .ShowDialog ' abre el diálogo

                ' si se presionó el botón aceptar ...
                If ret = Windows.Forms.DialogResult.OK Then
                    'Dim ruta As ObjectModel.ReadOnlyCollection(Of String)
                    TextBox6.Text = .SelectedPath
                End If

                .Dispose()

            End With
        Catch oe As Exception
            MsgBox(oe.Message, MsgBoxStyle.Critical)
        End Try


    End Sub

    Private Sub Boton_f1()
        If TextBox1.Text.Trim.Length = 0 Then
            MessageBox.Show("No especifico Ruta de Certificados", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox2.Text.Trim.Length = 0 Then
            MessageBox.Show("No especifico Ruta de Tickets", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox3.Text.Trim.Length = 0 Then
            MessageBox.Show("No especifico Ruta de Envios XML", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox5.Text.Trim.Length = 0 Then
            MessageBox.Show("No especifico Ruta de Respuestas XML", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If TextBox6.Text.Trim.Length = 0 Then
            MessageBox.Show("No especifico Ruta de Consultas XML", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        If TextBox4.Text.Trim.Length = 0 Then
            MessageBox.Show("No especifico Llave Certificado", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        Try

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim x1 As Integer = 0
            Dim x2 As String = ""
            Dim x3 As String = ""
            Dim x4 As String = ""
            Dim x5 As String = ""
            Dim x6 As String = ""
            Dim x7 As String = ""

            If CheckBox1.Checked = True Then
                x1 = 1
            End If

            x2 = TextBox1.Text.Trim
            x3 = TextBox2.Text.Trim
            x4 = TextBox3.Text.Trim
            x5 = TextBox4.Text.Trim
            x6 = TextBox5.Text.Trim
            x7 = TextBox6.Text.Trim

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Open Then
                ConSql.Close()
            End If
            ConSql.Open()

            Dim Sql As String = ""
            Sql = "Update Express_Configuracion_afip Set Homologacion=" & x1 & ",Certificados='" & x2 & "',Tickets='" & x3 & "',EnviosXml='" & x4 & "',Llave='" & x5 & "',RespuestasXml='" & x4 & "',ConsultasXml='" & x4 & "',"
            Sql = Sql & "Ua=" & j1 & ",Ha='" & j3 & "',Fa='" & j2 & "' WHERE ID=1"

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

            ConSql.Close()

            Me.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub Formulario_200_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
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
End Class