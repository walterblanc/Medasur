Imports System.Data.OleDb
Imports System.Data.SqlClient
Imports System.Net.NetworkInformation

Module procedimientos_comunes

    Public rsv_Usuario As Double
    Public rsv_Servidor As String
    Public rsv_Database As String

    Public rsv_UsuarioHabilitado As Boolean
    Public rsv_Io_dialog As Byte
    Public rsv_Habilitado As Boolean

    Public rsv_CambioClave As Boolean
    Public rsv_CambioClaveRealizado As Boolean
    Public m2_nro_usuario As Integer
    Public m2_Nombre_Usuario As String
    Public m2_Servidor As String
    Public m2_Database As String

    Public rsv_Impresora_Termica As String = ""
    Public rsv_Impresora_Defecto As String = ""
    Public rsv_NombreModulo As String = "Secretaría de Cultura. Gob. de La Pampa. Gestión de Venta"
    Public rsv_Seleccion_String As String = ""
    Public rsv_Nombre_Empresa As String = ""

    Public rsv_Afip_Homolog As Byte = 0
    Public rsv_Afip_Tickets As String = ""
    Public rsv_Afip_xml As String = ""
    Public rsv_Afip_EnviosXml As String = ""
    Public rsv_Afip_RespuestasXml As String = ""

    Public rsv_CpteAsoc_TipoRep As Byte = 0

    Public rsv_CpteAsoc_Cuit1 As String = ""
    Public rsv_CpteAsoc_Tipo1 As String = ""
    Public rsv_CpteAsoc_Letra1 As String = ""
    Public rsv_CpteAsoc_Letra2 As String = ""
    Public rsv_CpteAsoc_Letra3 As String = ""

    Public rsv_CpteAsoc_Cuit2 As String = ""
    Public rsv_CpteAsoc_Tipo2 As String = ""
    Public rsv_CpteAsoc_Pto1 As Integer = 0
    Public rsv_CpteAsoc_Pto2 As Integer = 0
    Public rsv_CpteAsoc_Pto3 As Integer = 0

    Public rsv_CpteAsoc_Cuit3 As String = ""
    Public rsv_CpteAsoc_Tipo3 As String = ""
    Public rsv_CpteAsoc_Nro1 As Integer = 0
    Public rsv_CpteAsoc_Nro2 As Integer = 0
    Public rsv_CpteAsoc_Nro3 As Integer = 0

    Public rsv_Salida_Formulario As Byte = 0
    Public rsv_Salida_Impresion As Integer = 0

    Public rsv_Tmp_Var As String = ""
    Public Sub cargar_combobox_parametros(ByRef Lista As ComboBox, ByVal Parametro As Integer, Optional xPar1 As Byte = 0)
        Try
            Using conn As New SqlConnection("data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'UsuarioDb'; password = '12345678'")

                Dim strComando As String = ""

                If xPar1 = 0 Then
                    strComando = "Select Codigo,Detalle As Expr1 From Parametros WHERE Param=" & Parametro & " And Estado=0 Order by Detalle"
                End If
                If xPar1 = 1 Then
                    strComando = "Select *,(convert(varchar(5),Codigo)  + ' - ' + Detalle) as Expr1  From Parametros WHERE Param=" & Parametro & " And Estado=0 Order by Detalle"
                End If
                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If

                Dim adapter As SqlDataAdapter
                Dim data As DataSet

                adapter = New System.Data.SqlClient.SqlDataAdapter(strComando, conn)
                data = New DataSet
                adapter.Fill(data)

                Lista.DataSource = data.Tables(0)

                Lista.DisplayMember = "Expr1"
                Lista.ValueMember = "Codigo"

                Lista.SelectedIndex = 0

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Public Sub cargar_combobox_usuarios(ByRef Lista As ComboBox)
        Try
            Using conn As New SqlConnection("data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'UsuarioDb'; password = '12345678'")


                Dim strComando As String = "Select * From Express_Usuarios WHERE Activo=1 And Estado=0 Order by NombreUsuario"

                If conn.State = ConnectionState.Closed Then
                    conn.Open()
                End If


                Dim adapter As SqlDataAdapter
                Dim data As DataSet

                adapter = New System.Data.SqlClient.SqlDataAdapter(strComando, conn)
                data = New DataSet
                adapter.Fill(data)

                Lista.DataSource = data.Tables(0)
                Lista.DisplayMember = "NombreUsuario"
                Lista.ValueMember = "CodigoUsuario"

                Lista.SelectedIndex = 0

            End Using

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Public Function ejecucion_comando_sql(ByVal Sql As String) As Long
        Dim r As Long = 0
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            r = cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            ejecucion_comando_sql = r
        End Try

    End Function
    Public Function ejecucion_comando_sql_escalar(ByVal Sql As String) As Long
        Dim r As Long = 0
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            r = cmdActualizar.ExecuteScalar
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            ejecucion_comando_sql_escalar = r
        End Try

    End Function

    Public Sub EntradaSistema()
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = " "

            Dim fechaHoy As String
            Dim horaActual As String
            fechaHoy = Today.ToString
            fechaHoy = FormatDateTime(fechaHoy, DateFormat.ShortDate) '10/01/2009
            horaActual = TimeOfDay.ToString("hh:mm:ss")

            InsSql = "Insert into Express_Usuarios_log_accesos (usuario,nombre,fecha,accion,sistema,hora) values ("
            InsSql = InsSql & "" & m2_nro_usuario & ",'" & m2_Nombre_Usuario & "','" & fechaHoy & "','Ingreso al aplicativo',1,'" & horaActual & "' )"
            Dim cmdConectar As New OleDbCommand(InsSql, ConSql)
            cmdConectar.ExecuteNonQuery()
            cmdConectar.Dispose()
            ConSql.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try
    End Sub
    Public Function validacion_de_cuit(ByVal NumeroCuit As String) As Boolean
        Dim s As Integer
        Dim coeficiente As String
        Dim cuitIngresado As String
        Dim R As Long
        Dim i As Byte
        Dim valido As Boolean

        coeficiente = "5432765432"

        If NumeroCuit.Trim.Length = 13 Then
            cuitIngresado = Left(NumeroCuit.ToString.Trim, 2) & Mid(NumeroCuit.ToString.Trim, 4, 8) & Right(NumeroCuit.ToString.Trim, 1)
        Else
            cuitIngresado = NumeroCuit.ToString.Trim
        End If
        s = 0
        For i = 1 To 10
            s = s + Val(Mid(cuitIngresado, i, 1)) * Val(Mid(coeficiente, i, 1))
        Next
        R = s Mod 11
        If R > 1 Then
            R = 11 - R
        End If
        If R = Right(cuitIngresado, 1) Then
            valido = True
        Else
            valido = False
        End If
        validacion_de_cuit = valido
    End Function
    Public Function EncodeStrToBase64(ByVal valor As String) As String
        Dim myByte As Byte() = System.Text.Encoding.UTF8.GetBytes(valor)
        Dim myBase64 As String = Convert.ToBase64String(myByte)

        Return myBase64
    End Function
    Public Function parametro_Sistema(ByVal Param As Integer, ByVal Cod As Integer) As String
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        Dim Retorno_funcion As String
        Retorno_funcion = ""

        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Parametros Where Param=" & Param & " And Numero=" & Cod & " And Estado=0 ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Retorno_funcion = drTemp("Detalle").ToString()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            parametro_Sistema = Retorno_funcion
        End Try

    End Function
    Public Function parametro_Indicadores(ByVal Param As Integer) As Double
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        Dim Retorno_funcion As Double = 0

        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Indicadores Where Indice=" & Param & " ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Retorno_funcion = Math.Round(drTemp("Importe"), 2)
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            parametro_Indicadores = Retorno_funcion
        End Try

    End Function


    Public Function Nombre_Empresa_Pantalla() As String
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        Dim Retorno_funcion As String
        Retorno_funcion = ""

        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from  Express_Empresa Where Id=1 ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Retorno_funcion = drTemp("Titulo6").ToString()
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            Nombre_Empresa_Pantalla = Retorno_funcion
        End Try

    End Function
    Public Function Tipo_Vista_Impresion() As Integer
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        Dim Retorno_funcion As Integer = 0

        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Vista_Impresiones Where Id=1 ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Retorno_funcion = Val(drTemp("Valor").ToString())
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            Tipo_Vista_Impresion = Retorno_funcion
        End Try

    End Function
    Public Function validacion_mail(ByVal xMail As String) As Byte
        Dim r As Byte = 0
        Try
            Dim mail As New System.Net.Mail.MailAddress(xMail)
            r = 0
        Catch ex As Exception
            r = 1
        Finally
            validacion_mail = r
        End Try
    End Function
    Public Function Retorna_Valor_Lista_Precios(ByVal xLista As Integer) As Double
        Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
        Dim ConSql As New OleDbConnection(Conexion)
        Dim Retorno_funcion As Double = 0

        Try
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Listas Where Id=" & xLista & " ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Retorno_funcion = Val(drTemp("Valor").ToString())
                End If
            End If
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            Retorna_Valor_Lista_Precios = Retorno_funcion
        End Try

    End Function

    Public Sub parametro_Empresa(ByRef Titulo_1 As String, ByRef Titulo_2 As String,
                                 ByRef Titulo_3 As String, ByRef Titulo_4 As String,
                                 ByRef Titulo_5 As String, ByRef VistaImpresora As Byte)
        Dim Retorno_funcion As String
        Retorno_funcion = ""

        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Empresa Where ID=1", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Titulo_1 = drTemp("Titulo1").ToString()
                    Titulo_2 = drTemp("Titulo2").ToString()
                    Titulo_3 = drTemp("Titulo3").ToString()
                    Titulo_4 = drTemp("Titulo4").ToString()
                    Titulo_5 = drTemp("Titulo5").ToString()
                    VistaImpresora = Val(drTemp("Impresora").ToString())
                End If
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try

    End Sub
    Public Sub lectura_param_facturacion(ByVal xPunto As Integer,
                                          ByRef Param_1 As String,
                                          ByRef Param_2 As String,
                                          ByRef Param_3 As String,
                                          ByRef Param_4 As String,
                                          ByRef Param_5 As String,
                                          ByRef Param_6 As String,
                                          ByRef Param_7 As String)


        Try
            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Puntos_de_ventas WHERE (Punto = " & xPunto & ") AND (Estado=0) ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    Param_1 = drTemp("RazonComercial").ToString()
                    Param_2 = drTemp("RazonComercial").ToString()
                    Param_3 = drTemp("Domicilio").ToString()

                    Param_4 = drTemp("Cuit").ToString()
                    Param_5 = drTemp("IngresosBrutos").ToString()
                    Param_6 = drTemp("FechaInicioActiv").ToString()
                    If drTemp("IvaResponsable").ToString() = 1 Then
                        Param_7 = "IVA Responsable Inscripto"
                    End If
                    If drTemp("IvaResponsable").ToString() = 2 Then
                        Param_7 = "Consumidor Final"
                    End If
                    If drTemp("IvaResponsable").ToString() = 4 Then
                        Param_7 = "IVA Sujeto Exento"
                    End If
                    If drTemp("IvaResponsable").ToString() = 5 Then
                        Param_7 = "Responsable Monotributo"
                    End If
                End If
            End If
            drTemp.Close()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        End Try

    End Sub
    Public Sub saldo_cuenta_corriente(ByVal xCuenta As Double, ByVal xFecha1 As String, ByVal xFecha2 As String, ByVal xTipo As Byte,
                          ByRef xSaldoDeudor As Double, ByRef xSaldoAcredor As Double)

        Dim xImp_Debitos As Double = 0
        Dim xImp_Creditos As Double = 0

        Try

            Dim InsSql As String = ""

            If xTipo = 0 Then
                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=1) AND (Estado=0)"
                xImp_Debitos = calculos_sql(InsSql)

                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=2) AND (Estado=0)"
                xImp_Creditos = calculos_sql(InsSql)
            End If

            If xTipo = 1 Then
                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=1) AND (Estado=0) AND (Fecha >= '" & xFecha1 & "') AND (Fecha <= '" & xFecha2 & "') "
                xImp_Debitos = calculos_sql(InsSql)

                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=2) AND (Estado=0) AND (Fecha >= '" & xFecha1 & "') AND (Fecha <= '" & xFecha2 & "') "
                xImp_Creditos = calculos_sql(InsSql)
            End If

            If xTipo = 2 Then
                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=1) AND (Estado=0) AND (Fecha < '" & xFecha1 & "') "
                xImp_Debitos = calculos_sql(InsSql)

                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=2) AND (Estado=0) AND (Fecha < '" & xFecha1 & "') "
                xImp_Creditos = calculos_sql(InsSql)
            End If

            If xTipo = 3 Then
                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=1) AND (Estado=0) AND (Fecha <= '" & xFecha1 & "') "
                xImp_Debitos = calculos_sql(InsSql)

                InsSql = "Select Sum (importe) as Expr from Express_CuentaCorriente_Clientes Where (Cliente =  " & xCuenta & ") AND (Debcre=2) AND (Estado=0) AND (Fecha <= '" & xFecha1 & "') "
                xImp_Creditos = calculos_sql(InsSql)
            End If


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            xSaldoDeudor = xImp_Debitos
            xSaldoAcredor = xImp_Creditos
        End Try

    End Sub
    Public Function calculos_sql(ByVal Sql As String) As Double
        Dim xImporte As Double = 0
        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If


            Dim cmdBuscar As New OleDbCommand(Sql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader
            If drBuscar.Read = True Then
                xImporte = Val(drBuscar("Expr").ToString)
            End If
            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            calculos_sql = xImporte
        End Try

    End Function
    Public Function fechaMes(ByVal xMes As Byte) As String
        Dim xResult As String
        xResult = ""
        If xMes = 1 Then
            xResult = "ENERO"
        End If
        If xMes = 2 Then
            xResult = "FEBRERO"
        End If
        If xMes = 3 Then
            xResult = "MARZO"
        End If
        If xMes = 4 Then
            xResult = "ABRIL"
        End If
        If xMes = 5 Then
            xResult = "MAYO"
        End If
        If xMes = 6 Then
            xResult = "JUNIO"
        End If
        If xMes = 7 Then
            xResult = "JULIO"
        End If
        If xMes = 8 Then
            xResult = "AGOSTO"
        End If
        If xMes = 9 Then
            xResult = "SEPTIEMBRE"
        End If
        If xMes = 10 Then
            xResult = "OCTUBRE"
        End If
        If xMes = 11 Then
            xResult = "NOVIEMBRE"
        End If
        If xMes = 12 Then
            xResult = "DICIEMBRE"
        End If
        fechaMes = xResult
    End Function
    Public Function ultimos_x_registros_cuentaCorriente(ByVal xCliente As Double, ByVal xCanReg As Integer) As String
        Dim r As String = ""
        Try
            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim InsSql As String = "Select TOP " & xCanReg.ToString.Trim & " * from Express_CuentaCorriente_Clientes Where Cliente=" & xCliente & " And Estado=0 order by Fecha desc "

            Dim cmdBuscar As New OleDbCommand(InsSql, ConSql)
            Dim drBuscar As OleDbDataReader = cmdBuscar.ExecuteReader


            If drBuscar.HasRows Then 'Tiene filas
                Do While drBuscar.Read
                    r = FormatDateTime(drBuscar("Fecha").ToString, DateFormat.ShortDate)
                Loop
            End If

            drBuscar.Close()

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            ultimos_x_registros_cuentaCorriente = r
        End Try

    End Function
    Public Function imageTobyte(ByVal pImagen As Image) As Byte()
        Dim mImage() As Byte
        Try
            If Not IsNothing(pImagen) Then
                Dim ms As New System.IO.MemoryStream
                pImagen.Save(ms, pImagen.RawFormat)
                mImage = ms.GetBuffer
                ms.Close()
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            imageTobyte = mImage
        End Try
    End Function

    Public Function SoloNumeros(ByVal Keyascii As Short) As Short
        If InStr("1234567890-.", Chr(Keyascii)) = 0 Then
            SoloNumeros = 0
        Else
            SoloNumeros = Keyascii
        End If
        Select Case Keyascii
            Case 8
                SoloNumeros = Keyascii
            Case 13
                SoloNumeros = Keyascii
        End Select
    End Function


    Public Function numeradorAutomatico(ByVal Sistema As Integer, ByVal TipoNumerador As Byte, ByVal Lectura As Byte) As Double

        'TipoNumerador
        ' 1 - Proformas
        ' 2 - Recibo Proveedores
        ' 3 - Recibo Clientes
        ' 4 - Presupuestos
        ' 5 - Comprobantes Manuales
        ' 6 - Remitos a Clientes
        ' 7 - Tickets


        Dim Numerador As Double
        Dim Result_bloqueo As Boolean
        Dim insSql As String

        Numerador = 0

        Result_bloqueo = bloqueoAutomatico(1, Sistema)

        If Result_bloqueo = False Then
            numeradorAutomatico = Numerador
            Exit Function
        End If

        Try
            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdTemp As New OleDbCommand("Select * from Express_Numeradores where Sistema = " & Sistema & " ", ConSql)
            Dim drTemp As OleDbDataReader = cmdTemp.ExecuteReader
            If drTemp.HasRows Then 'Tiene filas
                If drTemp.Read = True Then
                    If TipoNumerador = 1 Then
                        Numerador = drTemp("Numero1").ToString()
                    End If
                    If TipoNumerador = 2 Then
                        Numerador = drTemp("Numero2").ToString()
                    End If
                    If TipoNumerador = 3 Then
                        Numerador = drTemp("Numero3").ToString()
                    End If
                    If TipoNumerador = 4 Then
                        Numerador = drTemp("Numero4").ToString()
                    End If
                    If TipoNumerador = 5 Then
                        Numerador = drTemp("Numero5").ToString()
                    End If
                    If TipoNumerador = 6 Then
                        Numerador = drTemp("Numero6").ToString()
                    End If
                    If TipoNumerador = 7 Then
                        Numerador = drTemp("Numero7").ToString()
                    End If
                End If
            End If
            drTemp.Close()

            If Lectura = 2 Then
                insSql = ""
                If TipoNumerador = 1 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero1 = Numero1 + 1 where Sistema = " & Sistema & "  "
                End If
                If TipoNumerador = 2 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero2 = Numero2 + 1 where Sistema = " & Sistema & "  "
                End If
                If TipoNumerador = 3 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero3 = Numero3 + 1 where Sistema = " & Sistema & "  "
                End If
                If TipoNumerador = 4 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero4 = Numero4 + 1 where Sistema = " & Sistema & "  "
                End If
                If TipoNumerador = 5 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero5 = Numero5 + 1 where Sistema = " & Sistema & "  "
                End If
                If TipoNumerador = 6 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero6 = Numero6 + 1 where Sistema = " & Sistema & "  "
                End If
                If TipoNumerador = 7 Then
                    insSql = ""
                    insSql = "Update Express_Numeradores Set Numero7 = Numero7 + 1 where Sistema = " & Sistema & "  "
                End If

                If ConSql.State = ConnectionState.Open Then
                    ConSql.Close()
                End If
                ConSql.Open()
                Dim cmdActualizar As New OleDbCommand(insSql, ConSql)
                If (cmdActualizar.ExecuteNonQuery() < 1) Then
                    MessageBox.Show("      No se actualizaron los numeradores     ", rsv_NombreModulo, MessageBoxButtons.OK)
                End If
                cmdActualizar.Dispose()
            End If

            Result_bloqueo = bloqueoAutomatico(2, Sistema)

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
        Finally
            numeradorAutomatico = Numerador + 1
        End Try

    End Function

    Private Function bloqueoAutomatico(ByVal Tipo As Byte, ByVal Sistema As Integer) As Boolean
        Dim Con_Exito As Boolean = True
        Try
            Dim insSql As String

            Dim au1 As Byte
            Dim au2 As Byte

            If Tipo = 1 Then
                au1 = 1
                au2 = 0
            End If
            If Tipo = 2 Then
                au1 = 0
                au2 = 1
            End If

            insSql = ""
            insSql = "Update Express_Numeradores Set Bloqueado = " & au1 & " where Bloqueado = " & au2 & " and Sistema = " & Sistema & "  "

            Dim Conexion As String = "Provider=SQLOLEDB.1;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(insSql, ConSql)
            If (cmdActualizar.ExecuteNonQuery() < 1) Then
                If Tipo = 1 Then
                    MessageBox.Show("      Imposible Obtener bloqueo     ", rsv_NombreModulo, MessageBoxButtons.OK)
                Else
                    MessageBox.Show("      Imposible Obtener Desbloqueo     ", rsv_NombreModulo, MessageBoxButtons.OK)
                End If
                Con_Exito = False
            End If
            cmdActualizar.Dispose()
        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK)
            Con_Exito = False
        Finally
            bloqueoAutomatico = Con_Exito
        End Try

    End Function

    Public Function Letras(ByVal numero As String) As String
        '********Declara variables de tipo cadena************
        Dim palabras As String
        Dim entero As String
        Dim dec As String
        Dim flag As String

        entero = ""
        dec = ""
        flag = ""
        palabras = ""

        '********Declara variables de tipo entero***********
        Dim num, x, y As Integer

        flag = "N"

        '**********Número Negativo***********
        If Mid(numero, 1, 1) = "-" Then
            numero = Mid(numero, 2, numero.ToString.Length - 1).ToString
            palabras = "menos "
        End If

        '**********Si tiene ceros a la izquierda*************
        For x = 1 To numero.ToString.Length
            If Mid(numero, 1, 1) = "0" Then
                numero = Trim(Mid(numero, 2, numero.ToString.Length).ToString)
                If Trim(numero.ToString.Length) = 0 Then palabras = ""
            Else
                Exit For
            End If
        Next

        '*********Dividir parte entera y decimal************
        For y = 1 To Len(numero)
            If Mid(numero, y, 1) = "." Then
                flag = "S"
            Else
                If flag = "N" Then
                    entero = entero + Mid(numero, y, 1)
                Else
                    dec = dec + Mid(numero, y, 1)
                End If
            End If
        Next y

        If Len(dec) = 1 Then dec = dec & "0"

        '**********proceso de conversión***********
        flag = "N"

        If Val(numero) <= 999999999 Then
            For y = Len(entero) To 1 Step -1
                num = Len(entero) - (y - 1)
                Select Case y
                    Case 3, 6, 9
                        '**********Asigna las palabras para las centenas***********
                        Select Case Mid(entero, num, 1)
                            Case "1"
                                If Mid(entero, num + 1, 1) = "0" And Mid(entero, num + 2, 1) = "0" Then
                                    palabras = palabras & "cien "
                                Else
                                    palabras = palabras & "ciento "
                                End If
                            Case "2"
                                palabras = palabras & "doscientos "
                            Case "3"
                                palabras = palabras & "trescientos "
                            Case "4"
                                palabras = palabras & "cuatrocientos "
                            Case "5"
                                palabras = palabras & "quinientos "
                            Case "6"
                                palabras = palabras & "seiscientos "
                            Case "7"
                                palabras = palabras & "setecientos "
                            Case "8"
                                palabras = palabras & "ochocientos "
                            Case "9"
                                palabras = palabras & "novecientos "
                        End Select
                    Case 2, 5, 8
                        '*********Asigna las palabras para las decenas************
                        Select Case Mid(entero, num, 1)
                            Case "1"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    flag = "S"
                                    palabras = palabras & "diez "
                                End If
                                If Mid(entero, num + 1, 1) = "1" Then
                                    flag = "S"
                                    palabras = palabras & "once "
                                End If
                                If Mid(entero, num + 1, 1) = "2" Then
                                    flag = "S"
                                    palabras = palabras & "doce "
                                End If
                                If Mid(entero, num + 1, 1) = "3" Then
                                    flag = "S"
                                    palabras = palabras & "trece "
                                End If
                                If Mid(entero, num + 1, 1) = "4" Then
                                    flag = "S"
                                    palabras = palabras & "catorce "
                                End If
                                If Mid(entero, num + 1, 1) = "5" Then
                                    flag = "S"
                                    palabras = palabras & "quince "
                                End If
                                If Mid(entero, num + 1, 1) > "5" Then
                                    flag = "N"
                                    palabras = palabras & "dieci"
                                End If
                            Case "2"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "veinte "
                                    flag = "S"
                                Else
                                    palabras = palabras & "veinti"
                                    flag = "N"
                                End If
                            Case "3"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "treinta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "treinta y "
                                    flag = "N"
                                End If
                            Case "4"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "cuarenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "cuarenta y "
                                    flag = "N"
                                End If
                            Case "5"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "cincuenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "cincuenta y "
                                    flag = "N"
                                End If
                            Case "6"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "sesenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "sesenta y "
                                    flag = "N"
                                End If
                            Case "7"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "setenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "setenta y "
                                    flag = "N"
                                End If
                            Case "8"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "ochenta "
                                    flag = "S"
                                Else
                                    palabras = palabras & "ochenta y "
                                    flag = "N"
                                End If
                            Case "9"
                                If Mid(entero, num + 1, 1) = "0" Then
                                    palabras = palabras & "noventa "
                                    flag = "S"
                                Else
                                    palabras = palabras & "noventa y "
                                    flag = "N"
                                End If
                        End Select
                    Case 1, 4, 7
                        '*********Asigna las palabras para las unidades*********
                        Select Case Mid(entero, num, 1)
                            Case "1"
                                If flag = "N" Then
                                    If y = 1 Then
                                        palabras = palabras & "uno "
                                    Else
                                        palabras = palabras & "un "
                                    End If
                                End If
                            Case "2"
                                If flag = "N" Then palabras = palabras & "dos "
                            Case "3"
                                If flag = "N" Then palabras = palabras & "tres "
                            Case "4"
                                If flag = "N" Then palabras = palabras & "cuatro "
                            Case "5"
                                If flag = "N" Then palabras = palabras & "cinco "
                            Case "6"
                                If flag = "N" Then palabras = palabras & "seis "
                            Case "7"
                                If flag = "N" Then palabras = palabras & "siete "
                            Case "8"
                                If flag = "N" Then palabras = palabras & "ocho "
                            Case "9"
                                If flag = "N" Then palabras = palabras & "nueve "
                        End Select
                End Select

                '***********Asigna la palabra mil***************
                If y = 4 Then
                    If Mid(entero, 6, 1) <> "0" Or Mid(entero, 5, 1) <> "0" Or Mid(entero, 4, 1) <> "0" Or _
                    (Mid(entero, 6, 1) = "0" And Mid(entero, 5, 1) = "0" And Mid(entero, 4, 1) = "0" And _
                    Len(entero) <= 6) Then palabras = palabras & "mil "
                End If

                '**********Asigna la palabra millón*************
                If y = 7 Then
                    If Len(entero) = 7 And Mid(entero, 1, 1) = "1" Then
                        palabras = palabras & "millón "
                    Else
                        palabras = palabras & "millones "
                    End If
                End If
            Next y

            '**********Une la parte entera y la parte decimal*************
            If dec <> "" Then
                Letras = palabras & "con " & dec
            Else
                Letras = palabras
            End If
        Else
            Letras = ""
        End If
    End Function
    Public Function Grabacion_numero_Tickets(ByVal x As Byte) As Long
        Dim r As Long = 0
        Try
            Dim Sql As String = ""
            Dim v_1 As String = FormatDateTime(Today.ToString, DateFormat.ShortDate) '10/01/2009

            If x = 1 Then
                Sql = "Insert Into Express_Numerador_Tickets (Fecha) Values ('" & v_1 & "')"
                Sql = Sql & "SELECT SCOPE_IDENTITY()"
            End If
            If x = 2 Then
                Sql = "Insert Into Express_Numerador_Presupuestos (Fecha) Values ('" & v_1 & "')"
                Sql = Sql & "SELECT SCOPE_IDENTITY()"
            End If

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"

            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            r = cmdActualizar.ExecuteScalar
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Finally
            Grabacion_numero_Tickets = r
        End Try

    End Function
    Public Function Formatea_Numero_Comprobante(ByVal x1 As Integer, ByVal x2 As Double) As String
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
    Public Function fecha_hora_lineal() As String
        Dim f As DateTime = Now
        Dim ff As String = f
        ff = ff.Replace("/", "")
        ff = ff.Replace(" ", "")
        ff = ff.Replace(":", "")

        fecha_hora_lineal = ff

    End Function
    Public Function generarDivitov(ByVal xString As String) As Byte

        Dim Dv As Byte = 0

        Dim Su As Integer = 0

        Dim Nl As String = ""

        Dim i As Byte = 0
        Dim c1 As Integer = 0
        Dim c3 As Integer = 0
        Dim c5 As Integer = 0
        Dim c7 As Integer = 0
        Dim c9 As Integer = 0


        c1 = Val(xString.Substring(0, 1))

        For i = 1 To 38 Step 4
            c3 = c3 + (Val(xString.Substring(i, 1)) * 3)
        Next

        For i = 2 To 38 Step 4
            c5 = c5 + (Val(xString.Substring(i, 1)) * 5)
        Next

        For i = 3 To 38 Step 4
            c7 = c7 + (Val(xString.Substring(i, 1)) * 7)
        Next

        For i = 4 To 38 Step 4
            c9 = c9 + (Val(xString.Substring(i, 1)) * 9)
        Next

        Su = c1 + c3 + c5 + c7 + c9
        Su = Int(Su / 2)




        Dv = (Su Mod 10)
        generarDivitov = Dv


    End Function
    Public Function cadenaCode128(ByVal chaine As String) As String
        'V 2.0.0
        'Parametres : une chaine
        'Parameters : a string
        'Retour : * une chaine qui, affichee avec la police CODE128.TTF, donne le code barre
        '         * une chaine vide si parametre fourni incorrect
        'Return : * a string which give the bar code when it is dispayed with CODE128.TTF font
        '         * an empty string if the supplied parameter is no good
        Dim i As Integer = 0
        Dim checksum As Long = 0
        Dim mini As Integer = 0
        Dim dummy As Integer = 0
        Dim tableB As Boolean = False

        Dim Code128 As String = ""
        If chaine.Length > 0 Then
            'Verifier si caracteres valides
            'Check for valid characters
            For i = 1 To chaine.Length
                Select Case Asc(Mid$(chaine, i, 1))
                    Case 32 To 126, 203
                    Case Else
                        i = 0
                        Exit For
                End Select
            Next
            'Calculer la chaine de code en optimisant l'usage des tables B et C
            'Calculation of the code string with optimized use of tables B and C
            Code128 = ""
            tableB = True
            If i > 0 Then
                i = 1 'i devient l'index sur la chaine / i become the string index
                Do While i <= chaine.Length
                    If tableB Then
                        'Voir si interessant de passer en table C / See if interesting to switch to table C
                        'Oui pour 4 chiffres au debut ou a la fin, sinon pour 6 chiffres / yes for 4 digits at start or end, else if 6 digits
                        mini = IIf(i = 1 Or i + 3 = chaine.Length, 4, 6)

                        'si les mini caracteres a partir de i sont numeriques, alors mini=0
                        'if the mini characters from i are numeric, then mini=0
                        mini = mini - 1
                        If i + mini <= chaine.Length Then
                            Do While mini >= 0
                                If Asc(Mid$(chaine, i + mini, 1)) < 48 Or Asc(Mid$(chaine, i + mini, 1)) > 57 Then Exit Do
                                mini = mini - 1
                            Loop
                        End If


                        If mini < 0 Then 'Choix table C / Choice of table C
                            If i = 1 Then 'Debuter sur table C / Starting with table C
                                Code128 = Chr(210)
                            Else 'Commuter sur table C / Switch to table C
                                Code128 = Code128 & Chr(204)
                            End If
                            tableB = False
                        Else
                            If i = 1 Then Code128 = Chr(209) 'Debuter sur table B / Starting with table B
                        End If
                    End If
                    If Not tableB Then
                        'On est sur la table C, essayer de traiter 2 chiffres / We are on table C, try to process 2 digits
                        mini = 2

                        'si les mini caracteres a partir de i sont numeriques, alors mini=0
                        'if the mini characters from i are numeric, then mini=0
                        mini = mini - 1
                        If i + mini <= Len(chaine) Then
                            Do While mini >= 0
                                If Asc(Mid$(chaine, i + mini, 1)) < 48 Or Asc(Mid$(chaine, i + mini, 1)) > 57 Then Exit Do
                                mini = mini - 1
                            Loop
                        End If

                        If mini < 0 Then 'OK pour 2 chiffres, les traiter / OK for 2 digits, process it
                            dummy = Val(Mid$(chaine, i, 2))
                            dummy = IIf(dummy < 95, dummy + 32, dummy + 105)
                            Code128 = Code128 & Chr(dummy)
                            i = i + 2
                        Else 'On n'a pas 2 chiffres, repasser en table B / We haven't 2 digits, switch to table B
                            Code128 = Code128 & Chr(205)
                            tableB = True
                        End If
                    End If
                    If tableB Then
                        'Traiter 1 caractere en table B / Process 1 digit with table B
                        Code128 = Code128 & Mid$(chaine, i, 1)
                        i = i + 1
                    End If
                Loop
                'Calcul de la cle de controle / Calculation of the checksum
                For i = 1 To Len(Code128)
                    dummy = Asc(Mid$(Code128, i, 1))
                    dummy = IIf(dummy < 127, dummy - 32, dummy - 105)
                    If i = 1 Then checksum = dummy
                    checksum = (checksum + (i - 1) * dummy) Mod 103
                Next
                'Calcul du code ASCII de la cle / Calculation of the checksum ASCII code
                checksum = IIf(checksum < 95, checksum + 32, checksum + 105)
                'Ajout de la cle et du STOP / Add the checksum and the STOP
                Code128 = Code128 & Chr(checksum) & Chr(211)
            End If
        End If
        cadenaCode128 = Code128
        Exit Function
    End Function

    Public Sub buscarCombo(ByRef Lista As ComboBox,
                           ByVal IdentificadorText As String)

        For Each vdp As ValueDescriptionPair In Lista.Items
            If vdp.Value = IdentificadorText Then
                Lista.SelectedItem = vdp
                Exit For
            End If
        Next
    End Sub
    Public Sub Eliminar_Remito(ByVal T As Byte, ByVal x As Long)
        Try
            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = m2_nro_usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")

            Dim c1 As Byte = 0
            Dim c2 As Byte = 0
            Dim c3 As Byte = 0

            Dim InsSql As String = ""
            If T = 1 Then
                InsSql = "Update Express_RemitoEntrada SET Estado=9,FechaBaja='" & j2 & "',UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "' WHERE Remito= " & x & " And Estado=0"
            End If
            If T = 2 Then
                InsSql = "Update Express_RemitoSalida SET Estado=9,FechaBaja='" & j2 & "',UsuarioBaja=" & j1 & ",HoraBaja='" & j3 & "' WHERE Remito= " & x & " And Estado=0"
            End If

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Public Sub Cerrar_Remito_Entrada(ByVal T As Byte, ByVal xRemito As Long)
        Try
            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim j1 As Integer
            Dim j2 As String
            Dim j3 As String

            j1 = m2_nro_usuario

            Dim fechaHoy As String
            fechaHoy = Today.ToString
            j2 = FormatDateTime(fechaHoy, DateFormat.ShortDate)
            j3 = TimeOfDay.ToString("hh:mm:ss")

            Dim c1 As Byte = 0
            Dim c2 As Byte = 0
            Dim c3 As Byte = 0

            Dim InsSql As String = ""
            If T = 1 Then
                InsSql = "Update Express_RemitoEntrada SET Cerrado=1,FechaCierre='" & j2 & "',UsuarioCierre=" & j1 & ",HoraCierre='" & j3 & "' WHERE Remito= " & xRemito & " And Estado=0"
            End If
            If T = 2 Then
                InsSql = "Update Express_RemitoSalida SET Cerrado=1,FechaCierre='" & j2 & "',UsuarioCierre=" & j1 & ",HoraCierre='" & j3 & "' WHERE Remito= " & xRemito & " And Estado=0"
            End If

            Dim cmdActualizar As New OleDbCommand(InsSql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()

            If T = 1 Then
                Incrementar_Cantidades(xRemito)
            End If
            If T = 2 Then
                Decrementar_Cantidades(xRemito)
            End If

        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Private Sub Incrementar_Cantidades(ByVal xRemito As Long)
        Try
            Dim Sql As String = "UPDATE P
                                    SET P.Cantidad = P.Cantidad + E.Cantidad
                                 FROM Express_Productos P
                                    INNER JOIN (
                                    SELECT Codigo, Cantidad FROM Express_RemitoEntrada WHERE Estado = 0 AND Cerrado = 1 AND Remito = " & xRemito & ") AS E ON P.CodBarr = E.Codigo;"

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Private Sub Decrementar_Cantidades(ByVal xRemito As Long)
        Try
            Dim Sql As String = "UPDATE P
                                    SET P.Cantidad = P.Cantidad - E.Cantidad
                                 FROM Express_Productos P
                                    INNER JOIN (
                                    SELECT Codigo, Cantidad FROM Express_RemitoSalida WHERE Estado = 0 AND Cerrado = 1 AND Remito = " & xRemito & ") AS E ON P.CodBarr = E.Codigo;"

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)

            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            cmdActualizar.ExecuteNonQuery()
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub
    Public Sub IncrementarDecrementarStock(ByVal TipComp As Byte, ByVal Codigo As String, ByVal Cantidad As Double)

        Dim CodigoNumerico As Long = Val(Codigo)

        Try

            Dim Sql As String = ""

            If TipComp = 3 Then
                Sql = "Update Express_Productos SET Cantidad = Cantidad + " & Cantidad & " WHERE ID = " & CodigoNumerico & " "
            Else
                Sql = "Update Express_Productos SET Cantidad = Cantidad - " & Cantidad & " WHERE ID = " & CodigoNumerico & " "
            End If

            Dim Conexion As String = "Provider=SQLOLEDB;data source = '" & rsv_Servidor & "'; initial catalog = '" & rsv_Database & "'; user id = 'usuariodb'; password = '12345678'"
            Dim ConSql As New OleDbConnection(Conexion)
            If ConSql.State = ConnectionState.Closed Then
                ConSql.Open()
            End If

            Dim cmdActualizar As New OleDbCommand(Sql, ConSql)
            If (cmdActualizar.ExecuteNonQuery() < 1) Then
                MessageBox.Show("      No se actualizó Stock    ", rsv_NombreModulo, MessageBoxButtons.OK)
            End If
            cmdActualizar.Dispose()


        Catch ex As Exception
            MessageBox.Show(ex.Message.ToString, rsv_NombreModulo, MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try

    End Sub
    Public Function encriptarDesencriptar(ByVal Word As String, ByVal Key As String,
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
    '
    ' Procedimientos Sistema
    '
    'Public Function isOnline() As Boolean
    '    Dim r As Boolean = False
    '    Dim Url As New System.Uri("http://www.google.com.ar")
    '    Dim oWebReq As System.Net.WebRequest
    '    oWebReq = System.Net.WebRequest.Create(Url)
    '    Dim oResp As System.Net.WebResponse
    '    Try
    '        oResp = oWebReq.GetResponse
    '        oResp.Close()
    '        oWebReq = Nothing
    '        r = True
    '    Catch ex As Exception
    '        r = False
    '        oWebReq = Nothing
    '    Finally
    '        isOnline = r

    '    End Try
    'End Function

    Public Function IsOnline() As Boolean
        Try
            Dim ping As New Ping()
            Dim reply As PingReply = ping.Send("8.8.8.8", 1000) ' Google DNS con timeout 1s

            Return reply.Status = IPStatus.Success
        Catch
            Return False
        End Try
    End Function

    Public Function Retorna_Numero_Formateado(ByVal xValor As String) As String
        Dim x As String = "0.00"
        If xValor.Trim <> "" Then
            x = FormatNumber(CDbl(xValor), 2)
        End If
        Retorna_Numero_Formateado = x
    End Function
    Public Class ValueDescriptionPair
        Private m_Value As Object
        Private m_Description As String

        Public ReadOnly Property Value() As Object
            Get
                Return m_Value
            End Get
        End Property

        Public ReadOnly Property Description() As String
            Get
                Return m_Description
            End Get
        End Property

        Public Sub New(ByVal NewValue As Object, ByVal NewDescription As String)
            m_Value = NewValue
            m_Description = NewDescription
        End Sub

        Public Overrides Function ToString() As String
            Return m_Description
        End Function

    End Class



End Module
