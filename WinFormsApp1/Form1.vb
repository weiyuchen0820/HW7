Public Class Form1
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ' 先清除警告文字
        Warning.Text = ""
        Warning.ForeColor = Color.Black
        Warning.Font = New Font(Warning.Font, FontStyle.Regular)

        Dim nameStr As String = NameInput.Text.Trim()
        Dim timeStr As String = TimeInput.Text.Trim()
        Dim timeValue As Integer

        ' 檢查是否為正整數
        If Not Integer.TryParse(timeStr, timeValue) OrElse timeValue <= 0 Then
            NameInput.Clear()
            TimeInput.Clear()

            Warning.Text = "請輸入正整數"
            Warning.ForeColor = Color.Red
            Warning.Font = New Font(Warning.Font, FontStyle.Bold)

            Exit Sub
        End If

        ' 判斷停車費
        Dim fee As Double

        If timeValue <= 15 Then
            fee = 15
        ElseIf timeValue <= 30 Then
            fee = timeValue * 1.5
        ElseIf timeValue <= 60 Then
            fee = timeValue * 2
        ElseIf timeValue <= 120 Then
            fee = timeValue * 3
        Else
            fee = timeValue * 5
        End If

        ' 將結果輸出
        NameOutput.Text = nameStr
        MoneyOutput.Text = fee.ToString()
    End Sub
End Class
