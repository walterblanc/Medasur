Public Class Formulario_003

    Private m_Tit As String
    Private m_Msg As String

    Public Sub New(ByVal v_Tit As String, ByVal v_Msg As String)
        InitializeComponent()
        m_Tit = v_Tit
        m_Msg = v_Msg
    End Sub
    Private Sub Formulario_003_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Label1.Text = m_Tit
        Label2.Text = m_Msg
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name
    End Sub

    Private Sub Boton_f1()
        rsv_Io_dialog = 1
        Me.Close()
    End Sub

    Private Sub Boton_f12()
        rsv_Io_dialog = 0
        Me.Close()
    End Sub

    Private Sub Formulario_003_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_f1()
        End If
        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call Boton_f12()
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_f1()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_f12()
    End Sub
End Class