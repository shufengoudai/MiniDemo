Imports System

''' <summary>
''' データベースコントロール（static ファクトリクラス）
''' 接続タイプに応じたclsDatabaseインスタンスを生成する
''' </summary>
Public NotInheritable Class clsDbControl

    ' インスタンス化禁止
    Private Sub New()
    End Sub

    Public Const CG_CONNECT_TYPE_SQLITE As String = "SQLITE"

    ''' <summary>
    ''' データベースインスタンスを生成する
    ''' App.configのConnectionType設定に基づく
    ''' </summary>
    Public Shared Function GetDatabase() As clsDatabase
        Dim connType As String = System.Configuration.ConfigurationManager.AppSettings("ConnectionType")
        If String.IsNullOrEmpty(connType) Then
            connType = CG_CONNECT_TYPE_SQLITE
        End If
        Return GetDatabase(connType)
    End Function

    ''' <summary>
    ''' データベースインスタンスを生成する（接続タイプ指定）
    ''' </summary>
    Public Shared Function GetDatabase(p_connection_type As String) As clsDatabase
        Dim impl As clsDbImplement

        Select Case p_connection_type.ToUpper()
            Case CG_CONNECT_TYPE_SQLITE
                impl = New clsSqliteImplement()
            Case Else
                Throw New NotSupportedException("サポートされていない接続タイプ: " & p_connection_type)
        End Select

        Return New clsDatabase(impl)
    End Function

End Class
