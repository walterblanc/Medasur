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
Imports System.Windows.Forms
Module reportes_Clientes

    Dim numero_cliente As Double = 0
    Dim nombre_cliente As String = ""
    Dim numero_cuit_cliente As Double = 0
    Dim tipo_responsable_cliente As Integer
    Dim numero_documento_cliente As Double = 0
    Dim codigo_postal_cliente As Integer = 0
    Dim domicilio_cliente As String = ""
    Dim ciudad_cliente As String = ""
    Dim Telefono_cliente As String = ""
    Dim Domicilio_Pago_cliente As String = ""

    Dim provincia_cliente As String = ""

    Public Sub Reporte_Saldos_Clientes(ByVal f1 As String, ByVal op1 As Byte, ByVal op2 As Byte)
        Dim dts As New DataSet

        Try

            Dim Titulo_1 As String = ""
            Dim Titulo_2 As String = ""
            Dim Titulo_3 As String = ""
            Dim Titulo_4 As String = ""
            Dim Titulo_5 As String = ""
            Dim VistaImpresora As Byte = 0

            Call parametro_Empresa(Titulo_1, Titulo_2, Titulo_3, Titulo_4, Titulo_5, VistaImpresora)

            Dim rsv_PathLogo As String = My.Computer.FileSystem.CurrentDirectory

            Dim tabla As DataTable
            Dim campo As DataColumn
            Dim registro As DataRow
            tabla = New DataTable("ReportesComunes")

            campo = New DataColumn("Titulo1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo3", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo4", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo5", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("fecha1", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha2", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha3", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha4", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha5", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha6", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha7", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal3", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal4", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal5", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal6", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal7", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal8", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal9", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal10", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero1", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero2", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero3", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero4", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero5", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero6", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero7", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero8", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero9", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero10", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)

            campo = New DataColumn("numero11", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero12", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero13", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero14", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero15", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero16", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero17", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero18", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero19", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero20", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Imagen", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            registro = tabla.NewRow

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim xSaldoDeudor As Double = 0
            Dim xSaldoAcredor As Double = 0
            Dim xSaldo As Double = 0

            Dim xTipo As Byte = 1
            Dim xSaldoDebito As Double = 0
            Dim xSaldoCredito As Double = 0

            Dim p As Boolean
            Dim Exis As Boolean = False
            Dim insSql As String = ""

            If op2 = 1 Then
                insSql = "Select * from Express_Clientes Order by Nombre"
            End If
            If op2 = 0 Then
                insSql = "Select * from Express_Clientes Where (Activo = 0) Order by Nombre"
            End If

            Dim cmdRecordSet As New OleDbCommand(insSql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows = True Then 'Tiene filas

                Dim img1() As Byte = imageTobyte(Image.FromFile(rsv_PathLogo & "\logo.jpg"))

                Do While drRecordSet.Read

                    p = True

                    Call Sp_Saldo_clientes_CuentaCorriente(Convert.ToDouble(drRecordSet("Numero").ToString), f1, f1, xTipo, xSaldoDebito, xSaldoCredito, xSaldo)


                    If xSaldo = 0 Then
                        p = False
                        If op1 = 1 Then
                            p = True
                        End If
                    End If

                    If p = True Then
                        registro = tabla.NewRow
                        Exis = True

                        registro("Titulo1") = Titulo_1
                        registro("Titulo2") = Titulo_2
                        registro("Titulo3") = Titulo_3
                        registro("Titulo4") = Titulo_4
                        registro("Titulo5") = Titulo_5

                        registro("Imagen") = img1

                        registro("Fecha1") = f1
                        registro("Fecha2") = f1

                        registro("Numero1") = Convert.ToDouble(drRecordSet("Numero").ToString)
                        registro("Literal1") = drRecordSet("Nombre").ToString
                        registro("Literal2") = drRecordSet("Domicilio").ToString
                        registro("Numero2") = xSaldo

                        tabla.Rows.Add(registro)
                    End If
                Loop
                dts.Tables.Add(tabla)
            End If

            If Exis = False Then
                Exit Sub
            End If

            Dim mi_CryResumen As New CrReporte1()
            mi_CryResumen.SetDataSource(dts.Tables("ReportesComunes"))

            Dim miForma As New Formulario_500()
            miForma.CrvReportes.ReportSource = mi_CryResumen
            miForma.ShowDialog()
            mi_CryResumen.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Public Sub Reporte_Resumen_Reducido(ByVal xCliente As Double, ByVal f1 As String, ByVal f2 As String,
                                        ByVal xImpresora As String)
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            'Saldo Inicial

            Dim xSaldoDeudor As Double = 0
            Dim xSaldoAcredor As Double = 0


            Dim xSaldo As Double = 0
            Dim xSaldoInicial As Double = 0

            Call saldo_cuenta_corriente(xCliente, f1, f2, 2, xSaldoDeudor, xSaldoAcredor)

            xSaldoInicial = xSaldoDeudor - xSaldoAcredor
            xSaldo = xSaldoInicial

            Dim Sql As String = ""

            Sql = "Select Express_Clientes.Numero, Express_Clientes.Nombre, Express_Clientes.NombreFantasia, Express_Clientes.Telefono, Express_Clientes.Domicilio, Express_Clientes.CodigoPostal, Express_Clientes.Ciudad, Express_Clientes.Provincia, "
            Sql = Sql & "    Express_Clientes.TipoDocumento, Express_Clientes.NumeroDocumento, Express_Clientes.TipoResponsable, Express_Clientes.Cuit, Express_Clientes.Mail, Express_CuentaCorriente_Clientes.Fecha,"
            Sql = Sql & "    Express_CuentaCorriente_Clientes.FechaImputado, Express_CuentaCorriente_Clientes.Debcre, Express_CuentaCorriente_Clientes.CodigoMovimiento, Express_CuentaCorriente_Clientes.LetraComprobante,"
            Sql = Sql & "    Express_CuentaCorriente_Clientes.NumeroComprobante, Express_CuentaCorriente_Clientes.Retenciones, Express_CuentaCorriente_Clientes.Importe, Express_CuentaCorriente_Clientes.Detalle,"
            Sql = Sql & "    Express_CuentaCorriente_Clientes.Id"
            Sql = Sql & "    From Express_Clientes INNER Join"
            Sql = Sql & "    Express_CuentaCorriente_Clientes On Express_Clientes.Numero = Express_CuentaCorriente_Clientes.Cliente"
            Sql = Sql & " WHERE     (Express_CuentaCorriente_Clientes.Estado = 0) AND (Express_CuentaCorriente_Clientes.Cliente = " & xCliente & ") AND "
            Sql = Sql & "    (Express_CuentaCorriente_Clientes.Fecha>='" & f1 & "') And (Express_CuentaCorriente_Clientes.Fecha<='" & f2 & "') "
            Sql = Sql & " ORDER BY Express_CuentaCorriente_Clientes.Fecha,Express_CuentaCorriente_Clientes.CodigoMovimiento"

            Dim dts As New DataSet

            Dim Titulo_1 As String = ""
            Dim Titulo_2 As String = ""
            Dim Titulo_3 As String = ""
            Dim Titulo_4 As String = ""
            Dim Titulo_5 As String = ""
            Dim VistaImpresora As Byte = 0

            Call parametro_Empresa(Titulo_1, Titulo_2, Titulo_3, Titulo_4, Titulo_5, VistaImpresora)

            Dim rsv_PathLogo As String = My.Computer.FileSystem.CurrentDirectory

            Dim tabla As DataTable
            Dim campo As DataColumn
            Dim registro As DataRow
            tabla = New DataTable("ReportesComunes")

            campo = New DataColumn("Titulo1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo3", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo4", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo5", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("fecha1", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha2", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha3", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha4", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha5", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha6", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha7", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal3", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal4", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal5", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal6", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal7", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal8", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal9", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal10", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero1", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero2", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero3", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero4", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero5", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero6", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero7", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero8", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero9", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero10", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)

            campo = New DataColumn("numero11", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero12", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero13", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero14", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero15", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero16", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero17", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero18", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero19", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero20", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Imagen", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            registro = tabla.NewRow

            Dim existen_mov As Boolean = False

            Dim deb As Double = 0
            Dim cred As Double = 0

            Dim xVar1 As String = ""
            Dim xSaldoAcum As Double = xSaldoInicial

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    registro = tabla.NewRow

                    existen_mov = True

                    registro("Numero1") = Convert.ToDouble(drRecordSet("Numero").ToString)
                    registro("Literal1") = drRecordSet("Numero").ToString.Trim & " - " & drRecordSet("Nombre").ToString
                    registro("Fecha3") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)

                    xVar1 = "FA"
                    If Convert.ToInt16(drRecordSet("CodigoMovimiento").ToString) = 2 Then
                        xVar1 = "ND"
                    End If
                    If Convert.ToInt16(drRecordSet("CodigoMovimiento").ToString) = 3 Then
                        xVar1 = "NC"
                    End If
                    If Convert.ToInt16(drRecordSet("CodigoMovimiento").ToString) = 4 Then
                        xVar1 = "RE"
                    End If
                    If Convert.ToInt16(drRecordSet("CodigoMovimiento").ToString) = 5 Then
                        xVar1 = "AD"
                    End If
                    If Convert.ToInt16(drRecordSet("CodigoMovimiento").ToString) = 6 Then
                        xVar1 = "AA"
                    End If
                    registro("Literal6") = xVar1
                    registro("Literal7") = drRecordSet("LetraComprobante").ToString & " " & drRecordSet("NumeroComprobante").ToString
                    registro("Literal8") = " "
                    registro("Literal9") = drRecordSet("Detalle").ToString

                    registro("Numero3") = 0
                    registro("Numero4") = 0
                    If Val(drRecordSet("DebCre").ToString) = 1 Then
                        xSaldoAcum = xSaldoAcum + Convert.ToDouble(drRecordSet("Importe").ToString)
                        deb = deb + Convert.ToDouble(drRecordSet("Importe").ToString)
                        registro("Numero3") = Convert.ToDouble(drRecordSet("Importe").ToString)
                    End If

                    If Val(drRecordSet("DebCre").ToString) = 2 Then
                        xSaldoAcum = xSaldoAcum - Convert.ToDouble(drRecordSet("Importe").ToString)
                        cred = cred + Convert.ToDouble(drRecordSet("Importe").ToString)
                        registro("Numero3") = Convert.ToDouble(drRecordSet("Importe").ToString) * -1
                    End If
                    registro("Numero4") = xSaldoAcum

                    tabla.Rows.Add(registro)

                Loop
                dts.Tables.Add(tabla)
            End If

            If existen_mov = False Then
                drRecordSet.Close()
                If xSaldoAcum <> 0 Then
                    MessageBox.Show("No hay movimientos para el período pero posee un Saldo de " & FormatNumber(xSaldoAcum, 2), rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


            Dim img1() As Byte = imageTobyte(Image.FromFile(rsv_PathLogo & "\logo.jpg"))

            For Each registro In tabla.Rows
                registro("Titulo1") = Titulo_1
                registro("Titulo2") = Titulo_2
                registro("Titulo3") = Titulo_3
                registro("Titulo4") = Titulo_4
                registro("Titulo5") = Titulo_5
                registro("Imagen") = img1
                registro("Fecha1") = FormatDateTime(f1, DateFormat.ShortDate)
                registro("Fecha2") = FormatDateTime(f2, DateFormat.ShortDate)
                registro("Numero17") = deb
                registro("Numero18") = cred
                registro("Numero19") = xSaldoInicial
                registro("Numero20") = xSaldoAcum


                registro("Numero7") = xSaldoAcum

            Next

            If VistaImpresora = 1 Then
                Dim mi_CryResumen As New CrReporte2()
                mi_CryResumen.SetDataSource(dts.Tables("ReportesComunes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = xImpresora
                mi_CryResumen.PrintToPrinter(1, True, 1, 1)
                mi_CryResumen.Dispose()
            End If

            If VistaImpresora = 0 Then
                Dim mi_CryResumen As New CrReporte2()
                mi_CryResumen.SetDataSource(dts.Tables("ReportesComunes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                miForma.ShowDialog()
                mi_CryResumen.Dispose()
            End If

            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try


    End Sub


    Public Sub Reporte_Impresion_Recibo(ByVal xNumeroRecibo As String, ByVal xNumeroCliente As Long, ByVal xImpresora As String)
        Dim dts As New DataSet

        Try

            Dim xSaldoDeudor As Double = 0
            Dim xSaldoAcredor As Double = 0
            Dim xSaldo As Double = 0

            Call saldo_cuenta_corriente(xNumeroCliente, " ", " ", 0, xSaldoDeudor, xSaldoAcredor)

            xSaldo = xSaldoDeudor - xSaldoAcredor

            Call cargar_datos_cliente(xNumeroCliente)


            Dim tabla As DataTable
            Dim campo As DataColumn
            Dim registro As DataRow
            tabla = New DataTable("estructuraComprobantes")
            campo = New DataColumn("Original", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("FechaEmision", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("LetraComprobante", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("CodigoComprobante", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("NumeroComprobante", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("TipoComprobante", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("CuitEmisor", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("IngresosBrutosEmisor", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("FechaInicioActividades", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("EmpresaNombreComercial", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("EmpresaRazonSocial", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("EmpresaDomicilio", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("EmpresaResponsable", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("PeriodoFacturadoDesde", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("PeriodoFacturadoHasta", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("GlnPropio", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("FechaVtoPago", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("ClienteNumero", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("ClienteNombre", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("ClienteDomicilio", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("ClienteProvincia", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("ClienteCuit", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("ClienteResponsable", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("ClienteTelefono", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("CondicionDeVenta", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("NumeroRemito", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("GlnCliente", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)


            campo = New DataColumn("Codigo", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("Producto", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("Cantidad", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("UnidadMedida", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("PrecioUnitario", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Bonificacion", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("SubTotal", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("AlicuotaIva", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("SubTotalIva", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("FechVto", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("Lote", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("LoteDescripcion", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)


            campo = New DataColumn("CantidadUnidades", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)


            campo = New DataColumn("ImporteNetoGrabado", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)

            campo = New DataColumn("Iva27", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Iva21", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Iva105", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Iva5", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Iva25", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Iva0", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("OtrosTributos", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("ImporteTotal", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("PercepRetenGanan", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("PercepRetenIva", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("PercepRetenIngBru", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("ImpuestosInternos", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("ImpuestosMunicipales", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("OtrosImpuestos", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Cae", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("FechaVtoCae", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("CodigoBarras", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("DetalleCodigoBarras", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("NumeroDocumento", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)

            campo = New DataColumn("Observacion1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Observacion2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("FacturaOrigen", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("ImagenQr", GetType(System.Byte()))
            tabla.Columns.Add(campo)


            registro = tabla.NewRow

            Dim Titulo_1 As String = ""
            Dim Titulo_2 As String = ""
            Dim Titulo_3 As String = ""
            Dim Titulo_4 As String = ""
            Dim Titulo_5 As String = ""
            Dim VistaImpresora As Byte = 0

            Call parametro_Empresa(Titulo_1, Titulo_2, Titulo_3, Titulo_4, Titulo_5, VistaImpresora)

            Dim Param_1 As String = ""
            Dim Param_2 As String = ""
            Dim Param_3 As String = ""
            Dim Param_4 As String = ""
            Dim Param_5 As String = ""
            Dim Param_6 As String = ""
            Dim Param_7 As String = ""

            Call lectura_param_facturacion(891, Param_1, Param_2, Param_3, Param_4, Param_5, Param_6, Param_7)


            Dim cliente_Qr As String = ""
            Dim fecha_Qr As String = ""
            Dim tipo_comprobante_Qr As String = "R"
            Dim numero_comprobante_Qr As String = ""
            Dim importe_Qr As String = ""

            Dim rsv_Path_Qr As String = ""
            Dim var_aux_str As String = ""

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * From Express_CuentaCorriente_Clientes WHERE (CodigoMovimiento= 4) AND (LetraComprobante= 'R') AND (NumeroComprobante= '" & xNumeroRecibo & "') And (Cliente= " & xNumeroCliente & " ) And (Estado=0) "
            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    'Qr

                    Dim f_qr As Date = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    fecha_Qr = f_qr.ToString("yyyy-MM-dd")
                    numero_comprobante_Qr = drRecordSet("NumeroComprobante").ToString.Trim

                    var_aux_str = FormatNumber(Convert.ToDouble(drRecordSet("Importe").ToString), 2)
                    var_aux_str = var_aux_str.Replace(",", "")
                    var_aux_str = Formatea_Numero_zeros_izq(var_aux_str, 12)

                    importe_Qr = var_aux_str.Trim

                    var_aux_str = drRecordSet("Cliente").ToString
                    var_aux_str = Formatea_Numero_zeros_izq(var_aux_str, 8)

                    importe_Qr = var_aux_str.Trim

                    tipo_comprobante_Qr = "R"

                    Dim p1 As String = cliente_Qr
                    Dim p2 As String = fecha_Qr
                    Dim p3 As String = tipo_comprobante_Qr
                    Dim p4 As String = numero_comprobante_Qr
                    Dim p5 As String = importe_Qr
                    Dim p6 As String = numero_comprobante_Qr

                    Dim valorFechaUnica As String = Now.ToString("ddMMyyyyhhmmssfff")
                    valorFechaUnica = "\qr\" & valorFechaUnica & ".bmp"

                    rsv_Path_Qr = My.Computer.FileSystem.CurrentDirectory & valorFechaUnica

                    If File.Exists(rsv_Path_Qr) Then
                        File.Delete(rsv_Path_Qr)
                    End If

                    Dim CadenaQr As String = p1 & p2 & p3 & p4 & p5 & p6

                    Call generar_archivo_qr(CadenaQr, rsv_Path_Qr)

                    'Cabecera
                    registro = tabla.NewRow


                    registro("FechaEmision") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    registro("LetraComprobante") = "R"
                    registro("NumeroComprobante") = drRecordSet("NumeroComprobante").ToString
                    registro("TipoComprobante") = "RECIBO"

                    registro("CuitEmisor") = Param_4
                    registro("IngresosBrutosEmisor") = Param_5
                    registro("FechaInicioActividades") = FormatDateTime(Param_6, DateFormat.ShortDate)
                    registro("EmpresaNombreComercial") = Param_2
                    registro("EmpresaRazonSocial") = Param_1
                    registro("EmpresaDomicilio") = Param_3
                    registro("EmpresaResponsable") = Param_7

                    registro("ClienteNumero") = xNumeroCliente
                    registro("ClienteNombre") = nombre_cliente
                    registro("ClienteDomicilio") = domicilio_cliente
                    registro("ClienteTelefono") = Telefono_cliente
                    registro("ClienteProvincia") = ciudad_cliente & " " &
                                                   provincia_cliente

                    If numero_cuit_cliente = 0 Then
                        registro("ClienteCuit") = " "
                    Else
                        registro("ClienteCuit") = numero_cuit_cliente
                    End If

                    Dim t_Responsable As String = parametro_Sistema(1, tipo_responsable_cliente)
                    registro("ClienteResponsable") = t_Responsable.ToUpper
                    registro("CondicionDeVenta") = "CUENTA CORRIENTE"

                    registro("ImporteTotal") = Convert.ToDouble(drRecordSet("Importe").ToString)
                    registro("Producto") = drRecordSet("Detalle").ToString
                    registro("SubTotalIva") = Convert.ToDouble(drRecordSet("Importe").ToString)
                    registro("OtrosImpuestos") = xSaldo

                    registro("ImagenQr") = imageTobyte(Image.FromStream(New MemoryStream(File.ReadAllBytes(rsv_Path_Qr))))

                    tabla.Rows.Add(registro)

                End If
            End If

            dts.Tables.Add(tabla)

            If VistaImpresora = 1 Then
                Dim mi_CryResumen As New CrReporte3()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = xImpresora
                mi_CryResumen.PrintToPrinter(1, True, 0, 0)
                mi_CryResumen.Dispose()
            End If


            If VistaImpresora = 0 Then
                Dim mi_CryResumen As New CrReporte3()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                miForma.ShowDialog()
                mi_CryResumen.Dispose()
            End If



        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

    Private Function Formatea_Numero_zeros_izq(ByVal nro As String, ByVal cant_zeros As Long) As String
        Dim xNumero As String = ""
        xNumero = nro
        xNumero = xNumero.PadLeft(cant_zeros)
        xNumero = xNumero.Replace(" ", "0")

        Formatea_Numero_zeros_izq = xNumero
    End Function
    Private Sub cargar_datos_cliente(ByVal vNumero As Double)
        Try
            Dim d_c1 As String = ""
            Dim d_c2 As String = ""
            Dim d_c3 As String = ""
            Dim d_c4 As String = ""
            Dim d_c5 As String = ""
            Dim d_c6 As Integer = 0
            Dim d_c8 As Double = 0
            Dim d_c9 As Double = 0
            Dim d_c10 As String = ""
            Dim d_c11 As String = ""
            Dim d_c12 As Byte = 0
            Dim d_c13 As Integer = 0



            nombre_cliente = ""
            numero_cuit_cliente = 0
            tipo_responsable_cliente = 0
            numero_documento_cliente = 0
            domicilio_cliente = ""
            ciudad_cliente = ""
            provincia_cliente = ""
            codigo_postal_cliente = 0

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * from Express_Clientes  WHERE (Numero= " & vNumero & ") And (Estado=0)"

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                If drRecordSet.Read Then
                    d_c1 = drRecordSet("Nombre").ToString
                    d_c2 = drRecordSet("Nombre").ToString
                    d_c3 = drRecordSet("Domicilio").ToString
                    d_c4 = drRecordSet("Ciudad").ToString
                    d_c5 = drRecordSet("Provincia").ToString
                    d_c6 = Convert.ToInt16(drRecordSet("TipoResponsable").ToString)
                    d_c8 = Convert.ToDouble(drRecordSet("NumeroDocumento").ToString)
                    d_c9 = Val(drRecordSet("Cuit").ToString)
                    d_c10 = drRecordSet("Telefono").ToString
                    d_c11 = ""
                    d_c12 = 1
                    d_c13 = Val(drRecordSet("CodigoPostal").ToString)

                End If
            End If

            drRecordSet.Close()


            nombre_cliente = d_c1
            'If d_c2.Trim <> "" Then
            '    nombre_cliente = d_c2.Trim
            'End If
            tipo_responsable_cliente = d_c6
            If d_c6 = 3 Then
                numero_cuit_cliente = 0
                numero_documento_cliente = d_c8
            Else
                numero_cuit_cliente = d_c9
                numero_documento_cliente = d_c8
            End If

            domicilio_cliente = d_c3.Trim
            ciudad_cliente = d_c4.Trim
            Telefono_cliente = d_c10.Trim
            Domicilio_Pago_cliente = d_c11.Trim
            codigo_postal_cliente = d_c13


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Public Sub Reporte_Resumen_Ventas(ByVal f1 As String, ByVal f2 As String, ByVal xImpresora As String, ByVal T As Byte)
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            'Saldo Inicial

            Dim Sql As String = ""
            If T = 0 Then
                Sql = "
                    SELECT Fecha, TipoComprobante, LetraComprobante, NumeroComprobante, ImporteTotal
                            FROM     Express_Ventas_detalle 
                            WHERE  (Orden = 1) And  (Fecha>='" & f1 & "') And (Fecha<='" & f2 & "') 
                       ORDER BY Fecha, TipoComprobante, LetraComprobante, NumeroComprobante"
            End If
            If T = 1 Then
                Sql = "
                    SELECT Fecha, TipoComprobante, LetraComprobante, NumeroComprobante, ImporteTotal 
                            FROM     Express_Ventas_detalle 
                            WHERE  (Orden = 1) And  (Fecha>='" & f1 & "') And (Fecha<='" & f2 & "') 
                    UNION ALL 
                    SELECT Fecha, TipoComprobante, LetraComprobante, NumeroComprobante, ImporteTotal 
                            FROM     Express_Movimientos 
                            WHERE  (Orden = 1) And  (Fecha>='" & f1 & "') And (Fecha<='" & f2 & "') 
                    ORDER BY Fecha, TipoComprobante, LetraComprobante, NumeroComprobante"
            End If


            Dim dts As New DataSet

            Dim Titulo_1 As String = ""
            Dim Titulo_2 As String = ""
            Dim Titulo_3 As String = ""
            Dim Titulo_4 As String = ""
            Dim Titulo_5 As String = ""
            Dim VistaImpresora As Byte = 0

            Call parametro_Empresa(Titulo_1, Titulo_2, Titulo_3, Titulo_4, Titulo_5, VistaImpresora)

            Dim rsv_PathLogo As String = My.Computer.FileSystem.CurrentDirectory

            Dim tabla As DataTable
            Dim campo As DataColumn
            Dim registro As DataRow
            tabla = New DataTable("ReportesComunes")

            campo = New DataColumn("Titulo1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo3", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo4", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Titulo5", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("fecha1", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha2", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha3", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha4", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha5", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha6", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("fecha7", GetType(System.DateTime))
            campo.DefaultValue = Nothing
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal1", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal2", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal3", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal4", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal5", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal6", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal7", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal8", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal9", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("literal10", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero1", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero2", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero3", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero4", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero5", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero6", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero7", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero8", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero9", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero10", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)

            campo = New DataColumn("numero11", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero12", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero13", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero14", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero15", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero16", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero17", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero18", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero19", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("numero20", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("Imagen", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            registro = tabla.NewRow

            Dim existen_mov As Boolean = False

            Dim deb As Double = 0
            Dim cred As Double = 0

            Dim xVar1 As String = ""
            Dim xSaldoAcum As Double = 0

            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    registro = tabla.NewRow

                    existen_mov = True
                    registro("Fecha3") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)

                    xVar1 = "FA"
                    If Convert.ToInt16(drRecordSet("TipoComprobante").ToString) = 2 Then
                        xVar1 = "ND"
                    End If
                    If Convert.ToInt16(drRecordSet("TipoComprobante").ToString) = 3 Then
                        xVar1 = "NC"
                    End If
                    If Convert.ToInt16(drRecordSet("TipoComprobante").ToString) = 4 Then
                        xVar1 = "RE"
                    End If
                    If Convert.ToInt16(drRecordSet("TipoComprobante").ToString) = 5 Then
                        xVar1 = "AD"
                    End If
                    If Convert.ToInt16(drRecordSet("TipoComprobante").ToString) = 6 Then
                        xVar1 = "AA"
                    End If
                    registro("Literal6") = xVar1
                    registro("Literal7") = drRecordSet("LetraComprobante").ToString & " " & drRecordSet("NumeroComprobante").ToString
                    registro("Literal8") = " "

                    registro("Numero3") = 0
                    registro("Numero4") = 0
                    If Val(drRecordSet("Tipocomprobante").ToString) < 3 Then
                        xSaldoAcum = xSaldoAcum + Convert.ToDouble(drRecordSet("ImporteTotal").ToString)
                        deb = deb + Convert.ToDouble(drRecordSet("ImporteTotal").ToString)
                        registro("Numero3") = Convert.ToDouble(drRecordSet("ImporteTotal").ToString)
                    End If

                    If Val(drRecordSet("Tipocomprobante").ToString) > 2 Then
                        xSaldoAcum = xSaldoAcum - Convert.ToDouble(drRecordSet("ImporteTotal").ToString)
                        cred = cred + Convert.ToDouble(drRecordSet("ImporteTotal").ToString)
                        registro("Numero3") = Convert.ToDouble(drRecordSet("ImporteTotal").ToString) * -1
                    End If
                    registro("Numero4") = xSaldoAcum

                    tabla.Rows.Add(registro)

                Loop
                dts.Tables.Add(tabla)
            End If

            If existen_mov = False Then
                drRecordSet.Close()
                If xSaldoAcum <> 0 Then
                    MessageBox.Show("No hay movimientos para el período pero posee un Saldo de " & FormatNumber(xSaldoAcum, 2), rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    Exit Sub
                End If
            End If


            Dim img1() As Byte = imageTobyte(Image.FromFile(rsv_PathLogo & "\logo.jpg"))

            For Each registro In tabla.Rows
                registro("Titulo1") = Titulo_1
                registro("Titulo2") = Titulo_2
                registro("Titulo3") = Titulo_3
                registro("Titulo4") = Titulo_4
                registro("Titulo5") = Titulo_5
                registro("Imagen") = img1
                registro("Fecha1") = FormatDateTime(f1, DateFormat.ShortDate)
                registro("Fecha2") = FormatDateTime(f2, DateFormat.ShortDate)
                registro("Numero17") = deb
                registro("Numero18") = cred
                registro("Numero7") = xSaldoAcum

            Next

            If VistaImpresora = 1 Then
                Dim mi_CryResumen As New CrReporte4()
                mi_CryResumen.SetDataSource(dts.Tables("ReportesComunes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = xImpresora
                mi_CryResumen.PrintToPrinter(1, True, 1, 1)
                mi_CryResumen.Dispose()
            End If

            If VistaImpresora = 0 Then
                Dim mi_CryResumen As New CrReporte4()
                mi_CryResumen.SetDataSource(dts.Tables("ReportesComunes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                miForma.ShowDialog()
                mi_CryResumen.Dispose()
            End If

            drRecordSet.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try


    End Sub

End Module
