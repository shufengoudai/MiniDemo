Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Collections.Generic
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 発送単位管理フォーム
''' 発送単位の一覧表示、検索、一括作成、発送状態更新
''' </summary>
Public Class frmSOOperationManager
    Inherits frmBaseForm

    ' UI コントロール
    Private WithEvents dgvList As DataGridView
    Private txtNcSOFrom As TextBox
    Private txtNcSOTo As TextBox
    Private txtNmSO As TextBox
    Private txtNmSendTo As TextBox
    Private cboSendStatus As ComboBox
    Private cboPrintStatus As ComboBox
    Private WithEvents btnSearch As Button
    Private WithEvents btnCreateBatch As Button
    Private WithEvents btnDetail As Button
    Private WithEvents btnSend As Button
    Private WithEvents btnPrint As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnClose As Button
    Private lblMessage As Label

    ' データアクセス
    Private _da As New clsSOOperationDataAccess()
    Private _list As New List(Of udcSOOperation)()
    Private _searchParam As New udcSeekParameterSO()

    Private Sub frmSOOperationManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "発送単位管理"
        Me.Size = New Size(1024, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.KeyPreview = True

        InitControls()
        DoSearch()
    End Sub

    Private Sub InitControls()
        ' ===== 検索エリア =====
        Dim grpSearch As New GroupBox()
        grpSearch.Dock = DockStyle.Top
        grpSearch.Height = 75
        grpSearch.Text = "検索条件"
        grpSearch.Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)

        Dim yPos As Integer = 16

        ' 発送単位 ID
        Dim lbl1 As New Label() With {.Text = "発送単位 ID:", .Location = New Point(10, yPos + 3), .AutoSize = True}
        txtNcSOFrom = New TextBox() With {.Location = New Point(90, yPos), .Size = New Size(100, 19)}
        txtNcSOFrom.Font = New Font("MS P Gothic", 9.75!)
        Dim lblWave As New Label() With {.Text = "～", .Location = New Point(195, yPos + 3), .AutoSize = True}
        txtNcSOTo = New TextBox() With {.Location = New Point(215, yPos), .Size = New Size(100, 19)}
        txtNcSOTo.Font = New Font("MS P Gothic", 9.75!)

        ' 発送単位名
        Dim lbl2 As New Label() With {.Text = "発送単位名:", .Location = New Point(340, yPos + 3), .AutoSize = True}
        txtNmSO = New TextBox() With {.Location = New Point(430, yPos), .Size = New Size(150, 19)}
        txtNmSO.Font = New Font("MS P Gothic", 9.75!)

        ' 検索ボタン
        btnSearch = New Button() With {.Text = "検索 (F5)", .Location = New Point(620, yPos - 2), .Size = New Size(90, 24), .Tag = "F5"}

        Dim yPos2 As Integer = yPos + 24

        ' 送付先名称
        Dim lbl3 As New Label() With {.Text = "送付先名:", .Location = New Point(10, yPos2 + 3), .AutoSize = True}
        txtNmSendTo = New TextBox() With {.Location = New Point(90, yPos2), .Size = New Size(150, 19)}
        txtNmSendTo.Font = New Font("MS P Gothic", 9.75!)

        ' 発送状態
        Dim lbl4 As New Label() With {.Text = "発送状態:", .Location = New Point(280, yPos2 + 3), .AutoSize = True}
        cboSendStatus = New ComboBox() With {.Location = New Point(350, yPos2), .Size = New Size(120, 19), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboSendStatus.Font = New Font("MS P Gothic", 9.75!)
        cboSendStatus.Items.AddRange({"", "0:未発送", "1:発送済"})

        ' 印刷状態
        Dim lbl5 As New Label() With {.Text = "印刷状態:", .Location = New Point(510, yPos2 + 3), .AutoSize = True}
        cboPrintStatus = New ComboBox() With {.Location = New Point(580, yPos2), .Size = New Size(120, 19), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboPrintStatus.Font = New Font("MS P Gothic", 9.75!)
        cboPrintStatus.Items.AddRange({"", "0:未印刷", "1:印刷済"})

        grpSearch.Controls.AddRange({lbl1, txtNcSOFrom, lblWave, txtNcSOTo, lbl2, txtNmSO, btnSearch, lbl3, txtNmSendTo, lbl4, cboSendStatus, lbl5, cboPrintStatus})

        ' ===== ボタンエリア =====
        Dim pnlButton As New Panel()
        pnlButton.Dock = DockStyle.Bottom
        pnlButton.Height = 36

        btnCreateBatch = New Button() With {.Text = "一括作成 (F2)", .Location = New Point(10, 4), .Size = New Size(110, 28), .Tag = "F2"}
        btnDetail = New Button() With {.Text = "詳細 (F3)", .Location = New Point(125, 4), .Size = New Size(90, 28), .Tag = "F3"}
        btnSend = New Button() With {.Text = "発送済 (F4)", .Location = New Point(220, 4), .Size = New Size(90, 28), .Tag = "F4"}
        btnPrint = New Button() With {.Text = "印刷 (F5)", .Location = New Point(315, 4), .Size = New Size(90, 28), .Tag = "F5"}
        btnDelete = New Button() With {.Text = "削除 (F8)", .Location = New Point(410, 4), .Size = New Size(90, 28), .Tag = "F8"}
        btnClose = New Button() With {.Text = "終了 (F1)", .Location = New Point(900, 4), .Size = New Size(90, 28), .Tag = "F1"}

        pnlButton.Controls.AddRange({btnCreateBatch, btnDetail, btnSend, btnPrint, btnDelete, btnClose})

        ' ===== メッセージエリア =====
        lblMessage = New Label() With {.Dock = DockStyle.Bottom, .Height = 24, .Text = "", .BorderStyle = BorderStyle.Fixed3D, .BackColor = Color.White}

        ' ===== データグリッド =====
        dgvList = New DataGridView()
        dgvList.Dock = DockStyle.Fill
        dgvList.AllowUserToAddRows = False
        dgvList.AllowUserToDeleteRows = False
        dgvList.ReadOnly = True
        dgvList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvList.MultiSelect = False
        dgvList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        dgvList.EnableHeadersVisualStyles = False
        dgvList.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control
        dgvList.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText
        dgvList.ColumnHeadersDefaultCellStyle.Font = New Font("MS UI Gothic", 9.0!)
        dgvList.DefaultCellStyle.Font = New Font("MS UI Gothic", 9.0!)
        dgvList.RowTemplate.Height = 18

        ' 列定義
        dgvList.Columns.Add("NC_SO", "発送単位 ID")
        dgvList.Columns.Add("NM_SO", "発送単位名")
        dgvList.Columns.Add("CT_SEND_TO", "送付先区分")
        dgvList.Columns.Add("NM_SEND_TO", "送付先名称")
        dgvList.Columns.Add("DT_SEND", "発送日")
        dgvList.Columns.Add("CT_PRINT_STATUS", "印刷状態")
        dgvList.Columns.Add("CT_SEND_STATUS", "発送状態")
        dgvList.Columns.Add("DT_ENTRY", "登録日時")

        ' コントロール追加
        Me.Controls.Add(dgvList)
        Me.Controls.Add(lblMessage)
        Me.Controls.Add(pnlButton)
        Me.Controls.Add(grpSearch)
    End Sub

    ''' <summary>検索実行</summary>
    Private Sub DoSearch()
        _searchParam.NcSOFrom = txtNcSOFrom.Text.Trim()
        _searchParam.NcSOTo = txtNcSOTo.Text.Trim()
        _searchParam.NmSO = txtNmSO.Text.Trim()
        _searchParam.NmSendTo = txtNmSendTo.Text.Trim()

        If cboSendStatus.SelectedIndex > 0 Then
            _searchParam.CtSendStatus = cboSendStatus.Text.Substring(0, 1)
        End If
        If cboPrintStatus.SelectedIndex > 0 Then
            _searchParam.CtPrintStatus = cboPrintStatus.Text.Substring(0, 1)
        End If

        _list.Clear()
        dgvList.Rows.Clear()

        Dim result As enumResult = _da.ReadSOOperationList(_searchParam, _list)

        If result = enumResult.Success Then
            For Each row As udcSOOperation In _list
                Dim printSt As String = If(row.CtPrintStatus = "1", "印刷済", "未印刷")
                Dim sendSt As String = If(row.CtSendStatus = "1", "発送済", "未発送")
                dgvList.Rows.Add(row.NcSO, row.NmSO, row.CtSendTo, row.NmSendTo, row.DtSend, printSt, sendSt, row.DtEntry)
            Next
            lblMessage.Text = String.Format("{0} 件のデータを取得しました。", _list.Count)
        Else
            lblMessage.Text = "検索に失敗しました。"
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DoSearch()
    End Sub

    ''' <summary>一括作成ボタンクリック</summary>
    Private Sub btnCreateBatch_Click(sender As Object, e As EventArgs) Handles btnCreateBatch.Click
        If MessageBox.Show("印刷済みの通知書から発送単位を一括作成します。" & vbCrLf & "よろしいですか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim cond As New udcCreateSOCondition()
            Dim createdList As New List(Of String)()

            Dim result As enumResult = _da.CreateSOOperationBatch(cond, createdList)

            Select Case result
                Case enumResult.Success
                    MessageBox.Show(String.Format("発送単位を作成しました。" & vbCrLf & "作成件数：{0} 件", createdList.Count), "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    DoSearch()
                Case enumResult.DataEmpty
                    MessageBox.Show("対象データがありません。" & vbCrLf & "（印刷済みで発送単位未設定の通知書がありません）", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Case Else
                    MessageBox.Show("一括作成に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Select
        End If
    End Sub

    ''' <summary>詳細ボタンクリック</summary>
    Private Sub btnDetail_Click(sender As Object, e As EventArgs) Handles btnDetail.Click
        If dgvList.CurrentRow Is Nothing Then
            lblMessage.Text = "詳細を表示する行を選択してください。"
            Return
        End If

        Dim selected As udcSOOperation = _list(dgvList.CurrentRow.Index)
        MessageBox.Show(String.Format("発送単位 ID: {0}" & vbCrLf & "発送単位名：{1}" & vbCrLf & "送付先：{2}" & vbCrLf & "発送日：{3}" & vbCrLf & "印刷状態：{4}" & vbCrLf & "発送状態：{5}" & vbCrLf & "対象通知書件数：{6} 件",
            selected.NcSO, selected.NmSO, selected.NmSendTo, selected.DtSend,
            If(selected.CtPrintStatus = "1", "印刷済", "未印刷"),
            If(selected.CtSendStatus = "1", "発送済", "未発送"),
            selected.NoticeList.Count), "詳細情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    ''' <summary>発送済ボタンクリック</summary>
    Private Sub btnSend_Click(sender As Object, e As EventArgs) Handles btnSend.Click
        If dgvList.CurrentRow Is Nothing Then
            lblMessage.Text = "発送済にする行を選択してください。"
            Return
        End If

        Dim selected As udcSOOperation = _list(dgvList.CurrentRow.Index)
        If MessageBox.Show(String.Format("発送単位 {0} を発送済にします。" & vbCrLf & "よろしいですか？", selected.NcSO), "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim list As New List(Of String) From {selected.NcSO}
            Dim result As enumResult = _da.ChangeSendStatus(list, "1")

            If result = enumResult.Success Then
                MessageBox.Show("発送済に更新しました。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DoSearch()
            Else
                MessageBox.Show("更新に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        MessageBox.Show("印刷機能は準備中です。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvList.CurrentRow Is Nothing Then
            lblMessage.Text = "削除する行を選択してください。"
            Return
        End If

        Dim selected As udcSOOperation = _list(dgvList.CurrentRow.Index)
        If MessageBox.Show(String.Format("発送単位 {0} を削除します。" & vbCrLf & "よろしいですか？", selected.NcSO), "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            ' TODO: 削除処理を実装
            MessageBox.Show("削除機能は準備中です。", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub dgvList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvList.CellDoubleClick
        If e.RowIndex >= 0 Then
            btnDetail.PerformClick()
        End If
    End Sub

End Class
