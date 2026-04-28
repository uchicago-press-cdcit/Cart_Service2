Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols
Imports System.Data
Imports System.Net
Imports System.IO


' To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line.
' <System.Web.Script.Services.ScriptService()> _
<WebService(Namespace:="https://cdcshoppingcart.uchicago.edu/")>
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)>
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Public Class Cart
    Inherits System.Web.Services.WebService

    Public credentials As authHeader
    Dim strSQL As String
    Dim commF As New CommonFunctions
    Dim strCallStatus As String
    Dim wsCISPUB As New Cart_Service2.wsCPS.Service
    Dim PressID As Integer
    Dim DistID As Integer
    Dim Div As Integer
    Dim cpUser As String = ConfigurationManager.AppSettings("cpUser").ToString
    Dim cpPSWD As String = ConfigurationManager.AppSettings("cpPSWD").ToString
    Dim lAuthPPID As Long

    '    <WebMethod(), SoapHeader("credentials", Direction:=SoapHeaderDirection.In)>
    '    Public Function processCCOrders(ByRef errorMessage As String) As String
    '        If getAuthorized(credentials.userName, credentials.password) Then
    '            If credentials.userName = "rightsUser" And pressID = 1 Then
    '                strCallStatus = ""
    '                Dim BOIS() As Cart_Service2.wsCPS.BackOrderCCInfo
    '                Try
    '                    BOIS = wsCISPUB.GetPayPalOrders(cpUser, cpPSWD, strCallStatus)
    '                Catch ex As Exception
    '                    errorMessage = ex.Message
    '                    Return "Error retrieving record from CISPUB"
    '                End Try

    '                If strCallStatus = "" Then
    '                    strSQL = "DELETE FROM CDC_BackOrders_RefInfo"       'delete previous backorder reference information
    '                    commF.dbExecuteNonQuery(strSQL)

    '                    Dim PROCESSED, APPROVED, REJECTED, NoneProcessed As Integer
    '                    PROCESSED = 0
    '                    APPROVED = 0
    '                    REJECTED = 0
    '                    NoneProcessed = 0
    '                    Dim iUpdated As Integer = 0
    '                    Dim iCCTries As Integer
    '                    Try
    '                        Dim boi As Cart_Service2.wsCPS.BackOrderCCInfo
    '                        Dim cci As clsCardCharge.CCInData
    '                        Dim order_number As String
    '                        Dim trans_amount As Decimal
    '                        Dim ccr As clsCardCharge.CCReturnResults
    '                        Dim strPPID As String
    '                        Dim strCCErr As String

    '                        For Each boi In BOIS
    '                            iCCTries = 0
    '                            order_number = boi.OrderNumber
    '                            Dim iProcessed As Integer = 0
    '                            Dim iNum As Integer = 0

    '                            strSQL = "SELECT COUNT(*) FROM CDC_Backorders_Log WHERE Processed = 1 AND OrderNumber = '" & order_number & "'"
    '                            Try
    '                                iProcessed = commF.dbExecuteScalar(strSQL)
    '                            Catch ex As Exception
    '                                iProcessed = 0
    '                            End Try

    '                            If iProcessed = 1 Then
    '                                GoTo moveOn
    '                            End If

    '                            strSQL = "SELECT COUNT(*) FROM CDC_Backorders_Log WHERE ResultCode IS NOT NULL AND OrderNumber = '" & order_number & "'"
    '                            Try
    '                                iProcessed = commF.dbExecuteScalar(strSQL)
    '                            Catch ex As Exception
    '                                iProcessed = 0
    '                            End Try

    '                            If iProcessed = 1 Then
    '                                GoTo moveOn
    '                            End If

    '                            strSQL = "SELECT COUNT(*) FROM CDC_Backorders_Log WHERE OrderNumber = '" & order_number & "'"
    '                            Try
    '                                iNum = commF.dbExecuteScalar(strSQL)
    '                            Catch ex As Exception
    '                                iNum = 0
    '                            End Try

    '                            If iNum = 1 Then
    '                                strSQL = "UPDATE CDC_Backorders_Log SET OrderNumber = OrderNumber + 'HS' WHERE OrderNumber = '" & order_number & "'"
    '                                Try
    '                                    commF.dbExecuteNonQuery(strSQL)
    '                                Catch ex As Exception
    '                                    errorMessage &= "//Update None Processed DB Error:" & order_number & " -- " & ex.Message
    '                                End Try
    '                            End If

    'addNewRecord:               strSQL = "INSERT INTO CDC_Backorders_Log (OrderNumber, ReferenceID) VALUES ('" & order_number & "', '" & boi.ReferenceNumber & "')"
    '                            Try
    '                            commF.dbExecuteNonQuery(strSQL)
    '                            Catch ex As Exception
    '                                errorMessage &= "//Insert DB Error:" & order_number & " -- " & ex.Message
    '                            End Try

    '                            If boi.DelayedCapture = True Then
    '                                NoneProcessed += 1
    '                                GoTo moveOn
    '                            Else
    '                                If IsNumeric(boi.CardReference) Then
    '                                    NoneProcessed += 1
    '                                    GoTo moveOn
    '                                Else
    '                                    If boi.CardReference.IndexOf("|") = -1 Then
    '                                        NoneProcessed += 1
    '                                        GoTo moveOn
    '                                    Else
    '                                        If CDec(boi.Amount) = 0 Then
    '                                            NoneProcessed += 1
    '                                            GoTo moveOn
    '                                        End If

    '                                        strPPID = Mid(boi.CardReference, boi.CardReference.IndexOf("|") + 2)
    '                                        strSQL = "INSERT INTO CDC_BackOrders_RefInfo(OrderNumber, CardReference, BFirstname, BLastname, BAddress, BCity, BState, BZip, BCountryNo, SFirstname, SLastname, SAddress, SCity, SState, SZip, sCountryNo, ChargeAmount) " &
    '                                        "VALUES('" & order_number & "', '" & strPPID & "', '" & boi.BFirstname & "', '" & boi.BLastname & "', '" & boi.BAddress & "', '" & boi.BCity & "', '" & boi.BState & "', '" & boi.BZip & "', '" & boi.BCountryNo & "', '" & boi.SFirstname & "', '" & boi.SLastname & "', '" & boi.SAddress & "', '" & boi.SCity & "', '" & boi.SState & "', '" & boi.SZip & "', '" & boi.sCountryNo & "', " & CDec(boi.Amount) & ")"

    '                                        commF.dbExecuteNonQuery(strSQL)
    '                                    End If
    '                                End If
    '                            End If
    'moveOn:                 Next
    '                        BOIS = Nothing

    '                        strSQL = "SELECT OrderNumber, CardReference, BFirstname, BLastname, BAddress, BCity, BState, BZip, BCountryNo, SFirstname, SLastname, SAddress, SCity, SState, SZip, sCountryNo, ChargeAmount FROM CDC_BackOrders_RefInfo ORDER BY OrderNumber"
    '                        Dim dsBOI As DataSet
    '                        dsBOI = commF.dbExecuteDatabase(strSQL)
    '                        If Not dsBOI Is Nothing Then
    '                            If dsBOI.Tables(0).Rows.Count > 0 Then
    '                                Dim nBOIS(dsBOI.Tables(0).Rows.Count - 1) As Cart_Service2.wsCPS.BackOrderCCInfo
    '                                Dim drBOI As DataRow
    '                                For Each drBOI In dsBOI.Tables(0).Rows
    '                                    cci = New clsCardCharge.CCInData
    '                                    order_number = drBOI.Item("OrderNumber")
    '                                    strPPID = drBOI.Item("CardReference")
    '                                    cci.CVV2 = ""
    '                                    cci.BillFirst = IIf(IsDBNull(drBOI.Item("BFirstname")), "", drBOI.Item("BFirstname"))
    '                                    cci.BillLast = IIf(IsDBNull(drBOI.Item("BLastname")), "", drBOI.Item("BLastname"))
    '                                    cci.BillStreet = IIf(IsDBNull(drBOI.Item("BAddress")), "", IIf(drBOI.Item("BAddress").ToString.Length > 60, Mid(drBOI.Item("BAddress").ToString, 1, 60), drBOI.Item("BAddress").ToString))
    '                                    cci.BillCity = IIf(IsDBNull(drBOI.Item("BCity")), "", drBOI.Item("BCity"))
    '                                    cci.BillState = IIf(IsDBNull(drBOI.Item("BState")), "", drBOI.Item("BState"))
    '                                    cci.BillZip = IIf(IsDBNull(drBOI.Item("BZip")), "", drBOI.Item("BZip"))
    '                                    cci.BillCountryNo = IIf(IsDBNull(drBOI.Item("BCountryNo")), "", drBOI.Item("BCountryNo"))
    '                                    cci.ShipFirst = IIf(IsDBNull(drBOI.Item("SFirstname")), "", drBOI.Item("SFirstname"))
    '                                    cci.ShipLast = IIf(IsDBNull(drBOI.Item("SLastname")), "", drBOI.Item("SLastname"))
    '                                    cci.ShipStreet = IIf(IsDBNull(drBOI.Item("SAddress")), "", IIf(drBOI.Item("SAddress").ToString.Length > 60, Mid(drBOI.Item("SAddress").ToString, 1, 60), drBOI.Item("SAddress").ToString))
    '                                    cci.ShipCity = IIf(IsDBNull(drBOI.Item("SCity")), "", drBOI.Item("SCity"))
    '                                    cci.ShipState = IIf(IsDBNull(drBOI.Item("SState")), "", drBOI.Item("SState"))
    '                                    cci.ShipZip = IIf(IsDBNull(drBOI.Item("SZip")), "", drBOI.Item("SZip"))
    '                                    cci.ShipCountryNo = IIf(IsDBNull(drBOI.Item("sCountryNo")), "", drBOI.Item("sCountryNo"))
    '                                    If IsDBNull(drBOI.Item("ChargeAmount")) Then
    '                                        NoneProcessed += 1
    '                                        GoTo moveOn2
    '                                    End If
    '                                    trans_amount = CDec(drBOI.Item("ChargeAmount"))
    '                                    strCCErr = ""
    'ProcessAnTrans:                     Try
    '                                        ccr = clsCardCharge.processANTransaction(strPPID, order_number, trans_amount, cci, strCCErr)
    '                                    Catch ex As Exception
    '                                        errorMessage &= "//Payment Process Error: " & order_number & " -- " & ex.Message
    '                                    End Try


    '                                    If strCCErr <> "" Then
    '                                        errorMessage &= "//Payment Process Error: " & order_number & " -- " & strCCErr
    '                                        iCCTries += 1
    '                                        If iCCTries >= 3 Then
    '                                            iCCTries = 0
    '                                            NoneProcessed += 1
    '                                            GoTo moveOn2     'move to next record after 3 tries
    '                                        Else
    '                                            'add 10 seconds delay and try the PayPal transaction again
    '                                            Dim tmEnd As Double = Microsoft.VisualBasic.DateAndTime.Timer + 10
    '                                            If tmEnd >= 86400 Then
    '                                                Do While Microsoft.VisualBasic.DateAndTime.Timer < 86400
    '                                                    If Microsoft.VisualBasic.DateAndTime.Timer < 1 Then
    '                                                        Exit Do
    '                                                    End If
    '                                                Loop
    '                                                tmEnd = 10
    '                                            End If
    '                                            Do While Microsoft.VisualBasic.DateAndTime.Timer < tmEnd

    '                                            Loop
    '                                            GoTo ProcessAnTrans
    '                                        End If
    '                                    Else
    '                                        PROCESSED += 1
    '                                        nBOIS(PROCESSED - 1) = New Cart_Service2.wsCPS.BackOrderCCInfo

    '                                        Dim desc_msg As String = ccr.ResponseMessage
    '                                        If ccr.AVSAddress = "N" Then
    '                                            desc_msg &= " * Address Verification Mismatch!"
    '                                        End If
    '                                        If ccr.DuplicateTrans = True Then
    '                                            desc_msg &= " * Duplicate Transaction"
    '                                        End If
    '                                        'boi.ResponseMessage = desc_msg
    '                                        nBOIS(PROCESSED - 1).OrderNumber = order_number
    '                                        nBOIS(PROCESSED - 1).ResponseMessage = desc_msg
    '                                        If ccr.ResultCode = 0 Then
    '                                            nBOIS(PROCESSED - 1).Approved = "Y"
    '                                            nBOIS(PROCESSED - 1).ReferenceNumber = ccr.ReferenceNumber
    '                                            nBOIS(PROCESSED - 1).AuthorizationNumber = ccr.AuthCode
    '                                            APPROVED += 1
    '                                        Else
    '                                            nBOIS(PROCESSED - 1).Approved = "N"
    '                                            nBOIS(PROCESSED - 1).ReferenceNumber = "NULL"
    '                                            nBOIS(PROCESSED - 1).AuthorizationNumber = "NULL"
    '                                            REJECTED += 1
    '                                        End If

    '                                        strSQL = "UPDATE CDC_Backorders_Log SET Processed = 1, ResultCode = '" & ccr.ResultCode & "', Approved = '" & nBOIS(PROCESSED - 1).Approved & "', ReferenceNumber = '" & nBOIS(PROCESSED - 1).ReferenceNumber & "', AuthorizationNumber = '" & nBOIS(PROCESSED - 1).AuthorizationNumber & "', ResponseMessage = '" & desc_msg & "' WHERE OrderNumber = '" & order_number & "'"
    '                                        Try
    '                                            commF.dbExecuteNonQuery(strSQL)
    '                                        Catch ex As Exception
    '                                            errorMessage &= "//Update DB Error: " & order_number & " -- " & ex.Message
    '                                            'Return "Failed update database record."
    '                                        End Try
    '                                    End If
    'moveOn2:                        Next

    '                                strCallStatus = ""
    '                                Try
    '                                    wsCISPUB.UpdatePayPalOrders(cpUser, cpPSWD, strCallStatus, nBOIS)
    '                                Catch ex As Exception
    '                                    errorMessage &= ex.Message
    '                                    errorMessage &= "///---/// There are total " & PROCESSED & " credit cards processed, " & APPROVED & " approved, " & REJECTED & " rejected. " & NoneProcessed & " orders are not processed. However, update CISPUB failed."
    '                                End Try

    '                                If strCallStatus = "" Then
    '                                    errorMessage = ""
    '                                    For iUpdated = 0 To nBOIS.Length - 1
    '                                        strSQL = "UPDATE CDC_Backorders_Log SET Updated = 1 WHERE Processed = 1 AND OrderNumber = '" & nBOIS(iUpdated).OrderNumber & "'"
    '                                        commF.dbExecuteNonQuery(strSQL)
    '                                    Next

    '                                    iUpdated = nBOIS.Length
    '                                Else
    '                                    errorMessage &= "///---/// There are total " & PROCESSED & " credit cards processed, " & APPROVED & " approved, " & REJECTED & " rejected. " & NoneProcessed & " orders are not processed. However, update CISPUB failed " & strCallStatus
    '                                End If
    '                            End If
    '                        End If
    '                    Catch ex As Exception
    '                        errorMessage &= ex.Message
    '                        Return errorMessage
    '                    Finally

    '                    End Try

    '                    If errorMessage = "" Then
    '                        Return "There are total " & PROCESSED & " credit cards processed, " & APPROVED & " approved, " & REJECTED & " rejected. " & NoneProcessed & " orders are not processed. Total " & iUpdated & " credit card transactions updated on CISPUB."
    '                    Else
    '                        Return "Something went wrong: " & errorMessage
    '                    End If
    '                Else
    '                    errorMessage = strCallStatus
    '                    Return "Error retrieving record from CISPUB"
    '                End If
    '            Else
    '                errorMessage = "Unauthorized!"
    '                Return "Error login"
    '            End If
    '        Else
    '            errorMessage = "Unauthorized!"
    '            Return "Error login"
    '        End If
    '    End Function

    '    <WebMethod(), SoapHeader("credentials", Direction:=SoapHeaderDirection.In)>
    '    Public Function ReprocessCCOrders(ByRef errorMessage As String) As String
    '        If getAuthorized(credentials.userName, credentials.password) Then
    '            If credentials.userName = "rightsUser" And PressID = 1 Then
    '                Dim order_number As String
    '                Dim trans_amount As Decimal
    '                Dim boi As Cart_Service2.wsCPS.BackOrderCCInfo
    '                strSQL = "SELECT CDC_BackOrders_RefInfo.OrderNumber, CardReference, BFirstname, BLastname, BAddress, BCity, BState, BZip, BCountryNo, SFirstname, SLastname, SAddress, SCity, SState, SZip, sCountryNo, ChargeAmount FROM CDC_Backorders_Log INNER JOIN CDC_BackOrders_RefInfo ON CDC_Backorders_Log.OrderNumber = CDC_BackOrders_RefInfo.OrderNumber WHERE (CDC_Backorders_Log.Processed = 0) ORDER BY CDC_BackOrders_RefInfo.OrderNumber"
    '                Dim dsBOI As DataSet
    '                dsBOI = commF.dbExecuteDatabase(strSQL)
    '                If Not dsBOI Is Nothing Then
    '                    If dsBOI.Tables(0).Rows.Count > 0 Then
    '                        Dim drBOI As DataRow
    '                        Dim cci As clsCardCharge.CCInData
    '                        Dim ccr As clsCardCharge.CCReturnResults
    '                        Dim strPPID As String
    '                        Dim strCCErr As String
    '                        Dim iCCTries As Integer
    '                        For Each drBOI In dsBOI.Tables(0).Rows
    '                            cci = New clsCardCharge.CCInData
    '                            order_number = drBOI.Item("OrderNumber")
    '                            strPPID = drBOI.Item("CardReference")
    '                            cci.CVV2 = ""
    '                            cci.BillFirst = IIf(IsDBNull(drBOI.Item("BFirstname")), "", drBOI.Item("BFirstname"))
    '                            cci.BillLast = IIf(IsDBNull(drBOI.Item("BLastname")), "", drBOI.Item("BLastname"))
    '                            cci.BillStreet = IIf(IsDBNull(drBOI.Item("BAddress")), "", drBOI.Item("BAddress"))
    '                            cci.BillCity = IIf(IsDBNull(drBOI.Item("BCity")), "", drBOI.Item("BCity"))
    '                            cci.BillState = IIf(IsDBNull(drBOI.Item("BState")), "", drBOI.Item("BState"))
    '                            cci.BillZip = IIf(IsDBNull(drBOI.Item("BZip")), "", drBOI.Item("BZip"))
    '                            cci.BillCountryNo = IIf(IsDBNull(drBOI.Item("BCountryNo")), "", drBOI.Item("BCountryNo"))
    '                            cci.ShipFirst = IIf(IsDBNull(drBOI.Item("SFirstname")), "", drBOI.Item("SFirstname"))
    '                            cci.ShipLast = IIf(IsDBNull(drBOI.Item("SLastname")), "", drBOI.Item("SLastname"))
    '                            cci.ShipStreet = IIf(IsDBNull(drBOI.Item("SAddress")), "", drBOI.Item("SAddress"))
    '                            cci.ShipCity = IIf(IsDBNull(drBOI.Item("SCity")), "", drBOI.Item("SCity"))
    '                            cci.ShipState = IIf(IsDBNull(drBOI.Item("SState")), "", drBOI.Item("SState"))
    '                            cci.ShipZip = IIf(IsDBNull(drBOI.Item("SZip")), "", drBOI.Item("SZip"))
    '                            cci.ShipCountryNo = IIf(IsDBNull(drBOI.Item("sCountryNo")), "", drBOI.Item("sCountryNo"))
    '                            If IsDBNull(drBOI.Item("ChargeAmount")) Then
    '                                GoTo moveOn2
    '                            End If
    '                            trans_amount = CDec(drBOI.Item("ChargeAmount"))
    '                            strCCErr = ""
    'ProcessAnTrans:             Try
    '                                ccr = clsCardCharge.processANTransaction(strPPID, order_number, trans_amount, cci, strCCErr)
    '                            Catch ex As Exception
    '                                errorMessage &= "//Payment Process Error: " & order_number & " -- " & ex.Message
    '                            End Try


    '                            If strCCErr <> "" Then
    '                                errorMessage &= "//Payment Process Error: " & order_number & " -- " & strCCErr
    '                                iCCTries += 1
    '                                If iCCTries >= 3 Then
    '                                    iCCTries = 0
    '                                    GoTo moveOn2     'move to next record after 3 tries
    '                                Else
    '                                    'add 10 seconds delay and try the PayPal transaction again
    '                                    Dim tmEnd As Double = Microsoft.VisualBasic.DateAndTime.Timer + 10
    '                                    If tmEnd >= 86400 Then
    '                                        Do While Microsoft.VisualBasic.DateAndTime.Timer < 86400
    '                                            If Microsoft.VisualBasic.DateAndTime.Timer < 1 Then
    '                                                Exit Do
    '                                            End If
    '                                        Loop
    '                                        tmEnd = 10
    '                                    End If
    '                                    Do While Microsoft.VisualBasic.DateAndTime.Timer < tmEnd

    '                                    Loop
    '                                    GoTo ProcessAnTrans
    '                                End If
    '                            Else
    '                                Dim desc_msg As String = ccr.ResponseMessage
    '                                Dim strApproved As String
    '                                Dim strReferenceNumber As String
    '                                Dim strAuthorizationNumber As String
    '                                If ccr.AVSAddress = "N" Then
    '                                    desc_msg &= " * Address Verification Mismatch!"
    '                                End If
    '                                If ccr.DuplicateTrans = True Then
    '                                    desc_msg &= " * Duplicate Transaction"
    '                                End If

    '                                If ccr.ResultCode = 0 Then
    '                                    strApproved = "Y"
    '                                    strReferenceNumber = ccr.ReferenceNumber
    '                                    strAuthorizationNumber = ccr.AuthCode
    '                                Else
    '                                    strApproved = "N"
    '                                    strReferenceNumber = "NULL"
    '                                    strAuthorizationNumber = "NULL"
    '                                End If

    '                                strSQL = "UPDATE CDC_Backorders_Log SET Processed = 1, ResultCode = '" & ccr.ResultCode & "', Approved = '" & strApproved & "', ReferenceNumber = '" & strReferenceNumber & "', AuthorizationNumber = '" & strAuthorizationNumber & "', ResponseMessage = '" & desc_msg & "' WHERE OrderNumber = '" & order_number & "'"
    '                                Try
    '                                    commF.dbExecuteNonQuery(strSQL)
    '                                Catch ex As Exception
    '                                    errorMessage &= "//Update DB Error: " & order_number & " -- " & ex.Message
    '                                End Try
    '                            End If
    'moveOn2:                Next
    '                    End If
    '                End If

    '                Dim PROCESSED, APPROVED, REJECTED As Integer
    '                strSQL = "SELECT CDC_Backorders_Log.OrderNumber, Approved, ReferenceNumber, AuthorizationNumber, ResponseMessage FROM CDC_Backorders_Log INNER JOIN CDC_BackOrders_RefInfo ON CDC_Backorders_Log.OrderNumber = CDC_BackOrders_RefInfo.OrderNumber WHERE (CDC_Backorders_Log.Processed = 1) AND (CDC_Backorders_Log.Updated = 0) ORDER BY CDC_Backorders_Log.OrderNumber"
    '                Dim dsResults As DataSet

    '                Try
    '                    dsResults = commF.dbExecuteDatabase(strSQL)
    '                Catch ex As Exception
    '                    errorMessage &= "//Getting process results: " & ex.Message
    '                End Try

    '                If Not dsResults Is Nothing Then
    '                    If dsResults.Tables(0).Rows.Count > 0 Then
    '                        PROCESSED = dsResults.Tables(0).Rows.Count
    '                        Dim iRow As Integer
    '                        Dim nBOIS(PROCESSED - 1) As Cart_Service2.wsCPS.BackOrderCCInfo

    '                        For iRow = 0 To PROCESSED - 1
    '                            nBOIS(iRow) = New Cart_Service2.wsCPS.BackOrderCCInfo
    '                            nBOIS(iRow).Approved = dsResults.Tables(0).Rows(iRow).Item("Approved")
    '                            If dsResults.Tables(0).Rows(iRow).Item("Approved") = "Y" Then
    '                                APPROVED += 1
    '                            Else
    '                                REJECTED += 1
    '                            End If
    '                            nBOIS(iRow).AuthorizationNumber = dsResults.Tables(0).Rows(iRow).Item("AuthorizationNumber")
    '                            nBOIS(iRow).OrderNumber = dsResults.Tables(0).Rows(iRow).Item("OrderNumber")
    '                            nBOIS(iRow).ReferenceNumber = dsResults.Tables(0).Rows(iRow).Item("ReferenceNumber")
    '                            nBOIS(iRow).ResponseMessage = dsResults.Tables(0).Rows(iRow).Item("ResponseMessage")
    '                        Next

    '                        strCallStatus = ""
    '                        Try
    '                            wsCISPUB.UpdatePayPalOrders(cpUser, cpPSWD, strCallStatus, nBOIS)
    '                        Catch ex As Exception
    '                            errorMessage &= ex.Message
    '                            errorMessage &= "///---/// There are total " & PROCESSED & " credit cards processed, " & APPROVED & " approved, " & REJECTED & " rejected. However, update CISPUB failed."
    '                        End Try

    '                        If strCallStatus = "" Then
    '                            errorMessage = ""
    '                            Dim iUpdated As Integer
    '                            For iUpdated = 0 To PROCESSED - 1
    '                                strSQL = "UPDATE CDC_Backorders_Log SET Updated = 1 WHERE Processed = 1 AND OrderNumber = '" & nBOIS(iUpdated).OrderNumber & "'"
    '                                commF.dbExecuteNonQuery(strSQL)
    '                            Next
    '                        Else
    '                            errorMessage &= "///---/// There are total " & PROCESSED & " credit cards processed, " & APPROVED & " approved, " & REJECTED & " rejected. However, update CISPUB failed " & strCallStatus
    '                        End If

    '                        Return "There are total " & PROCESSED & " credit cards processed, " & APPROVED & " approved, " & REJECTED & " rejected. Total " & PROCESSED & " credit card transactions updated on CISPUB."
    '                    End If
    '                End If

    '                Return "There is no transaction to be updated on CISPUB."
    '            Else
    '                errorMessage = "Unauthorized!"
    '                Return "Error login"
    '            End If
    '        Else
    '            errorMessage = "Unauthorized!"
    '            Return "Error login"
    '        End If
    '    End Function

    <WebMethod(), SoapHeader("credentials", Direction:=SoapHeaderDirection.In)>
    Public Function UpdateCisPubwApproved(ByRef errorMessage As String) As String
        If getAuthorized(credentials.userName, credentials.password) Then
            If credentials.userName = "rightsUser" And PressID = 1 Then
                strSQL = "SELECT OrderNumber, ReferenceNumber, AuthorizationNumber, ResponseMessage FROM CDC_Backorders_Log WHERE (Processed = 1) AND (ResultCode = '0') AND (Approved = 'Y') AND (Updated = 0) AND (NOT (OrderNumber LIKE '%HS')) ORDER BY TimeStamp DESC"
                Dim dsRcs As DataSet
                Try
                    dsRcs = commF.dbExecuteDatabase(strSQL)
                Catch ex As Exception
                    errorMessage &= "//Getting process results: " & ex.Message
                End Try

                If Not dsRcs Is Nothing Then
                    If dsRcs.Tables(0).Rows.Count > 0 Then
                        Dim APPROVED As Integer = dsRcs.Tables(0).Rows.Count
                        Dim iRow As Integer
                        Dim nBOIS(APPROVED - 1) As Cart_Service2.wsCPS.BackOrderCCInfo

                        For iRow = 0 To APPROVED - 1
                            nBOIS(iRow) = New Cart_Service2.wsCPS.BackOrderCCInfo
                            nBOIS(iRow).Approved = "Y"
                            nBOIS(iRow).AuthorizationNumber = dsRcs.Tables(0).Rows(iRow).Item("AuthorizationNumber")
                            nBOIS(iRow).OrderNumber = dsRcs.Tables(0).Rows(iRow).Item("OrderNumber")
                            nBOIS(iRow).ReferenceNumber = dsRcs.Tables(0).Rows(iRow).Item("ReferenceNumber")
                            nBOIS(iRow).ResponseMessage = dsRcs.Tables(0).Rows(iRow).Item("ResponseMessage")
                        Next

                        strCallStatus = ""
                        Try
                            wsCISPUB.UpdatePayPalOrders(cpUser, cpPSWD, strCallStatus, nBOIS)
                        Catch ex As Exception
                            errorMessage &= ex.Message
                            errorMessage &= "///---/// There are total " & APPROVED & " approved. However, update CISPUB failed."
                        End Try

                        If strCallStatus = "" Then
                            errorMessage = ""
                            Dim iUpdated As Integer
                            For iUpdated = 0 To APPROVED - 1
                                strSQL = "UPDATE CDC_Backorders_Log SET Updated = 1 WHERE Processed = 1 AND OrderNumber = '" & nBOIS(iUpdated).OrderNumber & "'"
                                commF.dbExecuteNonQuery(strSQL)
                            Next
                        Else
                            errorMessage &= "///---/// There are total " & APPROVED & " approved. However, update CISPUB failed " & strCallStatus
                        End If

                        Return "There are total " & APPROVED & " approved. Total " & APPROVED & " credit card transactions updated on CISPUB."
                    End If
                End If
            End If
        End If
    End Function

    <WebMethod(), SoapHeader("credentials", Direction:=SoapHeaderDirection.In)>
    Public Function processCCTrans(ByVal order_number As String, ByVal CardReference As String, ByVal trans_amount As Decimal, ByRef strAuthCode As String, ByRef strTransID As String, ByRef errorMessage As String) As String
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

        If getAuthorized(credentials.userName, credentials.password) Then
            If credentials.userName = "rightsUser" And PressID = 1 Then
                Dim ccr As clsCardCharge.CCReturnResults
                Dim CreditCardResults As clsCardCharge.CCReturnResults
                Dim strCCErr As String = ""

                'If CardReference.IndexOf("|") > -1 Then
                '    strCallStatus = ""
                '    Dim strPPID As String = Mid(CardReference, CardReference.IndexOf("|") + 2)
                '    If strPPID = "" And strPPID = "0" Then
                '        errorMessage = "No Payment ID"
                '        Return "2"
                '    End If
                '    lAuthPPID = CType(Mid(CardReference, CardReference.IndexOf("|") + 2), Long)
                '    Try
                '        CreditCardResults = clsCardCharge.processANTransaction1(lAuthPPID, order_number, trans_amount, strCCErr)
                '    Catch ex As Exception
                '        errorMessage = ex.Message
                '        Return "NoneProcessed"
                '    End Try

                '    'Process Response
                '    If strCCErr <> "" Then
                '        errorMessage = strCCErr
                '        Return "NoneProcessed"
                '    Else
                '        ccr = CreditCardResults
                '        Dim desc_msg As String = ccr.ResponseMessage
                '        If ccr.AVSAddress = "N" Then
                '            desc_msg &= " * Address Verification Mismatch!"
                '        End If
                '        If ccr.DuplicateTrans = True Then
                '            desc_msg &= " * Duplicate Transaction"
                '        End If

                '        If ccr.ResultCode = 0 Then
                '            strAuthCode = ccr.AuthCode
                '            strTransID = ccr.ReferenceNumber
                '            errorMessage = desc_msg
                '            Return ccr.ResultCode
                '        Else
                '            errorMessage = desc_msg
                '            Return ccr.ResultCode
                '        End If
                '    End If
                'Else
                If Mid(CardReference, 1, 1) = "B" Or Mid(CardReference, 1, 1) = "P" Or Mid(CardReference, 1, 1) = "Q" Or Mid(CardReference, 1, 1) = "R" Or Mid(CardReference, 1, 1) = "A" Then
                    strCallStatus = ""
                    Try
                        CreditCardResults = clsCardCharge.processBFTransaction(Mid(CardReference, 2), order_number, trans_amount, strCCErr)
                    Catch ex As Exception
                        errorMessage = ex.Message
                        GoTo try1moretime
                    End Try

                    If strCCErr <> "" Then
