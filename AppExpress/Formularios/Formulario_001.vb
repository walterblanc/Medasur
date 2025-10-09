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
Imports System.Globalization

Public Class Formulario_001

    Dim Intentos As Byte = 0
    Private Sub Formulario_001_Load(sender As Object, e As EventArgs) Handles Me.Load
        TextBox1.Text = ""
        Label3.Text = Nombre_Empresa_Pantalla()
        Call cargar_combobox_usuarios(ComboBox1)
        CenterPictureBox()
        BtnAceptar.Select()
    End Sub
    Private Sub CenterPictureBox()
        PictureBox1.Left = (Me.ClientSize.Width - PictureBox1.Width) \ 2
        PictureBox1.Top = (Me.ClientSize.Height - PictureBox1.Height) \ 2
    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub


    Private Sub bloquearUsuario()
        Try
            Dim fechaHoy As String
            Dim horaActual As String
            fechaHoy = Today.ToString
            fechaHoy = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            horaActual = TimeOfDay.ToString("hh:mm:ss")
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdBloquear As New OleDbCommand("Update Express_Usuarios set Estado = 1 ,FechaBloqueo = '" & fechaHoy & "'  Where CodigoUsuario = " & Val(ComboBox1.SelectedValue.ToString) & " ", ConSql)

            cmdBloquear.ExecuteNonQuery()
            cmdBloquear.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)

        End Try

    End Sub

    Private Sub BtnAceptar_Click(sender As Object, e As EventArgs) Handles BtnAceptar.Click
        Try
            Dim InsSql As String
            If Trim(TextBox1.Text.Trim) = "" Or Trim(ComboBox1.SelectedValue.ToString) = "" Then
                MessageBox.Show("Debe especificar usuario o palabra clave", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Asterisk)
                Exit Sub
            End If

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            rsv_Usuario = Val(ComboBox1.SelectedValue.ToString)

            InsSql = "Select *  From Express_Usuarios Where CodigoUsuario = " & Val(ComboBox1.SelectedValue.ToString) & " "

            Dim cmdUser As New OleDbCommand(InsSql, ConSql)
            Dim drUser As OleDbDataReader = cmdUser.ExecuteReader
            If drUser.Read = True Then
                Dim fechaHoy As String
                'Dim formatoFecha As String
                Dim horaActual As String
                Dim claveIngresada As String

                Dim hora As Integer
                Dim minuto As Integer
                Dim segundo As Integer
                Dim horaRedefinida As String

                claveIngresada = encriptarDesencriptar(TextBox1.Text.Trim, "ad2et41fTbh389rTO", False)

                fechaHoy = Today.ToString
                'formatoFecha = System.Globalization.CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern
                'fechaHoy = DateTime.Now.ToUniversalTime().ToString(FormatoFecha)
                fechaHoy = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
                horaActual = TimeOfDay.ToString("hh:mm:ss")

                hora = TimeOfDay.Hour
                minuto = TimeOfDay.Minute
                segundo = TimeOfDay.Second

                horaRedefinida = ""
                If CStr(hora).Trim.Length = 1 Then
                    horaRedefinida = horaRedefinida & "0" & CStr(hora).Trim
                Else
                    horaRedefinida = horaRedefinida & CStr(hora).Trim
                End If
                If CStr(minuto).Trim.Length = 1 Then
                    horaRedefinida = horaRedefinida & "0" & CStr(minuto).Trim
                Else
                    horaRedefinida = horaRedefinida & CStr(minuto).Trim
                End If
                If CStr(segundo).Trim.Length = 1 Then
                    horaRedefinida = horaRedefinida & "0" & CStr(segundo).Trim
                Else
                    horaRedefinida = horaRedefinida & CStr(segundo).Trim
                End If

                If Val(drUser("CambioInicial").ToString) = 1 Then
                    MessageBox.Show("Se encuentra obligado a realizar el cambio de su clave", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    drUser.Close()
                    rsv_UsuarioHabilitado = False
                    rsv_CambioClave = True
                    Me.Close()
                    Exit Sub
                End If

                If drUser("Estado").ToString <> 0 Then
                    MessageBox.Show("Usuario bloqueado o estado distinto a operativo", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    drUser.Close()
                    Exit Sub
                End If

                If horaRedefinida > Val(drUser("HoraDesde").ToString) And horaRedefinida < Val(drUser("HoraHasta").ToString) Then

                    If claveIngresada = drUser("Password").ToString Then
                        m2_nro_usuario = ComboBox1.SelectedValue.ToString
                        m2_Nombre_Usuario = ComboBox1.Text.ToString
                        m2_Servidor = rsv_Servidor
                        m2_Database = rsv_Database

                        If ComboBox1.SelectedValue.ToString = TextBox1.Text.Trim Then
                            MessageBox.Show("Se recomienda realizar el cambio de su palabra clave", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        End If

                        If drUser("Cambio") = 1 And (DateAdd("d", Val(drUser("DiasDeCambio").ToString), drUser("FechaDeModificacion").ToString) < fechaHoy.ToString) Then
                            rsv_CambioClave = True
                            MessageBox.Show("Debe realizar el cambio de su palabra clave. Clave Vencida", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                        Else


                            MessageBox.Show("Bienvenido al aplicativo de Gestión de Venta Usuario " & ComboBox1.Text, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Dim cmdConectar As New OleDbCommand("Update Express_Usuarios set UltimoAcceso ='" & fechaHoy & "' Where CodigoUsuario = " & Val(ComboBox1.SelectedValue.ToString) & " ", ConSql)
                            cmdConectar.ExecuteNonQuery()
                            cmdConectar.Dispose()
                        End If
                        rsv_UsuarioHabilitado = True
                        drUser.Close()
                        EntradaSistema()
                        Me.Close()
                        Exit Sub

                    Else
                        Intentos = Intentos + 1
                        MessageBox.Show("Usted tiene " & Intentos & " intento fallido para identificarse en el sistema", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                        If Intentos > 2 Then
                            MessageBox.Show("Ha superado los intentos permitidos para acceder al aplicativo", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                            bloquearUsuario()
                            drUser.Close()
                            Me.Close()
                            Exit Sub
                        End If
                    End If
                Else
                    MessageBox.Show("Usuario fuera del rango horario permitido", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            Else
                Intentos = Intentos + 1
                MessageBox.Show("Usted tiene " & Intentos & " intento fallido para identificarse en el sistema", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                If Intentos > 2 Then
                    MessageBox.Show("Ha superado los intentos permitidos para acceder al aplicativo", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                    bloquearUsuario()
                    Me.Close()
                    Exit Sub
                End If
            End If
            ConSql.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Close()
    End Sub


    Private Sub ComboBox1_SelectedValueChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedValueChanged
        Intentos = 0
    End Sub


End Class