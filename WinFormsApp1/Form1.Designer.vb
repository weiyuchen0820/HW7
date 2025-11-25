<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        GroupBox1 = New GroupBox()
        Button1 = New Button()
        Label2 = New Label()
        Label1 = New Label()
        TimeInput = New TextBox()
        NameInput = New TextBox()
        GroupBox2 = New GroupBox()
        Label4 = New Label()
        Label3 = New Label()
        MoneyOutput = New TextBox()
        NameOutput = New TextBox()
        Warning = New Label()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        SuspendLayout()
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Button1)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(TimeInput)
        GroupBox1.Controls.Add(NameInput)
        GroupBox1.Location = New Point(29, 54)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(304, 99)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "輸入資訊"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(235, 29)
        Button1.Name = "Button1"
        Button1.Size = New Size(63, 58)
        Button1.TabIndex = 4
        Button1.Text = "送出"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(14, 60)
        Label2.Name = "Label2"
        Label2.Size = New Size(69, 19)
        Label2.TabIndex = 3
        Label2.Text = "停車時間"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(14, 32)
        Label1.Name = "Label1"
        Label1.Size = New Size(84, 19)
        Label1.TabIndex = 2
        Label1.Text = "請輸入姓名"
        ' 
        ' TimeInput
        ' 
        TimeInput.Location = New Point(104, 60)
        TimeInput.Name = "TimeInput"
        TimeInput.Size = New Size(125, 27)
        TimeInput.TabIndex = 1
        ' 
        ' NameInput
        ' 
        NameInput.Location = New Point(104, 29)
        NameInput.Name = "NameInput"
        NameInput.Size = New Size(125, 27)
        NameInput.TabIndex = 0
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(MoneyOutput)
        GroupBox2.Controls.Add(NameOutput)
        GroupBox2.Location = New Point(29, 169)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(239, 99)
        GroupBox2.TabIndex = 5
        GroupBox2.TabStop = False
        GroupBox2.Text = "繳費資訊"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(6, 63)
        Label4.Name = "Label4"
        Label4.Size = New Size(84, 19)
        Label4.TabIndex = 6
        Label4.Text = "應繳納金額"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(6, 32)
        Label3.Name = "Label3"
        Label3.Size = New Size(84, 19)
        Label3.TabIndex = 5
        Label3.Text = "使用者姓名"
        ' 
        ' MoneyOutput
        ' 
        MoneyOutput.Location = New Point(104, 60)
        MoneyOutput.Name = "MoneyOutput"
        MoneyOutput.Size = New Size(125, 27)
        MoneyOutput.TabIndex = 1
        ' 
        ' NameOutput
        ' 
        NameOutput.Location = New Point(104, 29)
        NameOutput.Name = "NameOutput"
        NameOutput.Size = New Size(125, 27)
        NameOutput.TabIndex = 0
        ' 
        ' Warning
        ' 
        Warning.AutoSize = True
        Warning.Location = New Point(43, 20)
        Warning.Name = "Warning"
        Warning.Size = New Size(0, 19)
        Warning.TabIndex = 6
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9.0F, 19.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(426, 298)
        Controls.Add(Warning)
        Controls.Add(GroupBox2)
        Controls.Add(GroupBox1)
        Name = "Form1"
        Text = "停車費計算系統"
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents TimeInput As TextBox
    Friend WithEvents NameInput As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents MoneyOutput As TextBox
    Friend WithEvents NameOutput As TextBox
    Friend WithEvents Warning As Label

End Class
