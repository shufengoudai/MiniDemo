Imports System
Imports System.Data
Imports System.Data.Common

''' <summary>
''' データベース接続・トランザクション管理クラス
''' Provider/Strategyパターンにより各DB製品に対応する
''' </summary>
Public Class clsDatabase
    Implements IDisposable

    Private _impl As clsDbImplement
    Private _connection As DbConnection
    Private _transaction As DbTransaction

    Friend Sub New(p_impl As clsDbImplement)
        _impl = p_impl
    End Sub

    ''' <summary>接続中かどうか</summary>
    Public ReadOnly Property BlConnected As Boolean
        Get
            Return _connection IsNot Nothing AndAlso _connection.State = ConnectionState.Open
        End Get
    End Property

    ''' <summary>トランザクション中かどうか</summary>
    Public ReadOnly Property BlInTrans As Boolean
        Get
            Return _transaction IsNot Nothing
        End Get
    End Property

    ''' <summary>接続オブジェクト</summary>
    Public ReadOnly Property DbConnectionObject As DbConnection
        Get
            Return _connection
        End Get
    End Property

    ''' <summary>トランザクションオブジェクト</summary>
    Public ReadOnly Property DbTransactionObject As DbTransaction
        Get
            Return _transaction
        End Get
    End Property

    ''' <summary>接続を開く（App.configの接続文字列を使用）</summary>
    Public Function Open() As enumResult
        Return Open(GetDefaultConnectionString())
    End Function

    ''' <summary>接続を開く（接続文字列指定）</summary>
    Public Function Open(p_connection_string As String) As enumResult
        Try
            _connection = _impl.MakeConnectionObject(p_connection_string)
            _connection.Open()
            Return enumResult.Success
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("DB接続エラー: " & ex.Message)
            Return enumResult.Fail
        End Try
    End Function

    ''' <summary>接続を閉じる</summary>
    Public Sub Close()
        If _transaction IsNot Nothing Then
            Try
                _transaction.Rollback()
            Catch
            End Try
            _transaction = Nothing
        End If
        If _connection IsNot Nothing Then
            If _connection.State = ConnectionState.Open Then
                _connection.Close()
            End If
            _connection.Dispose()
            _connection = Nothing
        End If
    End Sub

    ''' <summary>トランザクションを開始する</summary>
    Public Sub BeginTrans()
        If Not BlConnected Then Throw New InvalidOperationException("データベースに接続されていません。")
        If BlInTrans Then Throw New InvalidOperationException("すでにトランザクション中です。")
        _transaction = _connection.BeginTransaction()
    End Sub

    ''' <summary>トランザクションをコミットする</summary>
    Public Sub CommitTrans()
        If Not BlInTrans Then Throw New InvalidOperationException("トランザクションが開始されていません。")
        _transaction.Commit()
        _transaction.Dispose()
        _transaction = Nothing
    End Sub

    ''' <summary>トランザクションをロールバックする</summary>
    Public Sub RollbackTrans()
        If Not BlInTrans Then Throw New InvalidOperationException("トランザクションが開始されていません。")
        _transaction.Rollback()
        _transaction.Dispose()
        _transaction = Nothing
    End Sub

    ''' <summary>コマンドオブジェクトを生成する</summary>
    Public Function CreateCommand() As clsDbCommand
        Return New clsDbCommand(_impl, _connection, _transaction)
    End Function

    ''' <summary>非クエリSQLを直接実行する</summary>
    Public Function ExecuteNonQuery(p_sql As String, Optional p_silent As Boolean = False) As Integer
        Using cmd As clsDbCommand = CreateCommand()
            cmd.BlSilent = p_silent
            Return cmd.ExecuteNonQuery(p_sql)
        End Using
    End Function

    ''' <summary>SELECT結果をDataTableに取得する</summary>
    Public Function Fill(p_sql As String, p_table As DataTable) As Integer
        Using adp As DbDataAdapter = _impl.MakeAdapterObject(_connection, _transaction)
            adp.SelectCommand.CommandText = p_sql
            Return adp.Fill(p_table)
        End Using
    End Function

    ''' <summary>App.configからデフォルト接続文字列を取得する</summary>
    Private Shared Function GetDefaultConnectionString() As String
        Dim connStr As String = System.Configuration.ConfigurationManager.AppSettings("ConnectionString")
        If String.IsNullOrEmpty(connStr) Then
            ' SQLite フォールバック: カレントディレクトリにDBファイル
            connStr = "Data Source=Data\MiniDemo.db;Version=3;"
        End If
        Return connStr
    End Function

#Region "IDisposable Support"
    Private disposed As Boolean = False

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not disposed Then
            If disposing Then
                Close()
            End If
        End If
        disposed = True
    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        Dispose(True)
        GC.SuppressFinalize(Me)
    End Sub
#End Region

End Class
