Imports System
Imports Microsoft.VisualBasic
Imports System.Data

''' <summary>
''' データベースユーティリティ
''' SQL文字列のエスケープ処理等を提供する
''' </summary>
Public Class clsDbUtility

    ''' <summary>文字列値をSQL用にエスケープする</summary>
    Public Shared Function EditSqlString(p_value As String) As String
        If p_value Is Nothing Then
            Return "NULL"
        End If
        Return "'" & p_value.Replace("'", "''") & "'"
    End Function

    ''' <summary>日付値をSQL用にフォーマットする</summary>
    Public Shared Function EditSqlDateTime(p_value As Object) As String
        If p_value Is Nothing OrElse IsDBNull(p_value) Then
            Return "NULL"
        End If
        If TypeOf p_value Is Date Then
            Dim d As Date = CDate(p_value)
            Return String.Format("'{0:yyyy-MM-dd HH:mm:ss}'", d)
        End If
        Return EditSqlString(p_value.ToString())
    End Function

    ''' <summary>数値をSQL用にフォーマットする</summary>
    Public Shared Function EditSqlNumber(p_value As Object) As String
        If p_value Is Nothing OrElse IsDBNull(p_value) Then
            Return "NULL"
        End If
        Return p_value.ToString()
    End Function

    ''' <summary>SQLのUPDATE/DELETEにWHERE句が含まれるかチェックする</summary>
    Public Shared Function CheckWhereClause(p_sql As String) As Boolean
        If p_sql Is Nothing Then Return False
        Dim upper As String = p_sql.Replace(vbCrLf, " ").Replace(vbCr, " ").Replace(vbLf, " ").ToUpper().Trim()
        If upper.StartsWith("UPDATE") OrElse upper.StartsWith("DELETE") Then
            Return upper.Contains("WHERE ")
        End If
        Return True
    End Function

End Class
