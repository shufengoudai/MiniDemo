Imports System
Imports System.Data
Imports System.Data.Common

''' <summary>
''' データベースコマンドのラッパークラス
''' パラメータ管理、SQL安全性チェック、エラーハンドリングを提供する
''' </summary>
Public Class clsDbCommand
    Implements IDisposable

    Private _impl As clsDbImplement
    Private _command As DbCommand
    Private _bl_silent As Boolean = False

    Friend Sub New(p_impl As clsDbImplement, p_connection As DbConnection, p_transaction As DbTransaction)
        _impl = p_impl
        _command = _impl.MakeCommandObject(p_connection, p_transaction)
    End Sub

    ''' <summary>SQL文の設定・取得</summary>
    Public Property SqlCommand As String
        Get
            Return _command.CommandText
        End Get
        Set(value As String)
            _command.CommandText = value
        End Set
    End Property

    ''' <summary>コマンドタイムアウト（秒）</summary>
    Public Property CommandTimeout As Integer
        Get
            Return _command.CommandTimeout
        End Get
        Set(value As Integer)
            _command.CommandTimeout = value
        End Set
    End Property

    ''' <summary>エラーダイアログを抑制するか</summary>
    Public Property BlSilent As Boolean
        Get
            Return _bl_silent
        End Get
        Set(value As Boolean)
            _bl_silent = value
        End Set
    End Property

    ''' <summary>パラメータコレクション</summary>
    Public ReadOnly Property Parameters As DbParameterCollection
        Get
            Return _command.Parameters
        End Get
    End Property

    ''' <summary>パラメータを生成して追加する（名前+値）</summary>
    Public Function CreateParameter(p_name As String, p_value As Object) As DbParameter
        Dim param As DbParameter = _impl.MakeParameter(p_name, p_value)
        _command.Parameters.Add(param)
        Return param
    End Function

    ''' <summary>パラメータを生成して追加する（名前のみ）</summary>
    Public Function CreateParameter(p_name As String) As DbParameter
        Dim param As DbParameter = _impl.MakeParameter(p_name)
        _command.Parameters.Add(param)
        Return param
    End Function

    ''' <summary>パラメータを設定する（既存なら更新、なければ追加）</summary>
    Public Sub SetParam(p_name As String, p_value As Object)
        For Each p As DbParameter In _command.Parameters
            If p.ParameterName = p_name Then
                p.Value = If(p_value, DBNull.Value)
                Return
            End If
        Next
        CreateParameter(p_name, p_value)
    End Sub

    ''' <summary>パラメータをクリアする</summary>
    Public Sub ClearParam()
        _command.Parameters.Clear()
    End Sub

    ''' <summary>非クエリSQLを実行する</summary>
    Public Function ExecuteNonQuery() As Integer
        Try
            Return _command.ExecuteNonQuery()
        Catch ex As Exception
            Dim dbex As clsDbException = _impl.GetDbException(ex)
            If dbex IsNot Nothing Then
                Throw dbex
            End If
            Throw
        End Try
    End Function

    ''' <summary>非クエリSQLを実行する（SQL文指定）</summary>
    Public Function ExecuteNonQuery(p_sql As String) As Integer
        SqlCommand = p_sql
        Return ExecuteNonQuery()
    End Function

    ''' <summary>データリーダーを取得する</summary>
    Public Function ExecuteReader() As IDataReader
        Try
            Return _command.ExecuteReader()
        Catch ex As Exception
            Dim dbex As clsDbException = _impl.GetDbException(ex)
            If dbex IsNot Nothing Then
                Throw dbex
            End If
            Throw
        End Try
    End Function

    ''' <summary>データリーダーを取得する（SQL文指定）</summary>
    Public Function ExecuteReader(p_sql As String) As IDataReader
        SqlCommand = p_sql
        Return ExecuteReader()
    End Function

    ''' <summary>スカラー値を取得する</summary>
    Public Function ExecuteScalar() As Object
        Try
            Return _command.ExecuteScalar()
        Catch ex As Exception
            Dim dbex As clsDbException = _impl.GetDbException(ex)
            If dbex IsNot Nothing Then
                Throw dbex
            End If
            Throw
        End Try
    End Function

#Region "IDisposable Support"
    Private disposed As Boolean = False

    Protected Overridable Sub Dispose(disposing As Boolean)
        If Not disposed Then
            If disposing Then
                If _command IsNot Nothing Then
                    _command.Dispose()
                    _command = Nothing
                End If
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
