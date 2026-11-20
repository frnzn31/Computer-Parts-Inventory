<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Button1 = New Button()
        Button2 = New Button()
        Label1 = New Label()
        txtpcid = New TextBox()
        Label2 = New Label()
        txtmotherboard = New TextBox()
        Label3 = New Label()
        Label4 = New Label()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(362, 510)
        Button1.Margin = New Padding(2)
        Button1.Name = "Button1"
        Button1.Size = New Size(268, 50)
        Button1.TabIndex = 6
        Button1.Text = "CREATE"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(724, 510)
        Button2.Margin = New Padding(2)
        Button2.Name = "Button2"
        Button2.Size = New Size(268, 50)
        Button2.TabIndex = 7
        Button2.Text = "BACK"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(288, 196)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(172, 42)
        Label1.TabIndex = 9
        Label1.Text = "PC NUMBER"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtpcid
        ' 
        txtpcid.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpcid.Location = New Point(288, 240)
        txtpcid.Margin = New Padding(2)
        txtpcid.Multiline = True
        txtpcid.Name = "txtpcid"
        txtpcid.Size = New Size(374, 51)
        txtpcid.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(710, 196)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(238, 42)
        Label2.TabIndex = 11
        Label2.Text = "MOTHER BOARD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtmotherboard
        ' 
        txtmotherboard.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtmotherboard.Location = New Point(710, 240)
        txtmotherboard.Margin = New Padding(2)
        txtmotherboard.Multiline = True
        txtmotherboard.Name = "txtmotherboard"
        txtmotherboard.Size = New Size(374, 51)
        txtmotherboard.TabIndex = 10
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.WhiteSmoke
        Label3.Location = New Point(504, 327)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(371, 42)
        Label3.TabIndex = 12
        Label3.Text = "TEST ADD FOR REPOSITORY"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.WhiteSmoke
        Label4.Location = New Point(504, 401)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(371, 42)
        Label4.TabIndex = 13
        Label4.Text = "KUPALL NAMAN"
        Label4.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(1539, 844)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtmotherboard)
        Controls.Add(Label1)
        Controls.Add(txtpcid)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Margin = New Padding(2)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtpcid As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmotherboard As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
