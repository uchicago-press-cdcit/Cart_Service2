Imports Microsoft.VisualBasic
Imports Microsoft.Practices.EnterpriseLibrary.Data.Sql
Imports System.Data


Public Class CommonFunctions
    Dim cmdText As String
    Dim db1 As SqlDatabase
    Dim strCon1 As String = ConfigurationManager.ConnectionStrings("ConnectionString1").ToString

    Public Function dbExecuteScalar(ByVal strSQL As String) As Object
        Dim oReturn As Object
        If strSQL <> "" Then
            db1 = New SqlDatabase(strCon1)
            Try
                oReturn = db1.ExecuteScalar(CommandType.Text, strSQL)
            Catch ex As Exception
                Return Nothing
            End Try

            If Not oReturn Is Nothing And Not IsDBNull(oReturn) Then
                Return oReturn
                Exit Function
            End If
        End If

        Return Nothing
    End Function

    Public Sub dbExecuteNonQuery(ByVal strSQL As String)
        If strSQL <> "" Then
            db1 = New SqlDatabase(strCon1)
            Try
                db1.ExecuteNonQuery(CommandType.Text, strSQL)
            Catch ex As Exception

            End Try
        End If
    End Sub

    Public Overloads Function dbExecuteDatabase(ByVal strSQL As String) As DataSet
        If strSQL <> "" Then
            Dim dsDataset As New DataSet
            db1 = New SqlDatabase(strCon1)
            Try
                dsDataset = db1.ExecuteDataSet(CommandType.Text, strSQL)
            Catch ex As Exception
                Return Nothing
            End Try

            If Not dsDataset Is Nothing Then
                If dsDataset.Tables(0).Rows.Count > 0 Then
                    Return dsDataset
                End If
            End If
        End If

        Return Nothing
    End Function

    Public Overloads Function dbExecuteDatabase(ByVal strSPName As String, ByVal oParm As Object()) As DataSet
        If strSPName <> "" Then
            Dim dsDataset As New DataSet
            db1 = New SqlDatabase(strCon1)
            Try
                dsDataset = db1.ExecuteDataSet(strSPName, oParm)
            Catch ex As Exception
                Return Nothing
            End Try

            If Not dsDataset Is Nothing Then
                If dsDataset.Tables(0).Rows.Count > 0 Then
                    Return dsDataset
                End If
            End If
        End If

        Return Nothing
    End Function
End Class
