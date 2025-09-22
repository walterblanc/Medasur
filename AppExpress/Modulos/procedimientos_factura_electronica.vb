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
Imports System.Windows.Forms
Module procedimientos_factura_electronica

    Public Sub configuracion_factura_electronica(ByRef Path_Cert As String, ByRef Path_Tickets As String, _
                                                 ByRef Path_Envios As String, ByRef Path_Respuestas As String, _
                                                 ByRef Path_Consultas As String, ByRef Llave As String)
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If


            Dim cmdTemp As New OleDbCommand("Select * from Express_Configuracion_Afip WHERE Id=1", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Path_Cert = drTemp("Certificados").ToString.Trim
                    Path_Envios = drTemp("EnviosXml").ToString.Trim
                    Path_Respuestas = drTemp("RespuestasXml").ToString.Trim
                    Path_Consultas = drTemp("ConsultasXml").ToString.Trim
                    Path_Tickets = drTemp("Tickets").ToString.Trim
                    Llave = drTemp("Llave").ToString.Trim
                End If
            End If
            drTemp.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try
    End Sub
    Public Function fecha_expir_ticket(ByVal pto As Integer) As Boolean
        Dim r As Boolean = False
        Dim tic As String = ""
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If


            Dim cmdTemp As New OleDbCommand("Select * from Express_AfipToken WHERE (Punto=" & pto & ") ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then

                    Dim h1 As DateTime = drTemp("GenerTime").ToString
                    Dim h2 As DateTime = drTemp("ExpirTime").ToString

                    tic = drTemp("Ticket").ToString.Trim

                    Dim h3 As DateTime = Now

                    If h3 > h1 And h3 < h2 Then
                        r = True
                    End If
                End If
            End If
            drTemp.Close()
            ConSql.Close()

            If tic <> "" Then
                Call actualizo_ticket_pto_venta(tic, pto)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            fecha_expir_ticket = r
        End Try
    End Function

    Private Sub actualizo_ticket_pto_venta(ByVal tic As String, ByVal Pto As Integer)

        Dim Path_Cert As String = ""
        Dim Path_Tickets As String = ""
        Dim Path_Envios As String = ""
        Dim Path_Respuestas As String = ""
        Dim Path_Consultas As String = ""
        Dim Llave As String = ""

        Call configuracion_factura_electronica(Path_Cert, Path_Tickets, Path_Envios, Path_Respuestas, Path_Consultas, Llave)

        Path_Tickets = Path_Tickets.Trim & "\" & Pto.ToString

        Dim File_Ticket As String = Path_Tickets & "\" & "TA.XML"

        If System.IO.File.Exists(File_Ticket) Then
            My.Computer.FileSystem.DeleteFile(File_Ticket)
        End If

        Dim ruta As String = File_Ticket

        Dim escritor As StreamWriter
        escritor = File.AppendText(ruta)
        escritor.Write(tic)
        escritor.Flush()
        escritor.Close()
    End Sub
    Public Function homologacion_afip() As Byte
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        Dim r As Byte = 0

        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * from Express_Configuracion_Afip WHERE Id=1"

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    If Val(drRecordSet("Homologacion").ToString) = 1 Then
                        r = 1
                    Else
                        r = 0
                    End If
                End If
            End If

            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            homologacion_afip = r
        End Try

    End Function



End Module
