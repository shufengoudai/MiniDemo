Imports System
Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel

''' <summary>
''' フィームベースクラス
''' Enter→Tab変換、ファンクションキー処理、パラメータ管理を提供する
''' </summary>
Public Class frmBaseForm
    Inherits System.Windows.Forms.Form

    Private _bl_force_end As Boolean = False
    Private _bl_closing As Boolean = False

    Public Sub New()
        Me.Font = New Font("MS UI Gothic", 9.75!)
    End Sub

    ''' <summary>強制終了フラグ</summary>
    Public Property BlForceEnd As Boolean
        Get
            Return _bl_force_end
        End Get
        Set(value As Boolean)
            _bl_force_end = value
        End Set
    End Property

    ''' <summary>クローズ中フラグ</summary>
    Public Property BlClosing As Boolean
        Get
            Return _bl_closing
        End Get
        Set(value As Boolean)
            _bl_closing = value
        End Set
    End Property

    ''' <summary>
    ''' キーボード入力のインターセプト
    ''' Enter→Tab変換、F1～F12のファンクションキー処理
    ''' </summary>
    Protected Overrides Function ProcessDialogKey(iKeyData As Keys) As Boolean
        ' Enter → Tab 変換（Button以外）
        If iKeyData = Keys.Enter Then
            If Not (TypeOf Me.ActiveControl Is Button) Then
                Return ProcessDialogKey(Keys.Tab)
            End If
        End If

        ' Shift+Enter → Shift+Tab
        If iKeyData = (Keys.Enter Or Keys.Shift) Then
            Return ProcessDialogKey(Keys.Tab Or Keys.Shift)
        End If

        Return MyBase.ProcessDialogKey(iKeyData)
    End Function

    ''' <summary>
    ''' コマンドキーのインターセプト
    ''' ProcessCmdKeyはDataGridView等のコントロールより先に呼ばれるため、
    ''' F1～F12キーを確実に捕捉する
    ''' </summary>
    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If keyData >= Keys.F1 AndAlso keyData <= Keys.F12 Then
            Dim funcKey As enumFunctionKey = CType(keyData - Keys.F1 + 1, enumFunctionKey)
            If SendPressFunction(funcKey) Then Return True
        End If
        Return MyBase.ProcessCmdKey(msg, keyData)
    End Function

    ''' <summary>
    ''' フォーム初期化
    ''' </summary>
    Public Overridable Function FormInit(p_str_param As String) As enumResult
        Return enumResult.Success
    End Function

    ''' <summary>
    ''' フォーム終了処理
    ''' </summary>
    Public Overridable Function FormTerm() As String
        Return ""
    End Function

    ''' <summary>
    ''' ファンクションキーボタンにクリックイベントを送る
    ''' </summary>
    Private Function SendPressFunction(p_func_key As enumFunctionKey) As Boolean
        Dim btn As Button = FindFunctionButton(p_func_key)
        If btn IsNot Nothing AndAlso btn.Enabled Then
            btn.PerformClick()
            Return True
        End If
        Return False
    End Function

    ''' <summary>
    ''' フォーム上から指定ファンクションキーのボタンを検索する
    ''' </summary>
    Private Function FindFunctionButton(p_func_key As enumFunctionKey) As Button
        Return FindFunctionButtonNest(Me, p_func_key)
    End Function

    Private Function FindFunctionButtonNest(parent As Control, p_func_key As enumFunctionKey) As Button
        For Each ctl As Control In parent.Controls
            If TypeOf ctl Is Button Then
                Dim btn As Button = DirectCast(ctl, Button)
                If btn.Tag IsNot Nothing AndAlso btn.Tag.ToString() = "F" & CInt(p_func_key).ToString() Then
                    Return btn
                End If
            End If
            If ctl.HasChildren Then
                Dim found As Button = FindFunctionButtonNest(ctl, p_func_key)
                If found IsNot Nothing Then Return found
            End If
        Next
        Return Nothing
    End Function

    ''' <summary>
    ''' フォームクローズ時の処理
    ''' </summary>
    Protected Overrides Sub OnClosing(e As CancelEventArgs)
        If _bl_force_end Then
            e.Cancel = False
        End If
        _bl_closing = True
        MyBase.OnClosing(e)
    End Sub

    ''' <summary>
    ''' メッセージ表示
    ''' </summary>
    Public Overridable Overloads Function ShowMessage(p_type As enumMsgType, p_msg As String, ParamArray p_args() As String) As DialogResult
        Dim msg As String = String.Format(p_msg, p_args)
        Select Case p_type
            Case enumMsgType.msgInformation, enumMsgType.msgOkInf
                Return MessageBox.Show(msg, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Information)
            Case enumMsgType.msgWarning, enumMsgType.msgOkWrn
                Return MessageBox.Show(msg, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Case enumMsgType.msgErrorOperation, enumMsgType.msgErrorProcess, enumMsgType.msgErrorSystem
                Return MessageBox.Show(msg, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.Error)
            Case enumMsgType.msgConfirmInf, enumMsgType.msgConfirmWrn
                Return MessageBox.Show(msg, Me.Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            Case Else
                Return MessageBox.Show(msg, Me.Text, MessageBoxButtons.OK, MessageBoxIcon.None)
        End Select
    End Function

End Class
