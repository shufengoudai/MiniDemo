Imports System
Imports System.Text
Imports System.Data
Imports System.Collections.Generic
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 通知書データアクセスクラス
''' DB読み書き、ステータス更新等を担当する
''' SQLite版（初回起動時にテーブル自動作成）
''' </summary>
Public Class clsNoticeDataAccess

    ''' <summary>初回起動時のDB初期化</summary>
    Public Function InitializeDatabase() As enumResult
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                ' テーブル存在チェック
                Dim cnt As Integer = 0
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='TMGR_NOTICE'"
                    cnt = CInt(cmd.ExecuteScalar())
                End Using

                If cnt = 0 Then
                    ' テーブル作成
                    db.ExecuteNonQuery("CREATE TABLE TMGR_NOTICE (" &
                        "NC_NOTICE TEXT PRIMARY KEY, CD_NOTICE TEXT NOT NULL, " &
                        "CT_SEND_TO TEXT DEFAULT '01', CD_SEND_TO_1 TEXT DEFAULT '', CD_SEND_TO_2 TEXT DEFAULT '', " &
                        "NM_SEND_TO TEXT DEFAULT '', AD_SEND_TO TEXT DEFAULT '', DT_SEND TEXT DEFAULT '', " &
                        "CT_PRINT_STATUS TEXT DEFAULT '0', DT_PRINT TEXT DEFAULT '', " &
                        "CT_SEND_STATUS TEXT DEFAULT '0', DT_SEND_DONE TEXT DEFAULT '', " &
                        "NT_REMARK TEXT DEFAULT '', FL_DELETE TEXT DEFAULT '0', " &
                        "DT_ENTRY TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), " &
                        "ID_ENTRY TEXT DEFAULT '', " &
                        "DT_UPDATE TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), " &
                        "ID_UPDATE TEXT DEFAULT '')", True)

                    db.ExecuteNonQuery("CREATE TABLE TMGR_NOTICE_DTL (" &
                        "NC_NOTICE TEXT NOT NULL, NO_SEQ INTEGER NOT NULL, " &
                        "NM_ITEM TEXT DEFAULT '', QT_AMOUNT REAL DEFAULT 0, " &
                        "CT_UNIT TEXT DEFAULT '', NT_REMARK TEXT DEFAULT '', " &
                        "PRIMARY KEY (NC_NOTICE, NO_SEQ), " &
                        "FOREIGN KEY (NC_NOTICE) REFERENCES TMGR_NOTICE(NC_NOTICE) ON DELETE CASCADE)", True)
                End If

                Return enumResult.Success
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("InitializeDatabase Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 通知書一覧を検索する
    ''' </summary>
    Public Function ReadNoticeList(p_param As udcSeekParameter, p_results As List(Of clsHdrNotice)) As enumResult
        Dim l_sql As New StringBuilder()

        l_sql.AppendLine("SELECT")
        l_sql.AppendLine("  H.NC_NOTICE, H.CD_NOTICE, H.CT_SEND_TO,")
        l_sql.AppendLine("  H.CD_SEND_TO_1, H.NM_SEND_TO, H.AD_SEND_TO,")
        l_sql.AppendLine("  H.DT_SEND, H.CT_PRINT_STATUS, H.CT_SEND_STATUS,")
        l_sql.AppendLine("  H.FL_DELETE, H.DT_ENTRY, H.ID_ENTRY")
        l_sql.AppendLine("FROM TMGR_NOTICE H")

        ' WHERE句構築
        Dim l_where As New StringBuilder()
        If Not String.IsNullOrEmpty(p_param.CdNotice) Then
            l_where.AppendFormat(" AND H.CD_NOTICE = {0}", clsDbUtility.EditSqlString(p_param.CdNotice))
        End If
        If Not String.IsNullOrEmpty(p_param.NcNoticeFrom) Then
            l_where.AppendFormat(" AND H.NC_NOTICE >= {0}", clsDbUtility.EditSqlString(p_param.NcNoticeFrom))
        End If
        If Not String.IsNullOrEmpty(p_param.NcNoticeTo) Then
            l_where.AppendFormat(" AND H.NC_NOTICE <= {0}", clsDbUtility.EditSqlString(p_param.NcNoticeTo))
        End If
        If Not String.IsNullOrEmpty(p_param.CtSendTo) Then
            l_where.AppendFormat(" AND H.CT_SEND_TO = {0}", clsDbUtility.EditSqlString(p_param.CtSendTo))
        End If
        If Not String.IsNullOrEmpty(p_param.NmSendTo) Then
            l_where.AppendFormat(" AND H.NM_SEND_TO LIKE {0}", clsDbUtility.EditSqlString("%" & p_param.NmSendTo & "%"))
        End If
        If Not String.IsNullOrEmpty(p_param.CtPrintStatus) Then
            l_where.AppendFormat(" AND H.CT_PRINT_STATUS = {0}", clsDbUtility.EditSqlString(p_param.CtPrintStatus))
        End If
        If Not String.IsNullOrEmpty(p_param.DtEntryFrom) Then
            l_where.AppendFormat(" AND H.DT_ENTRY >= {0}", clsDbUtility.EditSqlString(p_param.DtEntryFrom))
        End If
        If Not String.IsNullOrEmpty(p_param.DtEntryTo) Then
            l_where.AppendFormat(" AND H.DT_ENTRY < {0}", clsDbUtility.EditSqlString(CDate(p_param.DtEntryTo).AddDays(1).ToString("yyyy-MM-dd")))
        End If
        If Not p_param.BlShowDelete Then
            l_where.Append(" AND H.FL_DELETE = '0'")
        End If

        If l_where.Length > 0 Then
            l_sql.AppendLine("WHERE 1=1 " & l_where.ToString())
        End If

        l_sql.AppendLine("ORDER BY H.NC_NOTICE ASC")

        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = l_sql.ToString()
                    Using reader As IDataReader = cmd.ExecuteReader()
                        Do While reader.Read()
                            Dim row As New clsHdrNotice()
                            row.NcNotice = If(IsDBNull(reader("NC_NOTICE")), "", reader("NC_NOTICE").ToString())
                            row.CdNotice = If(IsDBNull(reader("CD_NOTICE")), "", reader("CD_NOTICE").ToString())
                            row.CtSendTo = If(IsDBNull(reader("CT_SEND_TO")), "", reader("CT_SEND_TO").ToString())
                            row.CdSendTo1 = If(IsDBNull(reader("CD_SEND_TO_1")), "", reader("CD_SEND_TO_1").ToString())
                            row.NmSendTo = If(IsDBNull(reader("NM_SEND_TO")), "", reader("NM_SEND_TO").ToString())
                            row.AdSendTo = If(IsDBNull(reader("AD_SEND_TO")), "", reader("AD_SEND_TO").ToString())
                            row.DtSend = If(IsDBNull(reader("DT_SEND")), "", reader("DT_SEND").ToString())
                            row.CtPrintStatus = If(IsDBNull(reader("CT_PRINT_STATUS")), "0", reader("CT_PRINT_STATUS").ToString())
                            row.CtSendStatus = If(IsDBNull(reader("CT_SEND_STATUS")), "0", reader("CT_SEND_STATUS").ToString())
                            row.FlDelete = If(IsDBNull(reader("FL_DELETE")), "0", reader("FL_DELETE").ToString())
                            row.DtEntry = If(IsDBNull(reader("DT_ENTRY")), "", reader("DT_ENTRY").ToString())
                            row.IdEntry = If(IsDBNull(reader("ID_ENTRY")), "", reader("ID_ENTRY").ToString())
                            p_results.Add(row)
                        Loop
                    End Using
                End Using
                Return enumResult.Success
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("ReadNoticeList Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 通知書を1件読み込む（ヘッダ＋明細）
    ''' </summary>
    Public Function ReadNotice(p_nc_notice As String, p_udc As udcNotice) As enumResult
        Dim sqlH As String = "SELECT * FROM TMGR_NOTICE WHERE NC_NOTICE = " & clsDbUtility.EditSqlString(p_nc_notice)

        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = sqlH
                    Using reader As IDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            With p_udc.Header
                                .NcNotice = reader("NC_NOTICE").ToString()
                                .CdNotice = reader("CD_NOTICE").ToString()
                                .CtSendTo = reader("CT_SEND_TO").ToString()
                                .CdSendTo1 = reader("CD_SEND_TO_1").ToString()
                                .CdSendTo2 = reader("CD_SEND_TO_2").ToString()
                                .NmSendTo = reader("NM_SEND_TO").ToString()
                                .AdSendTo = reader("AD_SEND_TO").ToString()
                                .DtSend = reader("DT_SEND").ToString()
                                .CtPrintStatus = reader("CT_PRINT_STATUS").ToString()
                                .DtPrint = reader("DT_PRINT").ToString()
                                .CtSendStatus = reader("CT_SEND_STATUS").ToString()
                                .DtSendDone = reader("DT_SEND_DONE").ToString()
                                .NtRemark = reader("NT_REMARK").ToString()
                                .FlDelete = reader("FL_DELETE").ToString()
                                .DtEntry = reader("DT_ENTRY").ToString()
                                .IdEntry = reader("ID_ENTRY").ToString()
                            End With
                        Else
                            Return enumResult.DataEmpty
                        End If
                    End Using
                End Using

                ' 明細読込
                Dim sqlD As String = "SELECT * FROM TMGR_NOTICE_DTL WHERE NC_NOTICE = " & clsDbUtility.EditSqlString(p_nc_notice) & " ORDER BY NO_SEQ"
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = sqlD
                    Using reader As IDataReader = cmd.ExecuteReader()
                        Do While reader.Read()
                            Dim dtl As New clsDtlNotice()
                            dtl.NcNotice = reader("NC_NOTICE").ToString()
                            dtl.NoSeq = CInt(reader("NO_SEQ"))
                            dtl.NmItem = reader("NM_ITEM").ToString()
                            dtl.QtAmount = CDec(reader("QT_AMOUNT"))
                            dtl.CtUnit = reader("CT_UNIT").ToString()
                            dtl.NtRemark = reader("NT_REMARK").ToString()
                            p_udc.Details.Add(dtl)
                        Loop
                    End Using
                End Using

                Return enumResult.Success
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("ReadNotice Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 通知書を新規作成する
    ''' </summary>
    Public Function CreateNotice(p_udc As udcNotice) As enumResult
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                db.BeginTrans()

                ' ヘッダINSERT
                Dim sqlH As New StringBuilder()
                sqlH.AppendLine("INSERT INTO TMGR_NOTICE (")
                sqlH.AppendLine("  NC_NOTICE, CD_NOTICE, CT_SEND_TO, CD_SEND_TO_1, CD_SEND_TO_2,")
                sqlH.AppendLine("  NM_SEND_TO, AD_SEND_TO, DT_SEND, CT_PRINT_STATUS, CT_SEND_STATUS,")
                sqlH.AppendLine("  NT_REMARK, FL_DELETE, DT_ENTRY, ID_ENTRY, DT_UPDATE, ID_UPDATE)")
                sqlH.AppendLine("VALUES (")
                sqlH.AppendFormat("  {0}, {1}, {2}, {3}, {4},", _
                    clsDbUtility.EditSqlString(p_udc.Header.NcNotice), _
                    clsDbUtility.EditSqlString(p_udc.Header.CdNotice), _
                    clsDbUtility.EditSqlString(p_udc.Header.CtSendTo), _
                    clsDbUtility.EditSqlString(p_udc.Header.CdSendTo1), _
                    clsDbUtility.EditSqlString(p_udc.Header.CdSendTo2))
                sqlH.AppendFormat("  {0}, {1}, {2}, '0', '0',", _
                    clsDbUtility.EditSqlString(p_udc.Header.NmSendTo), _
                    clsDbUtility.EditSqlString(p_udc.Header.AdSendTo), _
                    clsDbUtility.EditSqlString(p_udc.Header.DtSend))
                sqlH.AppendFormat("  {0}, '0', strftime('%Y-%m-%d %H:%M:%S','now','localtime'), {1}, strftime('%Y-%m-%d %H:%M:%S','now','localtime'), {2})", _
                    clsDbUtility.EditSqlString(p_udc.Header.NtRemark), _
                    clsDbUtility.EditSqlString(p_udc.Header.IdEntry), _
                    clsDbUtility.EditSqlString(p_udc.Header.IdEntry))

                db.ExecuteNonQuery(sqlH.ToString(), True)

                ' 明細INSERT
                For Each dtl As clsDtlNotice In p_udc.Details
                    Dim sqlD As New StringBuilder()
                    sqlD.AppendLine("INSERT INTO TMGR_NOTICE_DTL (")
                    sqlD.AppendLine("  NC_NOTICE, NO_SEQ, NM_ITEM, QT_AMOUNT, CT_UNIT, NT_REMARK)")
                    sqlD.AppendLine("VALUES (")
                    sqlD.AppendFormat("  {0}, {1}, {2}, {3}, {4}, {5})", _
                        clsDbUtility.EditSqlString(dtl.NcNotice), _
                        dtl.NoSeq.ToString(), _
                        clsDbUtility.EditSqlString(dtl.NmItem), _
                        clsDbUtility.EditSqlNumber(dtl.QtAmount), _
                        clsDbUtility.EditSqlString(dtl.CtUnit), _
                        clsDbUtility.EditSqlString(dtl.NtRemark))
                    db.ExecuteNonQuery(sqlD.ToString(), True)
                Next

                db.CommitTrans()
                Return enumResult.Success
            Catch ex As clsDbException
                Try : db.RollbackTrans() : Catch : End Try
                If ex.ErrorType = enumDbError.Overlap Then
                    Return enumResult.ExclusiveError
                End If
                Return enumResult.Fail
            Catch ex As Exception
                Try : db.RollbackTrans() : Catch : End Try
                System.Diagnostics.Debug.WriteLine("CreateNotice Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 通知書を更新する
    ''' </summary>
    Public Function UpdateNotice(p_udc As udcNotice, p_original As udcNotice) As enumResult
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                db.BeginTrans()

                ' ヘッダUPDATE
                Dim sqlH As New StringBuilder()
                sqlH.AppendLine("UPDATE TMGR_NOTICE SET")
                sqlH.AppendFormat("  NM_SEND_TO = {0},", clsDbUtility.EditSqlString(p_udc.Header.NmSendTo))
                sqlH.AppendFormat("  AD_SEND_TO = {0},", clsDbUtility.EditSqlString(p_udc.Header.AdSendTo))
                sqlH.AppendFormat("  DT_SEND = {0},", clsDbUtility.EditSqlString(p_udc.Header.DtSend))
                sqlH.AppendFormat("  NT_REMARK = {0},", clsDbUtility.EditSqlString(p_udc.Header.NtRemark))
                sqlH.AppendFormat("  FL_DELETE = {0},", clsDbUtility.EditSqlString(p_udc.Header.FlDelete))
                sqlH.AppendLine("  DT_UPDATE = strftime('%Y-%m-%d %H:%M:%S','now','localtime'), ID_UPDATE = 'DEMO'")
                sqlH.AppendFormat("WHERE NC_NOTICE = {0}", clsDbUtility.EditSqlString(p_udc.Header.NcNotice))

                db.ExecuteNonQuery(sqlH.ToString(), True)

                ' 明細DELETE + INSERT（削除再挿入方式）
                Dim sqlDel As String = "DELETE FROM TMGR_NOTICE_DTL WHERE NC_NOTICE = " & clsDbUtility.EditSqlString(p_udc.Header.NcNotice)
                db.ExecuteNonQuery(sqlDel, True)

                For Each dtl As clsDtlNotice In p_udc.Details
                    Dim sqlD As New StringBuilder()
                    sqlD.AppendLine("INSERT INTO TMGR_NOTICE_DTL (")
                    sqlD.AppendLine("  NC_NOTICE, NO_SEQ, NM_ITEM, QT_AMOUNT, CT_UNIT, NT_REMARK)")
                    sqlD.AppendLine("VALUES (")
                    sqlD.AppendFormat("  {0}, {1}, {2}, {3}, {4}, {5})", _
                        clsDbUtility.EditSqlString(dtl.NcNotice), _
                        dtl.NoSeq.ToString(), _
                        clsDbUtility.EditSqlString(dtl.NmItem), _
                        clsDbUtility.EditSqlNumber(dtl.QtAmount), _
                        clsDbUtility.EditSqlString(dtl.CtUnit), _
                        clsDbUtility.EditSqlString(dtl.NtRemark))
                    db.ExecuteNonQuery(sqlD.ToString(), True)
                Next

                db.CommitTrans()
                Return enumResult.Success
            Catch ex As clsDbException
                Try : db.RollbackTrans() : Catch : End Try
                Return enumResult.Fail
            Catch ex As Exception
                Try : db.RollbackTrans() : Catch : End Try
                System.Diagnostics.Debug.WriteLine("UpdateNotice Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 印刷ステータスを一括更新する
    ''' </summary>
    Public Function ChangePrintStatus(p_nc_list As IList(Of String), p_status As String) As enumResult
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                db.BeginTrans()

                For Each nc As String In p_nc_list
                    ' ステータス更新
                    Dim sqlUpd As String = String.Format(
                        "UPDATE TMGR_NOTICE SET CT_PRINT_STATUS = {0}, DT_PRINT = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE NC_NOTICE = {1}",
                        clsDbUtility.EditSqlString(p_status), clsDbUtility.EditSqlString(nc))
                    db.ExecuteNonQuery(sqlUpd, True)
                Next

                db.CommitTrans()
                Return enumResult.Success
            Catch ex As Exception
                Try : db.RollbackTrans() : Catch : End Try
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 次の通知番号を取得する
    ''' </summary>
    Public Function GetNextNoticeNo() As String
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return "0000000001"
            Try
                Dim sql As String = "SELECT PRINTF('%010d', COALESCE(MAX(CAST(NC_NOTICE AS INTEGER)),0)+1) FROM TMGR_NOTICE"
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = sql
                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        Return result.ToString()
                    End If
                End Using
                Return "0000000001"
            Catch ex As Exception
                Return "0000000001"
            Finally
                db.Close()
            End Try
        End Using
    End Function

End Class
