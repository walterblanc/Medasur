Imports System.Data.OleDb
Imports System.Globalization

Public Class Formulario_000
    Declare Function SetDefaultPrinter Lib "winspool.drv" Alias "SetDefaultPrinterA" (ByVal pszPrinter As String) As Boolean

    Dim online_Afip As Boolean = False

    Dim Importe_Total_Exento As Double = 0
    Dim Importe_Total_105 As Double = 0
    Dim Importe_Total_21 As Double = 0

    Dim Importe_MaximoVenta As Double = 0
    Dim Procesa_Cuenta_Corriente As Boolean = False
    Dim Valor_Lista_Precios As Double
    Private Sub Formulario_000_Load(sender As Object, e As EventArgs) Handles Me.Load

        Dim oldDecimalSeparator As String = Application.CurrentCulture.NumberFormat.NumberDecimalSeparator

        Dim forceDotCulture As CultureInfo
        forceDotCulture = Application.CurrentCulture.Clone()
        forceDotCulture.NumberFormat.NumberDecimalSeparator = "."
        forceDotCulture.NumberFormat.NumberGroupSeparator = ","
        Application.CurrentCulture = forceDotCulture

        'Fecha de implementacion 01-08-2020
        System.Net.ServicePointManager.SecurityProtocol = CType(3072, Net.SecurityProtocolType)

        Label100.Text = System.Reflection.MethodBase.GetCurrentMethod().DeclaringType.Name

        configuracioninicial()

        rsv_Habilitado = False
        rsv_UsuarioHabilitado = False

        rsv_Salida_Impresion = Tipo_Vista_Impresion()

        'Call Impresion_Presupuesto(891, "P", "0001-00000006", 1, 0, "")
        '  Call Impresion_Ticket(891, "V", "0001-00000033", 1, 0, "")

        '   Call impresion_comprobante_b(1, 1, "B", "0001-00001548", "07/05/2023", 1, 0, "")
        '  Call impresion_comprobante_a(1, 1, "A", "0001-00000951", FormatDateTime(Date.Now, DateFormat.ShortDate), 1, 0, 0, "")


        Dim Formulario_open As New Formulario_001
        Formulario_open.ShowDialog()

        'If rsv_CambioClave = True Then
        '    Dim Formulario_open_cambio As New Form_007
        '    Formulario_open_cambio.ShowDialog()
        '    If rsv_CambioClaveRealizado = False Then
        '        MessageBox.Show("No ha realizado el cambio de su palabra clave. La aplicación se cerrará", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Stop)
        '    Else
        '        MessageBox.Show("Cambio Realizado con Exito. La aplicación se cerrará", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Stop)
        '    End If
        '    End
        'End If
        If rsv_UsuarioHabilitado = False Then
            End
        End If

        Dim xVersionActual As String = valida_version()
        If xVersionActual <> Label2.Text Then
            MessageBox.Show("La Versión de Programa en uso no se encuentra actualizada. " & vbCrLf &
                            "La Versión Actual es " & xVersionActual & " " & vbCrLf &
                         "La Version del programa que está usando es " & Label2.Text.Trim & vbCrLf &
                            "Este programa se cerrará", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Stop)
            End
        End If

        Call definir_impresoras_trabajos()

        If rsv_Impresora_Termica.Trim = "" Or rsv_Impresora_Defecto.Trim = "" Then
            MessageBox.Show("Este PC no posee definidas Impresoras. Este Programa Finalizará", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End
        End If

        SetDefaultPrinter(rsv_Impresora_Defecto.Trim)

        PictureBox9.Visible = False
        PictureBox10.Visible = False

        rsv_Afip_Homolog = 1
        rsv_Afip_Homolog = homologacion_afip()


        If rsv_Afip_Homolog = 1 Then
            Dim xTit As String = "Modalidad de Facturación"

            Dim xMsg As String = "Se encuentra en modalidad de Homologación !!!"
            If rsv_Salida_Impresion = 0 Then
                xMsg = "Se encuentra en modalidad de Homologación !!!. Vista de Reportes por pantalla."
            Else
                xMsg = "Se encuentra en modalidad de Homologación !!!. Vista de Reportes por Impresora."
            End If
            Dim FormularioX_open As New Formulario_005(xTit, xMsg)
            FormularioX_open.ShowDialog()
        End If

        Importe_MaximoVenta = parametro_Indicadores(1)

        inicializar_formulario()

    End Sub
    Private Function valida_version() As String
        Dim Resp As String = ""
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select * From Express_Versiones Where Id = 1 "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader
            If drBuscar.Read = True Then
                Resp = drBuscar("Version").ToString.Trim
            End If
            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            valida_version = Resp
        End Try
    End Function
    Private Sub inicializar_formulario()
        TextBox7.BackColor = Color.White
        TextBox5.BackColor = Color.White
        TextBox11.BackColor = Color.White
        TextBox12.BackColor = Color.White

        TextBox1.Text = ""
        TextBox3.Text = ""
        TextBox10.Text = ""
        TextBox11.Text = ""
        TextBox12.Text = ""
        TextBox4.Text = "1.00"
        TextBox2.Text = "0.00"
        TextBox5.Text = ""
        TextBox6.Text = "0.00"
        TextBox7.Text = "0.00"
        TextBox8.Text = ""
        TextBox9.Text = "21"

        Valor_Lista_Precios = 0

        TextBox11.Enabled = True

        Procesa_Cuenta_Corriente = False

        Call inicializar_grilla()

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
        TextBox1.Select()
    End Sub
    Private Sub inicializar_grilla()
        With ListView1
            .Items.Clear()
            .Columns.Clear()
            .Refresh()
            .View = View.Details
            .GridLines = False
            .FullRowSelect = True
            .BorderStyle = BorderStyle.None
            ' añadir los nombres de columnas 
            .Columns.Add("Orden", 80, HorizontalAlignment.Left)
            .Columns.Add("Codigo", 80, HorizontalAlignment.Left)
            .Columns.Add("Detalle", 380, HorizontalAlignment.Left)
            .Columns.Add("Cantidad", 90, HorizontalAlignment.Right)
            .Columns.Add("Precio", 120, HorizontalAlignment.Right)
            .Columns.Add("Alicuota", 120, HorizontalAlignment.Right)
            .Columns.Add("Importe", 120, HorizontalAlignment.Right)
            .Refresh()
        End With
    End Sub
    'Private Sub nuevo_item_comprobante()
    '    Dim x_1 As String = ""
    '    Dim x_2 As String = ""
    '    Dim x_3 As String = ""
    '    Dim x_4 As String = ""
    '    Dim x_5 As String = ""
    '    Dim x_6 As String = ""
    '    Dim x_7 As String = ""


    '    If TextBox4.Text.Trim = "" Then
    '        x_4 = "1.00"
    '    End If
    '    If CDbl(TextBox4.Text.Trim) = 0 Then
    '        x_4 = "1.00"
    '    End If

    '    Try
    '        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
    '        Dim ConSql As New OleDbConnection(Conexion)
    '        If ConSql.State = ConnectionState.Closed Then
    '            ConSql.Open()
    '        End If

    '        Dim xCod As String = TextBox1.Text.Trim
    '        Dim xSubTot As Double = 0
    '        Dim xPrecio As Double = 0
    '        Dim xCanti As Double = 0
    '        Dim InsSql As String = "Select * From Express_Productos Where CodBarr = '" & xCod & "' And Estado=0 "

    '        Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
    '        Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader
    '        If drBuscar.Read = True Then
    '            x_2 = drBuscar("Id").ToString
    '            x_3 = drBuscar("Detalle").ToString

    '            xPrecio = Convert.ToDouble(drBuscar("Precio").ToString.Trim)

    '            If Valor_Lista_Precios <> 0 Then
    '                xPrecio = Math.Round(xPrecio + (xPrecio * Valor_Lista_Precios / 100), 2)
    '            End If

    '            x_5 = FormatNumber(xPrecio, 2)
    '            x_6 = FormatNumber(Convert.ToDouble(drBuscar("Alicuota").ToString.Trim), 2)

    '            If Val(drBuscar("Exento").ToString) = 1 Then
    '                x_6 = "0.00"
    '            End If
    '            xCanti = CDbl(TextBox4.Text.Trim)

    '            xSubTot = xPrecio * xCanti
    '            x_4 = FormatNumber(xCanti, 2)
    '            x_7 = FormatNumber(xSubTot, 2)

    '        End If
    '        drBuscar.Close()

    '        If x_2 = "" Then
    '            rsv_Seleccion_String = ""
    '            Dim Formulario_open As New Formulario_006(xCod)
    '            Formulario_open.ShowDialog()
    '            TextBox1.Text = rsv_Seleccion_String
    '            TextBox1.Select()
    '            Exit Sub
    '        End If

    '        x_1 = ListView1.Items.Count + 1

    '        Dim Grilla As New ListViewItem(x_1)
    '        Grilla.SubItems.Add(x_2)
    '        Grilla.SubItems.Add(x_3)
    '        Grilla.SubItems.Add(x_4)
    '        Grilla.SubItems.Add(x_5)
    '        Grilla.SubItems.Add(x_6)
    '        Grilla.SubItems.Add(x_7)

    '        ListView1.Items.Add(Grilla)

    '        Call Parcial_Suma()

    '        TextBox1.Text = ""
    '        TextBox4.Text = "1.00"

    '        If ListView1.Items.Count > 0 Then
    '            TextBox11.Enabled = False
    '        End If

    '        TextBox1.Select()

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '    End Try
    'End Sub
    Private Sub definir_impresoras_trabajos()
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim myPc As String = My.Computer.Name

            Dim InsSql As String = "Select * from Express_Dispositivos_Impresoras Where (NombrePC = '" & myPc & "' ) Order by Tipo"

            Dim cmdRec As New OleDbCommand(InsSql, ConSql)
            Dim drRec As OleDbDataReader = cmdRec.ExecuteReader

            If drRec.HasRows Then 'Tiene filas
                Do While drRec.Read
                    If Val(drRec("Tipo").ToString) = 1 Then
                        rsv_Impresora_Termica = drRec("Impresora").ToString.Trim
                    End If
                    If Val(drRec("Tipo").ToString) = 2 Then
                        rsv_Impresora_Defecto = drRec("Impresora").ToString.Trim
                    End If
                Loop
            End If

            drRec.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub configuracioninicial()
        Dim mFicheroTxt As String
        Dim Cadena1 As String
        Dim Cadena2 As String

        Cadena1 = ApplicationLocation() & "\" & "AppExpress.Ini"
        Cadena2 = "file:\"
        mFicheroTxt = Cadena1.Replace(Cadena2, "")
        'mFicheroTxt = Replace(ApplicationLocation() & "\" & "SiCfg.Ini", "file:\", "")

        If System.IO.File.Exists(mFicheroTxt) = False Then
            MessageBox.Show("Archivo de Configuración Inexistente",
                        rsv_NombreModulo,
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End
        End If
        ' Leer el fichero usando la codificación de Windows
        ' pero pudiendo usar la marca de tipo de fichero (BOM)
        Dim sr As New System.IO.StreamReader(
                    mFicheroTxt,
                    System.Text.Encoding.Default,
                    True)

        rsv_Servidor = ""
        rsv_Database = ""

        If sr.Peek() <> -1 Then
            rsv_Servidor = Trim(Mid(sr.ReadLine(), 5, 100))
        End If
        If sr.Peek() <> -1 Then
            rsv_Database = Trim(Mid(sr.ReadLine(), 5, 100))
        End If


        If rsv_Servidor = "" Or rsv_Database = "" Then
            MessageBox.Show("Problemas en Archivo de Configuración",
                        rsv_NombreModulo,
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End
        End If
        sr.Close()
    End Sub
    Private Function ApplicationLocation() As String
        Dim camino As String
        camino = System.IO.Path.GetDirectoryName(Reflection.Assembly.
        GetExecutingAssembly().GetName().CodeBase.ToString())
        ApplicationLocation = camino
    End Function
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
    Private Sub TextBox11_Validated(sender As Object, e As EventArgs) Handles TextBox11.Validated
        TextBox12.Text = ""
        If TextBox11.Text.Trim <> "" Then
            TextBox12.Text = ""
            Call Lectura_Cliente()
        End If
    End Sub
    Private Sub Lectura_Cliente()
        Try
            TextBox12.Text = ""
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Valor_Lista_Precios = 0

            Dim x As Long = Val(TextBox11.Text.Trim)
            Dim l As Integer = 0

            Dim InsSql As String = "Select * from Express_Clientes Where Numero=" & x & " And Estado=0 "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


            If drBuscar.HasRows Then 'Tiene filas
                If drBuscar.Read Then
                    TextBox12.Text = drBuscar("Nombre").ToString
                    l = Val(drBuscar("Lista").ToString)
                    Procesa_Cuenta_Corriente = True
                    TextBox1.Select()
                End If
            End If

            drBuscar.Close()

            If l <> 0 Then
                Valor_Lista_Precios = Retorna_Valor_Lista_Precios(l)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Sub Parcial_Suma()

        Importe_Total_Exento = 0
        Importe_Total_105 = 0
        Importe_Total_21 = 0

        Dim i As Integer
        Dim x_Total As Double = 0
        Dim x_Cantidad As Integer = 0

        For i = 0 To ListView1.Items.Count - 1
            x_Total = x_Total + CDbl(ListView1.Items(i).SubItems(6).Text.Trim)

            If CDbl(ListView1.Items(i).SubItems(5).Text.Trim) = 0 Then
                Importe_Total_Exento = Importe_Total_Exento + CDbl(ListView1.Items(i).SubItems(6).Text.Trim)
            End If
            If CDbl(ListView1.Items(i).SubItems(5).Text.Trim) = 10.5 Then
                Importe_Total_105 = Importe_Total_105 + CDbl(ListView1.Items(i).SubItems(6).Text.Trim)
            End If
            If CDbl(ListView1.Items(i).SubItems(5).Text.Trim) = 21 Then
                Importe_Total_21 = Importe_Total_21 + CDbl(ListView1.Items(i).SubItems(6).Text.Trim)
            End If
            x_Cantidad = x_Cantidad + CDbl(ListView1.Items(i).SubItems(3).Text.Trim)
        Next

        TextBox2.Text = FormatNumber(x_Total, 2)
        TextBox3.Text = FormatNumber(x_Cantidad, 0)
        TextBox10.Text = FormatNumber(i, 0)

    End Sub
    Private Sub TextBox1_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox1.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox5_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles TextBox5.KeyPress
        If e.KeyChar = ChrW(Keys.Enter) Then
            e.Handled = True
            SendKeys.Send("{TAB}")
        End If
    End Sub
    Private Sub TextBox1_Validated(sender As Object, e As EventArgs) Handles TextBox1.Validated
        If TextBox1.Text.Trim = "" Then
            Exit Sub
        End If
        Call lectura_articulos()
    End Sub
    Private Sub lectura_articulos()
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            TextBox5.Text = ""
            TextBox8.Text = ""
            TextBox6.Text = "0.00"
            TextBox7.Text = "0.00"
            TextBox9.Text = "21.00"

            Dim xCod As String = TextBox1.Text.Trim

            Dim xId As Long = 0
            Dim xDet As String = ""
            Dim xPrecio As Double = 0
            Dim xAlic As Double = 0
            Dim xSubTot As Double = 0
            Dim xCanti As Double = 0
            Dim InsSql As String = "Select * From Express_Productos Where CodBarr = '" & xCod & "' And Estado=0 "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader
            If drBuscar.Read = True Then
                xId = Val(drBuscar("Id").ToString)
                xDet = drBuscar("Detalle").ToString
                xPrecio = Convert.ToDouble(drBuscar("Precio").ToString.Trim)
                If Valor_Lista_Precios <> 0 Then
                    xPrecio = Math.Round(xPrecio + (xPrecio * Valor_Lista_Precios / 100), 2)
                End If

                xAlic = Convert.ToDouble(drBuscar("Alicuota").ToString.Trim)

                If Val(drBuscar("Exento").ToString) = 1 Then
                    xAlic = "0.00"
                End If

            End If
            drBuscar.Close()

            If xId <> 0 Then
                TextBox8.Text = xId
                TextBox5.Text = xDet
                TextBox9.Text = FormatNumber(xAlic, 2)
                TextBox6.Text = FormatNumber(xPrecio, 2)
                TextBox7.Text = "0.00"

                Call calculo_parciales_pantalla()

            End If

            If xId = 0 Then
                rsv_Seleccion_String = ""
                Dim Formulario_open As New Formulario_006(xCod)
                Formulario_open.ShowDialog()
                TextBox1.Text = rsv_Seleccion_String
                TextBox1.Select()
                Exit Sub
            End If

            If TextBox1.Text.Trim.Length = 3 Then
                TextBox5.Enabled = True
                TextBox5.SelectAll()
                TextBox5.Select()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Private Sub calculo_parciales_pantalla()
        Dim xPrecio As Double = 0
        Dim xCantidad As Double = 0
        Dim xSubTotal As Double = 0

        If TextBox4.Text.Trim <> "" Then
            xCantidad = CDbl(TextBox4.Text.Trim)
        End If
        If TextBox6.Text.Trim <> "" Then
            xPrecio = CDbl(TextBox6.Text.Trim)
        End If
        xSubTotal = Math.Round(xCantidad * xPrecio, 2)
        TextBox7.Text = FormatNumber(xSubTotal, 2)


    End Sub
    Private Sub ListView1_KeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyEventArgs) Handles ListView1.KeyDown
        If e.KeyCode = Keys.Delete Then
            If ListView1.Items.Count < 1 Then
                Exit Sub
            End If
            If ListView1.SelectedItems.Count > 0 Then
                ListView1.SelectedItems.Item(0).Remove()
                Parcial_Suma()

                If ListView1.Items.Count = 0 Then
                    TextBox11.Enabled = True
                End If

                TextBox1.Select()
            End If
        End If
    End Sub

    Private Sub Formulario_000_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F1 Then
            Call Boton_Cerrar()
        End If
        If e.KeyCode = Keys.F5 Then
            Call boton_Productos()
        End If
        If e.KeyCode = Keys.F6 Then
            Call Boton_Clientes()
        End If
        If e.KeyCode = Keys.F7 Then
            Call Boton_Autores()
        End If


        If e.KeyCode = Keys.F8 Then
            Call Boton_Administrativo()
        End If
        If e.KeyCode = Keys.F9 Then
            Call boton_Afip()
        End If

        If e.KeyCode = Keys.F4 Then
            Call Boton_Clientes_Buscar()
        End If

        If e.KeyCode = Keys.F10 Then
            Call boton_Cancelar()
        End If

        If e.KeyCode = Keys.F11 Then
            Call boton_limpiar()
        End If

        If e.KeyCode = Keys.F12 Then
            Call boton_Salir()
        End If

        If e.KeyCode = Keys.Escape Then
            TextBox11.Select()
        End If


    End Sub
    Private Sub boton_Productos()
        Dim Formulario_open1 As New Formulario_008()
        Formulario_open1.ShowDialog()
        TextBox1.Select()
    End Sub
    Private Sub Boton_Clientes()
        Dim Formulario_open1 As New Formulario_015()
        Formulario_open1.ShowDialog()
        TextBox1.Select()
    End Sub
    Private Sub Boton_Autores()
        Dim Formulario_open1 As New Formulario_031(0)
        Formulario_open1.ShowDialog()
        TextBox1.Select()
    End Sub
    Private Sub Boton_Administrativo()
        Me.Opacity = 0.3
        Dim Formulario_open1 As New Formulario_022()
        Formulario_open1.ShowDialog()
        Me.Opacity = 1
        TextBox1.Select()
    End Sub
    Private Sub boton_Salir()

        Dim xTit As String = "Salir de la Aplicación"
        Dim xMsg As String = "Confirme con seguridad que desea salir de la Applicación !!!"

        Dim FormularioX_open As New Formulario_019(xTit, xMsg)
        FormularioX_open.ShowDialog()
        If rsv_Io_dialog = 0 Then
            Exit Sub
        End If
        Me.Close()
    End Sub
    Private Sub boton_Cancelar()
        Call inicializar_formulario()
    End Sub
    Private Sub boton_Afip()
        Dim Formulario_open1 As New Formulario_004()
        Formulario_open1.ShowDialog()
        TextBox1.Select()
    End Sub
    Private Sub boton_CambioClave()
        Dim Formulario_open1 As New Formulario_003()
        Formulario_open1.ShowDialog()
    End Sub

    Private Sub boton_limpiar()
        TextBox1.Text = ""
        TextBox5.Text = ""
        TextBox4.Text = "1.00"
        TextBox6.Text = "0.00"
        TextBox7.Text = "0.00"
        TextBox8.Text = ""
        TextBox9.Text = "21.00"
        TextBox1.Select()
    End Sub
    Private Sub Boton_Cerrar()
        Dim x_Orden As Long = 0
        Dim x_Monto As Double = 0
        Dim x_Cantidad As Integer = 0
        Dim x_Exento As Double = Importe_Total_Exento
        Dim x_Tot105 As Double = Importe_Total_105
        Dim x_Tot21 As Double = Importe_Total_21


        Dim xTit As String = "Cierre de Ticket de venta. Errores de validación"
        Dim xMsg As String = ""

        If TextBox2.Text.Trim = "" Then
            xMsg = xMsg & "Monto de Comprobante es Cero !!!" & vbCrLf
        Else
            If CDbl(TextBox2.Text.Trim) = 0 Then
                xMsg = xMsg & "Monto de Comprobante es Cero !!!" & vbCrLf
            End If
        End If

        If TextBox10.Text.Trim = "" Then
            xMsg = xMsg & "No hay Items para emitir Comprobante !!!" & vbCrLf
        Else
            If Val(TextBox10.Text.Trim) = 0 Then
                xMsg = xMsg & "No hay Items para emitir Comprobante !!!" & vbCrLf
            End If
        End If

        If Math.Round(CDbl(TextBox2.Text.Trim), 2) > Importe_MaximoVenta Then
            xMsg = xMsg & "Esta intentado facturar un importe mayor a " & FormatNumber(Importe_MaximoVenta, 2) & vbCrLf
        End If


        If xMsg <> "" Then
            Dim Formulario_open As New Formulario_005(xTit, xMsg)
            Formulario_open.ShowDialog()
            Exit Sub
        End If

        Call Parcial_Suma()

        x_Monto = CDbl(TextBox2.Text.Trim)
        x_Cantidad = CInt(TextBox3.Text.Trim)

        rsv_Salida_Formulario = 0

        Me.Opacity = 0.3

        If Procesa_Cuenta_Corriente = True Then
            Dim x_Cliente As Long = Val(TextBox11.Text.Trim)
            Dim Formulario_open1 As New Formulario_002(x_Orden, x_Monto, x_Cantidad, ListView1, x_Exento, x_Tot105, x_Tot21, x_Cliente)
            Formulario_open1.ShowDialog()
        End If
        If Procesa_Cuenta_Corriente = False Then
            Dim Formulario_open1 As New Formulario_088(x_Orden, x_Monto, x_Cantidad, ListView1, x_Exento, x_Tot105, x_Tot21)
            Formulario_open1.ShowDialog()
        End If

        Me.Opacity = 1

        If rsv_Salida_Formulario = 0 Then
            Call inicializar_formulario()
        End If

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Call Boton_Cerrar()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Call inicializar_formulario()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Call boton_limpiar()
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

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Call boton_Afip()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Call boton_Productos()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Call Boton_Clientes()
    End Sub


    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click

        If ListView1.Items.Count > 0 Then
            Dim xTit As String = "Ticket."
            Dim xMsg As String = "El Ticket se encuentra en uso. No podrá cambiar Número de Cliente"

            Dim Formulario_open As New Formulario_005(xTit, xMsg)
            Formulario_open.ShowDialog()
            Exit Sub
        End If


        Call Boton_Clientes_Buscar()
    End Sub

    Private Sub Boton_Clientes_Buscar()
        rsv_Seleccion_String = ""
        Dim Formulario_open1 As New Formulario_016(1)
        Formulario_open1.ShowDialog()
        TextBox11.Text = rsv_Seleccion_String

        If TextBox11.Text.Trim <> "" Then
            Call Lectura_Cliente()
        End If

    End Sub
    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Call Boton_Administrativo()
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click

        If CDbl(TextBox7.Text.Trim) = 0 Then
            Exit Sub
        End If
        If TextBox5.Text.Trim = "" Then
            Exit Sub
        End If
        If TextBox8.Text.Trim = "" Then
            Exit Sub
        End If
        If IsNumeric(TextBox4.Text.Trim) = False Then
            Exit Sub
        End If
        If IsNumeric(TextBox9.Text.Trim) = False Then
            Exit Sub
        End If
        If IsNumeric(TextBox6.Text.Trim) = False Then
            Exit Sub
        End If
        If IsNumeric(TextBox7.Text.Trim) = False Then
            Exit Sub
        End If

        TextBox5.Enabled = False

        Dim x_1 As String = ListView1.Items.Count + 1
        Dim x_2 As String = TextBox8.Text
        Dim x_3 As String = TextBox5.Text
        Dim x_4 As String = TextBox4.Text
        Dim x_5 As String = TextBox6.Text
        Dim x_6 As String = TextBox9.Text
        Dim x_7 As String = TextBox7.Text

        Dim Grilla As New ListViewItem(x_1)
        Grilla.SubItems.Add(x_2)
        Grilla.SubItems.Add(x_3)
        Grilla.SubItems.Add(x_4)
        Grilla.SubItems.Add(x_5)
        Grilla.SubItems.Add(x_6)
        Grilla.SubItems.Add(x_7)

        ListView1.Items.Add(Grilla)

        With ListView1
            '    .Items.Item(.Items.Count - 1).Selected = True
            .Items.Item(.Items.Count - 1).EnsureVisible()
        End With

        Call Parcial_Suma()

        TextBox1.Text = ""
        TextBox8.Text = ""
        TextBox5.Text = ""
        TextBox9.Text = "0.00"
        TextBox4.Text = "1.00"
        TextBox6.Text = "0.00"
        TextBox7.Text = "0.00"

        If ListView1.Items.Count > 0 Then
            TextBox11.Enabled = False
        End If




        TextBox1.Select()

    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Sub TextBox6_Validated(sender As Object, e As EventArgs) Handles TextBox6.Validated
        Dim xPrecio As Double = 0

        If TextBox6.Text.Trim = "" Then
            TextBox6.Text = "0.00"
            Exit Sub
        End If

        If IsNumeric(TextBox6.Text.Trim) = False Then
            TextBox6.Text = "0.00"
            Exit Sub
        End If

        xPrecio = CDbl(TextBox6.Text.Trim)
        TextBox6.Text = FormatNumber(xPrecio, 2)

        calculo_parciales_pantalla()

    End Sub

    Private Sub TextBox4_Validated(sender As Object, e As EventArgs) Handles TextBox4.Validated
        Dim xCantidad As Double = 0
        If TextBox4.Text.Trim = "" Then
            TextBox4.Text = "1.00"
            Exit Sub
        End If

        If IsNumeric(TextBox4.Text.Trim) = False Then
            TextBox4.Text = "1.00"
            Exit Sub
        End If

        xCantidad = CDbl(TextBox4.Text.Trim)
        TextBox4.Text = FormatNumber(xCantidad, 2)

    End Sub


    Private Sub TextBox1_LostFocus(sender As Object, e As EventArgs) Handles TextBox1.LostFocus
        If TextBox1.Text.Length = 3 Then
            TextBox5.Enabled = True
        Else
            TextBox5.Enabled = False
        End If
    End Sub

    Private Sub TextBox9_Validated(sender As Object, e As EventArgs) Handles TextBox9.Validated
        Dim xAlicuota As Double = 21
        If IsNumeric(TextBox9.Text.Trim) = False Then
            xAlicuota = 0
        End If
        xAlicuota = CDbl(TextBox9.Text.Trim)
        If xAlicuota <> 0 And xAlicuota <> 21 And xAlicuota <> 10.5 Then
            xAlicuota = 21
        End If

        TextBox9.Text = FormatNumber(xAlicuota, 2)

    End Sub

    Private Sub TextBox1_KeyDown(sender As Object, e As KeyEventArgs) Handles TextBox1.KeyDown
        If e.KeyCode = Keys.F2 Then
            If ListView1.Items.Count = 0 Then
                TextBox11.Select()
            End If
        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Call boton_CambioClave()

        If rsv_CambioClaveRealizado = True Then
            End
        End If
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Boton_Autores
    End Sub
End Class