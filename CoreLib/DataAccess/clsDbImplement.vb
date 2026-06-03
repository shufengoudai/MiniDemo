Imports System
Imports System.Data.Common

''' <summary>
''' データベース実装の抽象基底クラス（Provider/Strategyパターン）
''' 各データベース製品ごとにサブクラスを作成する
''' </summary>
Public MustInherit Class clsDbImplement

    ''' <summary>DbProviderFactory（サブクラスで実装）</summary>
    Public MustOverride ReadOnly Property Factory() As DbProviderFactory

    ''' <summary>接続オブジェクトを生成する</summary>
    Public Overridable Function MakeConnectionObject(p_connection_string As String) As DbConnection
        Dim conn As DbConnection = Factory.CreateConnection()
        conn.ConnectionString = p_connection_string
        Return conn
    End Function

    ''' <summary>コマンドオブジェクトを生成する</summary>
    Public Overridable Function MakeCommandObject(p_connection As DbConnection,
                                                   Optional p_transaction As DbTransaction = Nothing) As DbCommand
        Dim cmd As DbCommand = Factory.CreateCommand()
        cmd.Connection = p_connection
        cmd.CommandTimeout = 30
        If p_transaction IsNot Nothing Then
            cmd.Transaction = p_transaction
        End If
        Return cmd
    End Function

    ''' <summary>アダプタオブジェクトを生成する</summary>
    Public Overridable Function MakeAdapterObject(p_connection As DbConnection,
                                                   Optional p_transaction As DbTransaction = Nothing) As DbDataAdapter
        Dim adp As DbDataAdapter = Factory.CreateDataAdapter()
        adp.SelectCommand = MakeCommandObject(p_connection, p_transaction)
        Return adp
    End Function

    ''' <summary>パラメータを生成する（名前+値）</summary>
    Public Overridable Function MakeParameter(p_name As String, p_value As Object) As DbParameter
        Dim param As DbParameter = Factory.CreateParameter()
        param.ParameterName = p_name
        param.Value = If(p_value, DBNull.Value)
        Return param
    End Function

    ''' <summary>パラメータを生成する（名前のみ）</summary>
    Public Overridable Function MakeParameter(p_name As String) As DbParameter
        Dim param As DbParameter = Factory.CreateParameter()
        param.ParameterName = p_name
        Return param
    End Function

    ''' <summary>ネイティブ例外を独自例外に変換する（サブクラスで実装）</summary>
    Public MustOverride Function GetDbException(p_ex As Exception) As clsDbException

End Class
