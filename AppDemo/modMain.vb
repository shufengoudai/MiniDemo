Imports System
Imports System.Windows.Forms
Imports MiniDemo.CoreLib

''' <summary>
''' アプリケーションエントリポイント
''' </summary>
Module modMain

    <STAThread()>
    Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        ' DB初期化（テーブルがなければ自動作成）
        Dim da As New clsNoticeDataAccess()
        Dim initResult As enumResult = da.InitializeDatabase()
        If initResult <> enumResult.Success Then
            MessageBox.Show("データベースの初期化に失敗しました。", "初期化エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' 発送単位テーブル初期化
        Dim daSO As New clsSOOperationDataAccess()
        Dim initResultSO As enumResult = daSO.InitializeDatabase()
        If initResultSO <> enumResult.Success Then
            MessageBox.Show("発送単位テーブルの初期化に失敗しました。", "初期化エラー", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        Application.Run(New frmMainMenu())
    End Sub

End Module
