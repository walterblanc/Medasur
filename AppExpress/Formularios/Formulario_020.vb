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
Imports System.Threading
Public Class Formulario_020
    Private trd As Thread

    Dim reser_Cliente As Double = 0
    Dim fila As Integer = 0
    Dim indice_pago As Integer

    Dim rsv_numero_Recibo As Long = 0

    Dim x_mail1 As String = ""

    Dim e_mail As String = ""
    Dim e_Asunto As String = ""
    Dim e_Texto As String = ""
    Dim e_File As String = ""

    Public Sub New(ByVal v_Cliente As Double)
        InitializeComponent()
        reser_Cliente = v_Cliente
    End Sub
    Private Sub Formulario_020_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        inicializo_formulario()
        Lectura_Cliente()
        cargar_datagrid()
    End Sub

    Private Sub inicializo_formulario()
        TextBox6.Text = "0.00"
        TextBox22.Text = "0.00"
        DateTimePicker1.Value = Now.Date.AddDays(-60)
        DateTimePicker2.Value = Now.Date
        DateTimePicker3.Value = Now.Date
        GroupBox5.Visible = False
    End Sub

  
    Private Sub Lectura_Cliente()
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * from Express_Clientes WHERE (Numero= " & reser_Cliente & ") And (Estado=0) "

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    TextBox1.Text = drRecordSet("Numero").ToString
                    TextBox2.Text = drRecordSet("Nombre").ToString
                    TextBox7.Text = drRecordSet("Mail").ToString.Trim
                    x_mail1 = drRecordSet("Mail").ToString.Trim
                    DateTimePicker1.Focus()

                End If
            End If

            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub cargar_datagrid()
        Dim h As Integer = 0
        Dim Sql As String = ""

        Dim xFecha1 As String = FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate)
        Dim xFecha2 As String = FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate)

        Dim xSaldoDeudor As Double = 0
        Dim xSaldoAcredor As Double = 0

        Dim xSaldo As Double = 0

        Call saldo_cuenta_corriente(reser_Cliente, FormatDateTime(DateTimePicker1.Value, DateFormat.ShortDate),
                                  FormatDateTime(DateTimePicker2.Value, DateFormat.ShortDate), 2, xSaldoDeudor, xSaldoAcredor)

        xSaldo = xSaldoDeudor - xSaldoAcredor

        TextBox3.Text = FormatNumber(xSaldo, 2)

        Sql = "Select * from Express_CuentaCorriente_clientes Where (Cliente=" & reser_Cliente & ") And (Fecha>= '" & xFecha1 & "') "
        Sql = Sql & "ORDER BY Fecha,CodigoMovimiento,LetraComprobante,NumeroComprobante"


        With ListView1
            .Items.Clear()
            .Columns.Clear()
            .Refresh()
            .View = View.Details
            .GridLines = True
            .FullRowSelect = True
            ' añadir los nombres de columnas 
            .Columns.Add("Fecha", 70, HorizontalAlignment.Left)
            .Columns.Add("Tipo", 80, HorizontalAlignment.Left)
            .Columns.Add("Letra", 40, HorizontalAlignment.Left)
            .Columns.Add("Nro.", 120, HorizontalAlignment.Left)
            .Columns.Add("Detalle", 220, HorizontalAlignment.Left)
            .Columns.Add("Debe", 120, HorizontalAlignment.Right)
            .Columns.Add("Haber", 120, HorizontalAlignment.Right)
            .Columns.Add("Saldo", 120, HorizontalAlignment.Right)
            .Refresh()
        End With

        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

        Dim ConSql As New OleDbConnection(Conexion)
        If ConSql.State = ConnectionState.Closed Then
            ConSql.Open()
        End If

        Dim xSaldoAcumulado As Double = xSaldo

        Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
        Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
        If drRecordSet.HasRows Then 'Tiene filas
            Do While drRecordSet.Read

                If Val(drRecordSet("Estado").ToString) = 0 Then
                    If Val(drRecordSet("DebCre").ToString) = 1 Then
                        xSaldoAcumulado = xSaldoAcumulado + Convert.ToDouble(drRecordSet("Importe").ToString)
                    End If

                    If Val(drRecordSet("DebCre").ToString) = 2 Then
                        xSaldoAcumulado = xSaldoAcumulado - Convert.ToDouble(drRecordSet("Importe").ToString)
                    End If
                End If

                Dim Grilla As New ListViewItem(FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate))
                If Val(drRecordSet("CodigoMovimiento").ToString) = 1 Then
                    Grilla.SubItems.Add("FA")
                End If
                If Val(drRecordSet("CodigoMovimiento").ToString) = 2 Then
                    Grilla.SubItems.Add("ND")
                End If
                If Val(drRecordSet("CodigoMovimiento").ToString) = 3 Then
                    Grilla.SubItems.Add("NC")
                End If
                If Val(drRecordSet("CodigoMovimiento").ToString) = 4 Then
                    Grilla.SubItems.Add("RE")
                End If
                If Val(drRecordSet("CodigoMovimiento").ToString) = 5 Then
                    Grilla.SubItems.Add("AD")
                End If
                If Val(drRecordSet("CodigoMovimiento").ToString) = 6 Then
                    Grilla.SubItems.Add("AH")
                End If
                Grilla.SubItems.Add(drRecordSet("LetraComprobante").ToString)
                Grilla.SubItems.Add(drRecordSet("NumeroComprobante").ToString)
                Grilla.SubItems.Add(drRecordSet("Detalle").ToString)

                If Val(drRecordSet("DebCre").ToString) = 1 Then
                    Grilla.SubItems.Add(FormatNumber(Convert.ToDouble(drRecordSet("Importe").ToString), 2))
                    Grilla.SubItems.Add(" ")
                Else
                    Grilla.SubItems.Add(" ")
                    Grilla.SubItems.Add(FormatNumber(Convert.ToDouble(drRecordSet("Importe").ToString), 2))
                End If
                Grilla.SubItems.Add(FormatNumber(xSaldoAcumulado, 2))

                If Val(drRecordSet("Estado").ToString) = 9 Then
                    Grilla.ForeColor = Color.Red
                    Grilla.Font = New Font("Microsoft Sans Serif", 8.25!, FontStyle.Strikeout)
                End If

                ListView1.Items.Add(Grilla)

            Loop
        End If

        TextBox22.Text = FormatNumber(xSaldoAcumulado, 2)
        TextBox6.Text = TextBox22.Text

        drRecordSet.Close()

    End Sub

    Private Sub refrescar_indicadores()
        TextBox6.Text = "0.00"
    End Sub

    Private Sub TextBox13_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs)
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
    Private Sub TextBox6_Validated(ByVal sender As Object, ByVal e As System.EventArgs) Handles TextBox6.Validated
        If TextBox6.Text.Trim = "" Then
            TextBox6.Text = "0.00"
        End If
        If TextBox6.Text.Trim <> "" Then
            TextBox6.Text = FormatNumber(CDbl(TextBox6.Text.Trim), 2)
        End If
    End Sub
    Private Sub refrescar_pantalla()
        inicializo_formulario()
        cargar_datagrid()
    End Sub


    Private Sub Registro_Cuenta_Corriente()
        Try
            Dim Aux1 As Double = 0

            Aux1 = Math.Round(CDbl(TextBox6.Text.Trim), 2)

            Dim x1 As Double = 0
            Dim x2 As String = ""
            Dim x3 As String = ""
            Dim x4 As Byte = 0
            Dim x5 As Byte = 0
            Dim x6 As String = ""
            Dim x7 As String = ""
            Dim x8 As Double = 0
            Dim x9 As String = ""
            Dim x10 As Double = 0
            Dim x11 As Double = 0
            Dim x12 As Double = 0


            Dim x13 As Double = 0
            Dim x14 As Double = 0
            Dim x15 As Double = 0
            Dim x17 As Double = 0

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")

            x1 = reser_Cliente
            x2 = FormatDateTime(DateTimePicker3.Value, DateFormat.ShortDate) '10/01/2009
            x3 = FormatDateTime(DateTimePicker3.Value, DateFormat.ShortDate) '10/01/2009

            x4 = 2
            x5 = 4

            x6 = "R"
            x7 = Formatea_Numero_Comprobante(0, rsv_numero_Recibo)
            x8 = Aux1
            x9 = "Pago según Recibo."
            x10 = 0
            x11 = 0
            x12 = 0

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Insert into Express_CuentaCorriente_clientes ("
            InsSql = InsSql & "Cliente,Fecha,FechaImputado,DebCre,CodigoMovimiento,LetraComprobante,NumeroComprobante,Importe,Detalle,Descuentos,Devoluciones,RetencionesPago,Efect,ChePro,CheTer,Tarj,"
            InsSql = InsSql & "UsuarioAlta,FechaAlta,HoraAlta,Estado) Values ("
            InsSql = InsSql & "" & x1 & ",'" & x2 & "','" & x3 & "'," & x4 & "," & x5 & ",'" & x6 & "','" & x7 & "'," & x8 & ",'" & x9 & "'," & x10 & "," & x11 & "," & x12 & "," & x13 & "," & x14 & "," & x15 & "," & x17 & ","
            InsSql = InsSql & "" & j1 & ",'" & j2 & "','" & j3 & "',0)"
            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub


    Private Sub registro_recibo()
        Try
            Dim x1 As String = ""
            Dim x2 As String = ""
            Dim x3 As String = ""
            Dim x4 As Double = 0
            Dim x5 As Double = 0

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")

            x1 = Formatea_Numero_Comprobante(0, rsv_numero_Recibo)
            x2 = "R"
            x3 = FormatDateTime(DateTimePicker3.Value, DateFormat.ShortDate) '10/01/2009
            x4 = reser_Cliente
            x5 = Convert.ToDouble(TextBox6.Text.Trim)

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Insert into Express_Recibos_Clientes ("
            InsSql = InsSql & "Recibo,Letra,Fecha,Cliente,Efectivo,TotalRecibo,"
            InsSql = InsSql & "Ua,Fa,Ha,Estado) Values ("
            InsSql = InsSql & "'" & x1 & "','" & x2 & "','" & x3 & "'," & x4 & "," & x5 & "," & x5 & ","
            InsSql = InsSql & "" & j1 & ",'" & j2 & "','" & j3 & "',0)"
            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Function Formatea_Numero_Comprobante(ByVal x1 As Integer, ByVal x2 As Double) As String
        Dim c3 As String

        Dim xNumeroDe4 As String
        Dim xNumeroDe8 As String

        xNumeroDe4 = x1
        xNumeroDe4 = xNumeroDe4.PadLeft(4)
        xNumeroDe4 = xNumeroDe4.Replace(" ", "0")

        xNumeroDe8 = x2
        xNumeroDe8 = xNumeroDe8.PadLeft(8)
        xNumeroDe8 = xNumeroDe8.Replace(" ", "0")

        c3 = xNumeroDe4.ToString & "-" & xNumeroDe8.ToString

        Formatea_Numero_Comprobante = c3
    End Function


    Private Sub Boton_Reimprimir_Recibo()

        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count = 1 Then
            If ListView1.SelectedItems.Item(0).SubItems(1).Text = "RE" Then
                Call Reporte_Impresion_Recibo(ListView1.SelectedItems.Item(0).SubItems(3).Text, reser_Cliente, rsv_Impresora_Termica)
            End If
        End If
    End Sub

    Private Sub Button12_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button12.Click
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count < 1 Then
            Exit Sub
        End If

        Dim f As String = ListView1.SelectedItems.Item(0).Text.Trim
        Dim c As Byte = 0
        Dim p As String = Val(Microsoft.VisualBasic.Left(ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim, 4))
        Dim t As Byte = 0
        Dim l As String = ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim
        Dim n As String = ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim


        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "FA" Then
            t = 1
        End If
        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "ND" Then
            t = 2
        End If
        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "NC" Then
            t = 3
        End If


        If t = 0 Then
            Exit Sub
        End If

        'If l = "A" Then
        '    Call impresion_comprobante_a(p, t, l, n, f, 1, 0, 0)
        'End If
        'If l = "B" Then
        '    Call impresion_comprobante_b(p, t, l, n, f, 1, 0, 0)
        'End If
        'If l = "T" Then
        '    Call impresion_comprobante_no_homologados(p, t, l, n, f, 1, 0, 0)
        'End If

    End Sub

    Private Sub Button15_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button15.Click
        If ListView1.Items.Count < 1 Then
            MessageBox.Show("No existen elementos para seleccionar", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If
        If ListView1.SelectedItems.Count < 1 Then
            Exit Sub
        End If

        If TextBox7.Text.Trim = "" Then
            MessageBox.Show("El Cliente no posee direccion de mail asociada", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Exit Sub
        End If

        Dim numero_cliente As String = TextBox1.Text.Trim
        numero_cliente = numero_cliente.PadLeft(6)
        numero_cliente = numero_cliente.Replace(" ", "0")

        Dim archivo_pdf As String = My.Computer.FileSystem.CurrentDirectory.Trim
        Dim nom_file As String = numero_cliente & "_" &
            ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim & "_" &
            ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim & "_" &
            ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim


        archivo_pdf = archivo_pdf & "\Pdf\" & nom_file & "_" & DateTime.Now.ToString("T").ToString.Replace(":", "") & ".pdf"
        If File.Exists(archivo_pdf) Then
            File.Delete(archivo_pdf)
        End If


        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "RE" Then
            Dim Largo As Boolean = False

            'Call impresion_recibos_clientes(ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim, reser_Cliente, Largo, 1, archivo_pdf)

            'If Largo = True Then
            '    Call impresion_recibos_clientes_largo(ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim, reser_Cliente, 1, archivo_pdf)
            'End If

            'If x_mail1 <> "" Then

            '    e_mail = x_mail1.Trim
            '    e_Asunto = "Recibo"
            '    e_Texto = "Adjuntamos Recibo de referencia en formato pdf. No responda a este mensaje, es un envío automático."
            '    e_File = archivo_pdf

            '    Call activar_pantalla_mail(1)

            '    trd = New Thread(AddressOf ThreadTask)
            '    trd.IsBackground = True
            '    trd.Start()

            '    Call activar_pantalla_mail(2)

            'End If


        End If

        If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "FA" Or ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "ND" Or ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "NC" Then
            Dim f As String = ListView1.SelectedItems.Item(0).Text.Trim
            Dim c As Byte = 2
            Dim p As String = Val(Microsoft.VisualBasic.Left(ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim, 4))
            Dim t As Byte = 0
            Dim l As String = ListView1.SelectedItems.Item(0).SubItems(2).Text.Trim
            Dim n As String = ListView1.SelectedItems.Item(0).SubItems(3).Text.Trim

            If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "FA" Then
                t = 1
            End If
            If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "ND" Then
                t = 2
            End If
            If ListView1.SelectedItems.Item(0).SubItems(1).Text.Trim = "NC" Then
                t = 3
            End If

            If t = 0 Then
                Exit Sub
            End If

            'If l = "A" Then
            '    Call impresion_comprobante_a(p, t, l, n, f, 1, 0, 1, archivo_pdf)
            'Else
            '    Call impresion_comprobante_b(p, t, l, n, f, 1, 0, 1, archivo_pdf)
            'End If

            'If x_mail1 <> "" Then

            '    e_mail = x_mail1.Trim
            '    e_Asunto = "Comprobante"
            '    e_Texto = "Adjuntamos Comprobante de refencia en formato pdf. Enviar Comprobante de Pago a ruralesdonjose@hotmail.com. No responda a este mensaje, es un envío automático." & vbCrLf & " Atte."
            '    e_File = archivo_pdf

            '    Call activar_pantalla_mail(1)

            '    trd = New Thread(AddressOf ThreadTask)
            '    trd.IsBackground = True
            '    trd.Start()

            '    Call activar_pantalla_mail(2)

            'End If
        End If
    End Sub
    Private Sub CentrarControl(ByVal ctrl As Control)

        ' Si el contenedor del control es Nothing, abandonamos el procedimiento
        '
        If ctrl.Parent Is Nothing Then Return

        With ctrl
            .Top = (.Parent.ClientSize.Height - .Height) \ 2
            .Left = (.Parent.ClientSize.Width - .Width) \ 2
        End With

    End Sub
    Private Sub ThreadTask()
        'Call enviar_mail(e_mail, e_Asunto, e_Texto, e_File)
    End Sub
    Private Sub activar_pantalla_mail(ByVal x As Byte)
        If x = 1 Then
            GroupBox1.Enabled = False
            GroupBox2.Enabled = False
            GroupBox5.Visible = True

            CentrarControl(GroupBox5)

            Me.Refresh()
            System.Threading.Thread.Sleep(600)
        End If
        If x = 2 Then
            System.Threading.Thread.Sleep(600)
            GroupBox1.Enabled = True
            GroupBox2.Enabled = True
            GroupBox5.Visible = False
            Me.Refresh()
        End If
    End Sub
    Private Function verifica_existencia_recibo() As Boolean
        Dim r As Boolean = False
        Try

            Dim x1 As String = Formatea_Numero_Comprobante(0, rsv_numero_Recibo)
            Dim x2 As String = "R"

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * from Express_Recibos_Clientes WHERE (Recibo= '" & x1 & "') And (Letra= '" & x2 & "') And (Estado=0) "

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    r = True
                End If
            End If

            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            verifica_existencia_recibo = r
        End Try
    End Function


    Private Sub Boton_Eliminar_Recibo()

        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count > 0 Then
            If ListView1.SelectedItems.Item(0).SubItems(1).Text = "RE" Then

                Dim ok As Byte = 0
                ok = MessageBox.Show("Confirma Eliminación del Recibo !!!! ", rsv_NombreModulo, MessageBoxButtons.YesNo, MessageBoxIcon.Information)

                If ok <> 6 Then
                    Exit Sub
                End If

                Dim xNumeroRecibo As String = ListView1.SelectedItems.Item(0).SubItems(3).Text

                Call Eliminar_Recibo_1(xNumeroRecibo)
                Call Eliminar_Recibo_2(xNumeroRecibo)
                refrescar_pantalla()
            End If

        End If

    End Sub
    Private Sub Eliminar_Comprobante_1(ByVal xNumeroComprobante As String)
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Update Express_CuentaCorriente_clientes SET Estado=9,UsuarioBaja=" & j1 & ",FechaBaja='" & j2 & "',HoraBaja='" & j3 & "' WHERE Cliente = " & reser_Cliente & " And NumeroComprobante='" & xNumeroComprobante & "' "

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            Dim x As Integer = cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub Eliminar_Recibo_1(ByVal xNumeroRecibo As String)
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Update Express_CuentaCorriente_clientes SET Estado=9,UsuarioBaja=" & j1 & ",FechaBaja='" & j2 & "',HoraBaja='" & j3 & "' WHERE LetraComprobante='R' And NumeroComprobante='" & xNumeroRecibo & "' "

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            Dim x As Integer = cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub Eliminar_Recibo_2(ByVal xNumeroRecibo As String)
        Try

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = rsv_Usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            j3 = TimeOfDay.ToString("hh:mm:ss")


            Dim InsSql As String = ""
            InsSql = ""
            InsSql = "Update Express_Recibos_Clientes SET Estado=9,UB=" & j1 & ",FB='" & j2 & "',HB='" & j3 & "' WHERE Letra='R' And Recibo='" & xNumeroRecibo & "' "

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            Dim x As Integer = cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub Formulario_013_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call boton_confirmar()
        End If
        If e.KeyCode = Keys.F2 Then
            Call boton_refrescar()
        End If
        If e.KeyCode = Keys.F3 Then
            Call Boton_Eliminar_Recibo()
        End If
        If e.KeyCode = Keys.F4 Then
            Call Boton_Reimprimir_Recibo()
        End If
        If e.KeyCode = Keys.F5 Then
            Call Boton_Eliminar_Comprobante
        End If
        If e.KeyCode = Keys.F6 Then
            Call Boton_Imprimir_Resumen()
        End If

        If e.KeyCode = Keys.F12 Or e.KeyCode = Keys.Escape Then
            Call boton_salir()
        End If
    End Sub
    Private Sub Boton_Eliminar_Comprobante()
        If ListView1.Items.Count < 1 Then
            Exit Sub
        End If
        If ListView1.SelectedItems.Count > 0 Then
            If ListView1.SelectedItems.Item(0).SubItems(1).Text <> "RE" Then

                Dim ok As Byte = 0
                ok = MessageBox.Show("Confirma Eliminación del Comprobante !!!! ", rsv_NombreModulo, MessageBoxButtons.YesNo, MessageBoxIcon.Information)

                If ok <> 6 Then
                    Exit Sub
                End If

                Dim xNumero As String = ListView1.SelectedItems.Item(0).SubItems(3).Text

                Call Eliminar_Comprobante_1(xNumero)

                refrescar_pantalla()
            End If

        End If

    End Sub

    Private Sub boton_salir()
        Me.Close()
    End Sub
    Private Sub boton_confirmar()
        Try
            Dim ok As Byte = 0

            Dim f1 As Date = FormatDateTime(DateTimePicker3.Value, DateFormat.ShortDate)
            Dim f2 As Date = FormatDateTime(Now.Date, DateFormat.ShortDate)

            If f1 > f2 Then
                MessageBox.Show(Me, "Esta intentado registrar un pago con fecha futura", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            If CDbl(TextBox6.Text.Trim) <= 0 Then
                MessageBox.Show(Me, "El Total del Recibo no puede ser menor a cero", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            '  Call Grabacion_Numero_Recibos()

            rsv_numero_Recibo = numeradorAutomatico(1, 3, 2)

            If rsv_numero_Recibo = 0 Then
                Dim xTit As String = "Numerador automático."
                Dim xMsg As String = "Problemas en generar número automático de operaciones !!!"

                Dim Formulario_open As New Formulario_005(xTit, xMsg)
                Formulario_open.ShowDialog()
                Exit Sub
            End If

            If verifica_existencia_recibo() = True Then
                MessageBox.Show(Me, "Número de recibo existente", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Information)
                Exit Sub
            End If

            Call Registro_Cuenta_Corriente()
            Call registro_recibo()

            Call Reporte_Impresion_Recibo(Formatea_Numero_Comprobante(0, rsv_numero_Recibo), reser_Cliente, rsv_Impresora_Termica)

            refrescar_pantalla()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        boton_confirmar()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        boton_salir()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        boton_refrescar()
    End Sub
    Private Sub boton_refrescar()
        cargar_datagrid()
        refrescar_indicadores()
    End Sub

    Private Sub Grabacion_Numero_Recibos()
        Try
            Dim Sql As String = ""
            Dim v_1 As String = FormatDateTime(Today.ToString, DateFormat.ShortDate) '10/01/2009

            Sql = "Insert Into Express_Numerador_Recibos (Fecha) Values ('" & v_1 & "')"
            Sql = Sql & "SELECT SCOPE_IDENTITY()"

            rsv_numero_Recibo = 0

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            rsv_numero_Recibo = cmdActualizar.ExecuteScalar
            cmdActualizar.Dispose()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_Eliminar_Recibo()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call Boton_Reimprimir_Recibo()
    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Call Boton_Eliminar_Comprobante
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Call Boton_Imprimir_Resumen
    End Sub
    Private Sub Boton_Imprimir_Resumen()
        'Dim xF1 As String = "01/01/2020"

        'Dim fecha_calculada As String = ultimos_x_registros_cuentaCorriente(reser_Cliente, 20)
        'If fecha_calculada <> "" Then
        '    xF1 = fecha_calculada
        '    Dim fec As Date = CDate(xF1)
        '    fec = fec.AddDays(1)
        '    xF1 = FormatDateTime(fec, DateFormat.ShortDate)
        'End If

        Dim xF1 As String = DateTimePicker1.Value.ToShortDateString
        Dim xF2 As String = FormatDateTime(Now.Date, DateFormat.ShortDate)
        Dim xImpresora As String = rsv_Impresora_Termica.Trim

        If CDate(xF1) > CDate(xF2) Then
            xF1 = xF2
        End If

        Call Reporte_Resumen_Reducido(reser_Cliente, xF1, xF2, xImpresora)
    End Sub
End Class