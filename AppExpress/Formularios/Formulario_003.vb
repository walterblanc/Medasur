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
Public Class Formulario_003
    Dim Intentos As Byte
    Dim HabilitaCambio As Boolean
    Dim ErrorEnCambio As Boolean


    Private Sub Formulario_003_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        rsv_CambioClaveRealizado = False
        TextBox1.Text = ""
        TextBox2.Text = ""
        TextBox3.Text = ""
    End Sub
#Region "TextBoxes"
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox2_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox2.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox3_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox3.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
#End Region

    Private Sub BtnAceptar_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnAceptar.Click
        ErrorProvider1.SetError(Me.TextBox1, "")
        ErrorProvider1.SetError(Me.TextBox2, "")
        ErrorProvider1.SetError(Me.TextBox3, "")
        Dim error_provid As Boolean
        error_provid = False

        HabilitaCambio = False

        If TextBox1.Text.Trim.Length = 0 Then
            MessageBox.Show("Debe especificar palabra clave anterior.", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ErrorProvider1.SetError(Me.TextBox1, "Debe especificar palabra clave anterior.")
            error_provid = True
            Exit Sub
        End If
        If TextBox2.Text.Trim.Length = 0 Then
            MessageBox.Show("Debe especificar la nueva palabra clave.", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ErrorProvider1.SetError(Me.TextBox2, "Debe especificar la nueva palabra clave.")
            error_provid = True
            Exit Sub
        End If
        If TextBox3.Text.Trim.Length = 0 Then
            MessageBox.Show("Debe especificar la clave nueva en repetir clave", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ErrorProvider1.SetError(Me.TextBox3, "Debe especificar la clave nueva en repetir clave")
            error_provid = True
            Exit Sub
        End If
        If TextBox2.Text.Trim <> TextBox3.Text.Trim Then
            MessageBox.Show("La palabra clave nueva es diferente a la ingresada en repetir clave", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ErrorProvider1.SetError(Me.TextBox2, "La palabra clave nueva es diferente a la ingresada en repetir clave")
            error_provid = True
            Exit Sub
        End If
        If TextBox1.Text.Trim = TextBox3.Text.Trim Then
            MessageBox.Show("La palabra clave nueva es igual a la palabra clave anterior", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)
            ErrorProvider1.SetError(Me.TextBox3, "La palabra clave nueva es igual a la palabra clave anterior")
            error_provid = True
            Exit Sub
        End If

        validacionUsuario()
        If HabilitaCambio = False Then
            MessageBox.Show("La palabra clave anterior no coincide. Intente nuevamente", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        ErrorEnCambio = True
        aplicaCambio()
        If ErrorEnCambio = False Then
            Me.Close()
            rsv_CambioClaveRealizado = True
        End If
    End Sub
    Private Sub validacionUsuario()
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If


            Dim InsSql As String = ""

            InsSql = "Select CambioInicial,Estado, Validacion,Password,HoraDesde,HoraHasta,"
            InsSql = InsSql & "Cambio,FechaDeModificacion,DiasDeCambio "
            InsSql = InsSql & "from Express_Usuarios Where CodigoUsuario = " & rsv_Usuario & " "

            Dim cmdUser As New OleDbCommand(InsSql, ConSql)
            Dim drUser As OleDbDataReader = cmdUser.ExecuteReader
            If drUser.Read = True Then
                Dim fechaHoy As String
                'Dim formatoFecha As String
                Dim horaActual As String
                Dim claveIngresada As String

                claveIngresada = encriptarDesencriptar(TextBox3.Text.Trim, "ad2et41fTbh389rTO", False)
                fechaHoy = Today.ToString
                fechaHoy = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
                horaActual = TimeOfDay.ToString("hh:mm:ss")
                If claveIngresada <> drUser("Password").ToString Then
                    HabilitaCambio = True
                End If
            End If
            drUser.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Private Sub aplicaCambio()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim x1 As Integer
            Dim x2 As String
            Dim x3 As String
            Dim x4 As String
            Dim x5 As String

            x4 = encriptarDesencriptar(TextBox1.Text.Trim, "ad2et41fTbh389rTO", False)
            x5 = encriptarDesencriptar(TextBox3.Text.Trim, "ad2et41fTbh389rTO", False)

            x1 = rsv_Usuario
            x2 = Today.ToString
            x2 = FormatDateTime(x2, DateFormat.ShortDate) '10/01/2009
            x3 = TimeOfDay.ToString("hh:mm:ss")

            Dim InsSql As String = ""
            InsSql = "Insert into Express_Usuarios_log_claves (Usuario,FechaDeCambio,HoraDeCambio,ClaveAnterior,ClaveNueva) Values ("
            InsSql = InsSql & " " & x1 & ",'" & x2 & "','" & x3 & "','" & x4 & "','" & x5 & "') "

            Dim cmdConectar As New OleDbCommand(InsSql, ConSql)
            cmdConectar.ExecuteNonQuery()
            cmdConectar.Dispose()

            InsSql = "Update Express_Usuarios set Password = '" & x5 & "',FechaDeModificacion= '" & x2 & "',CambioInicial=0 "
            InsSql = InsSql & "Where CodigoUsuario = " & x1 & ""
            Dim cmdConectar1 As New OleDbCommand(InsSql, ConSql)
            cmdConectar1.ExecuteNonQuery()
            cmdConectar1.Dispose()

            ErrorEnCambio = False


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Private Function encriptarDesencriptar(ByVal Word As String, ByVal Key As String, _
                  ByVal Mode As Boolean) As String
        Dim w As Long
        Dim k As Long
        Dim p As Long
        Dim j As Long
        Dim NuChr As Long
        Dim Cd As String
        Dim Kd As String
        Dim Rd As String

        Rd = ""
        ' Cantidad de caracteres...
        w = Len(Word)
        k = Len(Key)
        ' Modalidad de Encripción...
        If Mode = False Then
            For j = 1 To w
                Cd = Mid(Word, j, 1)
                If p = k Then p = 0
                p = p + 1
                Kd = Mid(Key, p, 1)
                NuChr = Asc(Cd) + Asc(Kd)
                If NuChr > 255 Then
                    NuChr = NuChr - 255
                End If
                Rd = Rd & Chr(NuChr)
            Next
        End If
        ' Modalidad de Dencripción...
        If Mode = True Then
            For j = 1 To w
                Cd = Mid(Word, j, 1)
                If p = k Then p = 0
                p = p + 1
                Kd = Mid(Key, p, 1)
                NuChr = Asc(Cd) - Asc(Kd)
                If NuChr < 0 Then
                    NuChr = NuChr + 255
                End If
                Rd = Rd & Chr(NuChr)
            Next
        End If
        encriptarDesencriptar = Rd
    End Function

    Private Sub BtnSalir_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles BtnSalir.Click
        Me.Close()
    End Sub
End Class