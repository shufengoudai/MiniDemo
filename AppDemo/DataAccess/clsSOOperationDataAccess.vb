Imports System
Imports System.Data
Imports System.Text
Imports System.Collections.Generic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 発送単位データアクセスクラス
''' 発送単位の DB 読み書き、発送単位一括作成を担当する
''' </summary>
Public Class clsSOOperationDataAccess
    ''' <summary>
    ''' 発送単位テーブル初期化
    ''' </summary>
    Public Function InitializeDatabase() As enumResult
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                ' 発送単位テーブル存在チェック
                Dim cnt As Integer = 0
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='TMGR_SO_OPERATION'"
                    cnt = Convert.ToInt32(cmd.ExecuteScalar())
                End Using

                If cnt = 0 Then
                    ' 発送単位テーブル作成
                    db.ExecuteNonQuery("CREATE TABLE TMGR_SO_OPERATION (" +
                        "NC_SO TEXT PRIMARY KEY, NM_SO TEXT DEFAULT '', " +
                        "CT_SEND_TO TEXT DEFAULT '01', CD_SEND_TO_1 TEXT DEFAULT '', CD_SEND_TO_2 TEXT DEFAULT '', " +
                        "NM_SEND_TO TEXT DEFAULT '', AD_SEND_TO TEXT DEFAULT '', DT_SEND TEXT DEFAULT '', " +
                        "CT_PRINT_STATUS TEXT DEFAULT '0', DT_PRINT TEXT DEFAULT '', " +
                        "CT_SEND_STATUS TEXT DEFAULT '0', DT_SEND_DONE TEXT DEFAULT '', " +
                        "NT_REMARK TEXT DEFAULT '', FL_DELETE TEXT DEFAULT '0', " +
                        "DT_ENTRY TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), " +
                        "ID_ENTRY TEXT DEFAULT '', " +
                        "DT_UPDATE TEXT DEFAULT (strftime('%Y-%m-%d %H:%M:%S','now','localtime')), " +
                        "ID_UPDATE TEXT DEFAULT '')", True)

                    ' 発送単位明細テーブル作成
                    db.ExecuteNonQuery("CREATE TABLE TMGR_SO_OPERATION_DTL (" +
                        "NC_SO TEXT NOT NULL, NO_SEQ INTEGER NOT NULL, " +
                        "NC_NOTICE TEXT NOT NULL, NT_REMARK TEXT DEFAULT '', " +
                        "PRIMARY KEY (NC_SO, NO_SEQ), " +
                        "FOREIGN KEY (NC_SO) REFERENCES TMGR_SO_OPERATION(NC_SO) ON DELETE CASCADE)", True)

                    ' 通知書テーブルに発送単位 ID カラムを追加
                    Try
                        db.ExecuteNonQuery("ALTER TABLE TMGR_NOTICE ADD COLUMN NC_SO TEXT DEFAULT ''", True)
                    Catch
                        ' カラムが既に存在する場合は無視
                    End Try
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
    ''' 発送単位一覧を検索する
    ''' </summary>
    Public Function ReadSOOperationList(p_param As udcSeekParameterSO, p_results As List(Of udcSOOperation)) As enumResult
        Dim l_sql As New StringBuilder()

        l_sql.AppendLine("SELECT")
        l_sql.AppendLine("  H.NC_SO, H.NM_SO, H.CT_SEND_TO,")
        l_sql.AppendLine("  H.CD_SEND_TO_1, H.NM_SEND_TO, H.AD_SEND_TO,")
        l_sql.AppendLine("  H.DT_SEND, H.CT_PRINT_STATUS, H.CT_SEND_STATUS,")
        l_sql.AppendLine("  H.FL_DELETE, H.DT_ENTRY, H.ID_ENTRY")
        l_sql.AppendLine("FROM TMGR_SO_OPERATION H")

        ' WHERE 句構築
        Dim l_where As New StringBuilder()
        If Not String.IsNullOrEmpty(p_param.NcSOFrom) Then
            l_where.AppendFormat(" AND H.NC_SO >= {0}", clsDbUtility.EditSqlString(p_param.NcSOFrom))
        End If
        If Not String.IsNullOrEmpty(p_param.NcSOTo) Then
            l_where.AppendFormat(" AND H.NC_SO <= {0}", clsDbUtility.EditSqlString(p_param.NcSOTo))
        End If
        If Not String.IsNullOrEmpty(p_param.NmSO) Then
            l_where.AppendFormat(" AND H.NM_SO LIKE {0}", clsDbUtility.EditSqlString("%" & p_param.NmSO & "%"))
        End If
        If Not String.IsNullOrEmpty(p_param.CtSendTo) Then
            l_where.AppendFormat(" AND H.CT_SEND_TO = {0}", clsDbUtility.EditSqlString(p_param.CtSendTo))
        End If
        If Not String.IsNullOrEmpty(p_param.NmSendTo) Then
            l_where.AppendFormat(" AND H.NM_SEND_TO LIKE {0}", clsDbUtility.EditSqlString("%" & p_param.NmSendTo & "%"))
        End If
        If Not String.IsNullOrEmpty(p_param.DtSendFrom) Then
            l_where.AppendFormat(" AND H.DT_SEND >= {0}", clsDbUtility.EditSqlString(p_param.DtSendFrom))
        End If
        If Not String.IsNullOrEmpty(p_param.DtSendTo) Then
            l_where.AppendFormat(" AND H.DT_SEND <= {0}", clsDbUtility.EditSqlString(p_param.DtSendTo))
        End If
        If Not String.IsNullOrEmpty(p_param.CtPrintStatus) Then
            l_where.AppendFormat(" AND H.CT_PRINT_STATUS = {0}", clsDbUtility.EditSqlString(p_param.CtPrintStatus))
        End If
        If Not String.IsNullOrEmpty(p_param.CtSendStatus) Then
            l_where.AppendFormat(" AND H.CT_SEND_STATUS = {0}", clsDbUtility.EditSqlString(p_param.CtSendStatus))
        End If
        If Not p_param.BlShowDelete Then
            l_where.Append(" AND H.FL_DELETE = '0'")
        End If

        If l_where.Length > 0 Then
            l_sql.AppendLine("WHERE 1=1 " & l_where.ToString())
        End If

        l_sql.AppendLine("ORDER BY H.NC_SO ASC")

        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = l_sql.ToString()
                    Using reader As IDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            Dim row As New udcSOOperation()
                            row.NcSO = If(Convert.IsDBNull(reader("NC_SO")), "", reader("NC_SO").ToString())
                            row.NmSO = If(Convert.IsDBNull(reader("NM_SO")), "", reader("NM_SO").ToString())
                            row.CtSendTo = If(Convert.IsDBNull(reader("CT_SEND_TO")), "", reader("CT_SEND_TO").ToString())
                            row.CdSendTo1 = If(Convert.IsDBNull(reader("CD_SEND_TO_1")), "", reader("CD_SEND_TO_1").ToString())
                            row.NmSendTo = If(Convert.IsDBNull(reader("NM_SEND_TO")), "", reader("NM_SEND_TO").ToString())
                            row.AdSendTo = If(Convert.IsDBNull(reader("AD_SEND_TO")), "", reader("AD_SEND_TO").ToString())
                            row.DtSend = If(Convert.IsDBNull(reader("DT_SEND")), "", reader("DT_SEND").ToString())
                            row.CtPrintStatus = If(Convert.IsDBNull(reader("CT_PRINT_STATUS")), "0", reader("CT_PRINT_STATUS").ToString())
                            row.CtSendStatus = If(Convert.IsDBNull(reader("CT_SEND_STATUS")), "0", reader("CT_SEND_STATUS").ToString())
                            row.FlDelete = If(Convert.IsDBNull(reader("FL_DELETE")), "0", reader("FL_DELETE").ToString())
                            row.DtEntry = If(Convert.IsDBNull(reader("DT_ENTRY")), "", reader("DT_ENTRY").ToString())
                            row.IdEntry = If(Convert.IsDBNull(reader("ID_ENTRY")), "", reader("ID_ENTRY").ToString())
                            p_results.Add(row)
                        End While
                    End Using
                End Using
                Return enumResult.Success
            Catch ex As Exception
                System.Diagnostics.Debug.WriteLine("ReadSOOperationList Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 発送単位を一括作成する（印刷済みの通知書から自動作成）
    ''' </summary>
    Public Function CreateSOOperationBatch(p_cond As udcCreateSOCondition, ByRef p_createdSOList As List(Of String)) As enumResult
        p_createdSOList = New List(Of String)()

        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                db.BeginTrans()

                ' 対象データ取得（印刷済みで発送単位未設定の通知書）
                Dim sql As String = "SELECT NC_NOTICE, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO " &
                                    "FROM TMGR_NOTICE " &
                                    "WHERE CT_PRINT_STATUS = '1' " &
                                    "  AND (NC_SO IS NULL OR NC_SO = '') " &
                                    "  AND FL_DELETE = '0' " &
                                    "ORDER BY CD_SEND_TO_1, NC_NOTICE"

                Dim noticeList As New List(Of clsHdrNotice)()
                Using cmd As clsDbCommand = db.CreateCommand()
                    cmd.SqlCommand = sql
                    Using reader As IDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            noticeList.Add(New clsHdrNotice() With {
                                .NcNotice = reader("NC_NOTICE").ToString(),
                                .CdSendTo1 = reader("CD_SEND_TO_1").ToString(),
                                .NmSendTo = reader("NM_SEND_TO").ToString(),
                                .AdSendTo = reader("AD_SEND_TO").ToString()
                            })
                        End While
                    End Using
                End Using

                If noticeList.Count = 0 Then
                    Return enumResult.DataEmpty
                End If

                ' 送付先ごとにグループ化
                Dim grouped As New Dictionary(Of String, List(Of clsHdrNotice))()
                For Each n As clsHdrNotice In noticeList
                    Dim key As String = n.CdSendTo1
                    If Not grouped.ContainsKey(key) Then
                        grouped(key) = New List(Of clsHdrNotice)()
                    End If
                    grouped(key).Add(n)
                Next

                ' 発送単位作成
                For Each group As KeyValuePair(Of String, List(Of clsHdrNotice)) In grouped
                    Dim ncSO As String = GetNextSONo(db)
                    Dim so As New udcSOOperation() With {
                        .NcSO = ncSO,
                        .NmSO = $"発送単位_{ncSO}",
                        .CtSendTo = "01",
                        .CdSendTo1 = group.Key,
                        .NmSendTo = If(group.Value.Count > 0, group.Value(0).NmSendTo, ""),
                        .AdSendTo = If(group.Value.Count > 0, group.Value(0).AdSendTo, ""),
                        .DtSend = DateTime.Now.ToString("yyyy-MM-dd"),
                        .CtPrintStatus = "1",
                        .CtSendStatus = "0",
                        .FlDelete = "0",
                        .IdEntry = "BATCH",
                        .IdUpdate = "BATCH"
                    }

                    ' ヘッダ登録
                    Dim sqlH As New StringBuilder()
                    sqlH.AppendLine("INSERT INTO TMGR_SO_OPERATION (")
                    sqlH.AppendLine("  NC_SO, NM_SO, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, AD_SEND_TO,")
                    sqlH.AppendLine("  DT_SEND, CT_PRINT_STATUS, CT_SEND_STATUS, FL_DELETE,")
                    sqlH.AppendLine("  DT_ENTRY, ID_ENTRY, DT_UPDATE, ID_UPDATE)")
                    sqlH.AppendLine("VALUES (")
                    sqlH.AppendFormat("  {0}, {1}, {2}, {3}, {4}, {5},",
                        clsDbUtility.EditSqlString(so.NcSO),
                        clsDbUtility.EditSqlString(so.NmSO),
                        clsDbUtility.EditSqlString(so.CtSendTo),
                        clsDbUtility.EditSqlString(so.CdSendTo1),
                        clsDbUtility.EditSqlString(so.NmSendTo),
                        clsDbUtility.EditSqlString(so.AdSendTo))
                    sqlH.AppendFormat("  {0}, {1}, {2}, {3},",
                        clsDbUtility.EditSqlString(so.DtSend),
                        clsDbUtility.EditSqlString(so.CtPrintStatus),
                        clsDbUtility.EditSqlString(so.CtSendStatus),
                        clsDbUtility.EditSqlString(so.FlDelete))
                    sqlH.AppendFormat("  strftime('%Y-%m-%d %H:%M:%S','now','localtime'), {0},",
                        clsDbUtility.EditSqlString(so.IdEntry))
                    sqlH.AppendFormat("  strftime('%Y-%m-%d %H:%M:%S','now','localtime'), {0})",
                        clsDbUtility.EditSqlString(so.IdUpdate))

                    db.ExecuteNonQuery(sqlH.ToString(), True)

                    ' 明細登録
                    Dim seq As Integer = 0
                    For Each notice As clsHdrNotice In group.Value
                        seq += 1
                        Dim sqlD As New StringBuilder()
                        sqlD.AppendLine("INSERT INTO TMGR_SO_OPERATION_DTL (")
                        sqlD.AppendLine("  NC_SO, NO_SEQ, NC_NOTICE, NT_REMARK)")
                        sqlD.AppendLine("VALUES (")
                        sqlD.AppendFormat("  {0}, {1}, {2}, {3})",
                            clsDbUtility.EditSqlString(so.NcSO),
                            seq,
                            clsDbUtility.EditSqlString(notice.NcNotice),
                            clsDbUtility.EditSqlString(""))
                        db.ExecuteNonQuery(sqlD.ToString(), True)

                        ' 通知書テーブルに発送単位 ID を設定
                        Dim sqlUpdate As String = String.Format(
                            "UPDATE TMGR_NOTICE SET NC_SO = {0} WHERE NC_NOTICE = {1}",
                            clsDbUtility.EditSqlString(so.NcSO),
                            clsDbUtility.EditSqlString(notice.NcNotice))
                        db.ExecuteNonQuery(sqlUpdate, True)

                        so.NoticeList.Add(notice.NcNotice)
                    Next

                    p_createdSOList.Add(ncSO)
                Next

                db.CommitTrans()
                Return enumResult.Success
            Catch ex As Exception
                Try
                    db.RollbackTrans()
                Catch
                End Try
                System.Diagnostics.Debug.WriteLine("CreateSOOperationBatch Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function

    ''' <summary>
    ''' 次の発送単位番号を取得する
    ''' </summary>
    Private Function GetNextSONo(db As clsDatabase) As String
        Dim sql As String = "SELECT PRINTF('SO%08d', COALESCE(MAX(CAST(SUBSTR(NC_SO, 3) AS INTEGER)),0)+1) FROM TMGR_SO_OPERATION"
        Using cmd As clsDbCommand = db.CreateCommand()
            cmd.SqlCommand = sql
            Dim result As Object = cmd.ExecuteScalar()
            If result IsNot Nothing AndAlso Not Convert.IsDBNull(result) Then
                Return result.ToString()
            End If
        End Using
        Return "SO00000001"
    End Function

    ''' <summary>
    ''' 発送状態を一括更新する
    ''' </summary>
    Public Function ChangeSendStatus(p_ncSO_list As List(Of String), p_status As String) As enumResult
        Using db As clsDatabase = clsDbControl.GetDatabase()
            If db.Open() <> enumResult.Success Then Return enumResult.Fail
            Try
                db.BeginTrans()

                For Each ncSO As String In p_ncSO_list
                    Dim sqlUpd As String = String.Format(
                        "UPDATE TMGR_SO_OPERATION SET CT_SEND_STATUS = {0}{1} WHERE NC_SO = {2}",
                        clsDbUtility.EditSqlString(p_status),
                        If(p_status = "1", ", DT_SEND_DONE = strftime('%Y-%m-%d %H:%M:%S','now','localtime')", ""),
                        clsDbUtility.EditSqlString(ncSO))
                    db.ExecuteNonQuery(sqlUpd, True)
                Next

                db.CommitTrans()
                Return enumResult.Success
            Catch ex As Exception
                Try
                    db.RollbackTrans()
                Catch
                End Try
                System.Diagnostics.Debug.WriteLine("ChangeSendStatus Error: " & ex.Message)
                Return enumResult.Fail
            Finally
                db.Close()
            End Try
        End Using
    End Function
End Class
