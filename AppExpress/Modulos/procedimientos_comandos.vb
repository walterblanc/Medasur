Imports System.Data.OleDb
Imports System.Data.SqlClient

Imports System.Data.Common
Imports System
Imports System.IO
Imports System.Data

Imports System.Windows.Forms.Binding
 
Imports Microsoft.VisualBasic.FileSystem
Imports Microsoft.VisualBasic

Module procedimientos_comandos
    Public Sub cargar_combobox_con_parametros(ByRef Lista As ComboBox, ByVal Param As Integer)
        Try
            Using conn As New SqlConnection("data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'UsuarioDb'; password = '12345678'")

                Dim strComando As String = "Select * from Express_Parametros WHERE Param= " & Param & " And Numero <> 0 And Estado=0 And Bloqueado=0 Order by detalle"

                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If


                Dim adapter As SqlDataAdapter
                Dim data As DataSet

                adapter = New System.Data.SqlClient.SqlDataAdapter(strComando, conn)
                data = New DataSet
                adapter.Fill(data)

                Lista.DataSource = data.Tables(0)
                Lista.DisplayMember = "Detalle"
                Lista.ValueMember = "Numero"

                Lista.SelectedIndex = 0

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
End Module
