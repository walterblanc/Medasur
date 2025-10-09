Imports System.Net.Mail
Imports System.Net.Mail.Attachment
Imports System.Data.OleDb.OleDbDataReader
Imports System.Data.OleDb.OleDbDataAdapter
Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Net


'artepropiolapampa@gmail.com
'Artepropio2025

'camilomercado25@gmail.com

'Contraseñas de aplicación
'kwco tssk khga gshm

Module procedimientos_mail
    Private Declare Function IsNetworkAlive Lib "SENSAPI.DLL" (ByRef lpdwFlags As Long) As Long

    Public Sub enviar_mail(ByVal eMail As String, ByVal eTitulo As String,
                                ByVal eTexto As String, ByVal eFile1 As String)
        Dim Ret As Byte = 1
        Try
            Dim xServidor As String = ""
            Dim xPuerto As String = ""
            Dim xCorreo As String = ""
            Dim xPass As String = ""

            Call retorna_parametros_correo(xServidor, xPuerto, xCorreo, xPass)

            If xServidor = "" Then
                Exit Sub
            End If

            If IsNetworkAlive(Ret) <> 0 Then
                If eFile1.Trim <> "" Then
                    Dim MyMailMsg As New MailMessage
                    Dim HostName As String = My.Computer.Name
                    Dim AddFile1 As New Mail.Attachment(eFile1)
                    '         Dim AddFile2 As New Mail.Attachment(eFile2)

                    MyMailMsg.From = New MailAddress(xCorreo)
                    MyMailMsg.To.Add(eMail)
                    MyMailMsg.Subject = eTitulo
                    MyMailMsg.Attachments.Add(AddFile1)
                    '      MyMailMsg.Attachments.Add(AddFile2)
                    MyMailMsg.Body = (eTexto)
                    Dim SMTP As New SmtpClient(xServidor) 'para enviar por Hotmail, SMTP de Gmail (smtp.gmail.com) veo que en tu codigo te falto agregar "smtp"
                    SMTP.Port = Convert.ToInt16(xPuerto)
                    SMTP.EnableSsl = True
                    SMTP.Credentials = New System.Net.NetworkCredential(xCorreo, xPass)
                    SMTP.Send(MyMailMsg)
                End If

            End If


        Catch ex As Exception
            MsgBox(ex.InnerException.ToString)

        End Try

    End Sub


    Private Sub retorna_parametros_correo(ByRef xServidor As String, ByRef xPuerto As String, ByRef xCorreo As String, _
                                          ByRef xPass As String)
        Dim eMail As String = ""
        Try
            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdSql As New OleDbCommand("Select * from Express_Servicio_Mail where Id=1", ConSql)
            Dim drSql As OleDbDataReader = cmdSql.ExecuteReader
            If drSql.HasRows Then 'Tiene filas
                If drSql.Read = True Then
                    xServidor = drSql("Servidor").ToString
                    xPuerto = drSql("Puerto").ToString
                    xCorreo = drSql("Correo").ToString
                    xPass = drSql("Clave").ToString
                End If
            End If
            drSql.Close()

        Catch ex As Exception
            MessageBox.Show("Error al conectar o recuperar lo datos :" & vbCrLf & _
                             ex.Message, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Sub

End Module
