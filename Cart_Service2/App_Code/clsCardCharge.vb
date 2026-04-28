Imports System.Net
Imports System.IO
Imports System.Data
Imports Newtonsoft.Json.Linq

Public Class clsCardCharge

    'Public Shared Function processANTransaction(ByVal lPPID As Long, ByVal uvOrderNumber As String, ByVal trans_amount As Decimal, ByVal InData As clsCardCharge.CCInData, ByRef process_error As String) As CCReturnResults
    '    System.Net.ServicePointManager.SecurityProtocol = Net.SecurityProtocolType.Tls12

    '    Dim Rtn As New clsCardCharge.CCReturnResults
    '    Dim wsAD As New AuthAPI.Service
    '    Dim mat As New AuthAPI.MerchantAuthenticationType
    '    mat.name = ConfigurationManager.AppSettings("AnMName")
    '    mat.transactionKey = ConfigurationManager.AppSettings("AnTKey")
    '    Dim oSQLRtn As Object
    '    Dim lProfID As Long
    '    Dim strSQL As String
    '    Dim commF As New CommonFunctions
    '    strSQL = "SELECT profile_ID FROM AD_PaymentList WHERE Payment_ID = " & lPPID
    '    oSQLRtn = commF.dbExecuteScalar(strSQL)
    '    If oSQLRtn Is Nothing Or IsDBNull(oSQLRtn) Then
    '        process_error = "The Customer Profile ID cannot be find for Payment Profile ID " & lPPID
    '        Rtn.ResultCode = 2
    '        Rtn.ResponseMessage = "No customer profile ID found."
    '        Rtn.AVSAddress = "X"
    '        Rtn.DuplicateTrans = False
    '        Return Rtn
    '    Else
    '        lProfID = oSQLRtn
    '    End If
    '    Dim ccptr As AuthAPI.CreateCustomerProfileTransactionResponseType
    '    Dim trans As New AuthAPI.ProfileTransactionType
    '    Dim anOrder As New AuthAPI.OrderExType
    '    anOrder.invoiceNumber = "CDC" & uvOrderNumber

    '    Dim trans1 As New AuthAPI.ProfileTransAuthCaptureType
    '    trans1.cardCode = ""
    '    trans1.customerProfileId = lProfID
    '    trans1.customerPaymentProfileId = lPPID
    '    trans1.amount = Math.Round(trans_amount, 2)
    '    trans1.order = anOrder
    '    trans.Item = trans1
    '    process_error = ""
    '    Try
    '        ccptr = wsAD.CreateCustomerProfileTransaction(mat, trans, "")
    '    Catch ex As Exception
    '        process_error = ex.Message
    '        Return Nothing
    '    End Try

    '    Dim strResults As String = ccptr.directResponse.ToString
    '    If ccptr.resultCode = AuthAPI.MessageTypeEnum.Ok Then
    '        strResults = Mid(strResults, 7)
    '        If strResults.IndexOf("This transaction has been approved") > -1 Then
    '            Dim strCCType As String
    '            strResults = Mid(strResults, strResults.IndexOf(",") + 2)
    '            Rtn.AuthCode = Left(strResults, strResults.IndexOf(","))
    '            strResults = Mid(strResults, strResults.IndexOf(",") + 4)
    '            Rtn.ReferenceNumber = Left(strResults, strResults.IndexOf(","))
    '            strResults = Mid(strResults, strResults.IndexOf("XXXX") + 5)
    '            Rtn.strLast4 = Left(strResults, strResults.IndexOf(","))
    '            strResults = Mid(strResults, strResults.IndexOf(",") + 2)
    '            strCCType = Left(strResults, strResults.IndexOf(","))
    '            Rtn.AVSAddress = "X"
    '            Rtn.DuplicateTrans = False
    '            Rtn.ResultCode = 0
    '            Rtn.ResponseMessage = "APPROVED"
    '            Select Case strCCType
    '                Case "Visa"
    '                    Rtn.strCCType = "VIS"
    '                Case "MasterCard"
    '                    Rtn.strCCType = "MC"
    '                Case "American Express"
    '                    Rtn.strCCType = "AE"
    '                Case "Discover"
    '                    Rtn.strCCType = "DIS"
    '                Case Else
    '                    Rtn.strCCType = "VIS"
    '            End Select
    '        Else
    '            Rtn.ResultCode = 2
    '            Rtn.ResponseMessage = ccptr.messages(0).text
    '            Rtn.AVSAddress = "X"
    '            Rtn.DuplicateTrans = False
    '        End If
    '    Else
    '        Rtn.ResultCode = 2
    '        Rtn.ResponseMessage = ccptr.messages(0).text
    '        Rtn.AVSAddress = "X"
    '        Rtn.DuplicateTrans = False
    '    End If

    '    Return Rtn
    'End Function

    'Public Shared Function processANTransaction1(ByVal lPPID As Long, ByVal uvOrderNumber As String, ByVal trans_amount As Decimal, ByRef process_error As String) As CCReturnResults
    '    System.Net.ServicePointManager.SecurityProtocol = Net.SecurityProtocolType.Tls12

    '    Dim Rtn As New clsCardCharge.CCReturnResults
    '    Dim wsAD As New AuthAPI.Service
    '    Dim mat As New AuthAPI.MerchantAuthenticationType
    '    mat.name = ConfigurationManager.AppSettings("AnMName")
    '    mat.transactionKey = ConfigurationManager.AppSettings("AnTKey")
    '    Dim oSQLRtn As Object
    '    Dim lProfID As Long
    '    Dim strSQL As String
    '    Dim commF As New CommonFunctions
    '    strSQL = "SELECT profile_ID FROM AD_PaymentList WHERE Payment_ID = " & lPPID
    '    oSQLRtn = commF.dbExecuteScalar(strSQL)
    '    If oSQLRtn Is Nothing Or IsDBNull(oSQLRtn) Then
    '        process_error = "The Customer Profile ID cannot be find for Payment Profile ID " & lPPID
    '        Rtn.ResultCode = 2
    '        Rtn.ResponseMessage = "No customer profile ID found."
    '        Rtn.AVSAddress = "X"
    '        Rtn.DuplicateTrans = False
    '        Return Rtn
    '    Else
    '        lProfID = oSQLRtn
    '    End If
    '    Dim ccptr As AuthAPI.CreateCustomerProfileTransactionResponseType
    '    Dim trans As New AuthAPI.ProfileTransactionType
    '    Dim anOrder As New AuthAPI.OrderExType
    '    anOrder.invoiceNumber = "CDC" & uvOrderNumber

    '    Dim trans1 As New AuthAPI.ProfileTransAuthCaptureType
    '    trans1.cardCode = ""
    '    trans1.customerProfileId = lProfID
    '    trans1.customerPaymentProfileId = lPPID
    '    trans1.amount = Math.Round(trans_amount, 2)
    '    trans1.order = anOrder
    '    trans.Item = trans1
    '    process_error = ""
    '    Try
    '        ccptr = wsAD.CreateCustomerProfileTransaction(mat, trans, "")
    '    Catch ex As Exception
    '        process_error = ex.Message
    '        Return Nothing
    '    End Try

    '    Dim strResults As String = ccptr.directResponse.ToString
    '    If ccptr.resultCode = AuthAPI.MessageTypeEnum.Ok Then
    '        strResults = Mid(strResults, 7)
    '        If strResults.IndexOf("This transaction has been approved") > -1 Then
    '            Dim strCCType As String
    '            strResults = Mid(strResults, strResults.IndexOf(",") + 2)
    '            Rtn.AuthCode = Left(strResults, strResults.IndexOf(","))
    '            strResults = Mid(strResults, strResults.IndexOf(",") + 4)
    '            Rtn.ReferenceNumber = Left(strResults, strResults.IndexOf(","))
    '            strResults = Mid(strResults, strResults.IndexOf("XXXX") + 5)
    '            Rtn.strLast4 = Left(strResults, strResults.IndexOf(","))
    '            strResults = Mid(strResults, strResults.IndexOf(",") + 2)
    '            strCCType = Left(strResults, strResults.IndexOf(","))
    '            Rtn.AVSAddress = "X"
    '            Rtn.DuplicateTrans = False
    '            Rtn.ResultCode = 0
    '            Rtn.ResponseMessage = "APPROVED"
    '            Select Case strCCType
    '                Case "Visa"
    '                    Rtn.strCCType = "VIS"
    '                Case "MasterCard"
    '                    Rtn.strCCType = "MC"
    '                Case "American Express"
    '                    Rtn.strCCType = "AE"
    '                Case "Discover"
    '                    Rtn.strCCType = "DIS"
    '                Case Else
    '                    Rtn.strCCType = "VIS"
    '            End Select
    '        Else
    '            Rtn.ResultCode = 2
    '            Rtn.ResponseMessage = ccptr.messages(0).text
    '            Rtn.AVSAddress = "X"
    '            Rtn.DuplicateTrans = False
    '        End If
    '    Else
    '        Rtn.ResultCode = 2
    '        Rtn.ResponseMessage = ccptr.messages(0).text
    '        Rtn.AVSAddress = "X"
    '        Rtn.DuplicateTrans = False
    '    End If

    '    Return Rtn
    'End Function

    Public Shared Function processBFTransaction(ByVal strRefID As String, ByVal uvOrderNumber As String, ByVal trans_amount As Decimal, ByRef process_error As String) As CCReturnResults
        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12

        Dim strSQL As String
        Dim commF As New CommonFunctions
        Dim Rtn As New clsCardCharge.CCReturnResults
        Dim strCCType As String
        Dim post_url As String
        post_url = ConfigurationManager.AppSettings("blfURL")
        Dim post_values As New Dictionary(Of String, String)
        post_values.Add("account_id", ConfigurationManager.AppSettings("account_id"))
        post_values.Add("api_accesskey", ConfigurationManager.AppSettings("api_accesskey"))
        post_values.Add("x_delim_char", "&")
        post_values.Add("tender_type", "CARD")
        post_values.Add("transaction_type", "SALE")
        post_values.Add("transaction_amount", trans_amount)
        post_values.Add("token_id", strRefID)
        post_values.Add("reissue", 1)
        post_values.Add("custom_id", "CDC" & uvOrderNumber)

        Dim post_string As String = ""
        For Each field As KeyValuePair(Of String, String) In post_values
            post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
        Next
        post_string = Left(post_string, Len(post_string) - 1)

        ' create an HttpWebRequest object to communicate with Authorize.net
        Dim objRequest As HttpWebRequest = CType(WebRequest.Create(post_url), HttpWebRequest)
        objRequest.Method = "POST"
        objRequest.ContentLength = post_string.Length
        objRequest.ContentType = "application/x-www-form-urlencoded"

        ' post data is sent as a stream
        Dim myWriter As StreamWriter = Nothing
        myWriter = New StreamWriter(objRequest.GetRequestStream())
        myWriter.Write(post_string)
        myWriter.Close()

        ' returned values are returned as a stream, then read into a string
        Dim objResponse As HttpWebResponse
        Try
            objResponse = CType(objRequest.GetResponse(), HttpWebResponse)
        Catch ex As Exception
            process_error = ex.Message
            Rtn = clsCardCharge.getBFTransDetail("CDC" & uvOrderNumber)
            Return Rtn
        End Try

        If Not objResponse Is Nothing Then
            Dim response_array As New Dictionary(Of String, String)
            Try
                Dim responseStream As New StreamReader(objResponse.GetResponseStream())
                Dim post_response As String = responseStream.ReadToEnd()
                responseStream.Close()

                For Each strTest In post_response.Split(post_values("x_delim_char"))
                    response_array.Add(Mid(strTest, 1, strTest.IndexOf("=")), Mid(strTest, strTest.IndexOf("=") + 2))
                Next
            Catch ex As Exception
                process_error = ex.Message
                Rtn = getBFTransDetail("CDC" & uvOrderNumber)
                Return Rtn
            End Try
            If response_array.Item("error").ToString <> "0" Then
                Rtn.ResultCode = 2
                Rtn.ResponseMessage = response_array.Item("error_message").ToString
                Rtn.AVSAddress = "X"
                Rtn.DuplicateTrans = False
            Else
                If response_array.Item("transaction_approved").ToString <> "1" Then
                    Rtn.ResultCode = 2
                    Rtn.ResponseMessage = response_array.Item("authorization_message").ToString
                    Rtn.AVSAddress = "X"
                    Rtn.DuplicateTrans = False
                    Return Rtn
                End If
                Rtn.ResultCode = 0
                Rtn.ResponseMessage = "APPROVED"
                Try
                    If response_array.ContainsKey("authorization_code") Then
                        If Not response_array.Item("authorization_code") Is Nothing And Not IsDBNull(response_array.Item("authorization_code")) Then
                            Rtn.AuthCode = response_array.Item("authorization_code").ToString
                        Else
                            Rtn.AuthCode = "000000"
                        End If
                    Else
                        Rtn.AuthCode = "000000"
                    End If
                    If response_array.ContainsKey("avs_response") Then
                        If Not response_array.Item("avs_response") Is Nothing And Not IsDBNull(response_array.Item("avs_response")) Then
                            Rtn.AVSAddress = response_array.Item("avs_response").ToString
                        Else
                            Rtn.AVSAddress = "N"
                        End If
                    Else
                        Rtn.AVSAddress = "N"
                    End If
                    If response_array.ContainsKey("transaction_id") Then
                        If Not response_array.Item("transaction_id") Is Nothing And Not IsDBNull(response_array.Item("transaction_id")) Then
                            Rtn.ReferenceNumber = "B" & response_array.Item("transaction_id").ToString
                        Else
