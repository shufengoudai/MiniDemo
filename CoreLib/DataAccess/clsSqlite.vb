Imports System
Imports System.Data.SQLite
Imports System.Data.Common

''' <summary>
''' SQLite 実装クラス
''' </summary>
Friend Class clsSqliteImplement
    Inherits clsDbImplement

    Public Overrides ReadOnly Property Factory As DbProviderFactory
        Get
            Return SQLiteFactory.Instance
        End Get
    End Property

    Public Overrides Function MakeCommandObject(p_connection As DbConnection,
                                                Optional p_transaction As DbTransaction = Nothing) As DbCommand
        Dim cmd As SQLiteCommand = New SQLiteCommand()
        cmd.Connection = DirectCast(p_connection, SQLiteConnection)
        cmd.CommandTimeout = 30
        If p_transaction IsNot Nothing Then
            cmd.Transaction = DirectCast(p_transaction, SQLiteTransaction)
        End If
        Return cmd
    End Function

    Public Overrides Function MakeAdapterObject(p_connection As DbConnection,
                                                Optional p_transaction As DbTransaction = Nothing) As DbDataAdapter
        Dim adp As New SQLiteDataAdapter()
        adp.SelectCommand = DirectCast(MakeCommandObject(p_connection, p_transaction), SQLiteCommand)
        Return adp
    End Function

    Public Overrides Function GetDbException(p_ex As Exception) As clsDbException
        If TypeOf p_ex Is SQLiteException Then
            Dim se As SQLiteException = DirectCast(p_ex, SQLiteException)
            ' SQLite: 5 = database is locked, 6 = table is locked
            ' 19 = constraint violation (unique)
            Return New clsDbException(se.ErrorCode, se)
        End If
        Return Nothing
    End Function

End Class
