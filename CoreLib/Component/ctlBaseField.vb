Imports System
Imports System.Windows.Forms
Imports System.Drawing
Imports System.ComponentModel

''' <summary>
''' テキストフィールド基底コントロール
''' 自動入力チェック、フォーマット、エラー表示を提供する
''' </summary>
<DefaultProperty("Text")>
<ToolboxBitmap(GetType(TextBox))>
Public Class ctlBaseField
    Inherits System.Windows.Forms.TextBox

    Private _bl_auto_check As Boolean = True
    Private _bl_auto_message As Boolean = True
    Private _bl_auto_select As Boolean = True
    Private _bl_checked As Boolean = False
    Private _bl_valid As Boolean = False
    Private _field_type As enumFieldTypes = enumFieldTypes.None
    Private _original_color As Color = SystemColors.Window

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        If Not Me.Enabled Then
            _original_color = Me.BackColor
            Me.BackColor = SystemColors.Control
        Else
            Me.BackColor = _original_color
        End If
    End Sub

    ''' <summary>フォーカス取得時に自動チェックするか</summary>
    <Category("動作"), DefaultValue(True)>
    Public Property BlAutoCheck As Boolean
        Get
            Return _bl_auto_check
        End Get
        Set(value As Boolean)
            _bl_auto_check = value
        End Set
    End Property

    ''' <summary>エラー時にメッセージを表示するか</summary>
    <Category("動作"), DefaultValue(True)>
    Public Property BlAutoMessage As Boolean
        Get
            Return _bl_auto_message
        End Get
        Set(value As Boolean)
            _bl_auto_message = value
        End Set
    End Property

    ''' <summary>フォーカス時に全選択するか</summary>
    <Category("動作"), DefaultValue(True)>
    Public Property BlAutoSelect As Boolean
        Get
            Return _bl_auto_select
        End Get
        Set(value As Boolean)
            _bl_auto_select = value
        End Set
    End Property

    ''' <summary>フィールドタイプ</summary>
    <Category("動作"), DefaultValue(enumFieldTypes.None)>
    Public Property FieldType As enumFieldTypes
        Get
            Return _field_type
        End Get
        Set(value As enumFieldTypes)
            _field_type = value
        End Set
    End Property

    ''' <summary>チェック済みか</summary>
    <Browsable(False)>
    Public ReadOnly Property BlCheckPassed As Boolean
        Get
            Return _bl_checked AndAlso (_bl_valid OrElse String.IsNullOrEmpty(Text))
        End Get
    End Property

    ''' <summary>値が有効か</summary>
    <Browsable(False)>
    Public ReadOnly Property BlValid As Boolean
        Get
            If Not _bl_checked Then
                CheckValue()
            End If
            Return _bl_valid
        End Get
    End Property

    ''' <summary>値が変更されたか</summary>
    <Browsable(False)>
    Public ReadOnly Property BlChanged As Boolean
        Get
            Return Not _bl_checked
        End Get
    End Property

    ''' <summary>フォーカス取得時</summary>
    Protected Overrides Sub OnEnter(e As EventArgs)
        MyBase.OnEnter(e)
        If _bl_auto_select AndAlso Me.Text.Length > 0 Then
            Me.SelectAll()
        End If
    End Sub

    ''' <summary>テキスト変更時</summary>
    Protected Overrides Sub OnTextChanged(e As EventArgs)
        MyBase.OnTextChanged(e)
        _bl_checked = False
        _bl_valid = False
    End Sub

    ''' <summary>入力チェック処理</summary>
    Public Overridable Function CheckValue() As enumResult
        Dim err As enumFieldError = enumFieldError.None
        Dim result As enumResult = extCheckValue(err)
        _bl_checked = True
        If result = enumResult.Success AndAlso Not String.IsNullOrEmpty(Text) Then
            Text = extGetFormattedText()
            _bl_valid = True
        ElseIf result = enumResult.Success Then
            _bl_valid = True
        Else
            _bl_valid = False
        End If
        Return result
    End Function

    ''' <summary>サブクラスでオーバーライドする入力チェック</summary>
    Protected Overridable Function extCheckValue(ByRef p_error As enumFieldError) As enumResult
        Return enumResult.Success
    End Function

    ''' <summary>サブクラスでオーバーライドするフォーマット処理</summary>
    Protected Overridable Function extGetFormattedText() As String
        Return Text
    End Function

    ''' <summary>クリア</summary>
    Public Shadows Sub Clear()
        MyBase.Clear()
        CheckValue()
    End Sub

End Class