noTid:                      Rtn.ResultCode = 2
                            Rtn.ResponseMessage = "No transID"
                            Rtn.AVSAddress = "X"
                            Return Rtn
                        End If
                    Else
                        GoTo noTid
                    End If
                    strSQL = "SELECT Credit_card_type, CCNum4 FROM SP_Credit_Card_transactions_ANNR WHERE BF_Transaction_ID = '" & strRefID & "'"
                    Dim dsCard As DataSet
                    dsCard = commF.dbExecuteDatabase(strSQL)
                    If Not dsCard Is Nothing Then
                        If dsCard.Tables(0).Rows.Count > 0 Then
                            Rtn.strLast4 = dsCard.Tables(0).Rows(0).Item("CCNum4")
                            strCCType = dsCard.Tables(0).Rows(0).Item("Credit_card_type")
                        Else
                            GoTo noCardDetail
                        End If
                    Else
noCardDetail:           Rtn.strLast4 = "1111"
                        strCCType = "VISA"
                    End If
                    Select Case strCCType
                        Case "VISA"
                            Rtn.strCCType = "VIS"
                        Case "MASTERCARD"
                            Rtn.strCCType = "MC"
                        Case "AMERICAN EXPRESS"
                            Rtn.strCCType = "AE"
                        Case "DISCOVER"
                            Rtn.strCCType = "DIS"
                        Case Else
                            Rtn.strCCType = "VIS"
                    End Select

                    Rtn.CVV2Match = "P"

                Catch ex As Exception
                    Rtn.AVSAddress = "N"
                    Rtn.AVSAddress = "N"
                    If response_array.ContainsKey("transaction_id") Then
                        If Not response_array.Item("transaction_id") Is Nothing And Not IsDBNull(response_array.Item("transaction_id")) Then
                            Rtn.ReferenceNumber = "B" & response_array.Item("transaction_id").ToString
                        Else
