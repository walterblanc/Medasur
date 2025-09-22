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

Public Class Formulario_017

    Private Sub Formulario_017_Load(sender As Object, e As System.EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
        inicializo_campos_pantalla()
    End Sub
    Private Sub inicializo_campos_pantalla()
        DateTimePicker1.Value = Now.Date
    End Sub
    Private Sub Formulario_013_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call boton_reporte()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call boton_salir()
    End Sub
    Private Sub boton_salir()
        Me.Close()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call boton_reporte
    End Sub
    Private Sub boton_reporte()
        Dim f1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate)


        Dim op1 As Byte = 0
        Dim op2 As Byte = 0

        If CheckBox1.Checked = True Then
            op1 = 1
        End If
        If CheckBox2.Checked = True Then
            op2 = 1
        End If

        Call Reporte_Saldos_Clientes(f1, op1, op2)
    End Sub
End Class