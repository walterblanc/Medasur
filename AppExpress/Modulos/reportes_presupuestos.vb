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
Module reportes_presupuestos
    Public Sub Impresion_Presupuesto(ByVal xPunto As Integer,
                                     ByVal xLetraComprobante As String,
                                     ByVal xNumeroComprobante As String,
                                     ByVal xCopias As Byte,
                                     ByVal xTipoImpresora As Byte,
                                     Optional ByVal xNombreArchivo As String = "")

        Dim dts As New DataSet

        Try

            Dim rsv_PathLogo As String = My.Computer.FileSystem.CurrentDirectory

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
            campo = New DataColumn("CondicionDeVenta", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("NumeroRemito", GetType(System.String))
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
            campo = New DataColumn("ImpInt", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("IngBru", GetType(System.Double))
            campo.DefaultValue = 0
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

            campo = New DataColumn("Mensaje01", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Imagen", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            campo = New DataColumn("ImagenQr", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            registro = tabla.NewRow

            Dim Param_1 As String = ""
            Dim Param_2 As String = ""
            Dim Param_3 As String = ""
            Dim Param_4 As String = ""
            Dim Param_5 As String = ""
            Dim Param_6 As String = ""
            Dim Param_7 As String = ""

            Call lectura_param_facturacion(xPunto, Param_1, Param_2, Param_3, Param_4, Param_5, Param_6, Param_7)

            If Param_1.Trim = "" Then
                MessageBox.Show("Problemas en el Parámetro de Punto de Venta", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim imagen_generada As Byte()

            Dim fs As New MemoryStream(File.ReadAllBytes(rsv_PathLogo & "\logo.jpg"))

            imagen_generada = imageTobyte(Image.FromStream(fs))

            fs.Dispose()

            Dim Cant_Items As Byte = 0

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * From Express_Presupuestos WHERE (LetraComprobante= '" & xLetraComprobante & "') AND (NumeroComprobante= '" & xNumeroComprobante & "') And (Estado=0) Order by Orden"
            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read

                    'Cabecera
                    registro = tabla.NewRow

                    Cant_Items = Cant_Items + 1

                    If xCopias = 1 Then
                        registro("Original") = "ORIGINAL"
                    End If
                    If xCopias = 2 Then
                        registro("Original") = "DUPLICADO"
                    End If
                    If xCopias = 3 Then
                        registro("Original") = "TRIPLICADO"
                    End If

                    registro("FechaEmision") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    registro("LetraComprobante") = "PRESUPUESTO"
                    registro("NumeroComprobante") = drRecordSet("NumeroComprobante").ToString

                    registro("CuitEmisor") = Param_4
                    registro("IngresosBrutosEmisor") = Param_5
                    registro("FechaInicioActividades") = FormatDateTime(Param_6, DateFormat.ShortDate)
                    registro("EmpresaNombreComercial") = Param_2
                    registro("EmpresaRazonSocial") = Param_1
                    registro("EmpresaDomicilio") = Param_3
                    registro("EmpresaResponsable") = Param_7

                    registro("PeriodoFacturadoDesde") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    registro("PeriodoFacturadoHasta") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    registro("FechaVtoPago") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)

                    If Val(drRecordSet("Cliente").ToString.Trim) <> 0 Then
                        registro("ClienteNumero") = drRecordSet("Cliente").ToString.Trim
                    End If

                    registro("ClienteNombre") = drRecordSet("Nombre").ToString.Trim.ToUpper
                    registro("ClienteDomicilio") = drRecordSet("Domicilio").ToString.Trim.ToUpper & " " &
                                                   drRecordSet("Ciudad").ToString.Trim.ToUpper & " " &
                                                   drRecordSet("Provincia").ToString.Trim.ToUpper()
                    registro("ClienteProvincia") = " "

                    If Convert.ToDouble(drRecordSet("TipoDocumento").ToString) = 80 Then
                        registro("ClienteCuit") = drRecordSet("Cuit").ToString
                        registro("NumeroDocumento") = 0
                    Else
                        registro("ClienteCuit") = " "
                        registro("NumeroDocumento") = 0
                    End If

                    If Convert.ToDouble(drRecordSet("TipoDocumento").ToString) = 96 Then
                        registro("NumeroDocumento") = drRecordSet("NumeroDocumento").ToString
                        registro("ClienteCuit") = " "
                    End If

                    registro("FacturaOrigen") = ""

                    registro("ClienteResponsable") = parametro_Sistema(1, Val(drRecordSet("TipoResponsable").ToString))

                    'Pie
                    registro("ImporteNetoGrabado") = Convert.ToDouble(drRecordSet("NetoGravado").ToString)
                    registro("ImporteTotal") = Convert.ToDouble(drRecordSet("ImporteTotal").ToString)

                    registro("Imagen") = imagen_generada

                    registro("Codigo") = drRecordSet("Codigo").ToString
                    registro("Producto") = drRecordSet("Producto").ToString
                    registro("Cantidad") = Convert.ToDouble(drRecordSet("Cantidad").ToString)
                    registro("PrecioUnitario") = Convert.ToDouble(drRecordSet("Precio").ToString)
                    registro("SubTotal") = Convert.ToDouble(drRecordSet("SubTotal").ToString)
                    registro("AlicuotaIva") = Convert.ToDouble(drRecordSet("Alicuota").ToString)
                    registro("SubTotalIva") = Convert.ToDouble(drRecordSet("SubTotal").ToString)
                    registro("CantidadUnidades") = Convert.ToDouble(drRecordSet("Cantidad").ToString)

                    tabla.Rows.Add(registro)


                Loop
            End If

            dts.Tables.Add(tabla)

            'If Cant_Items <= 9 Then
            '    If xTipoImpresora = 0 Then
            '        Dim mi_CryResumen As New CrPresupuestos()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        miForma.ShowDialog()
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 1 Then
            '        Dim mi_CryResumen As New CrPresupuestos()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 2 Then
            '        Dim mi_CryResumen As New CrPresupuestos()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 3 Then
            '        Dim mi_CryResumen As New CrPresupuestos()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
            '        mi_CryResumen.Dispose()
            '    End If
            'End If

            'If Cant_Items > 9 Then
            '    If xTipoImpresora = 0 Then
            '        Dim mi_CryResumen As New CrPresupuestos_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        miForma.ShowDialog()
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 1 Then
            '        Dim mi_CryResumen As New CrPresupuestos_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 2 Then
            '        Dim mi_CryResumen As New CrPresupuestos_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 3 Then
            '        Dim mi_CryResumen As New CrPresupuestos_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
            '        mi_CryResumen.Dispose()
            '    End If
            'End If

            If xTipoImpresora = 0 Then
                Dim mi_CryResumen As New CrPresupuestos()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                miForma.ShowDialog()
                mi_CryResumen.Dispose()
            End If

            If xTipoImpresora = 1 Then
                Dim mi_CryResumen As New CrPresupuestos()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
                mi_CryResumen.PrintToPrinter(1, True, 0, 0)
                mi_CryResumen.Dispose()
            End If

            If xTipoImpresora = 2 Then
                Dim mi_CryResumen As New CrPresupuestos()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
                mi_CryResumen.PrintToPrinter(1, True, 0, 0)
                mi_CryResumen.Dispose()
            End If

            If xTipoImpresora = 3 Then
                Dim mi_CryResumen As New CrPresupuestos()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
                mi_CryResumen.Dispose()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Public Sub Impresion_Ticket(ByVal xPunto As Integer,
                                     ByVal xLetraComprobante As String,
                                     ByVal xNumeroComprobante As String,
                                     ByVal xCopias As Byte,
                                     ByVal xTipoImpresora As Byte,
                                     Optional ByVal xNombreArchivo As String = "")

        Dim dts As New DataSet

        Try

            Dim rsv_PathLogo As String = My.Computer.FileSystem.CurrentDirectory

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
            campo = New DataColumn("CondicionDeVenta", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)
            campo = New DataColumn("NumeroRemito", GetType(System.String))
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
            campo = New DataColumn("ImpInt", GetType(System.Double))
            campo.DefaultValue = 0
            tabla.Columns.Add(campo)
            campo = New DataColumn("IngBru", GetType(System.Double))
            campo.DefaultValue = 0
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

            campo = New DataColumn("Mensaje01", GetType(System.String))
            campo.DefaultValue = " "
            tabla.Columns.Add(campo)

            campo = New DataColumn("Imagen", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            campo = New DataColumn("ImagenQr", GetType(System.Byte()))
            tabla.Columns.Add(campo)

            registro = tabla.NewRow

            Dim Param_1 As String = ""
            Dim Param_2 As String = ""
            Dim Param_3 As String = ""
            Dim Param_4 As String = ""
            Dim Param_5 As String = ""
            Dim Param_6 As String = ""
            Dim Param_7 As String = ""

            Call lectura_param_facturacion(xPunto, Param_1, Param_2, Param_3, Param_4, Param_5, Param_6, Param_7)

            If Param_1.Trim = "" Then
                MessageBox.Show("Problemas en el Parámetro de Punto de Venta", rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim Cant_Items As Byte = 0

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim Sql As String = "Select * From Express_Movimientos WHERE (LetraComprobante= '" & xLetraComprobante & "') AND (NumeroComprobante= '" & xNumeroComprobante & "') And (Estado=0) Order by Orden"
            Dim cmdRecordSet As New OleDbCommand(Sql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read

                    'Cabecera
                    registro = tabla.NewRow

                    Cant_Items = Cant_Items + 1

                    If xCopias = 1 Then
                        registro("Original") = "ORIGINAL"
                    End If
                    If xCopias = 2 Then
                        registro("Original") = "DUPLICADO"
                    End If
                    If xCopias = 3 Then
                        registro("Original") = "TRIPLICADO"
                    End If

                    registro("FechaEmision") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)

                    If Val(drRecordSet("TipoComprobante").ToString) = 1 Or Val(drRecordSet("TipoComprobante").ToString) = 2 Then
                        registro("LetraComprobante") = "ENTREGA"
                    End If
                    If Val(drRecordSet("TipoComprobante").ToString) = 3 Then
                        registro("LetraComprobante") = "DEVOLUCION"
                    End If

                    registro("NumeroComprobante") = drRecordSet("NumeroComprobante").ToString

                    registro("CuitEmisor") = Param_4
                    registro("IngresosBrutosEmisor") = Param_5
                    registro("FechaInicioActividades") = FormatDateTime(Param_6, DateFormat.ShortDate)
                    registro("EmpresaNombreComercial") = Param_2
                    registro("EmpresaRazonSocial") = Param_1
                    registro("EmpresaDomicilio") = Param_3
                    registro("EmpresaResponsable") = Param_7

                    registro("PeriodoFacturadoDesde") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    registro("PeriodoFacturadoHasta") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)
                    registro("FechaVtoPago") = FormatDateTime(drRecordSet("Fecha").ToString, DateFormat.ShortDate)

                    If Val(drRecordSet("Cliente").ToString.Trim) <> 0 Then
                        registro("ClienteNumero") = drRecordSet("Cliente").ToString.Trim
                    End If

                    registro("ClienteNombre") = drRecordSet("Nombre").ToString.Trim.ToUpper
                    registro("ClienteDomicilio") = drRecordSet("Domicilio").ToString.Trim.ToUpper & " " &
                                                   drRecordSet("Ciudad").ToString.Trim.ToUpper & " " &
                                                   drRecordSet("Provincia").ToString.Trim.ToUpper()
                    registro("ClienteProvincia") = " "

                    If Convert.ToDouble(drRecordSet("TipoDocumento").ToString) = 80 Then
                        registro("ClienteCuit") = drRecordSet("Cuit").ToString
                        registro("NumeroDocumento") = 0
                    Else
                        registro("ClienteCuit") = " "
                        registro("NumeroDocumento") = 0
                    End If

                    If Convert.ToDouble(drRecordSet("TipoDocumento").ToString) = 96 Then
                        registro("NumeroDocumento") = drRecordSet("NumeroDocumento").ToString
                        registro("ClienteCuit") = " "
                    End If

                    registro("FacturaOrigen") = ""

                    registro("ClienteResponsable") = parametro_Sistema(1, Val(drRecordSet("TipoResponsable").ToString))

                    'Pie
                    registro("ImporteNetoGrabado") = Convert.ToDouble(drRecordSet("NetoGravado").ToString)
                    registro("ImporteTotal") = Convert.ToDouble(drRecordSet("ImporteTotal").ToString)

                    registro("Codigo") = drRecordSet("Codigo").ToString
                    registro("Producto") = drRecordSet("Producto").ToString
                    registro("Cantidad") = Convert.ToDouble(drRecordSet("Cantidad").ToString)
                    registro("PrecioUnitario") = Convert.ToDouble(drRecordSet("Precio").ToString)
                    registro("SubTotal") = Convert.ToDouble(drRecordSet("SubTotal").ToString)
                    registro("AlicuotaIva") = Convert.ToDouble(drRecordSet("Alicuota").ToString)
                    registro("SubTotalIva") = Convert.ToDouble(drRecordSet("SubTotal").ToString)
                    registro("CantidadUnidades") = Convert.ToDouble(drRecordSet("Cantidad").ToString)

                    tabla.Rows.Add(registro)


                Loop
            End If

            dts.Tables.Add(tabla)

            'If Cant_Items <= 3 Then
            '    If xTipoImpresora = 0 Then
            '        Dim mi_CryResumen As New CrTicketSimple_03()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        miForma.ShowDialog()
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 1 Then
            '        Dim mi_CryResumen As New CrTicketSimple_03()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 2 Then
            '        Dim mi_CryResumen As New CrTicketSimple_03()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 3 Then
            '        Dim mi_CryResumen As New CrTicketSimple_03()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
            '        mi_CryResumen.Dispose()
            '    End If
            'End If

            'If Cant_Items > 3 And Cant_Items <= 9 Then
            '    If xTipoImpresora = 0 Then
            '        Dim mi_CryResumen As New CrTicketSimple()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        miForma.ShowDialog()
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 1 Then
            '        Dim mi_CryResumen As New CrTicketSimple()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 2 Then
            '        Dim mi_CryResumen As New CrTicketSimple()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 3 Then
            '        Dim mi_CryResumen As New CrTicketSimple()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
            '        mi_CryResumen.Dispose()
            '    End If
            'End If

            'If Cant_Items > 9 Then
            '    If xTipoImpresora = 0 Then
            '        Dim mi_CryResumen As New CrTicketSimple_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        miForma.ShowDialog()
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 1 Then
            '        Dim mi_CryResumen As New CrTicketSimple_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 2 Then
            '        Dim mi_CryResumen As New CrTicketSimple_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        Dim miForma As New Formulario_500()
            '        miForma.CrvReportes.ReportSource = mi_CryResumen
            '        mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
            '        mi_CryResumen.PrintToPrinter(1, True, 0, 0)
            '        mi_CryResumen.Dispose()
            '    End If

            '    If xTipoImpresora = 3 Then
            '        Dim mi_CryResumen As New CrTicketSimple_09()
            '        mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
            '        mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
            '        mi_CryResumen.Dispose()
            '    End If
            'End If


            If xTipoImpresora = 0 Then
                Dim mi_CryResumen As New CrTicketSimple()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))

                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                miForma.ShowDialog()
                mi_CryResumen.Dispose()
            End If

            If xTipoImpresora = 1 Then
                Dim mi_CryResumen As New CrTicketSimple()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Defecto
                mi_CryResumen.PrintToPrinter(1, True, 0, 0)
                mi_CryResumen.Dispose()
            End If

            If xTipoImpresora = 2 Then
                Dim mi_CryResumen As New CrTicketSimple()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                Dim miForma As New Formulario_500()
                miForma.CrvReportes.ReportSource = mi_CryResumen
                mi_CryResumen.PrintOptions.PrinterName = rsv_Impresora_Termica
                mi_CryResumen.PrintToPrinter(1, True, 0, 0)
                mi_CryResumen.Dispose()
            End If

            If xTipoImpresora = 3 Then
                Dim mi_CryResumen As New CrTicketSimple()
                mi_CryResumen.SetDataSource(dts.Tables("estructuraComprobantes"))
                mi_CryResumen.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, xNombreArchivo)
                mi_CryResumen.Dispose()
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub

End Module
