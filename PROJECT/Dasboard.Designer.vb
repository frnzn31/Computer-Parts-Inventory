<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dasboard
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
        Button4 = New Button()
        Button2 = New Button()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        Label7 = New Label()
        Label25 = New Label()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(12, 1201)
        Button4.Margin = New Padding(2)
        Button4.Name = "Button4"
        Button4.Size = New Size(223, 51)
        Button4.TabIndex = 109
        Button4.Text = "ADMIN PROFILE"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(12, 1247)
        Button2.Margin = New Padding(2)
        Button2.Name = "Button2"
        Button2.Size = New Size(223, 51)
        Button2.TabIndex = 108
        Button2.Text = "LOG OUT"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.GrayText
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(12, 169)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(233, 76)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 106
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.GrayText
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(39, 11)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(169, 163)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 105
        PictureBox1.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.BackColor = SystemColors.GrayText
        Label7.Font = New Font("Calibri", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.LightGray
        Label7.Location = New Point(1, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(255, 1329)
        Label7.TabIndex = 107
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label25
        ' 
        Label25.BackColor = SystemColors.GrayText
        Label25.Font = New Font("Segoe UI", 48F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label25.ForeColor = Color.WhiteSmoke
        Label25.Location = New Point(1102, 617)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(254, 88)
        Label25.TabIndex = 110
        Label25.Text = "50"
        Label25.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Dasboard
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(2459, 1322)
        Controls.Add(Label25)
        Controls.Add(Button4)
        Controls.Add(Button2)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Label7)
        Name = "Dasboard"
        Text = "Dasboard"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Button4 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label25 As Label
End Class