try1moretime:           Dim oCCR As Object
                        Try
                            oCCR = clsCardCharge.getBFTransDetail("CDC" & order_number)
                        Catch ex As Exception
                            errorMessage = ex.Message
                            Return "NoneProcessed"
                        End Try

                        If Not oCCR Is Nothing Then
                            ccr = CType(oCCR, clsCardCharge.CCReturnResults)
                            GoTo gotResults
                        End If

                        errorMessage = strCCErr
                        Return "NoneProcessed"
                    Else
                        ccr = CreditCardResults
gotResults:             Dim desc_msg As String = ccr.ResponseMessage
                        If ccr.AVSAddress = "N" Then
                            desc_msg &= " * Address Verification Mismatch!"
                        End If
                        If ccr.DuplicateTrans = True Then
                            desc_msg &= " * Duplicate Transaction"
                        End If

                        If ccr.ResultCode = 0 Then
                            strAuthCode = ccr.AuthCode
                            strTransID = ccr.ReferenceNumber
                            errorMessage = desc_msg
                            Return ccr.ResultCode
                        Else
                            errorMessage = desc_msg
                            Return ccr.ResultCode
                        End If
                    End If
                ElseIf IsNumeric(CardReference) Then
                    Try
                        CreditCardResults = clsCardCharge.processBFTransaction(CardReference, order_number, trans_amount, strCCErr)
                    Catch ex As Exception
                        errorMessage = ex.Message
                        GoTo try1moretime
                    End Try
                    If strCCErr = "" Then
                        ccr = CreditCardResults
                        GoTo gotResults
                    Else
                        errorMessage = strCCErr
                        Return "NoneProcessed"
                    End If
                Else
                        errorMessage = "Invalid credit card reference number."
                        Return "Error Invalid Reference Number"
                    End If
                'End If
            Else
                errorMessage = "Unauthorized!"
                Return "Error login"
            End If
        Else
            errorMessage = "Unauthorized!"
            Return "Error login"
        End If
    End Function

    Private Function getAuthorized(ByVal userName As String, ByVal password As String) As Boolean
        strSQL = "SELECT COUNT(*) FROM Press_Logins WHERE UserName = '" & userName & "' AND PSWD = '" & password & "'"
        If commF.dbExecuteScalar(strSQL) < 1 Then
            Return False
        Else
            Dim dsPress As New DataSet
            strSQL = "SELECT Press_Logins.Press_ID, Press_Logins.Dist_ID, Press_List.Div_Num FROM Press_Logins INNER JOIN Press_List ON Press_Logins.Press_ID = Press_List.Press_ID WHERE Press_Logins.UserName = '" & userName & "' AND Press_Logins.PSWD = '" & password & "'"
            dsPress = commF.dbExecuteDatabase(strSQL)
            If Not dsPress Is Nothing Then
                If dsPress.Tables(0).Rows.Count > 0 Then
                    PressID = dsPress.Tables(0).Rows(0).Item(0)
                    DistID = dsPress.Tables(0).Rows(0).Item(1)
                    If DistID = 1 Then
                        If Not IsDBNull(dsPress.Tables(0).Rows(0).Item(2)) Then
                            Div = dsPress.Tables(0).Rows(0).Item(2)
                        End If
                    End If
                    Return True
                End If
            End If
        End If

        Return False
    End Function
End Class

Public Class authHeader
    Inherits SoapHeader

    Public userName As String
    Public password As String

End Class