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
''' データインポート/エクスポートフォーム
''' CSV ファイルのインポート・エクスポートを行う
''' </summary>
Public Class frmDataImport
    Inherits frmBaseForm

    ' UI コントロール
    Private WithEvents radioImport As RadioButton
    Private WithEvents radioExport As RadioButton
    Private WithEvents grpFile As GroupBox
    Private WithEvents txtFilePath As TextBox
    Private WithEvents btnBrowse As Button
    Private WithEvents grpPreview As GroupBox
    Private WithEvents dgvPreview As DataGridView
    Private WithEvents btnExecute As Button
    Private WithEvents btnClose As Button
    Private WithEvents lblStatus As Label

    ' データアクセス
    Private _da As clsNoticeDataAccess
    Private _importData As New List(Of String())()
    Private _isExecuting As Boolean = False
    Private _exportFilePath As String = ""

    Public Sub New(da As clsNoticeDataAccess)
        InitializeComponent()
        _da = da
    End Sub

    Private Sub InitializeComponent()
        Me.Text = "外部 IF（インポート/エクスポート）"
        Me.Size = New Size(700, 650)
        Me.StartPosition = FormStartPosition.CenterParent
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.KeyPreview = True

        Dim yPos As Integer = 10

        ' 処理種別選択
        radioImport = New RadioButton() With {
            .Text = "インポート（CSV 取込）",
            .Location = New Point(20, yPos),
            .AutoSize = True,
            .Checked = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        yPos += 25

        radioExport = New RadioButton() With {
            .Text = "エクスポート（CSV 出力）",
            .Location = New Point(20, yPos),
            .AutoSize = True,
            .Font = New Font("MS P Gothic", 9.75!)
        }
        yPos += 35

        ' ファイル選択
        grpFile = New GroupBox() With {
            .Text = "ファイル選択",
            .Location = New Point(10, yPos),
            .Size = New Size(660, 60),
            .Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)
        }

        txtFilePath = New TextBox() With {
            .Location = New Point(15, 22),
            .Size = New Size(520, 19),
            .Font = New Font("MS UI Gothic", 9.0!)
        }

        btnBrowse = New Button() With {
            .Text = "参照...",
            .Location = New Point(545, 20),
            .Size = New Size(100, 24),
            .Font = New Font("MS P Gothic", 9.0!)
        }

        grpFile.Controls.Add(txtFilePath)
        grpFile.Controls.Add(btnBrowse)

        yPos += 80

        ' プレビュー
        grpPreview = New GroupBox() With {
            .Text = "データプレビュー",
            .Location = New Point(10, yPos),
            .Size = New Size(660, 380),
            .Font = New Font("MS P Gothic", 9.0!, FontStyle.Bold)
        }

        dgvPreview = New DataGridView() With {
            .Location = New Point(15, 20),
            .Size = New Size(630, 345),
            .AllowUserToAddRows = False,
            .AllowUserToDeleteRows = False,
            .ReadOnly = True,
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            .MultiSelect = False,
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            .Font = New Font("MS UI Gothic", 9.0!)
        }

        grpPreview.Controls.Add(dgvPreview)

        yPos += 400

        ' ステータス
        lblStatus = New Label() With {
            .Location = New Point(10, yPos),
            .Size = New Size(660, 24),
            .BorderStyle = BorderStyle.Fixed3D,
            .BackColor = Color.White,
            .Font = New Font("MS UI Gothic", 9.0!),
            .TextAlign = ContentAlignment.MiddleLeft
        }

        yPos += 35

        ' 実行ボタン
        btnExecute = New Button() With {
            .Text = "実行 (F5)",
            .Location = New Point(20, yPos),
            .Size = New Size(150, 30),
            .Font = New Font("MS P Gothic", 9.75!, FontStyle.Bold),
            .Tag = "F5"
        }
        btnClose = New Button() With {
            .Text = "終了 (F1)",
            .Location = New Point(560, yPos),
            .Size = New Size(100, 30),
            .Font = New Font("MS P Gothic", 9.75!),
            .Tag = "F1"
        }

        Me.Controls.Add(radioImport)
        Me.Controls.Add(radioExport)
        Me.Controls.Add(grpFile)
        Me.Controls.Add(grpPreview)
        Me.Controls.Add(lblStatus)
        Me.Controls.Add(btnExecute)
        Me.Controls.Add(btnClose)

        AddHandler radioImport.CheckedChanged, AddressOf OnModeChanged
        AddHandler radioExport.CheckedChanged, AddressOf OnModeChanged
    End Sub

    Private Sub OnModeChanged(sender As Object, e As EventArgs)
        UpdateUI()
    End Sub

    Private Sub UpdateUI()
        Dim isImport As Boolean = radioImport.Checked
        grpFile.Enabled = isImport
        grpPreview.Text = If(isImport, "データプレビュー（インポート前確認）", "エクスポートプレビュー")
        btnExecute.Text = If(isImport, "インポート実行 (F5)", "エクスポート実行 (F5)")

        If Not isImport Then
            _exportFilePath = Path.Combine(Application.StartupPath, "export",
                $"notice_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv")
            txtFilePath.Text = _exportFilePath
        Else
            txtFilePath.Text = ""
            _exportFilePath = ""
        End If
    End Sub

    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "CSV ファイル (*.csv)|*.csv|すべてのファイル (*.*)|*.*"
            ofd.Title = "インポートファイルを選択"

            If ofd.ShowDialog(Me) = DialogResult.OK Then
                txtFilePath.Text = ofd.FileName
                LoadPreview(ofd.FileName)
            End If
        End Using
    End Sub

    Private Sub LoadPreview(filePath As String)
        _importData.Clear()
        dgvPreview.Rows.Clear()

        Try
            Using reader As New StreamReader(filePath, Encoding.GetEncoding("Shift_JIS"))
                Dim lineNum As Integer = 0
                Dim headers As String() = Nothing

                While Not reader.EndOfStream
                    Dim line As String = reader.ReadLine()
                    Dim fields As String() = ParseCsvLine(line)

                    If lineNum = 0 Then
                        headers = fields
                        SetupPreviewColumns(headers)
                    Else
                        _importData.Add(fields)
                        dgvPreview.Rows.Add(fields)
                    End If

                    lineNum += 1
                    If lineNum > 100 Then
                        lblStatus.Text = "最初の 100 行のみ表示しています"
                        Exit While
                    End If
                End While

                lblStatus.Text = $"{lineNum - 1} 行を読み込みました"
            End Using
        Catch ex As Exception
            MessageBox.Show($"ファイル読込エラー：{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            lblStatus.Text = "エラー：" & ex.Message
        End Try
    End Sub

    Private Function ParseCsvLine(line As String) As String()
        Dim fields As New List(Of String)()
        Dim current As New StringBuilder()
        Dim inQuotes As Boolean = False

        For i As Integer = 0 To line.Length - 1
            Dim c As Char = line(i)

            If c = """" Then
                If inQuotes AndAlso i < line.Length - 1 AndAlso line(i + 1) = """" Then
                    current.Append("""")
                    i += 1
                Else
                    inQuotes = Not inQuotes
                End If
            ElseIf c = ","c AndAlso Not inQuotes Then
                fields.Add(current.ToString())
                current.Clear()
            Else
                current.Append(c)
            End If
        Next

        fields.Add(current.ToString())
        Return fields.ToArray()
    End Function

    Private Sub SetupPreviewColumns(headers As String())
        dgvPreview.Columns.Clear()
        For Each header As String In headers
            dgvPreview.Columns.Add(header, header)
        Next
    End Sub

    Private Async Sub btnExecute_Click(sender As Object, e As EventArgs) Handles btnExecute.Click
        If _isExecuting Then
            MessageBox.Show("処理が実行中です。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If radioImport.Checked Then
            If String.IsNullOrEmpty(txtFilePath.Text) OrElse Not File.Exists(txtFilePath.Text) Then
                MessageBox.Show("インポートファイルを選択してください。", "警告", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If
        End If

        Dim confirmResult As DialogResult = MessageBox.Show(
            If(radioImport.Checked, "インポートを実行します。" & vbCrLf & "よろしいですか？", "エクスポートを実行します。" & vbCrLf & "よろしいですか？"),
            "確認",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If confirmResult <> DialogResult.Yes Then
            Return
        End If

        _isExecuting = True
        btnExecute.Enabled = False
        lblStatus.Text = "処理実行中..."

        Try
            Await System.Threading.Tasks.Task.Run(Function() Execute())
        Catch ex As Exception
            MessageBox.Show($"エラー：{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            _isExecuting = False
            btnExecute.Enabled = True
        End Try
    End Sub

    Private Function Execute() As enumResult
        If radioImport.Checked Then
            Return ExecuteImport()
        Else
            Return ExecuteExport()
        End If
    End Function

    Private Function ExecuteImport() As enumResult
        Dim filePath As String = txtFilePath.Text
        Dim successCount As Integer = 0
        Dim errorCount As Integer = 0
        Dim errors As New List(Of String)()

        Try
            Using reader As New StreamReader(filePath, Encoding.GetEncoding("Shift_JIS"))
                Dim lineNum As Integer = 0
                Dim headers As String() = Nothing

                While Not reader.EndOfStream
                    Dim line As String = reader.ReadLine()
                    Dim fields As String() = ParseCsvLine(line)

                    If lineNum = 0 Then
                        headers = fields
                    Else
                        ' インポート処理
                        Dim result As enumResult = ImportRecord(fields, headers)
                        If result = enumResult.Success Then
                            successCount += 1
                        Else
                            errorCount += 1
                            errors.Add($"{lineNum} 行目：インポート失敗")
                        End If
                    End If

                    lineNum += 1
                End While
            End Using

            Me.Invoke(New Action(Sub()
                lblStatus.Text = $"完了：{successCount} 件正常、{errorCount} 件エラー"
                If errorCount > 0 Then
                    MessageBox.Show($"インポート完了" & vbCrLf & $"正常：{successCount} 件" & vbCrLf & $"エラー：{errorCount} 件" & vbCrLf & String.Join(vbCrLf, errors), "結果", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    MessageBox.Show($"インポートが完了しました。（{successCount} 件）", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Sub))

            Return enumResult.Success
        Catch ex As Exception
            Me.Invoke(New Action(Sub()
                lblStatus.Text = "エラー：" & ex.Message
                MessageBox.Show($"インポートエラー：{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Sub))
            Return enumResult.Fail
        End Try
    End Function

    Private Function ImportRecord(fields As String(), headers As String()) As enumResult
        ' CSVヘッダとDBカラムの対応表（日本語→カラム名）
        Dim headerMap As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
            {"通知番号", "NC_NOTICE"}, {"NC_NOTICE", "NC_NOTICE"},
            {"通知コード", "CD_NOTICE"}, {"CD_NOTICE", "CD_NOTICE"},
            {"送付先区分", "CT_SEND_TO"}, {"CT_SEND_TO", "CT_SEND_TO"},
            {"送付先コード", "CD_SEND_TO_1"}, {"CD_SEND_TO_1", "CD_SEND_TO_1"},
            {"送付先名称", "NM_SEND_TO"}, {"NM_SEND_TO", "NM_SEND_TO"},
            {"送付日", "DT_SEND"}, {"DT_SEND", "DT_SEND"},
            {"印刷状態", "CT_PRINT_STATUS"}, {"CT_PRINT_STATUS", "CT_PRINT_STATUS"},
            {"発送状態", "CT_SEND_STATUS"}, {"CT_SEND_STATUS", "CT_SEND_STATUS"}
        }

        Dim udc As New udcNotice()

        For i As Integer = 0 To Math.Min(fields.Length - 1, headers.Length - 1)
            Dim dbCol As String = ""
            If headerMap.TryGetValue(headers(i).Trim(), dbCol) Then
                Select Case dbCol
                    Case "CD_NOTICE"
                        udc.Header.CdNotice = fields(i)
                    Case "CT_SEND_TO"
                        udc.Header.CtSendTo = fields(i)
                    Case "CD_SEND_TO_1"
                        udc.Header.CdSendTo1 = fields(i)
                    Case "NM_SEND_TO"
                        udc.Header.NmSendTo = fields(i)
                    Case "DT_SEND"
                        udc.Header.DtSend = fields(i)
                    Case "CT_PRINT_STATUS"
                        udc.Header.CtPrintStatus = fields(i)
                    Case "CT_SEND_STATUS"
                        udc.Header.CtSendStatus = fields(i)
                End Select
            End If
        Next

        ' 通知コード必須チェック
        If String.IsNullOrEmpty(udc.Header.CdNotice) Then
            Return enumResult.Fail
        End If

        ' 通知番号自動採番（DBシーケンス使用）
        udc.Header.NcNotice = _da.GetNextNoticeNo()

        Return _da.CreateNotice(udc)
    End Function

    Private Function GenerateNcNotice() As String
        Return "NC" & DateTime.Now.ToString("yyyyMMddHHmmssfff")
    End Function

    Private Function ExecuteExport() As enumResult
        Try
            Dim list As New List(Of clsHdrNotice)()
            Dim param As New udcSeekParameter()
            Dim result As enumResult = _da.ReadNoticeList(param, list)

            If result <> enumResult.Success Then
                Me.Invoke(New Action(Sub()
                    lblStatus.Text = "データ取得に失敗しました。"
                    MessageBox.Show("データ取得に失敗しました。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Sub))
                Return enumResult.Fail
            End If

            Dim filePath As String = _exportFilePath
            If String.IsNullOrEmpty(filePath) Then
                filePath = Path.Combine(Application.StartupPath, "export",
                    $"notice_export_{DateTime.Now:yyyyMMdd_HHmmss}.csv")
            End If

            Dim dir As String = Path.GetDirectoryName(filePath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            Using writer As New StreamWriter(filePath, False, Encoding.UTF8)
                ' ヘッダ（半角カンマ区切り）
                writer.WriteLine("通知番号,通知コード,送付先区分,送付先コード,送付先名称,送付日,印刷状態,発送状態")

                ' データ
                For Each row As clsHdrNotice In list
                    Dim line As String = String.Join(",",
                        EscapeCsv(row.NcNotice),
                        EscapeCsv(row.CdNotice),
                        EscapeCsv(row.CtSendTo),
                        EscapeCsv(row.CdSendTo1),
                        EscapeCsv(row.NmSendTo),
                        EscapeCsv(row.DtSend),
                        EscapeCsv(row.CtPrintStatus),
                        EscapeCsv(row.CtSendStatus)
                    )
                    writer.WriteLine(line)
                Next
            End Using

            Me.Invoke(New Action(Sub()
                lblStatus.Text = $"エクスポート完了：{list.Count} 件"
                MessageBox.Show($"エクスポートが完了しました。" & vbCrLf & $"出力先：{filePath}" & vbCrLf & $"件数：{list.Count} 件", "情報", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End Sub))

            Return enumResult.Success
        Catch ex As Exception
            Me.Invoke(New Action(Sub()
                lblStatus.Text = "エラー：" & ex.Message
                MessageBox.Show($"エクスポートエラー：{ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Sub))
            Return enumResult.Fail
        End Try
    End Function

    Private Function EscapeCsv(value As String) As String
        If String.IsNullOrEmpty(value) Then Return ""
        If value.Contains(",") OrElse value.Contains("""") OrElse value.Contains(vbLf) OrElse value.Contains(vbCr) Then
            Return """" & value.Replace("""", """""") & """"
        End If
        Return value
    End Function

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.DialogResult = DialogResult.Cancel
        Me.Close()
    End Sub

    Private Sub frmDataImport_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.KeyCode = Keys.F5 AndAlso Not _isExecuting Then
            e.Handled = True
            btnExecute.PerformClick()
        ElseIf e.KeyCode = Keys.F1 AndAlso Not _isExecuting Then
            e.Handled = True
            btnClose.PerformClick()
        End If
    End Sub

End Class
