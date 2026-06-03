Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.IO
Imports System.Text
Imports System.Collections.Generic
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 帳�出力フォーム
''' CSV、PDF 形式での帳票出力を行う
''' </summary>
Public Class frmReportOutput
    Inherits frmBaseForm

    ' UI コントロール
    Private radioNoticeList As RadioButton
    Private radioNoticeDetail As RadioButton
    Private radioNoticePdf As RadioButton
    Private txtNcNoticeFrom As TextBox
    Private txtNcNoticeTo As TextBox
    Private dgvPreview As DataGridView
    Private lblCount As Label
    Private txtMessage As TextBox
    Private WithEvents btnSearch As Button
    Private WithEvents btnExecute As Button
    Private WithEvents btnClose As Button

    ' データアクセス
    Private _da As clsNoticeDataAccess
    Private _list As New List(Of clsHdrNotice)()
    Private _searchParam As New udcSeekParameter()

    Public Sub New(p_da As clsNoticeDataAccess)
        _da = p_da
        InitializeComponent()
    End Sub

    Private Sub frmReportOutput_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UpdateUI()
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "帳票出力"
        Me.Size = New Size(700, 500)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.KeyPreview = True
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        ' ===== 帳票種別選択 =====
        Dim grpReportType As New GroupBox()
        grpReportType.Dock = DockStyle.Top
        grpReportType.Height = 110
        grpReportType.Text = "帳票種別"
        grpReportType.Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)

        radioNoticeList = New RadioButton() With {
            .Text = "通知書一覧（CSV）",
            .Location = New Point(15, 20),
            .AutoSize = True,
            .Checked = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        radioNoticeDetail = New RadioButton() With {
            .Text = "通知書詳細（CSV）",
            .Location = New Point(15, 45),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        radioNoticePdf = New RadioButton() With {
            .Text = "通知書一覧（簡易 PDF）",
            .Location = New Point(15, 70),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }

        AddHandler radioNoticeList.CheckedChanged, AddressOf RadioButton_CheckedChanged
        AddHandler radioNoticeDetail.CheckedChanged, AddressOf RadioButton_CheckedChanged
        AddHandler radioNoticePdf.CheckedChanged, AddressOf RadioButton_CheckedChanged

        grpReportType.Controls.AddRange({radioNoticeList, radioNoticeDetail, radioNoticePdf})

        ' ===== 出力条件 =====
        Dim grpCondition As New GroupBox()
        grpCondition.Dock = DockStyle.Top
        grpCondition.Height = 65
        grpCondition.Text = "出力条件"
        grpCondition.Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)

        Dim lblNc As New Label() With {
            .Text = "通知番号:",
            .Location = New Point(10, 22),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.0!)
        }

        txtNcNoticeFrom = New TextBox() With {
            .Location = New Point(90, 20),
            .Size = New Size(120, 19),
            .Font = New Font("MS P Gothic", 9.0!)
        }

        Dim lblFrom As New Label() With {
            .Text = "から",
            .Location = New Point(215, 22),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.0!)
        }

        txtNcNoticeTo = New TextBox() With {
            .Location = New Point(250, 20),
            .Size = New Size(120, 19),
            .Font = New Font("MS P Gothic", 9.0!)
        }

        Dim lblTo As New Label() With {
            .Text = "まで",
            .Location = New Point(380, 22),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.0!)
        }

        grpCondition.Controls.AddRange({lblNc, txtNcNoticeFrom, lblFrom, txtNcNoticeTo, lblTo})

        ' ===== プレビューグリッド =====
        Dim grpPreview As New GroupBox()
        grpPreview.Dock = DockStyle.Fill
        grpPreview.Text = "対象データ一覧"
        grpPreview.Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)

        Dim pnlPreviewInner As New Panel()
        pnlPreviewInner.Dock = DockStyle.Fill

        dgvPreview = New DataGridView()
        dgvPreview.Dock = DockStyle.Fill
        dgvPreview.AllowUserToAddRows = False
        dgvPreview.AllowUserToDeleteRows = False
        dgvPreview.ReadOnly = True
        dgvPreview.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvPreview.MultiSelect = False
        dgvPreview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvPreview.EnableHeadersVisualStyles = False
        dgvPreview.ColumnHeadersDefaultCellStyle.Font = New Font("MS UI Gothic", 9.0!)
        dgvPreview.DefaultCellStyle.Font = New Font("MS UI Gothic", 9.0!)
        dgvPreview.RowTemplate.Height = 18

        ' 列定義
        dgvPreview.Columns.Add("NC_NOTICE", "通知番号")
        dgvPreview.Columns.Add("CD_NOTICE", "通知コード")
        dgvPreview.Columns.Add("CT_SEND_TO", "送付先区分")
        dgvPreview.Columns.Add("NM_SEND_TO", "送付先名称")
        dgvPreview.Columns.Add("DT_SEND", "送付日")
        dgvPreview.Columns.Add("CT_PRINT_STATUS", "印刷状態")

        lblCount = New Label() With {
            .Dock = DockStyle.Bottom,
            .Height = 20,
            .Text = "",
            .Font = New Font("MS P Gothic", 9.0!)
        }

        pnlPreviewInner.Controls.Add(dgvPreview)
        grpPreview.Controls.Add(pnlPreviewInner)
        grpPreview.Controls.Add(lblCount)

        ' ===== メッセージ表示 =====
        txtMessage = New TextBox() With {
            .Dock = DockStyle.Bottom,
            .Height = 60,
            .ReadOnly = True,
            .Multiline = True,
            .ScrollBars = ScrollBars.Vertical,
            .Font = New Font("MS P Gothic", 9.0!),
            .BorderStyle = BorderStyle.Fixed3D,
            .BackColor = Color.White
        }

        ' ===== ボタンエリア =====
        Dim pnlButton As New Panel()
        pnlButton.Dock = DockStyle.Bottom
        pnlButton.Height = 45

        btnSearch = New Button() With {
            .Text = "検索 (F2)",
            .Location = New Point(10, 8),
            .Size = New Size(90, 28),
            .Tag = "F2",
            .Font = New Font("MS P Gothic", 9.0!)
        }
        btnExecute = New Button() With {
            .Text = "出力 (F5)",
            .Location = New Point(110, 8),
            .Size = New Size(90, 28),
            .Tag = "F5",
            .Font = New Font("MS P Gothic", 9.0!)
        }
        btnClose = New Button() With {
            .Text = "閉じる (F1)",
            .Location = New Point(550, 8),
            .Size = New Size(90, 28),
            .Tag = "F1",
            .CausesValidation = False,
            .Font = New Font("MS P Gothic", 9.0!)
        }

        pnlButton.Controls.AddRange({btnSearch, btnExecute, btnClose})

        ' コントロール追加（順序重要）
        Me.Controls.Add(grpPreview)
        Me.Controls.Add(txtMessage)
        Me.Controls.Add(pnlButton)
        Me.Controls.Add(grpCondition)
        Me.Controls.Add(grpReportType)
    End Sub

    Private Sub UpdateUI()
        If radioNoticeList.Checked Then
            Me.Text = "帳票出力 - 通知書一覧（CSV）"
        ElseIf radioNoticeDetail.Checked Then
            Me.Text = "帳票出力 - 通知書詳細（CSV）"
        Else
            Me.Text = "帳票出力 - 通知書一覧（簡易 PDF）"
        End If
    End Sub

    Private Sub RadioButton_CheckedChanged(sender As Object, e As EventArgs)
        UpdateUI()
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DoSearch()
    End Sub

    Private Sub DoSearch()
        Try
            ' リストクリア
            _list.Clear()
            dgvPreview.Rows.Clear()

            ' 検索パラメータ作成
            _searchParam.NcNoticeFrom = txtNcNoticeFrom.Text.Trim()
            _searchParam.NcNoticeTo = txtNcNoticeTo.Text.Trim()

            ' データ取得
            Dim result As enumResult = _da.ReadNoticeList(_searchParam, _list)

            If result = enumResult.Success Then
                For Each row As clsHdrNotice In _list
                    Dim printSt As String = If(row.CtPrintStatus = "1", "印刷済", "未印刷")
                    dgvPreview.Rows.Add(row.NcNotice, row.CdNotice, row.CtSendTo, row.NmSendTo, row.DtSend, printSt)
                Next
                lblCount.Text = String.Format("{0} 件見つかりました。", _list.Count)
            Else
                MessageBox.Show("検索中にエラーが発生しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show(String.Format("検索中にエラーが発生しました。{0}", ex.Message), "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnExecute_Click(sender As Object, e As EventArgs) Handles btnExecute.Click
        If _list.Count = 0 Then
            MessageBox.Show("出力対象データがありません。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If radioNoticeList.Checked Then
            ExportNoticeListCsv()
        ElseIf radioNoticeDetail.Checked Then
            ExportNoticeDetailCsv()
        ElseIf radioNoticePdf.Checked Then
            ExportNoticeListPdf()
        End If
    End Sub

    ''' <summary>
    ''' 通知書一覧を CSV 出力
    ''' </summary>
    Private Sub ExportNoticeListCsv()
        Dim dlg As New SaveFileDialog()
        dlg.Filter = "CSV ファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*"
        dlg.Title = "CSV 出力先を選択"
        dlg.FileName = String.Format("notice_list_{0}.csv", DateTime.Now.ToString("yyyyMMdd_HHmmss"))

        If dlg.ShowDialog() = DialogResult.OK Then
            Try
                Dim report As New clsNoticeReport(_da)
                Dim result As enumResult = report.ExportNoticeListCsv(_list, dlg.FileName)

                If result = enumResult.Success Then
                    txtMessage.Text = String.Format("エクスポート完了{0}出力ファイル：{1}{0}出力件数：{2} 件", vbCrLf, dlg.FileName, _list.Count)
                    MessageBox.Show(String.Format("エクスポートしました。{0}出力ファイル：{1}{0}出力件数：{2} 件", vbCrLf, dlg.FileName, _list.Count), "完了", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' 成功してもウィンドウを閉じない
                Else
                    MessageBox.Show("エクスポートに失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show(String.Format("エクスポート中にエラーが発生しました。{0}", ex.Message), "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ''' <summary>
    ''' 通知書詳細を CSV 出力（選択行のみ）
    ''' </summary>
    Private Sub ExportNoticeDetailCsv()
        ' 選択行がない場合は最初の行を自動選択
        If dgvPreview.CurrentRow Is Nothing AndAlso _list.Count > 0 Then
            dgvPreview.Rows(0).Selected = True
            dgvPreview.FirstDisplayedScrollingRowIndex = 0
        End If

        If dgvPreview.CurrentRow Is Nothing Then
            MessageBox.Show("出力対象データがありません。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim selected As clsHdrNotice = _list(dgvPreview.CurrentRow.Index)

        Dim dlg As New SaveFileDialog()
        dlg.Filter = "CSV ファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*"
        dlg.Title = "CSV 出力先を選択"
        dlg.FileName = String.Format("notice_detail_{0}_{1}.csv", selected.NcNotice, DateTime.Now.ToString("yyyyMMdd_HHmmss"))

        If dlg.ShowDialog() = DialogResult.OK Then
            Try
                Dim report As New clsNoticeReport(_da)
                Dim result As enumResult = report.ExportNoticeDetailCsv(selected.NcNotice, dlg.FileName)

                If result = enumResult.Success Then
                    txtMessage.Text = String.Format("エクスポート完了{0}出力ファイル：{1}", vbCrLf, dlg.FileName)
                    MessageBox.Show(String.Format("エクスポートしました。{0}出力ファイル：{1}", vbCrLf, dlg.FileName), "完了", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' 成功してもウィンドウを閉じない
                Else
                    MessageBox.Show("エクスポートに失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show(String.Format("エクスポート中にエラーが発生しました。{0}", ex.Message), "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    ''' <summary>
    ''' 通知書一覧を簡易 PDF 出力
    ''' </summary>
    Private Sub ExportNoticeListPdf()
        Dim dlg As New SaveFileDialog()
        dlg.Filter = "PDF ファイル (*.pdf)|*.pdf|すべてのファイル (*.*)|*.*"
        dlg.Title = "PDF 出力先を選択"
        dlg.FileName = String.Format("notice_list_{0}.pdf", DateTime.Now.ToString("yyyyMMdd_HHmmss"))

        If dlg.ShowDialog() = DialogResult.OK Then
            Try
                Dim report As New clsNoticeReport(_da)
                Dim result As enumResult = report.ExportNoticeListPdf(_list, dlg.FileName)

                If result = enumResult.Success Then
                    txtMessage.Text = String.Format("PDF 出力完了{0}出力ファイル：{1}{0}出力件数：{2} 件", vbCrLf, dlg.FileName, _list.Count)
                    MessageBox.Show(String.Format("PDF を出力しました。{0}出力ファイル：{1}{0}出力件数：{2} ��", vbCrLf, dlg.FileName, _list.Count), "完了", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    ' 成功してもウィンドウを閉じない
                Else
                    MessageBox.Show("PDF 出力に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            Catch ex As Exception
                MessageBox.Show(String.Format("PDF 出力中にエラーが発生しました。{0}", ex.Message), "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Protected Overrides Sub OnKeyDown(e As KeyEventArgs)
        MyBase.OnKeyDown(e)

        If e.KeyCode = Keys.F2 Then
            e.Handled = True
            btnSearch.PerformClick()
        ElseIf e.KeyCode = Keys.F5 Then
            e.Handled = True
            btnExecute.PerformClick()
        ElseIf e.KeyCode = Keys.F1 Then
            e.Handled = True
            btnClose.PerformClick()
        End If
    End Sub

End Class
