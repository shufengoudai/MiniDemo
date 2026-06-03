Imports System

''' <summary>
''' 汎用列挙体定義
''' </summary>
Public Module modEnums

    ''' <summary>処理結果</summary>
    Public Enum enumResult As Integer
        Success = 0
        Fail = 1
        Cancel = 2
        Locked = 3
        DataEmpty = 4
        ExclusiveError = 5
    End Enum

    ''' <summary>データベースエラー種別</summary>
    Public Enum enumDbError As Integer
        None = 0
        Overlap = 1
        Locked = 2
        TimeOut = 3
        Other = 9
    End Enum

    ''' <summary>フィールド入力チェックエラー種別</summary>
    Public Enum enumFieldError As Integer
        None = 0
        Format = 1
        Range = 2
        Master = 3
        Other = 9
    End Enum

    ''' <summary>フィールドタイプ（フラグ）</summary>
    <Flags()>
    Public Enum enumFieldTypes As Integer
        None = 0
        Param = 1
        Key = 2
        Header = 4
        Detail = 8
        Other = 16
    End Enum

    ''' <summary>ファンクションキー</summary>
    Public Enum enumFunctionKey As Integer
        None = 0
        F1 = 1
        F2 = 2
        F3 = 3
        F4 = 4
        F5 = 5
        F6 = 6
        F7 = 7
        F8 = 8
        F9 = 9
        F10 = 10
        F11 = 11
        F12 = 12
    End Enum

    ''' <summary>メッセージ種別</summary>
    Public Enum enumMsgType As Integer
        msgNone = 0
        msgInformation = 1
        msgWarning = 2
        msgErrorOperation = 3
        msgErrorProcess = 4
        msgErrorSystem = 5
        msgConfirmInf = 11
        msgConfirmWrn = 12
        msgOkInf = 31
        msgOkWrn = 32
    End Enum

End Module
