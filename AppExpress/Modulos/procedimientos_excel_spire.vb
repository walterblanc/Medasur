Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Data.Common
Imports System
Imports System.IO
Imports System.Data
Imports System.Text
Imports System.Windows.Forms.Binding
Imports System.Data.OleDb.OleDbDataReader
Imports System.Data.OleDb.OleDbDataAdapter
Imports System.Globalization
Imports Microsoft.VisualBasic.FileSystem



Module procedimientos_excel_spire
    Public Sub Generar_Excel_Rendicion(ByVal f1 As String, ByVal f2 As String, ByVal ruta As String)
        Try

            Dim archivo_origen As String = My.Computer.FileSystem.CurrentDirectory & "\Libro1.xls"
            Dim archivo_destino As String = My.Computer.FileSystem.CurrentDirectory & "\Tmp\Libro1_" & Date.Now.ToString("ddMMyyyyHHmmss") & ".xls"

            File.Copy(archivo_origen, archivo_destino, True)

            Dim fila As Integer = 0
            Dim excel As New Microsoft.Office.Interop.Excel.Application

            With excel
                excel.Workbooks.Open(archivo_destino, , False)
                excel.Visible = True
                '.SheetsInNewWorkbook = 1
                '.Workbooks.Add()
                .Worksheets(1).Select()
            End With

            Dim vector_reporte(5000, 13) As String

            For i As Integer = 0 To 4999
                For j As Integer = 0 To 12
                    vector_reporte(i, j) = " "
                Next
            Next

            fila = fila + 1

            vector_reporte(fila, 1) = "Fecha"
            vector_reporte(fila, 2) = "Tipo"
            vector_reporte(fila, 3) = "Letra"
            vector_reporte(fila, 4) = "Numero"
            vector_reporte(fila, 5) = "Cod.Barras"
            vector_reporte(fila, 6) = "Codigo"
            vector_reporte(fila, 7) = "Producto"
            vector_reporte(fila, 8) = "Cantidad"
            vector_reporte(fila, 9) = "Precio"
            vector_reporte(fila, 10) = "Subtotal"
            vector_reporte(fila, 11) = "Autor"
            vector_reporte(fila, 12) = "Cliente"

            fila = fila + 1

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = ""

            InsSql = "SELECT Express_Ventas_detalle.Fecha, Express_Ventas_detalle.TipoComprobante, Express_Ventas_detalle.LetraComprobante, Express_Ventas_detalle.NumeroComprobante, Express_Ventas_detalle.Contado, Express_Ventas_detalle.Cliente, 
                          Express_Ventas_detalle.Nombre, Express_Ventas_detalle.Domicilio, Express_Ventas_detalle.Ciudad, Express_Ventas_detalle.Provincia, Express_Ventas_detalle.Codigo, Express_Ventas_detalle.Producto, 
                          Express_Ventas_detalle.Cantidad, Express_Ventas_detalle.Precio, Express_Ventas_detalle.SubTotal, Express_Ventas_detalle.SubTotalSinIva, Express_Autores.Nombre AS NombreAutor, Express_Productos.CodBarr
                      FROM     Express_Ventas_detalle LEFT OUTER JOIN
                             Express_Productos ON Express_Ventas_detalle.Codigo = Express_Productos.Id LEFT OUTER JOIN
                             Express_Autores ON Express_Productos.Autor = Express_Autores.Numero 
                      WHERE Express_Ventas_detalle.Fecha>='" & f1 & "' AND Express_Ventas_detalle.Fecha<='" & f2 & "'
                      ORDER BY Express_Ventas_detalle.Fecha,Express_Ventas_detalle.TipoComprobante, Express_Ventas_detalle.LetraComprobante, Express_Ventas_detalle.NumeroComprobante
                     "


            Dim cmdRecordSet As New OleDbCommand(InsSql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    With excel
                        vector_reporte(fila, 1) = "'" & FormatDateTime(drRecordSet("Fecha"), DateFormat.ShortDate)
                        If Val(drRecordSet("TipoComprobante")) = 1 Then
                            vector_reporte(fila, 2) = "FA"
                        End If
                        If Val(drRecordSet("TipoComprobante")) = 2 Then
                            vector_reporte(fila, 2) = "ND"
                        End If
                        If Val(drRecordSet("TipoComprobante")) = 3 Then
                            vector_reporte(fila, 2) = "NC"
                        End If
                        vector_reporte(fila, 3) = drRecordSet("LetraComprobante")
                        vector_reporte(fila, 4) = drRecordSet("NumeroComprobante")
                        vector_reporte(fila, 5) = "'" & drRecordSet("CodBarr").ToString
                        vector_reporte(fila, 6) = "'" & drRecordSet("Codigo").ToString
                        vector_reporte(fila, 7) = drRecordSet("Producto")

                        If Val(drRecordSet("TipoComprobante")) = 3 Then
                            vector_reporte(fila, 8) = CDbl(drRecordSet("Cantidad") * -1).ToString("N2")
                            vector_reporte(fila, 9) = CDbl(drRecordSet("Precio")).ToString("N2")
                            vector_reporte(fila, 10) = CDbl(drRecordSet("SubTotal") * -1).ToString("N2")
                        Else
                            vector_reporte(fila, 8) = CDbl(drRecordSet("Cantidad")).ToString("N2")
                            vector_reporte(fila, 9) = CDbl(drRecordSet("Precio")).ToString("N2")
                            vector_reporte(fila, 10) = CDbl(drRecordSet("SubTotal")).ToString("N2")
                        End If
                        vector_reporte(fila, 11) = drRecordSet("NombreAutor")
                        vector_reporte(fila, 12) = drRecordSet("Nombre")
                    End With
                    fila = fila + 1
                Loop
            End If

            Dim tituloPrincipal As Object = excel.Range("B1", "M1")

            With tituloPrincipal
                .Merge() ' Fusiona las celdas desde A1 hasta AB1
                .Value = "RENDICION " & f1 & " " & f2
                .Font.Bold = True
                .Font.Size = 10
                .HorizontalAlignment = -4108 ' Centrado
                .Interior.Color = RGB(0, 102, 204) ' Fondo azul
                .Font.Color = RGB(255, 255, 255)   ' Texto blanco
            End With

            excel.Range("A3").Resize(fila + 10, 13).Value = vector_reporte

            Dim colInicial As Integer = 9 ' Columna H
            Dim colFinal As Integer = colInicial + 2
            Dim filaInicial As Integer = 5
            Dim cantidadFilas As Integer = fila ' número real de filas de datos

            For col As Integer = colInicial To colFinal
                Dim letraColumna As String = ColumnaALetra(col)
                Dim rangoColumna As Object = excel.Range(letraColumna & filaInicial, letraColumna & (filaInicial + cantidadFilas - 1))

                ' Convertir texto a número con TextToColumns (una columna por vez)
                rangoColumna.TextToColumns(Destination:=rangoColumna, DataType:=1)

                ' Aplicar formato numérico
                rangoColumna.NumberFormat = "#,##0.00"
                ' Alinear a la derecha
                rangoColumna.HorizontalAlignment = -4152

            Next

            Dim fileName As String = ruta & "\Rendicion.xls"

            If System.IO.File.Exists(fileName) Then
                System.IO.File.Delete(fileName)
            End If

            Dim rangoFiltro As Object = excel.Range("B4:M4")
            rangoFiltro.AutoFilter()

            With excel
                .Columns("A:M").AutoFit()
                .ActiveCell.Worksheet.SaveAs(fileName.ToUpper)
                .Quit()
            End With


            System.Runtime.InteropServices.Marshal.ReleaseComObject(excel)
            excel = Nothing

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End Try
    End Sub
    Function ColumnaALetra(ByVal colIndex As Integer) As String
        Dim letra As String = ""

        While colIndex > 0
            colIndex -= 1
            letra = Chr(65 + (colIndex Mod 26)) & letra
            colIndex \= 26
        End While

        Return letra
    End Function


    Public Sub Generar_Excel_Rendicion_Comprobante(ByVal f1 As String, ByVal f2 As String, ByVal ruta As String)
        Try

            Dim archivo_origen As String = My.Computer.FileSystem.CurrentDirectory & "\Libro1.xls"
            Dim archivo_destino As String = My.Computer.FileSystem.CurrentDirectory & "\Tmp\Libro1_" & Date.Now.ToString("ddMMyyyyHHmmss") & ".xls"

            File.Copy(archivo_origen, archivo_destino, True)

            Dim fila As Integer = 0
            Dim excel As New Microsoft.Office.Interop.Excel.Application

            With excel
                excel.Workbooks.Open(archivo_destino, , False)
                excel.Visible = True
                '.SheetsInNewWorkbook = 1
                '.Workbooks.Add()
                .Worksheets(1).Select()
            End With

            Dim vector_reporte(5000, 13) As String

            For i As Integer = 0 To 4999
                For j As Integer = 0 To 12
                    vector_reporte(i, j) = " "
                Next
            Next

            fila = fila + 1

            vector_reporte(fila, 1) = "Fecha"
            vector_reporte(fila, 2) = "Tipo"
            vector_reporte(fila, 3) = "Letra"
            vector_reporte(fila, 4) = "Numero"
            vector_reporte(fila, 5) = "Importe"
            vector_reporte(fila, 6) = "Cliente"
            vector_reporte(fila, 7) = "Modo de Pago"
            vector_reporte(fila, 8) = "Importe"
            vector_reporte(fila, 9) = "Cupon"
            vector_reporte(fila, 10) = "Cuotas"
            vector_reporte(fila, 11) = "Banco"
            vector_reporte(fila, 12) = "Nro.Transfer."

            fila = fila + 1

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim fila_ante As Integer = 0
            Dim Importe_Final As Double = 0
            Dim Acum1 As Double = 0 : Dim Acum2 As Double = 0 : Dim Acum3 As Double = 0 : Dim Acum4 As Double = 0
            Dim Acum5 As Double = 0 : Dim Acum6 As Double = 0 : Dim Acum7 As Double = 0 : Dim Acum8 As Double = 0 : Dim Acum9 As Double = 0

            Dim InsSql As String = ""

            InsSql = "SELECT Express_Ventas_detalle.*, Express_Autores.Nombre AS NombreAutor, Express_Productos.CodBarr
                      FROM     Express_Ventas_detalle LEFT OUTER JOIN
                             Express_Productos ON Express_Ventas_detalle.Codigo = Express_Productos.Id LEFT OUTER JOIN
                             Express_Autores ON Express_Productos.Autor = Express_Autores.Numero 
                      WHERE Express_Ventas_detalle.Orden = 1 And Express_Ventas_detalle.Fecha>='" & f1 & "' AND Express_Ventas_detalle.Fecha<='" & f2 & "'
                      ORDER BY Express_Ventas_detalle.Fecha,Express_Ventas_detalle.TipoComprobante, Express_Ventas_detalle.LetraComprobante, Express_Ventas_detalle.NumeroComprobante
                     "

            Dim cmdRecordSet As New OleDbCommand(InsSql, ConSql)
            Dim drRecordSet As OleDbDataReader = cmdRecordSet.ExecuteReader
            If drRecordSet.HasRows Then 'Tiene filas
                Do While drRecordSet.Read
                    With excel
                        vector_reporte(fila, 1) = "'" & FormatDateTime(drRecordSet("Fecha"), DateFormat.ShortDate)
                        If Val(drRecordSet("TipoComprobante")) = 1 Then
                            vector_reporte(fila, 2) = "FA"
                        End If
                        If Val(drRecordSet("TipoComprobante")) = 2 Then
                            vector_reporte(fila, 2) = "ND"
                        End If
                        If Val(drRecordSet("TipoComprobante")) = 3 Then
                            vector_reporte(fila, 2) = "NC"
                        End If
                        vector_reporte(fila, 3) = drRecordSet("LetraComprobante")
                        vector_reporte(fila, 4) = drRecordSet("NumeroComprobante")

                        If Val(drRecordSet("TipoComprobante")) = 3 Then
                            Importe_Final = CDbl(drRecordSet("ImporteTotal") * -1).ToString("N2")
                        Else
                            Importe_Final = CDbl(drRecordSet("ImporteTotal")).ToString("N2")
                        End If

                        vector_reporte(fila, 5) = Importe_Final
                        vector_reporte(fila, 6) = drRecordSet("Nombre")

                        fila_ante = fila

                        'Modos de Pagos
                        If CDbl(drRecordSet("Efectivo").ToString) <> 0 Then
                            Acum1 = Acum1 + Importe_Final
                            vector_reporte(fila, 7) = "PAGO CONTADO"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("Efectivo").ToString).ToString("N2")
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("CtaCte").ToString) <> 0 Then
                            Acum2 = Acum2 + Importe_Final
                            vector_reporte(fila, 7) = "CUENTA CORRIENTE"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("CtaCte").ToString).ToString("N2")
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTrans").ToString) <> 0 Then
                            Acum3 = Acum3 + Importe_Final
                            vector_reporte(fila, 7) = "TRANSFERENCIA"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTrans").ToString)
                            vector_reporte(fila, 11) = parametro_Sistema(10, Val(drRecordSet("NroBanco").ToString))
                            vector_reporte(fila, 12) = drRecordSet("NroTrans").ToString
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTarj1").ToString) <> 0 Then
                            Acum4 = Acum4 + Importe_Final
                            vector_reporte(fila, 7) = "VISA DEBITO"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTarj1").ToString).ToString("N2")
                            vector_reporte(fila, 9) = Convert.ToDouble(drRecordSet("Cupon1").ToString)
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTarj2").ToString) <> 0 Then
                            Acum5 = Acum5 + Importe_Final
                            vector_reporte(fila, 7) = "MAESTRO"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTarj2").ToString).ToString("N2")
                            vector_reporte(fila, 9) = Convert.ToDouble(drRecordSet("Cupon2").ToString)
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTarj3").ToString) <> 0 Then
                            Acum6 = Acum6 + Importe_Final
                            vector_reporte(fila, 7) = "VISA"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTarj3").ToString).ToString("N2")
                            vector_reporte(fila, 9) = Convert.ToDouble(drRecordSet("Cupon3").ToString)
                            vector_reporte(fila, 10) = Convert.ToDouble(drRecordSet("Cuotas1").ToString)
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTarj4").ToString) <> 0 Then
                            Acum7 = Acum7 + Importe_Final
                            vector_reporte(fila, 7) = "MASTERCARD"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTarj4").ToString).ToString("N2")
                            vector_reporte(fila, 9) = Convert.ToDouble(drRecordSet("Cupon4").ToString)
                            vector_reporte(fila, 10) = Convert.ToDouble(drRecordSet("Cuotas2").ToString)
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTarj5").ToString) <> 0 Then
                            Acum8 = Acum8 + Importe_Final
                            vector_reporte(fila, 7) = "AMERCICAN EXPRESS"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTarj5").ToString).ToString("N2")
                            vector_reporte(fila, 9) = Convert.ToDouble(drRecordSet("Cupon5").ToString)
                            vector_reporte(fila, 10) = Convert.ToDouble(drRecordSet("Cuotas3").ToString)
                            fila = fila + 1
                        End If

                        If CDbl(drRecordSet("ImpTarj6").ToString) <> 0 Then
                            Acum9 = Acum9 + Importe_Final
                            vector_reporte(fila, 7) = "CABAL"
                            vector_reporte(fila, 8) = Convert.ToDouble(drRecordSet("ImpTarj6").ToString).ToString("N2")
                            vector_reporte(fila, 9) = Convert.ToDouble(drRecordSet("Cupon6").ToString)
                            vector_reporte(fila, 10) = Convert.ToDouble(drRecordSet("Cuotas4").ToString)
                            fila = fila + 1
                        End If
                    End With
                    If fila_ante = fila Then
                        fila = fila + 1
                    End If
                Loop
            End If

            Dim tituloPrincipal As Object = excel.Range("B1", "M1")

            With tituloPrincipal
                .Merge() ' Fusiona las celdas desde A1 hasta AB1
                .Value = "RENDICION " & f1 & " " & f2
                .Font.Bold = True
                .Font.Size = 10
                .HorizontalAlignment = -4108 ' Centrado
                .Interior.Color = RGB(0, 102, 204) ' Fondo azul
                .Font.Color = RGB(255, 255, 255)   ' Texto blanco
            End With

            excel.Range("A3").Resize(fila + 10, 13).Value = vector_reporte

            Dim colInicial As Integer = 9 ' Columna H
            Dim colFinal As Integer = colInicial + 2
            Dim filaInicial As Integer = 5
            Dim cantidadFilas As Integer = fila ' número real de filas de datos

            For col As Integer = colInicial To colFinal
                Dim letraColumna As String = ColumnaALetra(col)
                Dim rangoColumna As Object = excel.Range(letraColumna & filaInicial, letraColumna & (filaInicial + cantidadFilas - 1))

                ' Convertir texto a número con TextToColumns (una columna por vez)
                rangoColumna.TextToColumns(Destination:=rangoColumna, DataType:=1)

                ' Aplicar formato numérico
                rangoColumna.NumberFormat = "#,##0.00"
                ' Alinear a la derecha
                rangoColumna.HorizontalAlignment = -4152

            Next

            Dim fileName As String = ruta & "\Rendicion_Comprobantes.xls"

            If System.IO.File.Exists(fileName) Then
                System.IO.File.Delete(fileName)
            End If

            Dim rangoFiltro As Object = excel.Range("B4:M4")
            rangoFiltro.AutoFilter()


            excel.Cells(4, 16) = "CONTADO "
            excel.Cells(5, 16) = "CUENTA CORRIENTE "
            excel.Cells(6, 16) = "TRANSFERENCIAS "
            excel.Cells(7, 16) = "VISA DEBITO "
            excel.Cells(8, 16) = "MAESTRO "
            excel.Cells(9, 16) = "VISA"
            excel.Cells(10, 16) = "MASTERCARD"
            excel.Cells(11, 16) = "AMERICAN EXPRESS"
            excel.Cells(12, 16) = "CABAL"

            excel.Cells(4, 17) = Acum1
            excel.Cells(5, 17) = Acum2
            excel.Cells(6, 17) = Acum3
            excel.Cells(7, 17) = Acum4
            excel.Cells(8, 17) = Acum5
            excel.Cells(9, 17) = Acum6
            excel.Cells(10, 17) = Acum7
            excel.Cells(11, 17) = Acum8
            excel.Cells(12, 17) = Acum9

            For j As Integer = 4 To 12
                excel.Cells(j, 17).numberformat = "#,##0.00"
            Next

            With excel
                .Columns("A:Q").AutoFit()
                .ActiveCell.Worksheet.SaveAs(fileName.ToUpper)
                .Quit()
            End With


            System.Runtime.InteropServices.Marshal.ReleaseComObject(excel)
            excel = Nothing

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)

        End Try
    End Sub

End Module
