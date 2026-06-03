Imports System
Imports System.IO
Imports System.Text
Imports System.Collections.Generic
Imports Microsoft.VisualBasic
Imports MiniDemo.CoreLib
Imports MiniDemo.CoreLib.DataClass

''' <summary>
''' 通知書帳票出力クラス
''' CSV、PDF 形式での出力を担当する
''' 参考：SUMMITS 11.ProjectLibrary/PmeReportOutput/PclReportOutput
''' </summary>
Public Class clsNoticeReport
    Private _da As clsNoticeDataAccess

    ''' <summary>
    ''' コンストラクタ
    ''' </summary>
    Public Sub New(p_da As clsNoticeDataAccess)
        _da = p_da
    End Sub

    ''' <summary>
    ''' 通知書一覧を CSV 出力する
    ''' 参考：SUMMITS 01.BasicLibrary/ErmCommon/DataAccess/FileSystem/clsCsvFile.vb
    ''' </summary>
    Public Function ExportNoticeListCsv(p_list As List(Of clsHdrNotice), p_outputPath As String) As enumResult
        Try
            ' 出力ディレクトリ存在チェック
            Dim dir As String = Path.GetDirectoryName(p_outputPath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            ' CSV 出力（Shift_JIS）
            Using writer As New StreamWriter(p_outputPath, False, Encoding.GetEncoding("Shift_JIS"))
                ' ヘッダー出力
                writer.WriteLine("通知番号，通知コード，送付先区分，送付先コード，送付先名称，送付先住所，送付日，印刷状態，発送状態，削除フラグ，登録日時，登録者，備考")

                ' データ出力
                For Each row As clsHdrNotice In p_list
                    Dim line As New StringBuilder()
                    line.Append(EscapeCsv(row.NcNotice)).Append(",")
                    line.Append(EscapeCsv(row.CdNotice)).Append(",")
                    line.Append(EscapeCsv(row.CtSendTo)).Append(",")
                    line.Append(EscapeCsv(row.CdSendTo1)).Append(",")
                    line.Append(EscapeCsv(row.NmSendTo)).Append(",")
                    line.Append(EscapeCsv(row.AdSendTo)).Append(",")
                    line.Append(EscapeCsv(row.DtSend)).Append(",")
                    line.Append(EscapeCsv(row.CtPrintStatus)).Append(",")
                    line.Append(EscapeCsv(row.CtSendStatus)).Append(",")
                    line.Append(EscapeCsv(row.FlDelete)).Append(",")
                    line.Append(EscapeCsv(row.DtEntry)).Append(",")
                    line.Append(EscapeCsv(row.IdEntry)).Append(",")
                    line.Append(EscapeCsv(row.NtRemark))
                    writer.WriteLine(line.ToString())
                Next
            End Using

            Return enumResult.Success
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"ExportNoticeListCsv Error: {ex.Message}")
            Return enumResult.Fail
        End Try
    End Function

    ''' <summary>
    ''' 通知書詳細を CSV 出力する（ヘッダー＋明細）
    ''' </summary>
    Public Function ExportNoticeDetailCsv(p_nc_notice As String, p_outputPath As String) As enumResult
        Try
            ' 出力ディレクトリ存在チェック
            Dim dir As String = Path.GetDirectoryName(p_outputPath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            ' データ取得
            Dim udc As New udcNotice()
            Dim result As enumResult = _da.ReadNotice(p_nc_notice, udc)
            If result <> enumResult.Success Then
                Return result
            End If

            ' CSV 出力（Shift_JIS）
            Using writer As New StreamWriter(p_outputPath, False, Encoding.GetEncoding("Shift_JIS"))
                ' ヘッダー情報出力
                writer.WriteLine("=== 通知書ヘッダー情報 ===")
                writer.WriteLine($"通知番号，{udc.Header.NcNotice}")
                writer.WriteLine($"通知コード，{udc.Header.CdNotice}")
                writer.WriteLine($"送付先区分，{udc.Header.CtSendTo}")
                writer.WriteLine($"送付先名称，{udc.Header.NmSendTo}")
                writer.WriteLine($"送付先住所，{udc.Header.AdSendTo}")
                writer.WriteLine($"送付日，{udc.Header.DtSend}")
                writer.WriteLine($"備考，{udc.Header.NtRemark}")
                writer.WriteLine("")

                ' 明細出力
                writer.WriteLine("=== 明細情報 ===")
                writer.WriteLine("行番号，項目名，数量，単位，備考")
                For Each dtl As clsDtlNotice In udc.Details
                    Dim line As New StringBuilder()
                    line.Append(dtl.NoSeq).Append(",")
                    line.Append(EscapeCsv(dtl.NmItem)).Append(",")
                    line.Append(dtl.QtAmount).Append(",")
                    line.Append(EscapeCsv(dtl.CtUnit)).Append(",")
                    line.Append(EscapeCsv(dtl.NtRemark))
                    writer.WriteLine(line.ToString())
                Next
            End Using

            Return enumResult.Success
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"ExportNoticeDetailCsv Error: {ex.Message}")
            Return enumResult.Fail
        End Try
    End Function

    ''' <summary>
    ''' CSV 用エスケープ処理
    ''' </summary>
    Private Function EscapeCsv(p_value As String) As String
        If String.IsNullOrEmpty(p_value) Then Return ""

        ' 改行、カンマ、ダブルクォートを含む場合はエスケープ
        If p_value.Contains(",") OrElse p_value.Contains("""") OrElse p_value.Contains(vbLf) OrElse p_value.Contains(vbCr) Then
            Return """" & p_value.Replace("""", """""") & """"
        End If
        Return p_value
    End Function

    ''' <summary>
    ''' 印刷ステータスを一括更新して出力する
    ''' 参考：SUMMITS 21.DS/10.Library/DSInvoice/30.ReportOutput/clsPrintInvoice
    ''' </summary>
    Public Function PrintNotices(p_nc_list As IList(Of String), p_outputPath As String) As enumResult
        Try
            ' 対象データ取得
            Dim results As New List(Of clsHdrNotice)()
            For Each nc As String In p_nc_list
                Dim udc As New udcNotice()
                Dim result As enumResult = _da.ReadNotice(nc, udc)
                If result = enumResult.Success Then
                    results.Add(udc.Header)
                End If
            Next

            If results.Count = 0 Then
                Return enumResult.DataEmpty
            End If

            ' CSV 出力
            Dim exportResult As enumResult = ExportNoticeListCsv(results, p_outputPath)
            If exportResult <> enumResult.Success Then
                Return exportResult
            End If

            ' 印刷ステータス更新
            Dim updateResult As enumResult = _da.ChangePrintStatus(p_nc_list, "1")
            If updateResult <> enumResult.Success Then
                Return updateResult
            End If

            Return enumResult.Success
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"PrintNotices Error: {ex.Message}")
            Return enumResult.Fail
        End Try
    End Function

    ''' <summary>
    ''' 通知書一覧を簡易 PDF 出力する
    ''' </summary>
    Public Function ExportNoticeListPdf(p_list As List(Of clsHdrNotice), p_outputPath As String) As enumResult
        Try
            ' 出力ディレクトリ存在チェック
            Dim dir As String = Path.GetDirectoryName(p_outputPath)
            If Not String.IsNullOrEmpty(dir) AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If

            ' 簡易 PDF 出力（テキストベース）
            Using writer As New StreamWriter(p_outputPath, False, Encoding.UTF8)
                ' PDF ヘッダー
                writer.WriteLine("%PDF-1.4")
                writer.WriteLine("1 0 obj")
                writer.WriteLine("<< /Type /Catalog /Pages 2 0 R >>")
                writer.WriteLine("endobj")
                writer.WriteLine("2 0 obj")
                writer.WriteLine("<< /Type /Pages /Count 1 /Kids [3 0 R] >>")
                writer.WriteLine("endobj")
                writer.WriteLine("3 0 obj")
                writer.WriteLine("<< /Type /Page /Parent 2 0 R /Resources << /Font << /F1 4 0 R >> >> /Contents 5 0 R >>")
                writer.WriteLine("endobj")
                writer.WriteLine("4 0 obj")
                writer.WriteLine("<< /Type /Font /Subtype /Type1 /BaseFont /Courier >>")
                writer.WriteLine("endobj")

                ' 簡易コンテンツ（実際には Proper PDF 構造が必要）
                Dim content As New StringBuilder()
                content.AppendLine("BT /F1 12 Tf 50 750 Td")
                content.AppendLine("(Notice List) Tj")
                Dim yPos As Integer = 730
                For Each row As clsHdrNotice In p_list
                    content.AppendLine($"50 {yPos} Td ({row.NcNotice} - {row.NmSendTo}) Tj")
                    yPos -= 15
                Next
                content.AppendLine("ET")

                writer.WriteLine("5 0 obj")
                writer.WriteLine("<< /Length " & content.Length & " >>")
                writer.WriteLine("stream")
                writer.Write(content.ToString())
                writer.WriteLine("endstream")
                writer.WriteLine("endobj")
                writer.WriteLine("xref")
                writer.WriteLine("0 6")
                writer.WriteLine("trailer")
                writer.WriteLine("<< /Size 6 /Root 1 0 R >>")
                writer.WriteLine("startxref")
                writer.WriteLine("%%EOF")
            End Using

            Return enumResult.Success
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine($"ExportNoticeListPdf Error: {ex.Message}")
            Return enumResult.Fail
        End Try
    End Function
End Class
