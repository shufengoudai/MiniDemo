Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 通知書編集フォーム
''' 新規作成・編集両対応
''' </summary>
Public Class frmNoticeEdit
    Inherits frmBaseForm

    Private _da As clsNoticeDataAccess
    Private _udc As New udcNotice()
    Private _udc_original As udcNotice
    Private _is_new As Boolean = True
    Private _nc_notice As String = ""

    ' UIコントロール
    Private txtNcNotice As TextBox
    Private txtCdNotice As TextBox
    Private cboSendTo As ComboBox
    Private txtCdSendTo As TextBox
    Private txtNmSendTo As TextBox
    Private txtAdSendTo As TextBox
    Private txtDtSend As TextBox
    Private txtRemark As TextBox
    Private dgvDetails As DataGridView
    Private WithEvents btnOk As Button
    Private WithEvents btnCancel As Button

    ''' <summary>新規モードで開く</summary>
    Public Sub SetNewMode(p_da As clsNoticeDataAccess)
        _da = p_da
        _is_new = True
    End Sub

    ''' <summary>編集モードで開く</summary>
    Public Sub SetEditMode(p_da As clsNoticeDataAccess, p_nc_notice As String)
        _da = p_da
        _is_new = False
        _nc_notice = p_nc_notice
    End Sub

    Private Sub frmNoticeEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.Text = If(_is_new, "通知書 新規作成", "通知書 編集")
        Me.Size = New Size(800, 600)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.KeyPreview = True
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False

        InitControls()

        If _is_new Then
            _udc.Header.NcNotice = _da.GetNextNoticeNo()
            txtNcNotice.Text = _udc.Header.NcNotice
        Else
            Dim result As enumResult = _da.ReadNotice(_nc_notice, _udc)
            If result <> enumResult.Success Then
                MessageBox.Show("データの読み込みに失敗しました。")
                Me.DialogResult = DialogResult.Cancel
                Me.Close()
                Return
            End If
            _udc_original = CType(CloneUdc(_udc), udcNotice)
            SetDataToForm()
        End If
    End Sub

    Private Sub InitControls()
        Dim yPos As Integer = 12

        ' 通知番号
        AddLabel("通知番号:", 20, yPos)
        txtNcNotice = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(140, 19), .ReadOnly = True, .BackColor = SystemColors.Control}
        txtNcNotice.Font = New Font("MS P Gothic", 9.75!)
        yPos += 24

        ' 通知コード
        AddLabel("通知コード:", 20, yPos)
        txtCdNotice = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(140, 19)}
        txtCdNotice.Font = New Font("MS P Gothic", 9.75!)
        txtCdNotice.BackColor = Color.FromArgb(255, 255, 192)
        yPos += 24

        ' 送付先区分
        AddLabel("送付先区分:", 20, yPos)
        cboSendTo = New ComboBox() With {.Location = New Point(130, yPos), .Size = New Size(200, 19), .DropDownStyle = ComboBoxStyle.DropDownList}
        cboSendTo.Font = New Font("MS P Gothic", 9.75!)
        cboSendTo.Items.AddRange({"01:顧客", "02:取引先", "03:部門", "04:担当者"})
        yPos += 24

        ' 送付先コード
        AddLabel("送付先コード:", 20, yPos)
        txtCdSendTo = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(140, 19)}
        txtCdSendTo.Font = New Font("MS P Gothic", 9.75!)
        txtCdSendTo.BackColor = Color.FromArgb(255, 255, 192)
        yPos += 24

        ' 送付先名称
        AddLabel("送付先名称:", 20, yPos)
        txtNmSendTo = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(400, 19)}
        txtNmSendTo.Font = New Font("MS P Gothic", 9.75!)
        yPos += 24

        ' 送付先住所
        AddLabel("送付先住所:", 20, yPos)
        txtAdSendTo = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(400, 19)}
        txtAdSendTo.Font = New Font("MS P Gothic", 9.75!)
        yPos += 24

        ' 送付日
        AddLabel("送付日:", 20, yPos)
        txtDtSend = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(140, 19)}
        txtDtSend.Font = New Font("MS P Gothic", 9.75!)
        txtDtSend.BackColor = Color.FromArgb(255, 255, 192)
        yPos += 28

        ' 備考
        AddLabel("備考:", 20, yPos)
        txtRemark = New TextBox() With {.Location = New Point(130, yPos), .Size = New Size(400, 50), .Multiline = True, .ScrollBars = ScrollBars.Vertical}
        txtRemark.Font = New Font("MS P Gothic", 9.75!)
        yPos += 56

        ' 明細グリッド
        AddLabel("明細:", 20, yPos)
        yPos += 18

        dgvDetails = New DataGridView() With {.Location = New Point(20, yPos), .Size = New Size(740, 150), .AllowUserToAddRows = True, .AllowUserToDeleteRows = True}
        dgvDetails.EnableHeadersVisualStyles = False
        dgvDetails.ColumnHeadersDefaultCellStyle.BackColor = SystemColors.Control
        dgvDetails.ColumnHeadersDefaultCellStyle.ForeColor = SystemColors.ControlText
        dgvDetails.ColumnHeadersDefaultCellStyle.Font = New Font("MS UI Gothic", 9.0!)
        dgvDetails.DefaultCellStyle.Font = New Font("MS UI Gothic", 9.0!)
        dgvDetails.RowTemplate.Height = 18
        dgvDetails.Columns.Add("NO_SEQ", "行番号")
        dgvDetails.Columns.Add("NM_ITEM", "項目名")
        dgvDetails.Columns.Add("QT_AMOUNT", "数量")
        dgvDetails.Columns.Add("CT_UNIT", "単位")
        dgvDetails.Columns.Add("NT_REMARK", "備考")
        dgvDetails.Columns("NO_SEQ").ValueType = GetType(Integer)
        dgvDetails.Columns("QT_AMOUNT").ValueType = GetType(Decimal)

        ' ボタン
        btnOk = New Button() With {.Text = "登録(F12)", .Location = New Point(520, 510), .Size = New Size(110, 32), .Tag = "F12"}
        btnCancel = New Button() With {.Text = "取消(F1)", .Location = New Point(640, 510), .Size = New Size(110, 32), .Tag = "F1", .CausesValidation = False}

        Me.Controls.AddRange({txtNcNotice, txtCdNotice, cboSendTo, txtCdSendTo, txtNmSendTo, txtAdSendTo, txtDtSend, txtRemark, dgvDetails, btnOk, btnCancel})
    End Sub

    Private Sub AddLabel(p_text As String, p_x As Integer, p_y As Integer)
        Dim lbl As New Label() With {.Text = p_text, .Location = New Point(p_x, p_y + 3), .AutoSize = True}
        Me.Controls.Add(lbl)
    End Sub

    Private Sub SetDataToForm()
        With _udc.Header
            txtNcNotice.Text = .NcNotice
            txtCdNotice.Text = .CdNotice
            If .CtSendTo.Length >= 2 Then
                For i As Integer = 0 To cboSendTo.Items.Count - 1
                    If cboSendTo.Items(i).ToString().StartsWith(.CtSendTo) Then
                        cboSendTo.SelectedIndex = i
                        Exit For
                    End If
                Next
            End If
            txtCdSendTo.Text = .CdSendTo1
            txtNmSendTo.Text = .NmSendTo
            txtAdSendTo.Text = .AdSendTo
            txtDtSend.Text = .DtSend
            txtRemark.Text = .NtRemark
        End With

        dgvDetails.Rows.Clear()
        For Each dtl As clsDtlNotice In _udc.Details
            dgvDetails.Rows.Add(dtl.NoSeq, dtl.NmItem, dtl.QtAmount, dtl.CtUnit, dtl.NtRemark)
        Next
    End Sub

    Private Function GetFormData() As udcNotice
        Dim udc As New udcNotice()

        With udc.Header
            .NcNotice = txtNcNotice.Text.Trim()
            .CdNotice = txtCdNotice.Text.Trim()
            If cboSendTo.SelectedIndex >= 0 Then
                .CtSendTo = cboSendTo.Text.Substring(0, 2)
            End If
            .CdSendTo1 = txtCdSendTo.Text.Trim()
            .NmSendTo = txtNmSendTo.Text.Trim()
            .AdSendTo = txtAdSendTo.Text.Trim()
            .DtSend = txtDtSend.Text.Trim()
            .NtRemark = txtRemark.Text.Trim()
            .IdEntry = "DEMO"
        End With

        For Each row As DataGridViewRow In dgvDetails.Rows
            If row.IsNewRow Then Continue For
            Dim dtl As New clsDtlNotice()
            dtl.NcNotice = udc.Header.NcNotice
            dtl.NoSeq = If(IsDBNull(row.Cells("NO_SEQ").Value), 0, CInt(row.Cells("NO_SEQ").Value))
            dtl.NmItem = If(IsDBNull(row.Cells("NM_ITEM").Value), "", row.Cells("NM_ITEM").Value.ToString())
            dtl.QtAmount = If(IsDBNull(row.Cells("QT_AMOUNT").Value), 0D, CDec(row.Cells("QT_AMOUNT").Value))
            dtl.CtUnit = If(IsDBNull(row.Cells("CT_UNIT").Value), "", row.Cells("CT_UNIT").Value.ToString())
            dtl.NtRemark = If(IsDBNull(row.Cells("NT_REMARK").Value), "", row.Cells("NT_REMARK").Value.ToString())
            udc.Details.Add(dtl)
        Next

        ' 行番号再採番
        For i As Integer = 0 To udc.Details.Count - 1
            udc.Details(i).NoSeq = i + 1
        Next

        Return udc
    End Function

    Private Sub btnOk_Click(sender As Object, e As EventArgs) Handles btnOk.Click
        ' 入力チェック
        If String.IsNullOrEmpty(txtCdNotice.Text.Trim()) Then
            MessageBox.Show("通知コードを入力してください。", "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCdNotice.Focus()
            Return
        End If

        Dim udc As udcNotice = GetFormData()
        Dim result As enumResult

        If _is_new Then
            result = _da.CreateNotice(udc)
        Else
            result = _da.UpdateNotice(udc, _udc_original)
        End If

        Select Case result
            Case enumResult.Success
                Me.DialogResult = DialogResult.OK
                Me.Close()
            Case enumResult.ExclusiveError
                MessageBox.Show("他のユーザーが使用中です。", "排他エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Case Else
                MessageBox.Show("登録に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Select
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    ''' <summary>簡易ディープコピー</summary>
    Private Function CloneUdc(p_source As udcNotice) As udcNotice
        Dim dest As New udcNotice()
        With dest.Header
            .NcNotice = p_source.Header.NcNotice
            .CdNotice = p_source.Header.CdNotice
            .CtSendTo = p_source.Header.CtSendTo
            .CdSendTo1 = p_source.Header.CdSendTo1
            .CdSendTo2 = p_source.Header.CdSendTo2
            .NmSendTo = p_source.Header.NmSendTo
            .AdSendTo = p_source.Header.AdSendTo
            .DtSend = p_source.Header.DtSend
            .CtPrintStatus = p_source.Header.CtPrintStatus
            .CtSendStatus = p_source.Header.CtSendStatus
            .NtRemark = p_source.Header.NtRemark
            .FlDelete = p_source.Header.FlDelete
        End With
        For Each d As clsDtlNotice In p_source.Details
            dest.Details.Add(New clsDtlNotice() With {
                .NcNotice = d.NcNotice, .NoSeq = d.NoSeq, .NmItem = d.NmItem,
                .QtAmount = d.QtAmount, .CtUnit = d.CtUnit, .NtRemark = d.NtRemark})
        Next
        Return dest
    End Function

End Class
