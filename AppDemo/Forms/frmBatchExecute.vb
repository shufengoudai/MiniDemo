Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.IO
Imports System.Text
Imports System.Collections.Generic
Imports System.Linq
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' バッチ処理実行ダイアログ
''' UI からバッチ処理を実行するためのフォーム
''' </summary>
Public Class frmBatchExecute
    Inherits frmBaseForm

    ' UI コントロール
    Private WithEvents radioCleanup As RadioButton
    Private WithEvents radioStatusUpdate As RadioButton
    Private WithEvents radioExport As RadioButton
    Private WithEvents radioSOCreate As RadioButton
    Private WithEvents grpConditions As GroupBox
    Private WithEvents gridConditions As TableLayoutPanel
    Private WithEvents btnExecute As Button
    Private WithEvents btnClear As Button
    Private WithEvents btnClose As Button
    Private WithEvents grpLog As GroupBox
    Private WithEvents txtProgress As TextBox
    Private WithEvents progressBar As ProgressBar

    ' データベース
    Private _db As clsDatabase
    Private _isExecuting As Boolean = False

    Private Sub frmBatchExecute_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "バッチ処理実行"
        Me.Size = New Size(600, 500)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.KeyPreview = True

        InitControls()
        UpdateConditionGrid()
    End Sub

    Private Sub InitControls()
        Dim yPos As Integer = 10

        ' バッチ種別選択
        radioCleanup = New RadioButton() With {
            .Text = "データクリーンアップ（旧データ削除）",
            .Location = New Point(20, yPos),
            .AutoSize = True,
            .Checked = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        yPos += 25

        radioStatusUpdate = New RadioButton() With {
            .Text = "状態更新（印刷済み→発送可能）",
            .Location = New Point(20, yPos),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        yPos += 25

        radioExport = New RadioButton() With {
            .Text = "データエクスポート（CSV 出力）",
            .Location = New Point(20, yPos),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        yPos += 25

        radioSOCreate = New RadioButton() With {
            .Text = "発送単位一括作成",
            .Location = New Point(20, yPos),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        yPos += 35

        ' 条件パネル
        grpConditions = New GroupBox() With {
            .Text = "実行条件",
            .Location = New Point(10, yPos),
            .Size = New Size(560, 80),
            .Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)
        }

        gridConditions = New TableLayoutPanel() With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 1
        }
        gridConditions.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        gridConditions.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        grpConditions.Controls.Add(gridConditions)

        yPos += 95

        ' 実行ボタン
        btnExecute = New Button() With {
            .Text = "実行 (F5)",
            .Location = New Point(20, yPos),
            .Size = New Size(100, 30),
            .Font = New Font("MS P Gothic", 9.75!, FontStyle.Bold),
            .Tag = "F5"
        }
        btnClear = New Button() With {
            .Text = "クリア",
            .Location = New Point(130, yPos),
            .Size = New Size(80, 30),
            .Font = New Font("MS P Gothic", 9.75!)
        }
        btnClose = New Button() With {
            .Text = "終了 (F1)",
            .Location = New Point(450, yPos),
            .Size = New Size(100, 30),
            .Font = New Font("MS P Gothic", 9.75!),
            .Tag = "F1"
        }

        yPos += 40

        ' ログ表示
        grpLog = New GroupBox() With {
            .Text = "処理ログ",
            .Location = New Point(10, yPos),
            .Size = New Size(560, 280),
            .Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)
        }

        txtProgress = New TextBox() With {
            .Location = New Point(15, 20),
            .Size = New Size(530, 180),
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Font = New Font("MS UI Gothic", 9.0!),
            .ReadOnly = True
        }

        progressBar = New ProgressBar() With {
            .Location = New Point(15, 210),
            .Size = New Size(530, 23),
            .Style = ProgressBarStyle.Continuous
        }

        grpLog.Controls.Add(txtProgress)
        grpLog.Controls.Add(progressBar)

        Me.Controls.Add(radioCleanup)
        Me.Controls.Add(radioStatusUpdate)
        Me.Controls.Add(radioExport)
        Me.Controls.Add(radioSOCreate)
        Me.Controls.Add(grpConditions)
        Me.Controls.Add(btnExecute)
        Me.Controls.Add(btnClear)
        Me.Controls.Add(btnClose)
        Me.Controls.Add(grpLog)

        AddHandler radioCleanup.CheckedChanged, AddressOf OnRadioChanged
        AddHandler radioStatusUpdate.CheckedChanged, AddressOf OnRadioChanged
        AddHandler radioExport.CheckedChanged, AddressOf OnRadioChanged
        AddHandler radioSOCreate.CheckedChanged, AddressOf OnRadioChanged
    End Sub

    Private Sub OnRadioChanged(sender As Object, e As EventArgs)
        UpdateConditionGrid()
    End Sub

    Private Sub UpdateConditionGrid()
        gridConditions.Controls.Clear()
        gridConditions.RowStyles.Clear()
        gridConditions.RowCount = 0

        Dim fontFamily As New Font("MS P Gothic", 9.75!)

        If radioCleanup.Checked Then
            ' クリーンアップバッチ条件
            gridConditions.RowCount = 1
            gridConditions.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            Dim lblLabel As New Label() With {
                .Text = "保存期間:",
                .Margin = New Padding(5),
                .AutoSize = True,
                .Font = fontFamily
            }
            gridConditions.Controls.Add(lblLabel, 0, 0)

            Dim txtRetention As New TextBox() With {
                .Name = "txtRetentionDays",
                .Width = 150,
                .Margin = New Padding(5),
                .Text = "365",
                .Font = fontFamily
            }
            gridConditions.Controls.Add(txtRetention, 1, 0)

            Dim lblDays As New Label() With {
                .Text = "日",
                .Margin = New Padding(5),
                .AutoSize = True,
                .Font = fontFamily
            }
            gridConditions.Controls.Add(lblDays, 2, 0)

        ElseIf radioStatusUpdate.Checked Then
            ' 状態更新バッチ条件
            gridConditions.RowCount = 1
            gridConditions.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            Dim lblDesc As New Label() With {
                .Text = "処理内容：印刷状態または発送状態を一括更新",
                .Margin = New Padding(5),
                .AutoSize = True,
                .Font = fontFamily
            }
            gridConditions.Controls.Add(lblDesc, 0, 0)

        ElseIf radioExport.Checked Then
            ' エクスポートバッチ条件
            gridConditions.RowCount = 1
            gridConditions.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            Dim lblDesc As New Label() With {
                .Text = "処理内容：通知書データを CSV ファイル出力",
                .Margin = New Padding(5),
                .AutoSize = True,
                .Font = fontFamily
            }
            gridConditions.Controls.Add(lblDesc, 0, 0)

        ElseIf radioSOCreate.Checked Then
            ' 発送単位一括作成バッチ条件
            gridConditions.RowCount = 1
            gridConditions.RowStyles.Add(New RowStyle(SizeType.AutoSize))

            Dim lblDesc As New Label() With {
                .Text = "処理内容：印刷済みの通知書から発送単位を自動作成",
                .Margin = New Padding(5),
                .AutoSize = True,
                .Font = fontFamily
            }
            gridConditions.Controls.Add(lblDesc, 0, 0)
        End If
    End Sub

    Private Async Sub btnExecute_Click(sender As Object, e As EventArgs) Handles btnExecute.Click
        If _isExecuting Then
            MessageBox.Show("処理が実行中です。しばらくお待ちください。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim confirmResult As DialogResult = MessageBox.Show(
            "バッチ処理を実行します。" & vbCrLf & "よろしいですか？",
            "確認",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If confirmResult <> DialogResult.Yes Then
            Return
        End If

        _isExecuting = True
        btnExecute.Enabled = False
        progressBar.Style = ProgressBarStyle.Marquee
        txtProgress.Clear()

        Try
            Await System.Threading.Tasks.Task.Run(Sub() ExecuteBatch())
        Catch ex As Exception
            txtProgress.AppendText($"エラーが発生しました：{ex.Message}{vbCrLf}")
        Finally
            _isExecuting = False
            btnExecute.Enabled = True
            progressBar.Style = ProgressBarStyle.Continuous
            progressBar.Value = 100
        End Try
    End Sub

    ''' <summary>
    ''' バッチ処理実行
    ''' </summary>
    Private Sub ExecuteBatch()
        _db = clsDbControl.GetDatabase()
        Dim result As enumResult = enumResult.Fail
        Dim logMessages As New List(Of String)()

        Try
            _db.Open()
            ReportProgress("バッチ処理を開始します...")

            If radioCleanup.Checked Then
                result = ExecuteCleanup(logMessages)
            ElseIf radioStatusUpdate.Checked Then
                result = ExecuteStatusUpdate(logMessages)
            ElseIf radioExport.Checked Then
                result = ExecuteExport(logMessages)
            ElseIf radioSOCreate.Checked Then
                result = ExecuteSOCreate(logMessages)
            End If

            ' 結果表示
            Dim summary As String = If(result = enumResult.Success OrElse result = enumResult.DataEmpty, "正常終了", "異常終了")
            logMessages.Add("================================")
            logMessages.Add($"処理結果：{summary}")
            logMessages.Add($"終了日時：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")

            If result = enumResult.Success Then
                MessageBox.Show("バッチ処理が正常に完了しました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
            ElseIf result = enumResult.DataEmpty Then
                MessageBox.Show("対象データがありませんでした。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("バッチ処理が失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            logMessages.Add($"エラー：{ex.Message}")
            ReportProgress($"エラー：{ex.Message}")
            Throw
        Finally
            If _db IsNot Nothing Then
                _db.Close()
                _db.Dispose()
            End If
        End Try
    End Sub

    ''' <summary>
    ''' データクリーンアップバッチ
    ''' </summary>
    Private Function ExecuteCleanup(logMessages As List(Of String)) As enumResult
        ReportProgress("データクリーンアップ処理を実行します...")
        logMessages.Add($"クリーンアップ処理開始：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")

        Dim retentionDays As Integer = 365
        Dim txtRetention As TextBox = TryCast(gridConditions.Controls.Find("txtRetentionDays", True).FirstOrDefault(), TextBox)
        If txtRetention IsNot Nothing AndAlso Integer.TryParse(txtRetention.Text, retentionDays) Then
            ' 使用
        End If

        Dim whereClause As String = $"DT_SEND < datetime('now', '-{retentionDays} days') AND CT_PRINT_STATUS = '9' AND CT_SEND_STATUS = '9'"

        ' 削除対象の通知番号を取得
        Dim selectSql As String = $"SELECT NC_NOTICE FROM TMGR_NOTICE WHERE {whereClause}"
        Dim targetNotices As New List(Of String)()
        Using cmdSel As clsDbCommand = _db.CreateCommand()
            cmdSel.SqlCommand = selectSql
            Using reader = cmdSel.ExecuteReader()
                While reader.Read()
                    targetNotices.Add(reader("NC_NOTICE").ToString())
                End While
            End Using
        End Using

        If targetNotices.Count = 0 Then
            logMessages.Add("削除対象データがありません。")
            logMessages.Add($"クリーンアップ処理終了：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")
            ReportProgress("削除対象データがありません。")
            Return enumResult.Success
        End If

        _db.BeginTrans()
        Try
            Dim deletedCount As Integer = 0

            For Each ncNotice As String In targetNotices
                ' 発送単位明細から該当通知書を削除
                _db.ExecuteNonQuery($"DELETE FROM TMGR_SO_OPERATION_DTL WHERE NC_NOTICE = {clsDbUtility.EditSqlString(ncNotice)}", True)
                ' 通知書明細を削除
                _db.ExecuteNonQuery($"DELETE FROM TMGR_NOTICE_DTL WHERE NC_NOTICE = {clsDbUtility.EditSqlString(ncNotice)}", True)
                ' 通知書ヘッダを削除
                _db.ExecuteNonQuery($"DELETE FROM TMGR_NOTICE WHERE NC_NOTICE = {clsDbUtility.EditSqlString(ncNotice)}", True)
                deletedCount += 1
            Next

            _db.CommitTrans()

            logMessages.Add($"削除件数：{deletedCount} 件")
            logMessages.Add($"クリーンアップ処理終了：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")
            ReportProgress($"削除件数：{deletedCount} 件")

            Return enumResult.Success
        Catch ex As Exception
            Try
                _db.RollbackTrans()
            Catch
            End Try
            logMessages.Add($"エラー：{ex.Message}")
            ReportProgress($"エラー：{ex.Message}")
            Return enumResult.Fail
        End Try
    End Function

    ''' <summary>
    ''' 状態更新バッチ
    ''' </summary>
    Private Function ExecuteStatusUpdate(logMessages As List(Of String)) As enumResult
        ReportProgress("状態更新処理を実行します...")
        logMessages.Add($"状態更新処理開始：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")

        Dim sql As String = "UPDATE TMGR_NOTICE SET CT_PRINT_STATUS = '9', DT_PRINT = strftime('%Y-%m-%d %H:%M:%S','now','localtime') WHERE CT_PRINT_STATUS = '5'"

        Dim cmd As clsDbCommand = _db.CreateCommand()
        cmd.SqlCommand = sql
        Dim updatedCount As Integer = cmd.ExecuteNonQuery()

        logMessages.Add($"更新件数：{updatedCount} 件")
        logMessages.Add($"状態更新処理終了：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")
        ReportProgress($"更新件数：{updatedCount} 件")

        Return enumResult.Success
    End Function

    ''' <summary>
    ''' データエクスポートバッチ
    ''' </summary>
    Private Function ExecuteExport(logMessages As List(Of String)) As enumResult
        ReportProgress("データエクスポート処理を実行します...")
        logMessages.Add($"エクスポート処理開始：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")

        Dim exportPath As String = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "export",
            $"notice_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv")

        Dim dir As String = Path.GetDirectoryName(exportPath)
        If Not Directory.Exists(dir) Then
            Directory.CreateDirectory(dir)
        End If

        Dim sql As String = "SELECT NC_NOTICE, CD_NOTICE, CT_SEND_TO, CD_SEND_TO_1, NM_SEND_TO, DT_SEND, CT_PRINT_STATUS, CT_SEND_STATUS FROM TMGR_NOTICE ORDER BY NC_NOTICE"

        Dim cmd As clsDbCommand = _db.CreateCommand()
        cmd.SqlCommand = sql
        Dim exportCount As Integer = 0

        Using writer As New StreamWriter(exportPath, False, Encoding.UTF8)
            writer.WriteLine("通知番号，通知コード，送付先区分，送付先コード，送付先名称，送付日，印刷状態，発送状態")

            Using reader = cmd.ExecuteReader()
                While reader.Read()
                    Dim line As String = String.Join(",",
                        EscapeCsv(If(Convert.IsDBNull(reader("NC_NOTICE")), "", reader("NC_NOTICE").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("CD_NOTICE")), "", reader("CD_NOTICE").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("CT_SEND_TO")), "", reader("CT_SEND_TO").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("CD_SEND_TO_1")), "", reader("CD_SEND_TO_1").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("NM_SEND_TO")), "", reader("NM_SEND_TO").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("DT_SEND")), "", reader("DT_SEND").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("CT_PRINT_STATUS")), "", reader("CT_PRINT_STATUS").ToString())),
                        EscapeCsv(If(Convert.IsDBNull(reader("CT_SEND_STATUS")), "", reader("CT_SEND_STATUS").ToString()))
                    )
                    writer.WriteLine(line)
                    exportCount += 1
                End While
            End Using
        End Using

        logMessages.Add($"エクスポート件数：{exportCount} 件")
        logMessages.Add($"出力ファイル：{exportPath}")
        logMessages.Add($"エクスポート処理終了：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")
        ReportProgress($"エクスポート件数：{exportCount} 件")

        Return enumResult.Success
    End Function

    ''' <summary>
    ''' 発送単位一括作成バッチ
    ''' </summary>
    Private Function ExecuteSOCreate(logMessages As List(Of String)) As enumResult
        ReportProgress("発送単位一括作成処理を実行します...")
        logMessages.Add($"発送単位一括作成開始：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")

        Dim da As New clsSOOperationDataAccess()
        Dim cond As New udcCreateSOCondition()
        Dim createdList As New List(Of String)()

        Dim result As enumResult = da.CreateSOOperationBatch(cond, createdList)

        If result = enumResult.Success Then
            logMessages.Add($"作成件数：{createdList.Count} 件")
            For Each ncSO As String In createdList
                logMessages.Add($"  - {ncSO}")
            Next
            ReportProgress($"発送単位を作成しました：{createdList.Count} 件")
        ElseIf result = enumResult.DataEmpty Then
            logMessages.Add("対象データがありません。（印刷済みで発送単位未設定の通知書がありません）")
            ReportProgress("対象データがありません。（印刷済みで発送単位未設定の通知書がありません）")
        Else
            logMessages.Add($"エラー：処理に失敗しました")
            ReportProgress("処理に失敗しました。")
        End If

        logMessages.Add($"発送単位一括作成終了：{DateTime.Now:yyyy/MM/dd HH:mm:ss}")
        Return result
    End Function

    ''' <summary>
    ''' 進捗表示
    ''' </summary>
    Private Sub ReportProgress(message As String)
        If Me.InvokeRequired Then
            Me.Invoke(New Action(Of String)(AddressOf ReportProgress), message)
            Return
        End If
        txtProgress.AppendText($"{DateTime.Now:HH:mm:ss} - {message}{vbCrLf}")
        txtProgress.ScrollToCaret()
    End Sub

    ''' <summary>
    ''' CSV エスケープ
    ''' </summary>
    Private Function EscapeCsv(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""
        If value.Contains(",") OrElse value.Contains("""") OrElse value.Contains(vbLf) OrElse value.Contains(vbCr) Then
            Return """" & value.Replace("""", """""") & """"
        End If
        Return value
    End Function

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtProgress.Clear()
        progressBar.Value = 0
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        If _isExecuting Then
            MessageBox.Show("処理実行中は終了できません。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub frmBatchExecute_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F5 AndAlso Not _isExecuting Then
            e.Handled = True
            btnExecute.PerformClick()
        ElseIf e.KeyCode = Keys.F1 AndAlso Not _isExecuting Then
            e.Handled = True
            btnClose.PerformClick()
        End If
    End Sub

End Class
