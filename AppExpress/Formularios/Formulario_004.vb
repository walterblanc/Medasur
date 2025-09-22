Public Class Formulario_004


    Private Sub Formulario_004_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
    End Sub

    Private Sub Formulario_004_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_f1
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_f2
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_f3
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_f4
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call Boton_f12()
        End If

    End Sub
    Private Sub Boton_f1()
        Dim Formulario_open1 As New Formulario_200()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f2()
        Dim Formulario_open1 As New Formulario_201()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f3()
        Dim Formulario_open1 As New Formulario_202()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f4()
        Dim Formulario_open1 As New Formulario_203()
        Formulario_open1.ShowDialog()
    End Sub
    Private Sub Boton_f12()
        Me.Close()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_f12()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim Formulario_open1 As New Formulario_200()
        Formulario_open1.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim Formulario_open1 As New Formulario_201()
        Formulario_open1.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim Formulario_open1 As New Formulario_202()
        Formulario_open1.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Formulario_open1 As New Formulario_203()
        Formulario_open1.ShowDialog()
    End Sub
End Class