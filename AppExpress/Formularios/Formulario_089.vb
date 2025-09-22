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

Public Class Formulario_089

    Dim online_Afip As Boolean = False

    Dim reser_Orden As Long
    Dim reser_Total As Double
    Dim reser_Cantidad As Integer
    Dim reser_ListView As ListView

    Dim TipoResponsable As Integer = 0
    Dim TipoDocRecep_Afip As Integer = 0
    Dim NroDocRecep_Afip As Double = 0

    Dim Cae_Afip As String = ""
    Dim FecVtoCae_Afip As String = ""

    Dim letra_comprobante As String = ""
    Dim numero_comprobante As String = ""

    Dim Numero_Cuit_Cliente As Double = 0
    Dim Tipo_Documento_Cliente As Integer = 0
    Dim Numero_Documento_Cliente As Double = 0
    Dim Numero_Cliente As Double = 0
    Dim Nombre_Cliente As String = ""
    Dim Domicilio_Cliente As String = ""
    Dim Ciudad_Cliente As String = ""
    Dim Provincia_Cliente As String = 0
    Dim Telefono_Cliente As String = ""
    Dim CodigoPostal_Cliente As String = ""
    Dim Mail_Cliente As String = ""

    Dim reser_Importe_Exento As Double = 0
    Dim reser_Importe_105 As Double = 0
    Dim reser_Importe_21 As Double = 0

    Dim reser_Neto_105 As Double = 0
    Dim reser_Neto_21 As Double = 0
    Dim reser_Iva_105 As Double = 0
    Dim reser_Iva_21 As Double = 0

    Dim rsv_Numero As Long = 0

    Dim reser_posicion As Byte = 1
    Public Sub New(ByVal v_Orden As Long, ByVal v_Total As Double, ByVal v_Cantidad As Integer,
                   ByVal v_ListView As ListView, ByVal v_Exento As Double, ByVal v_Tot105 As Double, ByVal v_Tot21 As Double)
        InitializeComponent()
        reser_Orden = v_Orden
        reser_Total = v_Total
        reser_Cantidad = v_Cantidad
        reser_ListView = v_ListView
        reser_Importe_Exento = v_Exento
        reser_Importe_105 = v_Tot105
        reser_Importe_21 = v_Tot21
    End Sub

    Private Sub Formulario_089_Load(sender As Object, e As EventArgs) Handles Me.Load
        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        reser_Neto_105 = Math.Round(reser_Importe_105 / (1 + (10.5 / 100)), 2)
        reser_Neto_21 = Math.Round(reser_Importe_21 / (1 + (21 / 100)), 2)
        reser_Iva_105 = Math.Round(reser_Importe_105 - reser_Neto_105, 2)
        reser_Iva_21 = Math.Round(reser_Importe_21 - reser_Neto_21, 2)

        rsv_CpteAsoc_Cuit1 = ""
        rsv_CpteAsoc_Tipo1 = ""
        rsv_CpteAsoc_Letra1 = ""
        rsv_CpteAsoc_Pto1 = 0
        rsv_CpteAsoc_Nro1 = 0

        rsv_CpteAsoc_Cuit2 = ""
        rsv_CpteAsoc_Tipo2 = ""
        rsv_CpteAsoc_Letra2 = ""
        rsv_CpteAsoc_Pto2 = 0
        rsv_CpteAsoc_Nro2 = 0

        rsv_CpteAsoc_Cuit3 = ""
        rsv_CpteAsoc_Tipo3 = ""
        rsv_CpteAsoc_Letra3 = ""
        rsv_CpteAsoc_Pto3 = 0
        rsv_CpteAsoc_Nro3 = 0

        Call cargar_puntos_venta()

        Call inicializa_Formulario()
    End Sub
    Private Sub cargar_puntos_venta()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            ComboBox1.Items.Clear()

            Dim cmdCombo As New OleDbCommand("Select * from Express_Puntos_de_ventas where (Estado=0) AND (Electronica=1) order by Punto", ConSql)
            Dim drCombo As OleDbDataReader = cmdCombo.ExecuteReader
            If drCombo.HasRows Then 'Tiene filas
                Do While drCombo.Read
                    ComboBox1.Items.Add(New ValueDescriptionPair(Val(drCombo("Punto").ToString), drCombo("Detalle").ToString))
                Loop
            End If
            ComboBox1.SelectedIndex = 0
            drCombo.Close()
        Catch ex As Exception

            MessageBox.Show("Error al leer Puntos_de_Ventas. " & vbCrLf &
                             ex.Message, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try


    End Sub
    Private Sub inicializa_Formulario()
        TextBox1.Text = "0.00" : TextBox4.Text = "0.00" : TextBox5.Text = "0.00" : TextBox6.Text = "0.00"
        TextBox7.Text = "0.00" : TextBox8.Text = "0.00" : TextBox9.Text = "0.00" : TextBox10.Text = "0.00"

        TextBox23.Text = "" : TextBox24.Text = ""

        TextBox14.Text = "1" : TextBox16.Text = "1" : TextBox20.Text = "1" : TextBox22.Text = "1"

        TextBox13.Text = "" : TextBox15.Text = "" : TextBox17.Text = "" : TextBox18.Text = "" : TextBox19.Text = "" : TextBox21.Text = ""

        TextBox1.Text = FormatNumber(reser_Total)
        TextBox2.Text = FormatNumber(reser_Total)
        TextBox3.Text = reser_Cantidad

        TextBox1.Select()

        If isOnline() = True Then
            online_Afip = True
        Else
            online_Afip = False
        End If

        If online_Afip = True Then
            PictureBox9.Visible = True
            PictureBox10.Visible = False

            PictureBox9.Location = New Point(1354, 12)

        Else
            PictureBox9.Visible = False
            PictureBox10.Visible = True

            PictureBox10.Location = New Point(1354, 12)

        End If

    End Sub

    Private Sub boton_Salir()
        Me.Close()
    End Sub
    Private Sub boton_Cancelar()
        Call inicializa_Formulario()
    End Sub

    Private Sub Formulario_002_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_Comprobante(1)
        End If
        If e.KeyCode = Keys.F2 Then
            Call Boton_Comprobante(2)
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_Comprobante(3)
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_Comprobante(4)
        End If
        If e.KeyCode = Keys.F5 Then
            Call Boton_Comprobante(5)
        End If
        If e.KeyCode = Keys.F6 Then
            Call Boton_Comprobante(6)
        End If
        If e.KeyCode = Keys.F7 Then
            Call Boton_Comprobante(7)
        End If
        If e.KeyCode = Keys.F8 Then
            Call Boton_Ta()
        End If

        If e.KeyCode = Keys.F10 Then
            Call boton_Cancelar()
        End If
        If e.KeyCode = Keys.F11 Then
            Call boton_posicion()
        End If

        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            rsv_Salida_Formulario = 1
            Call boton_Salir()
        End If

    End Sub
    Private Sub TextBox11_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox11.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox4_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox4.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox5.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox23_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox23.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox24_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox24.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox6_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox6.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox7_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox7.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox8_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox8.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox9_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox9.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox10_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox10.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox14_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox14.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox16_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox16.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox20_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox20.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox22_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox22.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox13_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox13.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox15_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox15.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox17_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox17.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox18_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox18.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox19_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox19.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub
    Private Sub TextBox21_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox21.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
        Dim KeyAscii As Short = CShort(Asc(e.KeyChar))
        KeyAscii = CShort(SoloNumeros(KeyAscii))
        If KeyAscii = 0 Then
            e.Handled = True
        End If
    End Sub

    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        TextBox1.Text = Retorna_Numero_Formateado(TextBox1.Text.Trim)
    End Sub
    Private Sub TextBox4_Validated(sender As Object, e As EventArgs) Handles TextBox4.Validated
        TextBox4.Text = Retorna_Numero_Formateado(TextBox4.Text.Trim)
    End Sub
    Private Sub TextBox5_Validated(sender As Object, e As EventArgs) Handles TextBox5.Validated
        TextBox5.Text = Retorna_Numero_Formateado(TextBox5.Text.Trim)
    End Sub
    Private Sub TextBox6_Validated(sender As Object, e As EventArgs) Handles TextBox6.Validated
        TextBox6.Text = Retorna_Numero_Formateado(TextBox6.Text.Trim)
    End Sub
    Private Sub TextBox7_Validated(sender As Object, e As EventArgs) Handles TextBox7.Validated
        TextBox7.Text = Retorna_Numero_Formateado(TextBox7.Text.Trim)
    End Sub
    Private Sub TextBox8_Validated(sender As Object, e As EventArgs) Handles TextBox8.Validated
        TextBox8.Text = Retorna_Numero_Formateado(TextBox8.Text.Trim)
    End Sub
    Private Sub TextBox9_Validated(sender As Object, e As EventArgs) Handles TextBox9.Validated
        TextBox9.Text = Retorna_Numero_Formateado(TextBox9.Text.Trim)
    End Sub
    Private Sub TextBox10_Validated(sender As Object, e As EventArgs) Handles TextBox10.Validated
        TextBox10.Text = Retorna_Numero_Formateado(TextBox10.Text.Trim)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call boton_Cancelar()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        rsv_Salida_Formulario = 1
        Call boton_Salir()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_Comprobante(1)
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim Formulario_open1 As New Formulario_018()
        Formulario_open1.ShowDialog()
        If rsv_CpteAsoc_Nro1 = 0 Then
            Exit Sub
        End If

        Call Boton_Comprobante(2)
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim Formulario_open1 As New Formulario_018()
        Formulario_open1.ShowDialog()
        If rsv_CpteAsoc_Nro1 = 0 Then
            Exit Sub
        End If

        Call Boton_Comprobante(3)
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call Boton_Comprobante(4)
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Call Boton_Comprobante(5)
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Call Boton_Comprobante(6)
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Call Boton_Comprobante(7)
    End Sub
    Private Sub Boton_Comprobante(ByVal x As Byte)

        If TextBox11.Text.Trim = "" Then
            TipoResponsable = 2
        End If


        Dim xTit As String = ""
        Dim xMsg As String = ""

        Dim Seguir_rutina As Boolean = True

        TipoDocRecep_Afip = 0
        NroDocRecep_Afip = 0

        Cae_Afip = ""
        FecVtoCae_Afip = ""

        Dim r As String = Validacion_Formulario()
        If r <> "" Then
            xTit = "Errores de Validación en Cierre de Venta."
            xMsg = r
            Dim Formulario_open As New Formulario_005(xTit, xMsg)
            Formulario_open.ShowDialog()
            Exit Sub
        End If

        xTit = "Confirmación de Cierre de Venta/Presupuesto"
        xMsg = "Confirme con Seguridad el proceso de venta !!!"
        Dim FormularioX_open As New Formulario_003(xTit, xMsg)
        FormularioX_open.ShowDialog()
        If rsv_Io_dialog = 0 Then
            Exit Sub
        End If

        If x <> 4 Then
            Call grabacion_numero_Tickets(1)
        Else
            Call grabacion_numero_Tickets(2)
        End If

        If rsv_Numero = 0 Then
            xTit = "Numerador Automático."
            xMsg = "Problemas en generar número automático de operaciones !!!"

            Dim Formulario_open As New Formulario_005(xTit, xMsg)
            Formulario_open.ShowDialog()
            Exit Sub
        End If

        'Facturación Fiscal 
        ' Afip con servicios 
        If x = 1 Or x = 2 Or x = 3 Then
            If isOnline() = True Then
                online_Afip = True
            Else
                online_Afip = False
            End If

            If online_Afip = True Then
                PictureBox9.Visible = True
                PictureBox10.Visible = False

                PictureBox9.Location = New Point(1354, 12)

            Else
                PictureBox9.Visible = False
                PictureBox10.Visible = True

                PictureBox10.Location = New Point(1354, 12)

            End If
        End If

        If online_Afip = False Then
            'Afip sin servicios guardo Ticket Factura mas tarde

            If x = 1 Or x = 2 Or x = 3 Then
                Call Salvar_Comprobante_fiscal(True)
                Seguir_rutina = False
            End If
        End If


        If Seguir_rutina = True Then

            If x = 1 Or x = 2 Or x = 3 Then

                If TipoResponsable = 1 Or TipoResponsable = 4 Then
                    letra_comprobante = "A"
                Else
                    letra_comprobante = "B"
                End If

                Dim Pto As Byte = CType(ComboBox1.SelectedItem, ValueDescriptionPair).Value

                If fecha_expir_ticket(Pto) = False Then
                    xTit = "Facturación Electrónica."
                    xMsg = "Ticket Vencido. Rango de Horario inválido. Debe Solicitar Ticket !!!"

                    Dim Formulario_open As New Formulario_005(xTit, xMsg)
                    Formulario_open.ShowDialog()
                    Exit Sub
                End If

                Dim f As Date = FormatDateTime(Now.Date, DateFormat.ShortDate)

                If fecha_valida_facturacion(Pto, f) = False Then
                    xTit = "Facturación Electrónica."
                    xMsg = "Error en la correlatividad de Comprobantes !!!"

                    Dim FormularioY_open As New Formulario_005(xTit, xMsg)
                    FormularioY_open.ShowDialog()
                    Exit Sub
                End If

                If x = 2 Or x = 3 Then
                    If rsv_CpteAsoc_Pto1 = 0 And rsv_CpteAsoc_Nro1 = 0 Then
                        xTit = "Facturación Electrónica."
                        xMsg = "Debe especificar Números de Comprobantes Asociados !!!"

                        Dim FormularioY_open As New Formulario_005(xTit, xMsg)
                        FormularioY_open.ShowDialog()
                        Exit Sub
                    End If
                End If

                Dim xMens_Error As String = ""
                Dim xSi_Error As Boolean = False

                Call logica_facturacion_fiscal(Pto, x, xMens_Error, xSi_Error)

                If xSi_Error = True Then
                    xTit = "Facturación Electrónica."
                    xMsg = xMens_Error
                    Dim FormularioY_open As New Formulario_005(xTit, xMsg)
                    FormularioY_open.ShowDialog()
                    Exit Sub
                End If

                If Cae_Afip = "" And FecVtoCae_Afip = "" Then
                    xTit = "Facturación Electrónica."
                    xMsg = xMens_Error
                    Dim FormularioY_open As New Formulario_005(xTit, xMsg)
                    FormularioY_open.ShowDialog()
                    Exit Sub
                End If

            End If

            If x = 1 Or x = 2 Or x = 3 Then
                Call Salvar_Comprobante_fiscal(False)
            End If

            If x = 4 Then
                Call Salvar_Presupuestos()
            End If

            If x = 5 Or x = 6 Or x = 7 Then
                Call Salvar_Comprobante()
            End If

            If TextBox11.Text.Trim <> "" Then
                Call Salvar_Cuenta_Corriente(x)
            End If

            If x = 1 Or x = 2 Or x = 3 Then
                Call salvar_iva_ventas(x)
            End If

        End If

        rsv_Salida_Formulario = 0

        Call boton_Salir()

    End Sub
    Private Function fecha_valida_facturacion(ByVal pto As Integer, ByVal f As Date) As Boolean
        Dim h As Date = FormatDateTime(Now.Date, DateFormat.ShortDate)

        If f = h Then
            fecha_valida_facturacion = True
            Exit Function
        End If

        Dim h_10 As Date = FormatDateTime(Now.Date.AddDays(-10), DateFormat.ShortDate)
        If f < h_10 Then
            fecha_valida_facturacion = False
            Exit Function
        End If

        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If


        Dim pto_redef As String = ""
        Dim fi As Date = Now.Date

        pto_redef = pto.ToString
        pto_redef = pto_redef.PadLeft(4)
        pto_redef = pto_redef.Replace(" ", "0")

        Dim InsSql As String = "Select top 1 * from Express_Iva_ventas Where Left(numerocomprobante,4)='" & pto_redef & "' Order by fecha DESC "
        Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
        Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader
        If drBuscar.Read = True Then
            fi = FormatDateTime(drBuscar("fecha").ToString, DateFormat.ShortDate)
        End If
        drBuscar.Close()

        If fi > f Then
            fecha_valida_facturacion = False
            Exit Function
        End If

        fecha_valida_facturacion = True
        Exit Function

    End Function

    Private Function Validacion_Formulario() As String
        Dim xMsg As String = ""

        Dim x1 As Double = 0 : Dim x2 As Double = 0 : Dim x3 As Double = 0 : Dim x4 As Double = 0
        Dim x5 As Double = 0 : Dim x6 As Double = 0 : Dim x7 As Double = 0 : Dim x8 As Double = 0 : Dim x9 As Double = 0

        x1 = Retornar_Numero_String(TextBox1.Text.Trim)
        x2 = Retornar_Numero_String(TextBox4.Text.Trim)
        x3 = Retornar_Numero_String(TextBox5.Text.Trim)
        x4 = Retornar_Numero_String(TextBox6.Text.Trim)
        x5 = Retornar_Numero_String(TextBox7.Text.Trim)
        x6 = Retornar_Numero_String(TextBox8.Text.Trim)
        x7 = Retornar_Numero_String(TextBox9.Text.Trim)
        x8 = Retornar_Numero_String(TextBox10.Text.Trim)

        x9 = Retornar_Numero_String(TextBox2.Text.Trim)

        If (x1 + x2 + x3 + x4 + x5 + x6 + x7 + x8) <> x9 Then
            xMsg = xMsg & "La Suma de los Pagos no es Coindidente que el Total" & vbCrLf
        End If

        If x2 <> 0 And TextBox12.Text.Trim = "" Then
            xMsg = xMsg & "Debe especificar Número de Cliente para Cuenta Corriente" & vbCrLf
        End If

        If x3 <> 0 And TextBox13.Text.Trim <> "" Then
            xMsg = xMsg & "Debe especificar Número de Cupón para Tarjeta Nro 1" & vbCrLf
        End If
        If x4 <> 0 And TextBox15.Text.Trim <> "" Then
            xMsg = xMsg & "Debe especificar Número de Cupón para Tarjeta Nro 2" & vbCrLf
        End If
        If x5 <> 0 And TextBox17.Text.Trim <> "" Then
            xMsg = xMsg & "Debe especificar Número de Cupón para Tarjeta Nro 3" & vbCrLf
        End If
        If x6 <> 0 And TextBox18.Text.Trim <> "" Then
            xMsg = xMsg & "Debe especificar Número de Cupón para Tarjeta Nro 4" & vbCrLf
        End If
        If x7 <> 0 And TextBox19.Text.Trim <> "" Then
            xMsg = xMsg & "Debe especificar Número de Cupón para Tarjeta Nro 5" & vbCrLf
        End If
        If x8 <> 0 And TextBox21.Text.Trim <> "" Then
            xMsg = xMsg & "Debe especificar Número de Cupón para Tarjeta Nro 6" & vbCrLf
        End If

        If TextBox14.Text.Trim = "" Then
            TextBox14.Text = "1"
        End If
        If TextBox16.Text.Trim = "" Then
            TextBox16.Text = "1"
        End If
        If TextBox20.Text.Trim = "" Then
            TextBox20.Text = "1"
        End If
        If TextBox22.Text.Trim = "" Then
            TextBox22.Text = "1"
        End If

        Validacion_Formulario = xMsg

    End Function
    Private Function Retornar_Numero_String(ByVal xTexto) As Double
        Dim x As Double = 0
        If xTexto.trim <> "" Then
            x = CDbl(xTexto.trim)
        End If
        Retornar_Numero_String = x
    End Function
    Private Sub Salvar_Comprobante_fiscal(ByVal x_Pendiente As Boolean)
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = ""

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim x_1 As String = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            Dim x_2 As Byte = 1                                                     'Tipo Comprobante
            Dim x_3 As String = letra_comprobante                                   'Letra Comprobante
            Dim x_4 As String = numero_comprobante                                  'Numero Comprobante
            Dim x_5 As Byte = 1                                                     'Contado
            Dim x_6 As Double = Numero_Cliente                                      'Numero de Cliente
            Dim x_7 As String = Microsoft.VisualBasic.Left(Nombre_Cliente, 100)     'Nombre del Cliente
            Dim x_8 As String = Microsoft.VisualBasic.Left(Domicilio_Cliente, 100)  'Domicilio del Cliente
            Dim x_9 As String = Microsoft.VisualBasic.Left(Ciudad_Cliente, 100)     'Ciudad del Cliente
            Dim x_10 As String = Microsoft.VisualBasic.Left(Provincia_Cliente, 100) 'Provincia del Cliente
            Dim x_11 As String = Microsoft.VisualBasic.Left(Telefono_Cliente, 40)   'Telefono del Cliente
            Dim x_12 As Byte = TipoResponsable                                      'Tipo de Responsable  
            Dim x_13 As Byte = Tipo_Documento_Cliente                               'Tipo de Documento
            Dim x_14 As Double = Numero_Documento_Cliente                           'Numero de Documento
            Dim x_15 As Double = Numero_Cuit_Cliente                                'Cuit

            Dim x_16 As String = ""                       'Codigo
            Dim x_17 As String = ""                       'Producto

            Dim x_18 As Double = 0                        'Cantidad
            Dim x_19 As Double = 0                        'Precio
            Dim x_20 As Double = 0                        'Alicuota
            Dim x_21 As Double = 0                        'SubTotal

            Dim x_22 As Integer = 0                       'Orden


            Dim x_23 As Double = reser_Neto_105 + reser_Neto_21  'NetoGravado
            Dim x_24 As Double = reser_Importe_Exento            'Exento
            Dim x_25 As Double = reser_Neto_105                  'Neto105
            Dim x_26 As Double = reser_Neto_21                   'Neto21
            Dim x_27 As Double = 0                               'Neto27
            Dim x_28 As Double = reser_Iva_105                   'Iva105
            Dim x_29 As Double = reser_Iva_21                    'Iva21
            Dim x_30 As Double = 0                               'Iva27
            Dim x_31 As Double = reser_Total                     'Importe Total

            Dim x_32 As Byte = 0                          ' Nro Tarjeta 
            Dim x_33 As Byte = 0                          ' Nro Tarjeta 
            Dim x_34 As Byte = 0                          ' Nro Tarjeta 
            Dim x_35 As Byte = 0                          ' Nro Tarjeta 
            Dim x_36 As Byte = 0                          ' Nro Tarjeta 
            Dim x_37 As Byte = 0                          ' Nro Tarjeta 
            Dim x_38 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_39 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_40 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_41 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_42 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_43 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_44 As Integer = 0                       ' Cupon 1
            Dim x_45 As Integer = 0                       ' Cupon 2
            Dim x_46 As Integer = 0                       ' Cupon 3
            Dim x_47 As Integer = 0                       ' Cupon 4
            Dim x_48 As Integer = 0                       ' Cupon 5
            Dim x_49 As Integer = 0                       ' Cupon 6
            Dim x_50 As Byte = 0                          ' Cuotas 1
            Dim x_51 As Byte = 0                          ' Cuotas 2
            Dim x_52 As Byte = 0                          ' Cuotas 3
            Dim x_53 As Byte = 0                          ' Cuotas 4

            If TextBox5.Text.Trim <> "" Then
                If CDbl(TextBox5.Text.Trim) <> 0 Then
                    x_32 = 1
                    x_38 = CDbl(TextBox5.Text.Trim)
                    If TextBox13.Text.Trim <> "" Then
                        If Val(TextBox13.Text.Trim) <> 0 Then
                            x_44 = Val(TextBox13.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox6.Text.Trim <> "" Then
                If CDbl(TextBox6.Text.Trim) <> 0 Then
                    x_33 = 1
                    x_39 = CDbl(TextBox6.Text.Trim)
                    If TextBox15.Text.Trim <> "" Then
                        If Val(TextBox15.Text.Trim) <> 0 Then
                            x_45 = Val(TextBox15.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox7.Text.Trim <> "" Then
                If CDbl(TextBox7.Text.Trim) <> 0 Then
                    x_34 = 1
                    x_40 = CDbl(TextBox7.Text.Trim)
                    If TextBox17.Text.Trim <> "" Then
                        If Val(TextBox17.Text.Trim) <> 0 Then
                            x_46 = Val(TextBox17.Text.Trim)
                        End If
                    End If
                    If TextBox14.Text.Trim <> "" Then
                        If Val(TextBox14.Text.Trim) <> 0 Then
                            x_50 = Val(TextBox14.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox8.Text.Trim <> "" Then
                If CDbl(TextBox8.Text.Trim) <> 0 Then
                    x_35 = 1
                    x_41 = CDbl(TextBox8.Text.Trim)
                    If TextBox18.Text.Trim <> "" Then
                        If Val(TextBox18.Text.Trim) <> 0 Then
                            x_47 = Val(TextBox18.Text.Trim)
                        End If
                    End If
                    If TextBox16.Text.Trim <> "" Then
                        If Val(TextBox16.Text.Trim) <> 0 Then
                            x_51 = Val(TextBox16.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox9.Text.Trim <> "" Then
                If CDbl(TextBox9.Text.Trim) <> 0 Then
                    x_36 = 1
                    x_42 = CDbl(TextBox9.Text.Trim)

                    If TextBox19.Text.Trim <> "" Then
                        If Val(TextBox19.Text.Trim) <> 0 Then
                            x_48 = Val(TextBox19.Text.Trim)
                        End If
                    End If
                    If TextBox20.Text.Trim <> "" Then
                        If Val(TextBox20.Text.Trim) <> 0 Then
                            x_52 = Val(TextBox20.Text.Trim)
                        End If
                    End If

                End If
            End If


            If TextBox10.Text.Trim <> "" Then
                If CDbl(TextBox10.Text.Trim) <> 0 Then
                    x_37 = 1
                    x_43 = CDbl(TextBox10.Text.Trim)
                    If TextBox21.Text.Trim <> "" Then
                        If Val(TextBox21.Text.Trim) <> 0 Then
                            x_49 = Val(TextBox21.Text.Trim)
                        End If
                    End If
                    If TextBox22.Text.Trim <> "" Then
                        If Val(TextBox22.Text.Trim) <> 0 Then
                            x_53 = Val(TextBox22.Text.Trim)
                        End If
                    End If

                End If
            End If


            Dim x_56 As Double = 0                        ' Efectivo
            Dim x_57 As Double = 0                        ' ctaCte
            Dim x_58 As Long = rsv_Numero                 ' Numero de Operacion

            If TextBox1.Text.Trim <> "" Then
                If Val(TextBox1.Text.Trim) <> 0 Then
                    x_56 = Val(TextBox1.Text.Trim)
                End If
            End If
            If TextBox4.Text.Trim <> "" Then
                If Val(TextBox4.Text.Trim) <> 0 Then
                    x_57 = Val(TextBox4.Text.Trim)
                End If
            End If


            Dim x_59 As String = Cae_Afip                 'CaeAfip
            Dim x_60 As String = FecVtoCae_Afip           'FechaVtoCae

            Dim x_61 As Integer = TipoDocRecep_Afip       'TipoDocRecep
            Dim x_62 As Double = NroDocRecep_Afip         'NroDocRecep


            Dim x131 As String = " "
            Dim x132 As String = " "
            Dim x133 As String = " "
            Dim x134 As String = " "
            Dim x135 As String = " "

            Dim x141 As String = " "
            Dim x142 As String = " "
            Dim x143 As String = " "
            Dim x144 As String = " "
            Dim x145 As String = " "

            Dim x151 As String = " "
            Dim x152 As String = " "
            Dim x153 As String = " "
            Dim x154 As String = " "
            Dim x155 As String = " "

            If rsv_CpteAsoc_Nro1 <> 0 Then
                x131 = rsv_CpteAsoc_Cuit1
                x132 = rsv_CpteAsoc_Tipo1
                x133 = rsv_CpteAsoc_Letra1
                x134 = rsv_CpteAsoc_Pto1
                x135 = rsv_CpteAsoc_Nro1
            End If

            If rsv_CpteAsoc_Nro2 <> 0 Then
                x141 = rsv_CpteAsoc_Cuit2
                x142 = rsv_CpteAsoc_Tipo2
                x143 = rsv_CpteAsoc_Letra2
                x144 = rsv_CpteAsoc_Pto2
                x145 = rsv_CpteAsoc_Nro2
            End If

            If rsv_CpteAsoc_Nro3 <> 0 Then
                x151 = rsv_CpteAsoc_Cuit3
                x152 = rsv_CpteAsoc_Tipo3
                x153 = rsv_CpteAsoc_Letra3
                x154 = rsv_CpteAsoc_Pto3
                x155 = rsv_CpteAsoc_Nro3
            End If



            Dim i As Integer = 0
            For i = 0 To reser_ListView.Items.Count - 1

                x_16 = reser_ListView.Items(i).SubItems(1).Text.Trim
                x_17 = reser_ListView.Items(i).SubItems(2).Text.Trim
                x_18 = Convert.ToDouble(reser_ListView.Items(i).SubItems(3).Text.Trim)
                x_19 = Convert.ToDouble(reser_ListView.Items(i).SubItems(4).Text.Trim)
                x_20 = Convert.ToDouble(reser_ListView.Items(i).SubItems(5).Text.Trim)
                x_21 = Convert.ToDouble(reser_ListView.Items(i).SubItems(6).Text.Trim)

                x_16 = x_16.Replace("'", " ")
                x_17 = x_17.Replace("'", " ")

                x_22 = x_22 + 1

                If x_Pendiente = False Then
                    Sql = ""
                    Sql = "Insert into Express_Ventas_Detalle (Fecha,TipoComprobante,LetraComprobante,NumeroComprobante,Contado,Cliente,Nombre,Domicilio,Ciudad,"
                    Sql = Sql & "Provincia,Telefono,TipoResponsable,TipoDocumento,NumeroDocumento,Cuit,Codigo,Producto,Cantidad,Precio,Alicuota,"
                    Sql = Sql & "SubTotal,Orden,NetoGravado,Exento,Neto105,Neto21,Neto27,Iva105,Iva21,Iva27,ImporteTotal,"
                    Sql = Sql & "Tarj1,Tarj2,Tarj3,Tarj4,Tarj5,Tarj6,ImpTarj1,ImpTarj2,ImpTarj3,ImpTarj4,ImpTarj5,ImpTarj6,"
                    Sql = Sql & "Cupon1,Cupon2,Cupon3,Cupon4,Cupon5,Cupon6,Cuotas1,Cuotas2,Cuotas3,Cuotas4,"
                    Sql = Sql & "Efectivo,CtaCte,Numero,CaeAfip,FechaVtoCaeAfip,TipoDocRecepAfip,NroDocRecepAfip,"
                    Sql = Sql & "AsocC_Cuit1,AsocC_Tipo1,AsocC_Letra1,AsocC_Pto1,AsocC_Nro1,"
                    Sql = Sql & "AsocC_Cuit2,AsocC_Tipo2,AsocC_Letra2,AsocC_Pto2,AsocC_Nro2,"
                    Sql = Sql & "AsocC_Cuit3,AsocC_Tipo3,AsocC_Letra3,AsocC_Pto3,AsocC_Nro3,"
                    Sql = Sql & "UsuarioAlta,HoraAlta,FechaAlta) Values ("
                    Sql = Sql & "'" & x_1 & "'," & x_2 & ",'" & x_3 & "','" & x_4 & "'," & x_5 & "," & x_6 & ",'" & x_7 & "','" & x_8 & "','" & x_9 & "',"
                    Sql = Sql & "'" & x_10 & "','" & x_11 & "'," & x_12 & "," & x_13 & "," & x_14 & "," & x_15 & ",'" & x_16 & "','" & x_17 & "'," & x_18 & "," & x_19 & "," & x_20 & ","
                    Sql = Sql & "" & x_21 & "," & x_22 & "," & x_23 & "," & x_24 & "," & x_25 & "," & x_26 & "," & x_27 & "," & x_28 & "," & x_29 & "," & x_30 & "," & x_31 & ","
                    Sql = Sql & "" & x_32 & "," & x_33 & "," & x_34 & "," & x_35 & "," & x_36 & "," & x_37 & "," & x_38 & "," & x_39 & "," & x_40 & "," & x_41 & "," & x_42 & "," & x_43 & ","
                    Sql = Sql & "" & x_44 & "," & x_45 & "," & x_46 & "," & x_47 & "," & x_48 & "," & x_49 & "," & x_50 & "," & x_51 & "," & x_52 & "," & x_53 & ","
                    Sql = Sql & "" & x_56 & "," & x_57 & "," & x_58 & ",'" & x_59 & "','" & x_60 & "'," & x_61 & "," & x_62 & ","
                    Sql = Sql & "'" & x131 & "','" & x132 & "','" & x133 & "','" & x134 & "','" & x135 & "',"
                    Sql = Sql & "'" & x141 & "','" & x142 & "','" & x143 & "','" & x144 & "','" & x145 & "',"
                    Sql = Sql & "'" & x151 & "','" & x152 & "','" & x153 & "','" & x154 & "','" & x155 & "',"
                    Sql = Sql & "" & j1 & ",'" & j2 & "','" & j3 & "')"

                End If

                If x_Pendiente = True Then
                    Sql = ""
                    Sql = "Insert into Express_Ventas_Detalle_OffLine (Fecha,TipoComprobante,LetraComprobante,NumeroComprobante,Contado,Cliente,Nombre,Domicilio,Ciudad,"
                    Sql = Sql & "Provincia,Telefono,TipoResponsable,TipoDocumento,NumeroDocumento,Cuit,Codigo,Producto,Cantidad,Precio,Alicuota,"
                    Sql = Sql & "SubTotal,Orden,NetoGravado,Exento,Neto105,Neto21,Neto27,Iva105,Iva21,Iva27,ImporteTotal,"
                    Sql = Sql & "Tarj1,Tarj2,Tarj3,Tarj4,Tarj5,Tarj6,ImpTarj1,ImpTarj2,ImpTarj3,ImpTarj4,ImpTarj5,ImpTarj6,"
                    Sql = Sql & "Cupon1,Cupon2,Cupon3,Cupon4,Cupon5,Cupon6,Cuotas1,Cuotas2,Cuotas3,Cuotas4,"
                    Sql = Sql & "Efectivo,CtaCte,Numero,CaeAfip,FechaVtoCaeAfip,TipoDocRecepAfip,NroDocRecepAfip,"
                    Sql = Sql & "AsocC_Cuit1,AsocC_Tipo1,AsocC_Letra1,AsocC_Pto1,AsocC_Nro1,"
                    Sql = Sql & "AsocC_Cuit2,AsocC_Tipo2,AsocC_Letra2,AsocC_Pto2,AsocC_Nro2,"
                    Sql = Sql & "AsocC_Cuit3,AsocC_Tipo3,AsocC_Letra3,AsocC_Pto3,AsocC_Nro3,"
                    Sql = Sql & "UsuarioAlta,HoraAlta,FechaAlta) Values ("
                    Sql = Sql & "'" & x_1 & "'," & x_2 & ",'" & x_3 & "','" & x_4 & "'," & x_5 & "," & x_6 & ",'" & x_7 & "','" & x_8 & "','" & x_9 & "',"
                    Sql = Sql & "'" & x_10 & "','" & x_11 & "'," & x_12 & "," & x_13 & "," & x_14 & "," & x_15 & ",'" & x_16 & "','" & x_17 & "'," & x_18 & "," & x_19 & "," & x_20 & ","
                    Sql = Sql & "" & x_21 & "," & x_22 & "," & x_23 & "," & x_24 & "," & x_25 & "," & x_26 & "," & x_27 & "," & x_28 & "," & x_29 & "," & x_30 & "," & x_31 & ","
                    Sql = Sql & "" & x_32 & "," & x_33 & "," & x_34 & "," & x_35 & "," & x_36 & "," & x_37 & "," & x_38 & "," & x_39 & "," & x_40 & "," & x_41 & "," & x_42 & "," & x_43 & ","
                    Sql = Sql & "" & x_44 & "," & x_45 & "," & x_46 & "," & x_47 & "," & x_48 & "," & x_49 & "," & x_50 & "," & x_51 & "," & x_52 & "," & x_53 & ","
                    Sql = Sql & "" & x_56 & "," & x_57 & "," & x_58 & ",'" & x_59 & "','" & x_60 & "'," & x_61 & "," & x_62 & ","
                    Sql = Sql & "'" & x131 & "','" & x132 & "','" & x133 & "','" & x134 & "','" & x135 & "',"
                    Sql = Sql & "'" & x141 & "','" & x142 & "','" & x143 & "','" & x144 & "','" & x145 & "',"
                    Sql = Sql & "'" & x151 & "','" & x152 & "','" & x153 & "','" & x154 & "','" & x155 & "',"
                    Sql = Sql & "" & j1 & ",'" & j2 & "','" & j3 & "')"

                End If


                Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
                cmdActualizar.ExecuteNonQuery()
                cmdActualizar.Dispose()

            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString & " Error al grabar Express_Ventas_Detalle", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Private Sub Salvar_Comprobante()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = ""

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim x_1 As String = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            Dim x_2 As Byte = 1                                                     'Tipo Comprobante
            Dim x_3 As String = letra_comprobante                                   'Letra Comprobante
            Dim x_4 As String = numero_comprobante                                  'Numero Comprobante
            Dim x_5 As Byte = 1                                                     'Contado
            Dim x_6 As Double = Numero_Cliente                                      'Numero de Cliente
            Dim x_7 As String = Microsoft.VisualBasic.Left(Nombre_Cliente, 100)     'Nombre del Cliente
            Dim x_8 As String = Microsoft.VisualBasic.Left(Domicilio_Cliente, 100)  'Domicilio del Cliente
            Dim x_9 As String = Microsoft.VisualBasic.Left(Ciudad_Cliente, 100)     'Ciudad del Cliente
            Dim x_10 As String = Microsoft.VisualBasic.Left(Provincia_Cliente, 100) 'Provincia del Cliente
            Dim x_11 As String = Microsoft.VisualBasic.Left(Telefono_Cliente, 40)   'Telefono del Cliente
            Dim x_12 As Byte = TipoResponsable                                      'Tipo de Responsable  
            Dim x_13 As Byte = Tipo_Documento_Cliente                               'Tipo de Documento
            Dim x_14 As Double = Numero_Documento_Cliente                           'Numero de Documento
            Dim x_15 As Double = Numero_Cuit_Cliente                                'Cuit

            Dim x_16 As String = ""                       'Codigo
            Dim x_17 As String = ""                       'Producto

            Dim x_18 As Double = 0                        'Cantidad
            Dim x_19 As Double = 0                        'Precio
            Dim x_20 As Double = 0                        'Alicuota
            Dim x_21 As Double = 0                        'SubTotal

            Dim x_22 As Integer = 0                       'Orden


            Dim x_23 As Double = reser_Neto_105 + reser_Neto_21  'NetoGravado
            Dim x_24 As Double = reser_Importe_Exento            'Exento
            Dim x_25 As Double = reser_Neto_105                  'Neto105
            Dim x_26 As Double = reser_Neto_21                   'Neto21
            Dim x_27 As Double = 0                               'Neto27
            Dim x_28 As Double = reser_Iva_105                   'Iva105
            Dim x_29 As Double = reser_Iva_21                    'Iva21
            Dim x_30 As Double = 0                               'Iva27
            Dim x_31 As Double = reser_Total                     'Importe Total

            Dim x_32 As Byte = 0                          ' Nro Tarjeta 
            Dim x_33 As Byte = 0                          ' Nro Tarjeta 
            Dim x_34 As Byte = 0                          ' Nro Tarjeta 
            Dim x_35 As Byte = 0                          ' Nro Tarjeta 
            Dim x_36 As Byte = 0                          ' Nro Tarjeta 
            Dim x_37 As Byte = 0                          ' Nro Tarjeta 
            Dim x_38 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_39 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_40 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_41 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_42 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_43 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_44 As Integer = 0                       ' Cupon 1
            Dim x_45 As Integer = 0                       ' Cupon 2
            Dim x_46 As Integer = 0                       ' Cupon 3
            Dim x_47 As Integer = 0                       ' Cupon 4
            Dim x_48 As Integer = 0                       ' Cupon 5
            Dim x_49 As Integer = 0                       ' Cupon 6
            Dim x_50 As Byte = 0                          ' Cuotas 1
            Dim x_51 As Byte = 0                          ' Cuotas 2
            Dim x_52 As Byte = 0                          ' Cuotas 3
            Dim x_53 As Byte = 0                          ' Cuotas 4

            If TextBox5.Text.Trim <> "" Then
                If CDbl(TextBox5.Text.Trim) <> 0 Then
                    x_32 = 1
                    x_38 = CDbl(TextBox5.Text.Trim)
                    If TextBox13.Text.Trim <> "" Then
                        If Val(TextBox13.Text.Trim) <> 0 Then
                            x_44 = Val(TextBox13.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox6.Text.Trim <> "" Then
                If CDbl(TextBox6.Text.Trim) <> 0 Then
                    x_33 = 1
                    x_39 = CDbl(TextBox6.Text.Trim)
                    If TextBox15.Text.Trim <> "" Then
                        If Val(TextBox15.Text.Trim) <> 0 Then
                            x_45 = Val(TextBox15.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox7.Text.Trim <> "" Then
                If CDbl(TextBox7.Text.Trim) <> 0 Then
                    x_34 = 1
                    x_40 = CDbl(TextBox7.Text.Trim)
                    If TextBox17.Text.Trim <> "" Then
                        If Val(TextBox17.Text.Trim) <> 0 Then
                            x_46 = Val(TextBox17.Text.Trim)
                        End If
                    End If
                    If TextBox14.Text.Trim <> "" Then
                        If Val(TextBox14.Text.Trim) <> 0 Then
                            x_50 = Val(TextBox14.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox8.Text.Trim <> "" Then
                If CDbl(TextBox8.Text.Trim) <> 0 Then
                    x_35 = 1
                    x_41 = CDbl(TextBox8.Text.Trim)
                    If TextBox18.Text.Trim <> "" Then
                        If Val(TextBox18.Text.Trim) <> 0 Then
                            x_47 = Val(TextBox18.Text.Trim)
                        End If
                    End If
                    If TextBox16.Text.Trim <> "" Then
                        If Val(TextBox16.Text.Trim) <> 0 Then
                            x_51 = Val(TextBox16.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox9.Text.Trim <> "" Then
                If CDbl(TextBox9.Text.Trim) <> 0 Then
                    x_36 = 1
                    x_42 = CDbl(TextBox9.Text.Trim)

                    If TextBox19.Text.Trim <> "" Then
                        If Val(TextBox19.Text.Trim) <> 0 Then
                            x_48 = Val(TextBox19.Text.Trim)
                        End If
                    End If
                    If TextBox20.Text.Trim <> "" Then
                        If Val(TextBox20.Text.Trim) <> 0 Then
                            x_52 = Val(TextBox20.Text.Trim)
                        End If
                    End If

                End If
            End If


            If TextBox10.Text.Trim <> "" Then
                If CDbl(TextBox10.Text.Trim) <> 0 Then
                    x_37 = 1
                    x_43 = CDbl(TextBox10.Text.Trim)
                    If TextBox21.Text.Trim <> "" Then
                        If Val(TextBox21.Text.Trim) <> 0 Then
                            x_49 = Val(TextBox21.Text.Trim)
                        End If
                    End If
                    If TextBox22.Text.Trim <> "" Then
                        If Val(TextBox22.Text.Trim) <> 0 Then
                            x_53 = Val(TextBox22.Text.Trim)
                        End If
                    End If

                End If
            End If


            Dim x_56 As Double = 0                        ' Efectivo
            Dim x_57 As Double = 0                        ' ctaCte
            Dim x_58 As Long = rsv_Numero                 ' Numero de Operacion

            If TextBox1.Text.Trim <> "" Then
                If Val(TextBox1.Text.Trim) <> 0 Then
                    x_56 = Val(TextBox1.Text.Trim)
                End If
            End If
            If TextBox4.Text.Trim <> "" Then
                If Val(TextBox4.Text.Trim) <> 0 Then
                    x_57 = Val(TextBox4.Text.Trim)
                End If
            End If


            Dim x_59 As String = Cae_Afip                 'CaeAfip
            Dim x_60 As String = FecVtoCae_Afip           'FechaVtoCae

            Dim x_61 As Integer = TipoDocRecep_Afip       'TipoDocRecep
            Dim x_62 As Double = NroDocRecep_Afip         'NroDocRecep


            Dim x131 As String = " "
            Dim x132 As String = " "
            Dim x133 As String = " "
            Dim x134 As String = " "
            Dim x135 As String = " "

            Dim x141 As String = " "
            Dim x142 As String = " "
            Dim x143 As String = " "
            Dim x144 As String = " "
            Dim x145 As String = " "

            Dim x151 As String = " "
            Dim x152 As String = " "
            Dim x153 As String = " "
            Dim x154 As String = " "
            Dim x155 As String = " "

            If rsv_CpteAsoc_Nro1 <> 0 Then
                x131 = rsv_CpteAsoc_Cuit1
                x132 = rsv_CpteAsoc_Tipo1
                x133 = rsv_CpteAsoc_Letra1
                x134 = rsv_CpteAsoc_Pto1
                x135 = rsv_CpteAsoc_Nro1
            End If

            If rsv_CpteAsoc_Nro2 <> 0 Then
                x141 = rsv_CpteAsoc_Cuit2
                x142 = rsv_CpteAsoc_Tipo2
                x143 = rsv_CpteAsoc_Letra2
                x144 = rsv_CpteAsoc_Pto2
                x145 = rsv_CpteAsoc_Nro2
            End If

            If rsv_CpteAsoc_Nro3 <> 0 Then
                x151 = rsv_CpteAsoc_Cuit3
                x152 = rsv_CpteAsoc_Tipo3
                x153 = rsv_CpteAsoc_Letra3
                x154 = rsv_CpteAsoc_Pto3
                x155 = rsv_CpteAsoc_Nro3
            End If



            Dim i As Integer = 0
            For i = 0 To reser_ListView.Items.Count - 1

                x_16 = reser_ListView.Items(i).SubItems(1).Text.Trim
                x_17 = reser_ListView.Items(i).SubItems(2).Text.Trim
                x_18 = Convert.ToDouble(reser_ListView.Items(i).SubItems(3).Text.Trim)
                x_19 = Convert.ToDouble(reser_ListView.Items(i).SubItems(4).Text.Trim)
                x_20 = Convert.ToDouble(reser_ListView.Items(i).SubItems(5).Text.Trim)
                x_21 = Convert.ToDouble(reser_ListView.Items(i).SubItems(6).Text.Trim)

                x_16 = x_16.Replace("'", " ")
                x_17 = x_17.Replace("'", " ")

                x_22 = x_22 + 1

                Sql = ""
                Sql = "Insert into Express_Movimientos (Fecha,TipoComprobante,LetraComprobante,NumeroComprobante,Contado,Cliente,Nombre,Domicilio,Ciudad,"
                Sql = Sql & "Provincia,Telefono,TipoResponsable,TipoDocumento,NumeroDocumento,Cuit,Codigo,Producto,Cantidad,Precio,Alicuota,"
                Sql = Sql & "SubTotal,Orden,NetoGravado,Exento,Neto105,Neto21,Neto27,Iva105,Iva21,Iva27,ImporteTotal,"
                Sql = Sql & "Tarj1,Tarj2,Tarj3,Tarj4,Tarj5,Tarj6,ImpTarj1,ImpTarj2,ImpTarj3,ImpTarj4,ImpTarj5,ImpTarj6,"
                Sql = Sql & "Cupon1,Cupon2,Cupon3,Cupon4,Cupon5,Cupon6,Cuotas1,Cuotas2,Cuotas3,Cuotas4,"
                Sql = Sql & "Efectivo,CtaCte,Numero,CaeAfip,FechaVtoCaeAfip,TipoDocRecepAfip,NroDocRecepAfip,"
                Sql = Sql & "AsocC_Cuit1,AsocC_Tipo1,AsocC_Letra1,AsocC_Pto1,AsocC_Nro1,"
                Sql = Sql & "AsocC_Cuit2,AsocC_Tipo2,AsocC_Letra2,AsocC_Pto2,AsocC_Nro2,"
                Sql = Sql & "AsocC_Cuit3,AsocC_Tipo3,AsocC_Letra3,AsocC_Pto3,AsocC_Nro3,"
                Sql = Sql & "UsuarioAlta,HoraAlta,FechaAlta) Values ("
                Sql = Sql & "'" & x_1 & "'," & x_2 & ",'" & x_3 & "','" & x_4 & "'," & x_5 & "," & x_6 & ",'" & x_7 & "','" & x_8 & "','" & x_9 & "',"
                Sql = Sql & "'" & x_10 & "','" & x_11 & "'," & x_12 & "," & x_13 & "," & x_14 & "," & x_15 & ",'" & x_16 & "','" & x_17 & "'," & x_18 & "," & x_19 & "," & x_20 & ","
                Sql = Sql & "" & x_21 & "," & x_22 & "," & x_23 & "," & x_24 & "," & x_25 & "," & x_26 & "," & x_27 & "," & x_28 & "," & x_29 & "," & x_30 & "," & x_31 & ","
                Sql = Sql & "" & x_32 & "," & x_33 & "," & x_34 & "," & x_35 & "," & x_36 & "," & x_37 & "," & x_38 & "," & x_39 & "," & x_40 & "," & x_41 & "," & x_42 & "," & x_43 & ","
                Sql = Sql & "" & x_44 & "," & x_45 & "," & x_46 & "," & x_47 & "," & x_48 & "," & x_49 & "," & x_50 & "," & x_51 & "," & x_52 & "," & x_53 & ","
                Sql = Sql & "" & x_56 & "," & x_57 & "," & x_58 & ",'" & x_59 & "','" & x_60 & "'," & x_61 & "," & x_62 & ","
                Sql = Sql & "'" & x131 & "','" & x132 & "','" & x133 & "','" & x134 & "','" & x135 & "',"
                Sql = Sql & "'" & x141 & "','" & x142 & "','" & x143 & "','" & x144 & "','" & x145 & "',"
                Sql = Sql & "'" & x151 & "','" & x152 & "','" & x153 & "','" & x154 & "','" & x155 & "',"
                Sql = Sql & "" & j1 & ",'" & j2 & "','" & j3 & "')"

                Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
                cmdActualizar.ExecuteNonQuery()
                cmdActualizar.Dispose()

            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString & " Error al grabar Express_Movimientos", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Private Sub Salvar_Presupuestos()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = ""

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim x_1 As String = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            Dim x_2 As Byte = 1                                                     'Tipo Comprobante
            Dim x_3 As String = letra_comprobante                                   'Letra Comprobante
            Dim x_4 As String = numero_comprobante                                  'Numero Comprobante
            Dim x_5 As Byte = 1                                                     'Contado
            Dim x_6 As Double = Numero_Cliente                                      'Numero de Cliente
            Dim x_7 As String = Microsoft.VisualBasic.Left(Nombre_Cliente, 100)     'Nombre del Cliente
            Dim x_8 As String = Microsoft.VisualBasic.Left(Domicilio_Cliente, 100)  'Domicilio del Cliente
            Dim x_9 As String = Microsoft.VisualBasic.Left(Ciudad_Cliente, 100)     'Ciudad del Cliente
            Dim x_10 As String = Microsoft.VisualBasic.Left(Provincia_Cliente, 100) 'Provincia del Cliente
            Dim x_11 As String = Microsoft.VisualBasic.Left(Telefono_Cliente, 40)   'Telefono del Cliente
            Dim x_12 As Byte = TipoResponsable                                      'Tipo de Responsable  
            Dim x_13 As Byte = Tipo_Documento_Cliente                               'Tipo de Documento
            Dim x_14 As Double = Numero_Documento_Cliente                           'Numero de Documento
            Dim x_15 As Double = Numero_Cuit_Cliente                                'Cuit

            Dim x_16 As String = ""                       'Codigo
            Dim x_17 As String = ""                       'Producto

            Dim x_18 As Double = 0                        'Cantidad
            Dim x_19 As Double = 0                        'Precio
            Dim x_20 As Double = 0                        'Alicuota
            Dim x_21 As Double = 0                        'SubTotal

            Dim x_22 As Integer = 0                       'Orden


            Dim x_23 As Double = reser_Neto_105 + reser_Neto_21  'NetoGravado
            Dim x_24 As Double = reser_Importe_Exento            'Exento
            Dim x_25 As Double = reser_Neto_105                  'Neto105
            Dim x_26 As Double = reser_Neto_21                   'Neto21
            Dim x_27 As Double = 0                               'Neto27
            Dim x_28 As Double = reser_Iva_105                   'Iva105
            Dim x_29 As Double = reser_Iva_21                    'Iva21
            Dim x_30 As Double = 0                               'Iva27
            Dim x_31 As Double = reser_Total                     'Importe Total

            Dim x_32 As Byte = 0                          ' Nro Tarjeta 
            Dim x_33 As Byte = 0                          ' Nro Tarjeta 
            Dim x_34 As Byte = 0                          ' Nro Tarjeta 
            Dim x_35 As Byte = 0                          ' Nro Tarjeta 
            Dim x_36 As Byte = 0                          ' Nro Tarjeta 
            Dim x_37 As Byte = 0                          ' Nro Tarjeta 
            Dim x_38 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_39 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_40 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_41 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_42 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_43 As Double = 0                        ' Imp Nro Tarjeta 
            Dim x_44 As Integer = 0                       ' Cupon 1
            Dim x_45 As Integer = 0                       ' Cupon 2
            Dim x_46 As Integer = 0                       ' Cupon 3
            Dim x_47 As Integer = 0                       ' Cupon 4
            Dim x_48 As Integer = 0                       ' Cupon 5
            Dim x_49 As Integer = 0                       ' Cupon 6
            Dim x_50 As Byte = 0                          ' Cuotas 1
            Dim x_51 As Byte = 0                          ' Cuotas 2
            Dim x_52 As Byte = 0                          ' Cuotas 3
            Dim x_53 As Byte = 0                          ' Cuotas 4

            If TextBox5.Text.Trim <> "" Then
                If CDbl(TextBox5.Text.Trim) <> 0 Then
                    x_32 = 1
                    x_38 = CDbl(TextBox5.Text.Trim)
                    If TextBox13.Text.Trim <> "" Then
                        If Val(TextBox13.Text.Trim) <> 0 Then
                            x_44 = Val(TextBox13.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox6.Text.Trim <> "" Then
                If CDbl(TextBox6.Text.Trim) <> 0 Then
                    x_33 = 1
                    x_39 = CDbl(TextBox6.Text.Trim)
                    If TextBox15.Text.Trim <> "" Then
                        If Val(TextBox15.Text.Trim) <> 0 Then
                            x_45 = Val(TextBox15.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox7.Text.Trim <> "" Then
                If CDbl(TextBox7.Text.Trim) <> 0 Then
                    x_34 = 1
                    x_40 = CDbl(TextBox7.Text.Trim)
                    If TextBox17.Text.Trim <> "" Then
                        If Val(TextBox17.Text.Trim) <> 0 Then
                            x_46 = Val(TextBox17.Text.Trim)
                        End If
                    End If
                    If TextBox14.Text.Trim <> "" Then
                        If Val(TextBox14.Text.Trim) <> 0 Then
                            x_50 = Val(TextBox14.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox8.Text.Trim <> "" Then
                If CDbl(TextBox8.Text.Trim) <> 0 Then
                    x_35 = 1
                    x_41 = CDbl(TextBox8.Text.Trim)
                    If TextBox18.Text.Trim <> "" Then
                        If Val(TextBox18.Text.Trim) <> 0 Then
                            x_47 = Val(TextBox18.Text.Trim)
                        End If
                    End If
                    If TextBox16.Text.Trim <> "" Then
                        If Val(TextBox16.Text.Trim) <> 0 Then
                            x_51 = Val(TextBox16.Text.Trim)
                        End If
                    End If
                End If
            End If

            If TextBox9.Text.Trim <> "" Then
                If CDbl(TextBox9.Text.Trim) <> 0 Then
                    x_36 = 1
                    x_42 = CDbl(TextBox9.Text.Trim)

                    If TextBox19.Text.Trim <> "" Then
                        If Val(TextBox19.Text.Trim) <> 0 Then
                            x_48 = Val(TextBox19.Text.Trim)
                        End If
                    End If
                    If TextBox20.Text.Trim <> "" Then
                        If Val(TextBox20.Text.Trim) <> 0 Then
                            x_52 = Val(TextBox20.Text.Trim)
                        End If
                    End If

                End If
            End If


            If TextBox10.Text.Trim <> "" Then
                If CDbl(TextBox10.Text.Trim) <> 0 Then
                    x_37 = 1
                    x_43 = CDbl(TextBox10.Text.Trim)
                    If TextBox21.Text.Trim <> "" Then
                        If Val(TextBox21.Text.Trim) <> 0 Then
                            x_49 = Val(TextBox21.Text.Trim)
                        End If
                    End If
                    If TextBox22.Text.Trim <> "" Then
                        If Val(TextBox22.Text.Trim) <> 0 Then
                            x_53 = Val(TextBox22.Text.Trim)
                        End If
                    End If

                End If
            End If


            Dim x_56 As Double = 0                        ' Efectivo
            Dim x_57 As Double = 0                        ' ctaCte
            Dim x_58 As Long = rsv_Numero                 ' Numero de Operacion

            If TextBox1.Text.Trim <> "" Then
                If Val(TextBox1.Text.Trim) <> 0 Then
                    x_56 = Val(TextBox1.Text.Trim)
                End If
            End If
            If TextBox4.Text.Trim <> "" Then
                If Val(TextBox4.Text.Trim) <> 0 Then
                    x_57 = Val(TextBox4.Text.Trim)
                End If
            End If


            Dim x_59 As String = Cae_Afip                 'CaeAfip
            Dim x_60 As String = FecVtoCae_Afip           'FechaVtoCae

            Dim x_61 As Integer = TipoDocRecep_Afip       'TipoDocRecep
            Dim x_62 As Double = NroDocRecep_Afip         'NroDocRecep

            Dim i As Integer = 0
            For i = 0 To reser_ListView.Items.Count - 1

                x_16 = reser_ListView.Items(i).SubItems(1).Text.Trim
                x_17 = reser_ListView.Items(i).SubItems(2).Text.Trim
                x_18 = Convert.ToDouble(reser_ListView.Items(i).SubItems(3).Text.Trim)
                x_19 = Convert.ToDouble(reser_ListView.Items(i).SubItems(4).Text.Trim)
                x_20 = Convert.ToDouble(reser_ListView.Items(i).SubItems(5).Text.Trim)
                x_21 = Convert.ToDouble(reser_ListView.Items(i).SubItems(6).Text.Trim)

                x_16 = x_16.Replace("'", " ")
                x_17 = x_17.Replace("'", " ")

                x_22 = x_22 + 1

                Sql = ""
                Sql = "Insert into Express_Presupuestos (Fecha,TipoComprobante,LetraComprobante,NumeroComprobante,Contado,Cliente,Nombre,Domicilio,Ciudad,"
                Sql = Sql & "Provincia,Telefono,TipoResponsable,TipoDocumento,NumeroDocumento,Cuit,Codigo,Producto,Cantidad,Precio,Alicuota,"
                Sql = Sql & "SubTotal,Orden,NetoGravado,Exento,Neto105,Neto21,Neto27,Iva105,Iva21,Iva27,ImporteTotal,"
                Sql = Sql & "Tarj1,Tarj2,Tarj3,Tarj4,Tarj5,Tarj6,ImpTarj1,ImpTarj2,ImpTarj3,ImpTarj4,ImpTarj5,ImpTarj6,"
                Sql = Sql & "Cupon1,Cupon2,Cupon3,Cupon4,Cupon5,Cupon6,Cuotas1,Cuotas2,Cuotas3,Cuotas4,"
                Sql = Sql & "Efectivo,CtaCte,Numero,CaeAfip,FechaVtoCaeAfip,TipoDocRecepAfip,NroDocRecepAfip,"
                Sql = Sql & "UsuarioAlta,HoraAlta,FechaAlta) Values ("
                Sql = Sql & "'" & x_1 & "'," & x_2 & ",'" & x_3 & "','" & x_4 & "'," & x_5 & "," & x_6 & ",'" & x_7 & "','" & x_8 & "','" & x_9 & "',"
                Sql = Sql & "'" & x_10 & "','" & x_11 & "'," & x_12 & "," & x_13 & "," & x_14 & "," & x_15 & ",'" & x_16 & "','" & x_17 & "'," & x_18 & "," & x_19 & "," & x_20 & ","
                Sql = Sql & "" & x_21 & "," & x_22 & "," & x_23 & "," & x_24 & "," & x_25 & "," & x_26 & "," & x_27 & "," & x_28 & "," & x_29 & "," & x_30 & "," & x_31 & ","
                Sql = Sql & "" & x_32 & "," & x_33 & "," & x_34 & "," & x_35 & "," & x_36 & "," & x_37 & "," & x_38 & "," & x_39 & "," & x_40 & "," & x_41 & "," & x_42 & "," & x_43 & ","
                Sql = Sql & "" & x_44 & "," & x_45 & "," & x_46 & "," & x_47 & "," & x_48 & "," & x_49 & "," & x_50 & "," & x_51 & "," & x_52 & "," & x_53 & ","
                Sql = Sql & "" & x_56 & "," & x_57 & "," & x_58 & ",'" & x_59 & "','" & x_60 & "'," & x_61 & "," & x_62 & ","
                Sql = Sql & "" & j1 & ",'" & j2 & "','" & j3 & "')"

                Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
                cmdActualizar.ExecuteNonQuery()
                cmdActualizar.Dispose()

            Next

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString & " Error al grabar Express_Presupuestos", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub


    Private Sub Salvar_Cuenta_Corriente(ByVal x As Byte)
        Try
            Dim x1 As Double = 0
            Dim x2 As String = ""
            Dim x3 As String = ""
            Dim x4 As Byte = 0
            Dim x5 As Byte = 0
            Dim x6 As String = ""
            Dim x7 As String = ""
            Dim x8 As Double = 0
            Dim x9 As String = ""
            Dim x10 As Integer = 0
            Dim x11 As Double = 0
            Dim x12 As String = " "
            Dim x13 As Integer = 0

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")

            x1 = Val(TextBox11.Text.Trim)
            x2 = j2
            x3 = j2

            If x = 1 Or x = 5 Then
                x4 = 1
                x5 = 1
            End If
            If x = 2 Or x = 6 Then
                x4 = 1
                x5 = 2
            End If
            If x = 3 Or x = 7 Then
                x4 = 2
                x5 = 3
            End If

            If x = 1 Or x = 2 Or x = 3 Then
                x6 = letra_comprobante
                x7 = numero_comprobante
            End If
            If x = 5 Or x = 6 Or x = 7 Then
                x6 = "V"
                x7 = Formatea_Numero_Comprobante(9999, rsv_Numero)
            End If

            x8 = CDbl(TextBox4.Text.Trim)
            x9 = "COMPROBANTE DE REFERENCIA "

            x10 = 1
            x11 = 0
            x12 = rsv_Numero

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Insert Into Express_CuentaCorriente_Clientes("
            InsSql = InsSql & "Cliente,Fecha,FechaImputado,DebCre,CodigoMovimiento,LetraComprobante,NumeroComprobante,Importe,Detalle,Sucursal,"
            InsSql = InsSql & "NumeroOperacion,Asignacion,CaeAfip,FechaVtoCaeAfip,"
            InsSql = InsSql & "UsuarioAlta,FechaAlta,HoraAlta,Estado) Values ("
            InsSql = InsSql & "" & x1 & ",'" & x2 & "','" & x3 & "'," & x4 & "," & x5 & ",'" & x6 & "','" & x7 & "'," & x8 & ",'" & x9 & "'," & x10 & ","
            InsSql = InsSql & "'" & x12 & "'," & x13 & ",'" & Cae_Afip & "','" & FecVtoCae_Afip & "',"
            InsSql = InsSql & "" & j1 & ",'" & j2 & "','" & j3 & "',0)"

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString & " Error al grabar Express_CuentaCorriente_Clientes", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub salvar_iva_ventas(x)
        Try

            Dim x1 As String = ""
            Dim x2 As String = ""
            Dim x3 As String = ""
            Dim x4 As String = ""
            Dim x5 As String = ""
            Dim x6 As String = ""
            Dim x7 As Double = 0
            Dim x8 As String = ""
            Dim x9 As Double = 0
            Dim x10 As Double = 0
            Dim x11 As Double = 0
            Dim x12 As Double = 0
            Dim x13 As Double = 0
            Dim x14 As Double = 0
            Dim x15 As Double = 0
            Dim x16 As Double = 0
            Dim x17 As Double = 0
            Dim x18 As Double = 0
            Dim x19 As Integer = 0
            Dim x20 As Integer = 0
            Dim x21 As Double = 0
            Dim x22 As Integer = 0
            Dim x23 As Double = 0
            Dim x24 As String = ""
            Dim x25 As Double = 0
            Dim x26 As Double = 0

            Dim x60 As Integer = Tipo_Documento_Cliente
            Dim x61 As Double = Numero_Documento_Cliente
            Dim x62 As Byte = 1

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")

            x1 = j2
            x2 = j2

            If x = 1 Then
                x3 = "FA"
            End If
            If x = 2 Then
                x3 = "ND"
            End If
            If x = 3 Then
                x3 = "NC"
            End If

            x4 = letra_comprobante
            x5 = numero_comprobante

            x6 = TipoResponsable
            x7 = Numero_Cliente
            x8 = Nombre_Cliente
            x8 = Microsoft.VisualBasic.Left(x8.ToString, 50)
            x9 = reser_Neto_105
            x25 = reser_Neto_21
            x10 = 0
            x11 = 0
            x12 = reser_Iva_105
            x13 = reser_Iva_21
            x14 = 0
            x15 = reser_Importe_Exento
            x16 = 0
            x17 = 0
            x18 = reser_Total
            x19 = 0
            x20 = 0
            x21 = Numero_Cuit_Cliente
            x22 = rsv_Numero
            x23 = 0

            x26 = reser_Neto_105 + reser_Neto_21

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Insert into Express_Iva_ventas ("
            InsSql = InsSql & "Fecha,FechaImputacion,TipoComprobante,LetraComprobante,NumeroComprobante,TipoResponsable,"
            InsSql = InsSql & "Cliente,Nombre,NetoGravado,NetoGravado105,NetoGravado21,ConceptosNoGravados,Iva25,Iva105,Iva21,Iva27,Exento,"
            InsSql = InsSql & "Retenciones,Percepciones,Total,Rubro,SubRubro,Cuit,PuntoDeVenta,NumeroOperacion,ImpuestosInternos,IngresosBrutos,"
            InsSql = InsSql & "CaeAfip,FechaVtoCaeAfip,Electronico,"
            InsSql = InsSql & "UsuarioAlta,FechaAlta,HoraAlta,Estado,TipoDocumento,NumeroDocumento) Values ("
            InsSql = InsSql & "'" & x1 & "','" & x2 & "','" & x3 & "','" & x4 & "','" & x5 & "'," & x6 & ","
            InsSql = InsSql & "" & x7 & ",'" & x8 & "'," & x26 & "," & x9 & "," & x25 & "," & x10 & "," & x11 & "," & x12 & "," & x13 & "," & x14 & "," & x15 & ","
            InsSql = InsSql & "" & x16 & "," & x17 & "," & x18 & "," & x19 & "," & x20 & "," & x21 & "," & x22 & "," & x23 & "," & x10 & "," & x16 & ","
            InsSql = InsSql & "'" & Cae_Afip & "','" & FecVtoCae_Afip & "'," & x62 & ","
            InsSql = InsSql & "" & j1 & ",'" & j2 & "','" & j3 & "',0," & x60 & "," & x61 & ")"

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString & " Error al grabar Iva_Ventas", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub boton_posicion()

        If reser_posicion = 1 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = TextBox2.Text.Trim
            TextBox11.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 2 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = "0.00"
            TextBox5.Text = TextBox2.Text.Trim
            TextBox13.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 3 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = TextBox2.Text.Trim
            TextBox15.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 4 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            TextBox7.Text = TextBox2.Text.Trim
            TextBox17.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 5 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            TextBox7.Text = "0.00"
            TextBox8.Text = TextBox2.Text.Trim
            TextBox18.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 6 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            TextBox7.Text = "0.00"
            TextBox8.Text = "0.00"
            TextBox9.Text = TextBox2.Text.Trim
            TextBox19.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 7 Then
            TextBox1.Text = "0.00"
            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            TextBox7.Text = "0.00"
            TextBox8.Text = "0.00"
            TextBox9.Text = "0.00"
            TextBox10.Text = TextBox2.Text.Trim
            TextBox21.Select()
            reser_posicion = reser_posicion + 1
            Exit Sub
        End If

        If reser_posicion = 8 Then
            TextBox1.Text = TextBox2.Text.Trim
            TextBox4.Text = "0.00"
            TextBox5.Text = "0.00"
            TextBox6.Text = "0.00"
            TextBox7.Text = "0.00"
            TextBox8.Text = "0.00"
            TextBox9.Text = "0.00"
            TextBox10.Text = "0.00"
            TextBox1.Select()
            reser_posicion = 1
            Exit Sub
        End If

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Call boton_posicion()
    End Sub

    Private Sub logica_facturacion_fiscal(ByVal xPto As Byte,
                                          ByVal xTipoComprobante As Byte,
                                          ByRef xMens_Error As String, ByRef xSi_Error As Boolean)
        xSi_Error = False

        Dim r As Boolean = False
        r = state_service_afip()
        If r = False Then
            xSi_Error = True
            xMens_Error = "Problemas en los servicios de Afip"
            Exit Sub
        End If

        TipoDocRecep_Afip = 0
        NroDocRecep_Afip = 0

        'Leo nuevamente datos del cliente

        Dim txt_ptovta As String = ""
        Dim txt_tipo As String = ""
        Dim cod_err As Byte = 0
        Dim msg_err As String = ""

        txt_ptovta = xPto

        If letra_comprobante = "A" Then
            If xTipoComprobante = 1 Then
                txt_tipo = "01"
            End If
            If xTipoComprobante = 2 Then
                txt_tipo = "02"
            End If
            If xTipoComprobante = 3 Then
                txt_tipo = "03"
            End If
        Else
            If xTipoComprobante = 1 Then
                txt_tipo = "06"
            End If
            If xTipoComprobante = 2 Then
                txt_tipo = "07"
            End If
            If xTipoComprobante = 3 Then
                txt_tipo = "08"
            End If

        End If

        Dim Path_Cert As String = ""
        Dim Path_Tickets As String = ""
        Dim Path_Envios As String = ""
        Dim Path_Respuestas As String = ""
        Dim Path_Consultas As String = ""
        Dim Llave As String = ""

        Call configuracion_factura_electronica(Path_Cert, Path_Tickets, Path_Envios, Path_Respuestas, Path_Consultas, Llave)

        Path_Tickets = Path_Tickets & "\" & txt_ptovta.Trim

        rsv_Afip_xml = Path_Respuestas & "\" & txt_ptovta.Trim

        r = False

        Dim txt_ultimo_num_comp As String = ""
        txt_ultimo_num_comp = consulta_ultimo_comprobante_afip(txt_ptovta, txt_tipo, cod_err, msg_err, Path_Tickets)

        If cod_err <> 0 Then
            xSi_Error = True
            xMens_Error = "Problemas en Retornar Ultimo Nro. Comprobante " & msg_err & " Punto de Venta Utilizado " & txt_ptovta
            Exit Sub
        End If

        If txt_ultimo_num_comp.Trim = "" Then
            xSi_Error = True
            xMens_Error = "Problemas en Retornar Ultimo Nro. Comprobante "
            Exit Sub
        End If

        If msg_err.Trim <> "" Then
            If msg_err.Trim <> " 4 IMPORTANTE: El 01/11/2016 se renovarán los certificados SSL utilizados por los webservices de AFIP. Los nuevos certificados utilizarán el algoritmo de encriptación SHA-2. Para más información http://www.afip.gob.ar/ws/comoAfectaElCambio.asp" Then
                xSi_Error = False
                xMens_Error = msg_err.Trim
            End If
        End If

        ' Envío de Comprobante Electrónico

        Dim txt_token As String = ""
        Dim txt_sign As String = ""
        Dim txt_cuit As String = ""
        Dim arg_e As Byte = 0

        Call lectura_ticket(txt_token, txt_sign, txt_cuit, arg_e, Path_Tickets)

        If arg_e Then
            xSi_Error = True
            xMens_Error = "Problemas en lectura de Ticket"
            Exit Sub
        End If

        If txt_token.Trim = "" Or txt_sign.Trim = "" Or txt_cuit = "" Then
            xSi_Error = True
            xMens_Error = "Problemas en lectura de Ticket"
            Exit Sub
        End If


        Dim numero_comprobante_final As String = CStr(Val(txt_ultimo_num_comp) + 1)

        Dim txt_con As String = "3"
        Dim txt_doctipo As String = ""
        Dim txt_docnro As String = ""
        Dim txt_cbtedes As String = CStr(Val(txt_ultimo_num_comp) + 1)
        Dim txt_cbtehas As String = CStr(Val(txt_ultimo_num_comp) + 1)
        Dim txt_cbteFch As String = DateTime.Now.ToString("yyyyMMdd")


        Dim txt_imptot As String = ""
        Dim txt_imptotconc As String = ""
        Dim txt_impneto As String = ""
        Dim txt_impopex As String = ""
        Dim txt_imptrib As String = ""
        Dim txt_impiva As String = ""

        Dim txt_fecserdes As String = DateTime.Now.ToString("yyyyMMdd")
        Dim txt_fecserhas As String = DateTime.Now.ToString("yyyyMMdd")
        Dim txt_fecvtopago As String = DateTime.Now.ToString("yyyyMMdd")

        Dim txt_monid As String = "PES"
        Dim txt_moncot As String = "1"

        Dim txt_iva_baseimp1 As String = ""
        Dim txt_iva_id1 As String = ""
        Dim txt_iva_imp1 As String = ""

        Dim txt_iva_baseimp2 As String = ""
        Dim txt_iva_id2 As String = ""
        Dim txt_iva_imp2 As String = ""

        Dim txt_letra_comp As String = ""
        Dim txt_nro_comp As String = ""

        Dim txt_cae_result As String = ""
        Dim txt_cae As String = ""
        Dim txt_Fec_vto_cae As String = ""
        Dim txt_msg_err As String = ""

        Dim txt_ImpInternos As String = ""
        Dim txt_IngBrutos As String = ""

        Dim Cant_Alic As Byte = 0

        txt_imptot = reser_Total
        txt_imptotconc = "0.0"


        txt_impneto = reser_Neto_105 + reser_Neto_21
        txt_impopex = reser_Importe_Exento
        txt_imptrib = "0.00"
        txt_imptrib = "0.00"
        txt_impiva = reser_Iva_105 + reser_Iva_21

        txt_iva_id1 = "4"
        txt_iva_imp1 = reser_Iva_105
        txt_iva_baseimp1 = reser_Neto_105

        txt_iva_id2 = "5"
        txt_iva_imp2 = reser_Iva_21
        txt_iva_baseimp2 = reser_Neto_21

        If Convert.ToDouble(reser_Iva_105) <> 0 Then
            Cant_Alic = Cant_Alic + 1
        End If
        If Convert.ToDouble(reser_Iva_21) <> 0 Then
            Cant_Alic = Cant_Alic + 1
        End If

        'Comprobantes Asociados

        Dim Cant_CpteAsoc As Byte = 0

        Dim txt_CpteAsoc_Cuit1 As String = ""
        Dim txt_CpteAsoc_Nro1 As String = ""
        Dim txt_CpteAsoc_PtoVta1 As String = ""
        Dim txt_CpteAsoc_Tipo1 As String = ""

        Dim txt_CpteAsoc_Cuit2 As String = ""
        Dim txt_CpteAsoc_Nro2 As String = ""
        Dim txt_CpteAsoc_PtoVta2 As String = ""
        Dim txt_CpteAsoc_Tipo2 As String = ""

        Dim txt_CpteAsoc_Cuit3 As String = ""
        Dim txt_CpteAsoc_Nro3 As String = ""
        Dim txt_CpteAsoc_PtoVta3 As String = ""
        Dim txt_CpteAsoc_Tipo3 As String = ""

        If xTipoComprobante <> 1 Then

            'Primer Comprobante Asociado
            If rsv_CpteAsoc_Nro1 <> 0 Then
                Cant_CpteAsoc = 1
                txt_CpteAsoc_Cuit1 = rsv_CpteAsoc_Cuit1
                txt_CpteAsoc_Tipo1 = "1"
                txt_CpteAsoc_PtoVta1 = rsv_CpteAsoc_Pto1
                txt_CpteAsoc_Nro1 = rsv_CpteAsoc_Nro1

                If rsv_CpteAsoc_Tipo1.Trim.ToUpper = "FA" Then
                    If rsv_CpteAsoc_Letra1.Trim.ToUpper = "A" Then
                        txt_CpteAsoc_Tipo1 = "1"
                    End If
                    If rsv_CpteAsoc_Letra1.Trim.ToUpper = "B" Then
                        txt_CpteAsoc_Tipo1 = "6"
                    End If
                End If
                If rsv_CpteAsoc_Tipo1.Trim.ToUpper = "ND" Then
                    If rsv_CpteAsoc_Letra1.Trim.ToUpper = "A" Then
                        txt_CpteAsoc_Tipo1 = "2"
                    End If
                    If rsv_CpteAsoc_Letra1.Trim.ToUpper = "B" Then
                        txt_CpteAsoc_Tipo1 = "7"
                    End If
                End If
            End If

            If rsv_CpteAsoc_Nro2 <> 0 Then
                Cant_CpteAsoc = 2
                txt_CpteAsoc_Cuit2 = rsv_CpteAsoc_Cuit2
                txt_CpteAsoc_Tipo2 = "1"
                txt_CpteAsoc_PtoVta2 = rsv_CpteAsoc_Pto2
                txt_CpteAsoc_Nro2 = rsv_CpteAsoc_Nro2

                If rsv_CpteAsoc_Tipo2.Trim.ToUpper = "FA" Then
                    If rsv_CpteAsoc_Letra2.Trim.ToUpper = "A" Then
                        txt_CpteAsoc_Tipo2 = "1"
                    End If
                    If rsv_CpteAsoc_Letra2.Trim.ToUpper = "B" Then
                        txt_CpteAsoc_Tipo2 = "6"
                    End If
                End If
                If rsv_CpteAsoc_Tipo2.Trim.ToUpper = "ND" Then
                    If rsv_CpteAsoc_Letra2.Trim.ToUpper = "A" Then
                        txt_CpteAsoc_Tipo2 = "2"
                    End If
                    If rsv_CpteAsoc_Letra2.Trim.ToUpper = "B" Then
                        txt_CpteAsoc_Tipo2 = "7"
                    End If
                End If
            End If

            If rsv_CpteAsoc_Nro3 <> 0 Then
                Cant_CpteAsoc = 3
                txt_CpteAsoc_Cuit3 = rsv_CpteAsoc_Cuit3
                txt_CpteAsoc_Tipo3 = "1"
                txt_CpteAsoc_PtoVta3 = rsv_CpteAsoc_Pto3
                txt_CpteAsoc_Nro3 = rsv_CpteAsoc_Nro3

                If rsv_CpteAsoc_Tipo3.Trim.ToUpper = "FA" Then
                    If rsv_CpteAsoc_Letra3.Trim.ToUpper = "A" Then
                        txt_CpteAsoc_Tipo3 = "1"
                    End If
                    If rsv_CpteAsoc_Letra3.Trim.ToUpper = "B" Then
                        txt_CpteAsoc_Tipo3 = "6"
                    End If
                End If
                If rsv_CpteAsoc_Tipo3.Trim.ToUpper = "ND" Then
                    If rsv_CpteAsoc_Letra3.Trim.ToUpper = "A" Then
                        txt_CpteAsoc_Tipo3 = "2"
                    End If
                    If rsv_CpteAsoc_Letra3.Trim.ToUpper = "B" Then
                        txt_CpteAsoc_Tipo3 = "7"
                    End If
                End If
            End If

        End If


        If letra_comprobante = "A" Then
            txt_doctipo = "80"
            txt_docnro = CStr(Numero_Cuit_Cliente)
        End If

        If letra_comprobante = "B" Then
            txt_doctipo = CStr(Tipo_Documento_Cliente)
            txt_docnro = CStr(Numero_Documento_Cliente)

            If TipoResponsable = 2 Then
                If Numero_Documento_Cliente = 0 Then
                    txt_doctipo = "99"
                    txt_docnro = "0"
                Else
                    txt_doctipo = "96"
                    txt_docnro = CStr(Numero_Documento_Cliente)
                End If
            End If

            If TipoResponsable <> 2 Then
                txt_doctipo = "80"
                txt_docnro = CStr(Numero_Cuit_Cliente)
            End If

        End If

        TipoDocRecep_Afip = Val(txt_doctipo)
        NroDocRecep_Afip = Val(txt_docnro)


        txt_letra_comp = letra_comprobante
        txt_nro_comp = Formatea_Numero_Comprobante(Val(txt_ptovta), Val(numero_comprobante_final))

        TextBox12.Text = Val(numero_comprobante_final)

        Dim txt_CondicionIVAReceptorId As String = RetornaTipoResponsableReceptor(TipoResponsable).ToString

        Call FECAESolicitar(txt_token, txt_sign,
                                             txt_cuit, txt_ptovta, txt_tipo,
                                             txt_con, txt_doctipo, txt_docnro, txt_cbtedes,
                                             txt_cbtehas, txt_cbteFch, txt_imptot, txt_imptotconc, txt_impneto,
                                             txt_impopex, txt_imptrib, txt_impiva, txt_fecserdes,
                                             txt_fecserhas, txt_fecvtopago, txt_monid, txt_moncot,
                                             txt_iva_baseimp1, txt_iva_id1, txt_iva_imp1,
                                             txt_iva_baseimp2, txt_iva_id2, txt_iva_imp2,
                                             txt_letra_comp, txt_nro_comp, Cant_Alic,
                                             Cant_CpteAsoc, txt_CpteAsoc_Cuit1, txt_CpteAsoc_Tipo1, txt_CpteAsoc_PtoVta1, txt_CpteAsoc_Nro1,
                                             txt_CpteAsoc_Cuit2, txt_CpteAsoc_Tipo2, txt_CpteAsoc_PtoVta2, txt_CpteAsoc_Nro2,
                                             txt_CpteAsoc_Cuit3, txt_CpteAsoc_Tipo3, txt_CpteAsoc_PtoVta3, txt_CpteAsoc_Nro3,
                                             txt_CondicionIVAReceptorId,
                                             txt_cae_result, txt_cae, txt_Fec_vto_cae, txt_msg_err)

        If txt_msg_err.Trim <> "" Then
            xSi_Error = False
            xMens_Error = "Mensaje de Afip " & txt_msg_err.Trim
        End If


        xSi_Error = True
        xMens_Error = "Comprobante no aprobado por Afip"


        If txt_cae_result = "A" Then

            Cae_Afip = txt_cae
            FecVtoCae_Afip = txt_Fec_vto_cae

            letra_comprobante = txt_letra_comp
            numero_comprobante = txt_nro_comp

            xSi_Error = False
            xMens_Error = ""

        End If


    End Sub
    Private Function RetornaTipoResponsableReceptor(ByVal Codigo As Integer) As Integer
        Dim r As Integer = 5
        If Codigo = 1 Then
            r = 1
        End If
        If Codigo = 2 Then
            r = 5
        End If
        If Codigo = 3 Then
            r = 4
        End If
        If Codigo = 4 Then
            r = 6
        End If
        If Codigo = 5 Then
            r = 13
        End If
        If Codigo = 6 Then
            r = 7
        End If
        Return r
    End Function

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Call Boton_Ta
    End Sub
    Private Sub Boton_Ta()
        Dim Formulario_open As New Formulario_202()
        Formulario_open.ShowDialog()
    End Sub

End Class