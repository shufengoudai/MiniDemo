Imports System

''' <summary>
''' データベース専用例外クラス
''' ネイティブエラー番号とエラー種別を保持する
''' </summary>
Public Class clsDbException
    Inherits ApplicationException

    Private _error_no As Integer
    Private _error_type As enumDbError

    Public ReadOnly Property ErrorNo As Integer
        Get
            Return _error_no
        End Get
    End Property

    Public ReadOnly Property ErrorType As enumDbError
        Get
            Return _error_type
        End Get
    End Property

    Public Sub New(p_error_no As Integer, p_inner As Exception)
        MyBase.New(p_inner.Message, p_inner)
        _error_no = p_error_no
        SetErrorType()
    End Sub

    Private Sub SetErrorType()
        ' SQLite: 5 = database is locked, 6 = table is locked, 19 = constraint violation
        Select Case _error_no
            Case 5, 6  ' SQLite lock
                _error_type = enumDbError.Locked
            Case 19  ' SQLite constraint
                _error_type = enumDbError.Overlap
            Case Else
                _error_type = enumDbError.Other
        End Select
    End Sub

End Class
