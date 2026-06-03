Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.Text
Imports System.Collections.Generic
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 通知書管理メインフォーム
''' 一覧表示、検索、新規作成、編集、印刷、ステータス更新
''' </summary>
Public Class frmNoticeManager
    Inherits frmBaseForm

    ' UIコントロール
    Private WithEvents dgvList As DataGridView
    Private txtNcFrom As TextBox
    Private txtNcTo As TextBox
    Private txtCdNotice As TextBox
    Private cboSendTo As ComboBox
    Private txtNmSendTo As TextBox
    Private cboPrintStatus As ComboBox
    Private WithEvents btnSearch As Button
    Private WithEvents btnCreate As Button
    Private WithEvents btnEdit As Button
    Private WithEvents btnPrint As Button
    Private WithEvents btnDelete As Button
    Private WithEvents btnClose As Button
    Private lblMessage As Label

    ' データアクセス
    Private _da As New clsNoticeDataAccess()
    Private _list As New List(Of clsHdrNotice)()
    ' 帳票出力
    Private _report As clsNoticeReport

    Private Sub frmNoticeManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = "通知書管理"
        Me.Size = New Size(1024, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.KeyPreview = True

        ' 帳票クラス初期化
        _report = New clsNoticeReport(_da)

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

        ' 通知番号
        Dim lbl1 As New Label() With {.Text = "通知番号:", .Location = New Point(10, yPos + 3), .AutoSize = True}
        txtNcFrom = New TextBox() With {.Location = New Point(90, yPos), .Size = New Size(100, 19)}
        txtNcFrom.Font = New Font("MS P Gothic", 9.75!)
        Dim lblWave As New Label() With {.Text = "～", .Location = New Point(195, yPos + 3), .AutoSize = True}
        txtNcTo = New TextBox() With {.Location = New Point(215, yPos), .Size = New Size(100, 19)}
        txtNcTo.Font = New Font("MS P Gothic", 9.75!)

        ' 通知コード
        Dim lbl2 As New Label() With {.Text = "通知コード:", .Location = New Point(340, yPos + 3), .AutoSize = True}
        txtCdNotice = New TextBox() With {.Location = New Point(430, yPos), .Size = New Size(100, 19)}
        txtCdNotice.Font = New Font("MS P Gothic", 9.75!)

        ' 送付先区分
        Dim lbl3 As New Label() With {.Text = "送付先:", .Location = New Point(570, yPos + 3), .AutoSize = True}
        cboSendTo = New ComboBox() With {.Location = New Point(630, yPos), .Size = New Size(130, 19), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboSendTo.Font = New Font("MS P Gothic", 9.75!)
        cboSendTo.Items.AddRange({"", "01:顧客", "02:取引先", "03:部門", "04:担当者"})

        ' 検索ボタン
        btnSearch = New Button() With {.Text = "検索(F5)", .Location = New Point(800, yPos - 2), .Size = New Size(90, 24), .Tag = "F5"}

        Dim yPos2 As Integer = yPos + 24

        ' 送付先名称
        Dim lbl4 As New Label() With {.Text = "送付先名:", .Location = New Point(10, yPos2 + 3), .AutoSize = True}
        txtNmSendTo = New TextBox() With {.Location = New Point(90, yPos2), .Size = New Size(180, 19)}
        txtNmSendTo.Font = New Font("MS P Gothic", 9.75!)

        ' 印刷ステータス
        Dim lbl5 As New Label() With {.Text = "印刷状態:", .Location = New Point(310, yPos2 + 3), .AutoSize = True}
        cboPrintStatus = New ComboBox() With {.Location = New Point(380, yPos2), .Size = New Size(120, 19), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboPrintStatus.Font = New Font("MS P Gothic", 9.75!)
        cboPrintStatus.Items.AddRange({"", "0:未印刷", "1:印刷済"})

        grpSearch.Controls.AddRange({lbl1, txtNcFrom, lblWave, txtNcTo, lbl2, txtCdNotice, lbl3, cboSendTo, btnSearch, lbl4, txtNmSendTo, lbl5, cboPrintStatus})

        ' ===== ボタンエリア =====
        Dim pnlButton As New Panel()
        pnlButton.Dock = DockStyle.Bottom
        pnlButton.Height = 36

        btnCreate = New Button() With {.Text = "新規(F2)", .Location = New Point(10, 4), .Size = New Size(90, 28), .Tag = "F2", .CausesValidation = False}
        btnEdit = New Button() With {.Text = "編集(F3)", .Location = New Point(105, 4), .Size = New Size(90, 28), .Tag = "F3", .CausesValidation = False}
        btnPrint = New Button() With {.Text = "印刷(F4)", .Location = New Point(200, 4), .Size = New Size(90, 28), .Tag = "F4"}
        btnDelete = New Button() With {.Text = "削除(F8)", .Location = New Point(295, 4), .Size = New Size(90, 28), .Tag = "F8"}
        btnClose = New Button() With {.Text = "終了(F1)", .Location = New Point(900, 4), .Size = New Size(90, 28), .Tag = "F1", .CausesValidation = False}

        pnlButton.Controls.AddRange({btnCreate, btnEdit, btnPrint, btnDelete, btnClose})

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
        dgvList.Columns.Add("NC_NOTICE", "通知番号")
        dgvList.Columns.Add("CD_NOTICE", "通知コード")
        dgvList.Columns.Add("CT_SEND_TO", "送付先区分")
        dgvList.Columns.Add("NM_SEND_TO", "送付先名称")
        dgvList.Columns.Add("DT_SEND", "送付日")
        dgvList.Columns.Add("CT_PRINT_STATUS", "印刷状態")
        dgvList.Columns.Add("CT_SEND_STATUS", "発送状態")
        dgvList.Columns.Add("DT_ENTRY", "登録日時")

        ' コントロール追加（順序重要: Fill → Bottom → Top）
        Me.Controls.Add(dgvList)
        Me.Controls.Add(lblMessage)
        Me.Controls.Add(pnlButton)
        Me.Controls.Add(grpSearch)
    End Sub

    ''' <summary>検索実行</summary>
    Private Sub DoSearch()
        Dim param As New udcSeekParameter()
        param.NcNoticeFrom = txtNcFrom.Text.Trim()
        param.NcNoticeTo = txtNcTo.Text.Trim()
        param.CdNotice = txtCdNotice.Text.Trim()

        If cboSendTo.SelectedIndex > 0 Then
            param.CtSendTo = cboSendTo.Text.Substring(0, 2)
        End If
        param.NmSendTo = txtNmSendTo.Text.Trim()

        If cboPrintStatus.SelectedIndex > 0 Then
            param.CtPrintStatus = cboPrintStatus.Text.Substring(0, 1)
        End If

        _list.Clear()
        dgvList.Rows.Clear()

        Dim result As enumResult = _da.ReadNoticeList(param, _list)

        If result = enumResult.Success Then
            For Each row As clsHdrNotice In _list
                Dim printSt As String = If(row.CtPrintStatus = "1", "印刷済", "未印刷")
                Dim sendSt As String = If(row.CtSendStatus = "1", "発送済", "未発送")
                dgvList.Rows.Add(row.NcNotice, row.CdNotice, row.CtSendTo, row.NmSendTo, row.DtSend, printSt, sendSt, row.DtEntry)
            Next
            lblMessage.Text = String.Format("{0}件のデータを取得しました。", _list.Count)
        Else
            lblMessage.Text = "検索に失敗しました。"
        End If
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        DoSearch()
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Using dlg As New frmNoticeEdit()
            dlg.SetNewMode(_da)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                DoSearch()
                lblMessage.Text = "通知書を作成しました。"
            End If
        End Using
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If dgvList.CurrentRow Is Nothing Then
            lblMessage.Text = "編集対象を選択してください。"
            Return
        End If
        Dim nc As String = dgvList.CurrentRow.Cells("NC_NOTICE").Value.ToString()
        Using dlg As New frmNoticeEdit()
            dlg.SetEditMode(_da, nc)
            If dlg.ShowDialog(Me) = DialogResult.OK Then
                DoSearch()
                lblMessage.Text = "通知書を更新しました。"
            End If
        End Using
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs) Handles btnPrint.Click
        If dgvList.CurrentRow Is Nothing Then
            lblMessage.Text = "印刷対象を選択してください。"
            Return
        End If
        Dim nc As String = dgvList.CurrentRow.Cells("NC_NOTICE").Value.ToString()
        Dim ncList As New List(Of String) From {nc}
        Dim result As enumResult = _da.ChangePrintStatus(ncList, "1")
        If result = enumResult.Success Then
            DoSearch()
            lblMessage.Text = "印刷ステータスを更新しました。"
        ElseIf result = enumResult.ExclusiveError Then
            MessageBox.Show("他のユーザーが使用中です。後でもう一度お試しください。", "排他エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If dgvList.CurrentRow Is Nothing Then
            lblMessage.Text = "削除対象を選択してください。"
            Return
        End If
        Dim nc As String = dgvList.CurrentRow.Cells("NC_NOTICE").Value.ToString()
        If MessageBox.Show(String.Format("通知番号 {0} を削除しますか？", nc), "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim udc As New udcNotice()
            Dim result As enumResult = _da.ReadNotice(nc, udc)
            If result = enumResult.Success Then
                udc.Header.FlDelete = "1"
                _da.UpdateNotice(udc, udc)
                DoSearch()
                lblMessage.Text = "削除しました。"
            End If
        End If
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub dgvList_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvList.CellDoubleClick
        If e.RowIndex >= 0 Then
            btnEdit.PerformClick()
        End If
    End Sub

End Class
