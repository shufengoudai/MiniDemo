Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports MiniDemo.CoreLib

''' <summary>
''' メインメニューフォーム
''' 各機能への入り口
''' </summary>
Public Class frmMainMenu
    Inherits frmBaseForm

    Private WithEvents btnNotice As Button
    Private WithEvents btnSOOperation As Button
    Private WithEvents btnBatch As Button
    Private WithEvents btnImport As Button
    Private WithEvents btnReport As Button
    Private WithEvents btnClose As Button

    Public Sub New()
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.Size = New Size(460, 420)
        Me.Text = "MiniDemo メインメニュー"
        Me.FormBorderStyle = FormBorderStyle.FixedDialog
        Me.MaximizeBox = False

        InitControls()
    End Sub

    Private Sub InitControls()
        Dim yPos As Integer = 20

        ' 通知書管理
        btnNotice = New Button() With {
            .Text = "通知書管理 (F2)",
            .Location = New Point(50, yPos),
            .Size = New Size(340, 50),
            .Font = New Font("MS P Gothic", 12.0!, FontStyle.Bold),
            .Tag = "F2"
        }
        yPos += 60

        ' 発送単位管理
        btnSOOperation = New Button() With {
            .Text = "発送単位管理 (F3)",
            .Location = New Point(50, yPos),
            .Size = New Size(340, 50),
            .Font = New Font("MS P Gothic", 12.0!, FontStyle.Bold),
            .Tag = "F3"
        }
        yPos += 60

        ' バッチ処理
        btnBatch = New Button() With {
            .Text = "バッチ処理 (F4)",
            .Location = New Point(50, yPos),
            .Size = New Size(340, 50),
            .Font = New Font("MS P Gothic", 12.0!, FontStyle.Bold),
            .Tag = "F4"
        }
        yPos += 60

        ' 外部 IF（インポート/エクスポート）
        btnImport = New Button() With {
            .Text = "外部 IF (インポート/エクスポート) (F5)",
            .Location = New Point(50, yPos),
            .Size = New Size(340, 50),
            .Font = New Font("MS P Gothic", 12.0!, FontStyle.Bold),
            .Tag = "F5"
        }
        yPos += 60

        ' 帳票出力
        btnReport = New Button() With {
            .Text = "帳票出力 (F6)",
            .Location = New Point(50, yPos),
            .Size = New Size(340, 50),
            .Font = New Font("MS P Gothic", 12.0!, FontStyle.Bold),
            .Tag = "F6"
        }
        yPos += 70

        ' 終了
        btnClose = New Button() With {
            .Text = "終了 (F1)",
            .Location = New Point(50, yPos),
            .Size = New Size(340, 40),
            .Font = New Font("MS P Gothic", 12.0!, FontStyle.Bold),
            .Tag = "F1"
        }

        Me.Controls.Add(btnNotice)
        Me.Controls.Add(btnSOOperation)
        Me.Controls.Add(btnBatch)
        Me.Controls.Add(btnImport)
        Me.Controls.Add(btnReport)
        Me.Controls.Add(btnClose)
    End Sub

    Private Sub btnNotice_Click(sender As Object, e As EventArgs) Handles btnNotice.Click
        Dim frm As New frmNoticeManager()
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnSOOperation_Click(sender As Object, e As EventArgs) Handles btnSOOperation.Click
        Dim frm As New frmSOOperationManager()
        frm.ShowDialog(Me)
    End Sub

    Private Sub btnBatch_Click(sender As Object, e As EventArgs) Handles btnBatch.Click
        Dim da As New clsNoticeDataAccess()
        Using dlg As New frmBatchExecute()
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
        Dim da As New clsNoticeDataAccess()
        Using dlg As New frmDataImport(da)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnReport_Click(sender As Object, e As EventArgs) Handles btnReport.Click
        Dim da As New clsNoticeDataAccess()
        Using dlg As New frmReportOutput(da)
            dlg.ShowDialog(Me)
        End Using
    End Sub

    Private Sub btnClose_Click(sender As Object, e As EventArgs) Handles btnClose.Click
        Me.Close()
    End Sub

    Private Sub frmMainMenu_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        Select Case e.KeyCode
            Case Keys.F1
                btnClose.PerformClick()
            Case Keys.F2
                btnNotice.PerformClick()
            Case Keys.F3
                btnSOOperation.PerformClick()
            Case Keys.F4
                btnBatch.PerformClick()
            Case Keys.F5
                btnImport.PerformClick()
            Case Keys.F6
                btnReport.PerformClick()
        End Select
    End Sub

End Class
