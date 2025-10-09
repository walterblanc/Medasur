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
Public Class Formulario_022

    Private Sub Formulario_022_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
    End Sub

    Private Sub Formulario_022_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_f1()
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_f2()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_f3()
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_f4()
        End If
        If e.KeyCode = Keys.F5 Then
            Call Boton_f5()
        End If
        If e.KeyCode = Keys.F6 Then
            Call Boton_f6()
        End If
        If e.KeyCode = Keys.F7 Then
            Call Boton_f7()
        End If
        If e.KeyCode = Keys.F8 Then
            Call Boton_f8()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call Boton_f12()
        End If

    End Sub

    Private Sub Boton_f1()
        Dim Formulario_open1 As New Formulario_043()
        Formulario_open1.ShowDialog()
    End Sub

    Private Sub Boton_f2()
        Dim Formulario_open1 As New Formulario_025()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f3()
        Dim Formulario_open1 As New Formulario_023()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f4()
        Dim Formulario_open1 As New Formulario_024()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f5()
        Dim Formulario_open1 As New Formulario_202()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f6()
        Dim Formulario_open1 As New Formulario_042()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f7()
        Dim Formulario_open1 As New Formulario_029(1)
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f8()
        Dim Formulario_open1 As New Formulario_029(2)
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f12()
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_f12()
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_f2()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Call Boton_f3()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call Boton_f4()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call Boton_f5()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Call Boton_f6()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Call Boton_f7
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Call Boton_f8()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call Boton_f1()
    End Sub
End Class