noTid1:                     Rtn.ResultCode = 2
                            Rtn.ResponseMessage = "No transID"
                            Rtn.AVSAddress = "X"
                            Return Rtn
                        End If
                    Else
                        GoTo noTid1
                    End If

                    GoTo noCardDetail
                End Try
            End If


            Return Rtn
        Else
            Rtn.ResultCode = 2
            Rtn.ResponseMessage = "No response received."
            Rtn.AVSAddress = "X"
            Rtn.DuplicateTrans = False
            Return Rtn
        End If
    End Function

    Public Shared Function getBFTransDetail(ByVal strCustID As String) As CCReturnResults
        Dim Rtn1 As New clsCardCharge.CCReturnResults
        Dim strCCType As String
        Dim decCharge As Decimal
        Dim post_url As String
        post_url = ConfigurationManager.AppSettings("blfURLR")
        Dim post_values As New Dictionary(Of String, String)
        post_values.Add("account_id", ConfigurationManager.AppSettings("account_id"))
        post_values.Add("api_accesskey", ConfigurationManager.AppSettings("api_accesskey"))
        post_values.Add("transaction_date", "*")
        post_values.Add("group", "*")
        post_values.Add("cashier", "*")
        post_values.Add("custom_id", strCustID)
        post_values.Add("name", "*")
        post_values.Add("response_format", "JSON")

        Dim post_string As String = ""
        For Each field As KeyValuePair(Of String, String) In post_values
            post_string &= field.Key & "=" & HttpUtility.UrlEncode(field.Value) & "&"
        Next
        post_string = Left(post_string, Len(post_string) - 1)

        ' create an HttpWebRequest object to communicate with Authorize.net
        Dim objRequest As HttpWebRequest = CType(WebRequest.Create(post_url), HttpWebRequest)
        objRequest.Method = "POST"
        objRequest.ContentLength = post_string.Length
        objRequest.ContentType = "application/x-www-form-urlencoded"

        ' post data is sent as a stream
        Dim myWriter As StreamWriter = Nothing
        myWriter = New StreamWriter(objRequest.GetRequestStream())
        myWriter.Write(post_string)
        myWriter.Close()

        ' returned values are returned as a stream, then read into a string
        Dim objResponse As HttpWebResponse
        Try
            objResponse = CType(objRequest.GetResponse(), HttpWebResponse)
        Catch ex As Exception
            Rtn1.ResultCode = 2
            Rtn1.ResponseMessage = ex.Message
            Rtn1.AVSAddress = "X"
            Rtn1.DuplicateTrans = False
            Return Rtn1
        End Try

        If Not objResponse Is Nothing Then
            Dim responseStream As New StreamReader(objResponse.GetResponseStream())
            Dim post_response As String = responseStream.ReadToEnd()
            responseStream.Close()

            Dim rtn As JObject
            Try
                rtn = JObject.Parse(post_response)
            Catch ex As Exception
                Rtn1.ResultCode = 2
                Rtn1.ResponseMessage = ex.Message
                Rtn1.AVSAddress = "X"
                Rtn1.DuplicateTrans = False
                Return Rtn1
            End Try

            Dim jp As JProperty
            Dim results As List(Of JToken) = rtn.SelectToken("transactions").First.ToList

            For Each jp In results
                jp.CreateReader()
                'Response.Write(jp.Name.ToString & " / " & jp.Value.ToString & "<br />")
                If jp.Name.ToString = "cvv2_response" Then
                    Rtn1.CVV2Match = jp.Value.ToString
                End If

                If jp.Name.ToString = "card_brand" Then
                    strCCType = jp.Value.ToString
                    Select Case strCCType
                        Case "VISA"
                            Rtn1.strCCType = "VIS"
                        Case "MASTERCARD"
                            Rtn1.strCCType = "MC"
                        Case "AMERICAN EXPRESS"
                            Rtn1.strCCType = "AE"
                        Case "DISCOVER"
                            Rtn1.strCCType = "DIS"
                        Case Else
                            Rtn1.strCCType = "VIS"
                    End Select
                End If

                If jp.Name.ToString = "authorization_code" Then
                    Rtn1.AuthCode = jp.Value.ToString
                End If

                If jp.Name.ToString = "transaction_amount" Then
                    decCharge = CDec(jp.Value.ToString)
                End If

                If jp.Name.ToString = "transaction_id" Then
                    Rtn1.ReferenceNumber = "B" & jp.Value.ToString
                End If

                If jp.Name.ToString = "last4" Then
                    Rtn1.strLast4 = jp.Value.ToString
                End If

                'If jp.Name.ToString = "card_expiration" Then
                '    Rtn1. = jp.Value.ToString
                'End If
            Next

            If decCharge > 0 Then
                Rtn1.ResultCode = 0
                Rtn1.ResponseMessage = "APPROVED"
            Else
                Rtn1.ResultCode = 2
                Rtn1.ResponseMessage = "No charge found"
            End If
        Else
            Rtn1.ResultCode = 2
            Rtn1.ResponseMessage = "No response received."
            Rtn1.AVSAddress = "X"
            Rtn1.DuplicateTrans = False
        End If

        Return Rtn1
    End Function


    Public Structure CCReturnResults
        Public ResultCode As Integer
        Public ReferenceNumber As String
        Public ResponseMessage As String
        Public AuthCode As String
        Public AVSAddress As String
        Public IAVS As String
        Public AVSZip As String
        Public CVV2Match As String
        Public strLast4 As String
        Public strCCType As String
        Public DuplicateTrans As Boolean
    End Structure
    Public Structure CCInData
        Public CreditCardNumber As String
        Public ExpirationDate As String
        Public CVV2 As String
        Public OriginalTransNo As String
        Public BillFirst As String
        Public BillLast As String
        Public BillStreet As String
        Public BillCity As String
        Public BillState As String
        Public BillZip As String
        Public BillCountryNo As String
        Public BillShipSame As Boolean
        Public ShipFirst As String
        Public ShipLast As String
        Public ShipStreet As String
        Public ShipCity As String
        Public ShipState As String
        Public ShipZip As String
        Public ShipCountryNo As String
    End Structure

End Class
