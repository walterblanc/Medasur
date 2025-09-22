Imports System.Data.OleDb
Imports System.Data.SqlClient

Imports System.Data.Common
Imports System
Imports System.IO
Imports System.Data

Imports System.Windows.Forms.Binding

Imports Microsoft.VisualBasic.FileSystem
Imports Microsoft.VisualBasic
Module procedimientos_almacenados
    Public Sub Sp_Saldo_clientes_CuentaCorriente(ByVal xCuenta As Double, ByVal xFecha1 As String, ByVal xFecha2 As String,
                                                 ByVal xTipo As Byte, ByRef xSaldoDebito As Double, ByRef xSaldoCredito As Double, ByRef xSaldo As Double)

        Try
            Using conn As New SqlConnection("data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'UsuarioDb'; password = '12345678'")


                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If

                xSaldoDebito = 0
                xSaldoCredito = 0
                xSaldo = 0

                Dim cmd As New SqlCommand("sp_Express_Clientes_saldos", conn)
                cmd.CommandType = CommandType.StoredProcedure

                cmd.Parameters.Clear()

                cmd.Parameters.AddWithValue("@Cuenta", xCuenta)
                cmd.Parameters.AddWithValue("@Fecha1", xFecha1)
                cmd.Parameters.AddWithValue("@Fecha2", xFecha2)
                cmd.Parameters.AddWithValue("@Tipo", xTipo)

                cmd.Parameters.Add("@SaldoDebito", SqlDbType.Float).Direction = ParameterDirection.Output
                cmd.Parameters.Add("@SaldoCredito", SqlDbType.Float).Direction = ParameterDirection.Output
                cmd.Parameters.Add("@Saldo", SqlDbType.Float).Direction = ParameterDirection.Output

                cmd.ExecuteReader()


                Dim value1 As Object = cmd.Parameters("@SaldoDebito").Value
                If value1 IsNot DBNull.Value Then
                    xSaldoDebito = CDbl(cmd.Parameters("@SaldoDebito").Value)
                End If

                Dim value2 As Object = cmd.Parameters("@SaldoCredito").Value
                If value2 IsNot DBNull.Value Then
                    xSaldoCredito = CDbl(cmd.Parameters("@SaldoCredito").Value)
                End If

                Dim value3 As Object = cmd.Parameters("@Saldo").Value
                If value3 IsNot DBNull.Value Then
                    xSaldo = CDbl(cmd.Parameters("@Saldo").Value)
                End If

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

End Module
