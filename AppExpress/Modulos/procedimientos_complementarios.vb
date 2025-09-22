Imports System.Data.SqlClient
Imports System.Data.OleDb
Module procedimientos_complementarios
    Dim con As OleDbConnection
    Dim da As OleDbDataAdapter
    Dim ds As DataSet
    Private Sub ImportDataFromExcel(excelFilePath As String)

        Dim ssqltable As String = "Temporal"

        Dim myexceldataquery As String = "SELECT * FROM [Sheet1$]"

        Try

            Dim sExcelConnectionstring As String = (Convert.ToString("Provider = Microsoft.ACE.OLEDB.12.0;Data Source=") & excelFilePath) + ";Extended Properties=Excel 12.0"


            ' Dim sExcelConnectionstring As String = "Provider=Microsoft.Jet.OLEDB.4.0;" & "Data Source=" + excelFilePath + ";Extended Properties=""Excel 8.0;HDR=YES;"""

            Dim sSqlConnectionstring As String = "data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'UsuarioDb'; password = '12345678'"

            Dim sclearsql As String = Convert.ToString("delete from ") & ssqltable
            Dim sqlconn As New SqlConnection(sSqlConnectionstring)
            Dim sqlcmd As New SqlCommand(sclearsql, sqlconn)
            sqlconn.Open()
            sqlcmd.ExecuteNonQuery()
            sqlconn.Close()

            Dim oledbconn As New OleDbConnection(sExcelConnectionstring)
            Dim oledbcmd As New OleDbCommand(myexceldataquery, oledbconn)
            oledbconn.Open()
            Dim dr As OleDbDataReader = oledbcmd.ExecuteReader()
            Dim bulkcopy As New SqlBulkCopy(sSqlConnectionstring)
            bulkcopy.DestinationTableName = ssqltable

            While dr.Read()
                bulkcopy.WriteToServer(dr)
            End While

            dr.Close()

            oledbconn.Close()
            MsgBox(" Excel File Imported Successfully !", MsgBoxStyle.Information, "Import Excel File")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try

    End Sub

    Public Sub excelToTableSqlServer()

        Dim Excelfilename As New OpenFileDialog
        With Excelfilename
            .Filter = "All Files |*.*| Excel Files |*.xlsx"
            .Title = "Import data from Excel file"
        End With


        If Excelfilename.ShowDialog() = Windows.Forms.DialogResult.OK Then
            ImportDataFromExcel(Excelfilename.FileName)
        End If
    End Sub

 
End Module
