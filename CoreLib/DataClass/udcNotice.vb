Imports System
Imports System.Collections.Generic

Namespace DataClass
    ''' <summary>
    ''' 検索パラメータクラス
    ''' </summary>
    Public Class udcSeekParameter

        ''' <summary>通知番号 FROM</summary>
        Public NcNoticeFrom As String = ""

        ''' <summary>通知番号 TO</summary>
        Public NcNoticeTo As String = ""

        ''' <summary>通知コード</summary>
        Public CdNotice As String = ""

        ''' <summary>送付先区分</summary>
        Public CtSendTo As String = ""

        ''' <summary>送付先名称</summary>
        Public NmSendTo As String = ""

        ''' <summary>印刷状態</summary>
        Public CtPrintStatus As String = ""

        ''' <summary>発送状態</summary>
        Public CtSendStatus As String = ""

        ''' <summary>削除フラグ表示フラグ</summary>
        Public BlShowDelete As Boolean = False

        ''' <summary>登録日 FROM</summary>
        Public DtEntryFrom As String = ""

        ''' <summary>登録日 TO</summary>
        Public DtEntryTo As String = ""

    End Class

    ''' <summary>
    ''' 通知書ヘッダレコード
    ''' </summary>
    Public Class clsHdrNotice

        ''' <summary>通知番号（PK）</summary>
        Public NcNotice As String = ""

        ''' <summary>通知コード</summary>
        Public CdNotice As String = ""

        ''' <summary>送付先区分</summary>
        Public CtSendTo As String = ""

        ''' <summary>送付先コード 1</summary>
        Public CdSendTo1 As String = ""

        ''' <summary>送付先コード 2</summary>
        Public CdSendTo2 As String = ""

        ''' <summary>送付先名称</summary>
        Public NmSendTo As String = ""

        ''' <summary>送付先住所</summary>
        Public AdSendTo As String = ""

        ''' <summary>送付日</summary>
        Public DtSend As String = ""

        ''' <summary>印刷ステータス</summary>
        Public CtPrintStatus As String = "0"

        ''' <summary>印刷日時</summary>
        Public DtPrint As String = ""

        ''' <summary>発送ステータス</summary>
        Public CtSendStatus As String = "0"

        ''' <summary>発送日時</summary>
        Public DtSendDone As String = ""

        ''' <summary>備考</summary>
        Public NtRemark As String = ""

        ''' <summary>削除フラグ</summary>
        Public FlDelete As String = "0"

        ''' <summary>登録日時</summary>
        Public DtEntry As String = ""

        ''' <summary>登録者</summary>
        Public IdEntry As String = ""

        ''' <summary>更新日時</summary>
        Public DtUpdate As String = ""

        ''' <summary>更新者</summary>
        Public IdUpdate As String = ""

    End Class

    ''' <summary>
    ''' 通知書明細レコード
    ''' </summary>
    Public Class clsDtlNotice

        ''' <summary>通知番号</summary>
        Public NcNotice As String = ""

        ''' <summary>行番号</summary>
        Public NoSeq As Integer = 0

        ''' <summary>項目名</summary>
        Public NmItem As String = ""

        ''' <summary>数量</summary>
        Public QtAmount As Decimal = 0

        ''' <summary>単位</summary>
        Public CtUnit As String = ""

        ''' <summary>備考</summary>
        Public NtRemark As String = ""

    End Class

    ''' <summary>
    ''' 通知書データクラス（ヘッダ＋明細）
    ''' </summary>
    Public Class udcNotice

        ''' <summary>ヘッダレコード</summary>
        Public Header As New clsHdrNotice()

        ''' <summary>明細レコードリスト</summary>
        Public Details As New List(Of clsDtlNotice)()

    End Class

    ''' <summary>
    ''' 発送単位データクラス（ヘッダ＋明細）
    ''' </summary>
    Public Class udcSOOperation
        ''' <summary>発送単位 ID</summary>
        Public Property NcSO As String = ""

        ''' <summary>発送単位名</summary>
        Public Property NmSO As String = ""

        ''' <summary>送付先区分</summary>
        Public Property CtSendTo As String = ""

        ''' <summary>送付先コード 1</summary>
        Public Property CdSendTo1 As String = ""

        ''' <summary>送付先コード 2</summary>
        Public Property CdSendTo2 As String = ""

        ''' <summary>送付先名称</summary>
        Public Property NmSendTo As String = ""

        ''' <summary>送付先住所</summary>
        Public Property AdSendTo As String = ""

        ''' <summary>発送日</summary>
        Public Property DtSend As String = ""

        ''' <summary>印刷状態</summary>
        Public Property CtPrintStatus As String = "0"

        ''' <summary>印刷日時</summary>
        Public Property DtPrint As String = ""

        ''' <summary>発送状態</summary>
        Public Property CtSendStatus As String = "0"

        ''' <summary>発送日時</summary>
        Public Property DtSendDone As String = ""

        ''' <summary>備考</summary>
        Public Property NtRemark As String = ""

        ''' <summary>削除フラグ</summary>
        Public Property FlDelete As String = "0"

        ''' <summary>登録日時</summary>
        Public Property DtEntry As String = ""

        ''' <summary>登録者</summary>
        Public Property IdEntry As String = ""

        ''' <summary>更新日時</summary>
        Public Property DtUpdate As String = ""

        ''' <summary>更新者</summary>
        Public Property IdUpdate As String = ""

        ''' <summary>明細リスト</summary>
        Public Property Details As New List(Of DtlSOOperation)()

        ''' <summary>通知番号リスト</summary>
        Public Property NoticeList As New List(Of String)()

        ''' <summary>
        ''' 発送単位明細レコード
        ''' </summary>
        Public Class DtlSOOperation
            ''' <summary>発送単位 ID</summary>
            Public Property NcSO As String = ""

            ''' <summary>行番号</summary>
            Public Property NoSeq As Integer = 0

            ''' <summary>通知番号</summary>
            Public Property NcNotice As String = ""

            ''' <summary>備考</summary>
            Public Property NtRemark As String = ""
        End Class
    End Class

    ''' <summary>
    ''' 発送単位検索パラメータ
    ''' </summary>
    Public Class udcSeekParameterSO
        ''' <summary>発送単位 ID From</summary>
        Public Property NcSOFrom As String = ""

        ''' <summary>発送単位 ID To</summary>
        Public Property NcSOTo As String = ""

        ''' <summary>発送単位名</summary>
        Public Property NmSO As String = ""

        ''' <summary>送付先区分</summary>
        Public Property CtSendTo As String = ""

        ''' <summary>送付先名称</summary>
        Public Property NmSendTo As String = ""

        ''' <summary>発送日 From</summary>
        Public Property DtSendFrom As String = ""

        ''' <summary>発送日 To</summary>
        Public Property DtSendTo As String = ""

        ''' <summary>印刷状態</summary>
        Public Property CtPrintStatus As String = ""

        ''' <summary>発送状態</summary>
        Public Property CtSendStatus As String = ""

        ''' <summary>削除フラグ表示フラグ</summary>
        Public Property BlShowDelete As Boolean = False
    End Class

    ''' <summary>
    ''' 発送単位作成条件
    ''' </summary>
    Public Class udcCreateSOCondition
        ''' <summary>印刷状態指定（デフォルト：印刷済のみ）</summary>
        Public Property CtPrintStatus As String = "1"

        ''' <summary>発送日指定（未設定の場合は当日）</summary>
        Public Property DtSend As String = ""

        ''' <summary>登録者 ID</summary>
        Public Property IdEntry As String = "BATCH"
    End Class
End Namespace
