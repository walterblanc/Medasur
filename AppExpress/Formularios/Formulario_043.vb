Imports System.Data.OleDb
Public Class Formulario_043


    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()
    End Sub

    Private Sub Formulario_043_Load(sender As Object, e As EventArgs) Handles Me.Load
        DateTimePicker1.Value = Date.Now
        DateTimePicker2.Value = Date.Now
        TextBox1.Text = ""
        CheckBox1.Checked = True
        CheckBox2.Checked = True
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Try
            TextBox1.Text = ""
            If FolderBrowserDialog1.ShowDialog() = DialogResult.OK Then
                TextBox1.Text = FolderBrowserDialog1.SelectedPath
            End If
        Catch oe As Exception
            MsgBox(oe.Message, MsgBoxStyle.Critical)
        End Try

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If TextBox1.Text.Trim = "" Then
            MessageBox.Show("Debe especificar ruta de generación de Archivo !!! ", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim f1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate) '10/01/2009
        Dim f2 As String = FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate) '10/01/2009

        If CheckBox1.Checked = True Then
            Call Generar_Excel_Rendicion(f1, f2, TextBox1.Text)
        End If

        If CheckBox2.Checked = True Then
            Call Generar_Excel_Rendicion_Comprobante(f1, f2, TextBox1.Text)
        End If

    End Sub
End Class