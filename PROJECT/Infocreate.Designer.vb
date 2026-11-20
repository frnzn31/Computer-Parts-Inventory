<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Infocreate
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
        btnew = New Button()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        GroupBox2 = New GroupBox()
        TextBox22 = New TextBox()
        TextBox23 = New TextBox()
        Label6 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        TextBox24 = New TextBox()
        Button3 = New Button()
        groupbox1 = New GroupBox()
        ComboBox2 = New ComboBox()
        TextBox14 = New TextBox()
        txtMotherboard = New TextBox()
        TextBox15 = New TextBox()
        TextBox9 = New TextBox()
        txtCPU = New TextBox()
        TextBox8 = New TextBox()
        TextBox16 = New TextBox()
        TextBox7 = New TextBox()
        txtGPU = New TextBox()
        TextBox6 = New TextBox()
        TextBox17 = New TextBox()
        txtPSU = New TextBox()
        TextBox18 = New TextBox()
        Label9 = New Label()
        TextBox19 = New TextBox()
        txtChassis = New TextBox()
        TextBox20 = New TextBox()
        TextBox21 = New TextBox()
        Label1 = New Label()
        Label12 = New Label()
        Label3 = New Label()
        Label19 = New Label()
        Label16 = New Label()
        Label14 = New Label()
        Label2 = New Label()
        Label13 = New Label()
        ComboBox1 = New ComboBox()
        ComboBox3 = New ComboBox()
        ComboBox4 = New ComboBox()
        ComboBox5 = New ComboBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        groupbox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnew
        ' 
        btnew.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnew.Location = New Point(29, 648)
        btnew.Name = "btnew"
        btnew.Size = New Size(335, 63)
        btnew.TabIndex = 67
        btnew.Text = "CREATE"
        btnew.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(14, 172)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(350, 100)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 66
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(100, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(171, 152)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 65
        PictureBox1.TabStop = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(TextBox22)
        GroupBox2.Controls.Add(TextBox23)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(TextBox24)
        GroupBox2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(476, 782)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(819, 449)
        GroupBox2.TabIndex = 64
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' TextBox22
        ' 
        TextBox22.Location = New Point(40, 120)
        TextBox22.Multiline = True
        TextBox22.Name = "TextBox22"
        TextBox22.Size = New Size(744, 54)
        TextBox22.TabIndex = 96
        ' 
        ' TextBox23
        ' 
        TextBox23.Location = New Point(40, 243)
        TextBox23.Multiline = True
        TextBox23.Name = "TextBox23"
        TextBox23.Size = New Size(744, 54)
        TextBox23.TabIndex = 95
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label6.ForeColor = Color.WhiteSmoke
        Label6.Location = New Point(40, 177)
        Label6.Name = "Label6"
        Label6.Size = New Size(744, 69)
        Label6.TabIndex = 91
        Label6.Text = "KEYBOARD"
        Label6.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.WhiteSmoke
        Label4.Location = New Point(40, 300)
        Label4.Name = "Label4"
        Label4.Size = New Size(744, 69)
        Label4.TabIndex = 94
        Label4.Text = "MOUSE"
        Label4.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label5.ForeColor = Color.WhiteSmoke
        Label5.Location = New Point(40, 54)
        Label5.Name = "Label5"
        Label5.Size = New Size(744, 69)
        Label5.TabIndex = 92
        Label5.Text = "MONITOR"
        Label5.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' TextBox24
        ' 
        TextBox24.Location = New Point(40, 372)
        TextBox24.Multiline = True
        TextBox24.Name = "TextBox24"
        TextBox24.Size = New Size(744, 54)
        TextBox24.TabIndex = 93
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(29, 578)
        Button3.Name = "Button3"
        Button3.Size = New Size(335, 63)
        Button3.TabIndex = 63
        Button3.Text = "BACK"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' groupbox1
        ' 
        groupbox1.Controls.Add(ComboBox5)
        groupbox1.Controls.Add(ComboBox4)
        groupbox1.Controls.Add(ComboBox3)
        groupbox1.Controls.Add(ComboBox2)
        groupbox1.Controls.Add(TextBox14)
        groupbox1.Controls.Add(txtMotherboard)
        groupbox1.Controls.Add(TextBox15)
        groupbox1.Controls.Add(TextBox9)
        groupbox1.Controls.Add(txtCPU)
        groupbox1.Controls.Add(TextBox8)
        groupbox1.Controls.Add(TextBox16)
        groupbox1.Controls.Add(TextBox7)
        groupbox1.Controls.Add(txtGPU)
        groupbox1.Controls.Add(TextBox6)
        groupbox1.Controls.Add(TextBox17)
        groupbox1.Controls.Add(txtPSU)
        groupbox1.Controls.Add(TextBox18)
        groupbox1.Controls.Add(Label9)
        groupbox1.Controls.Add(TextBox19)
        groupbox1.Controls.Add(txtChassis)
        groupbox1.Controls.Add(TextBox20)
        groupbox1.Controls.Add(TextBox21)
        groupbox1.Controls.Add(Label1)
        groupbox1.Controls.Add(Label12)
        groupbox1.Controls.Add(Label3)
        groupbox1.Controls.Add(Label19)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(Label13)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(476, 24)
        groupbox1.Name = "groupbox1"
        groupbox1.Size = New Size(1709, 730)
        groupbox1.TabIndex = 62
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
        ' 
        ' ComboBox2
        ' 
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox2.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox2.FormattingEnabled = True
        ComboBox2.IntegralHeight = False
        ComboBox2.ItemHeight = 46
        ComboBox2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox2.Location = New Point(1387, 444)
        ComboBox2.MaxDropDownItems = 4
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(269, 54)
        ComboBox2.TabIndex = 68
        ' 
        ' TextBox14
        ' 
        TextBox14.Location = New Point(1387, 302)
        TextBox14.Multiline = True
        TextBox14.Name = "TextBox14"
        TextBox14.Size = New Size(269, 54)
        TextBox14.TabIndex = 90
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.Location = New Point(16, 122)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(744, 54)
        txtMotherboard.TabIndex = 72
        ' 
        ' TextBox15
        ' 
        TextBox15.Location = New Point(1387, 242)
        TextBox15.Multiline = True
        TextBox15.Name = "TextBox15"
        TextBox15.Size = New Size(269, 54)
        TextBox15.TabIndex = 89
        ' 
        ' TextBox9
        ' 
        TextBox9.Location = New Point(812, 624)
        TextBox9.Multiline = True
        TextBox9.Name = "TextBox9"
        TextBox9.Size = New Size(569, 54)
        TextBox9.TabIndex = 76
        ' 
        ' txtCPU
        ' 
        txtCPU.Location = New Point(16, 245)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(744, 54)
        txtCPU.TabIndex = 71
        ' 
        ' TextBox8
        ' 
        TextBox8.Location = New Point(812, 564)
        TextBox8.Multiline = True
        TextBox8.Name = "TextBox8"
        TextBox8.Size = New Size(569, 54)
        TextBox8.TabIndex = 75
        ' 
        ' TextBox16
        ' 
        TextBox16.Location = New Point(1387, 182)
        TextBox16.Multiline = True
        TextBox16.Name = "TextBox16"
        TextBox16.Size = New Size(269, 54)
        TextBox16.TabIndex = 88
        ' 
        ' TextBox7
        ' 
        TextBox7.Location = New Point(812, 504)
        TextBox7.Multiline = True
        TextBox7.Name = "TextBox7"
        TextBox7.Size = New Size(569, 54)
        TextBox7.TabIndex = 74
        ' 
        ' txtGPU
        ' 
        txtGPU.Location = New Point(16, 368)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(744, 54)
        txtGPU.TabIndex = 70
        ' 
        ' TextBox6
        ' 
        TextBox6.Location = New Point(812, 444)
        TextBox6.Multiline = True
        TextBox6.Name = "TextBox6"
        TextBox6.Size = New Size(569, 54)
        TextBox6.TabIndex = 73
        ' 
        ' TextBox17
        ' 
        TextBox17.Location = New Point(1387, 122)
        TextBox17.Multiline = True
        TextBox17.Name = "TextBox17"
        TextBox17.Size = New Size(269, 54)
        TextBox17.TabIndex = 87
        ' 
        ' txtPSU
        ' 
        txtPSU.Location = New Point(16, 491)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(744, 54)
        txtPSU.TabIndex = 69
        ' 
        ' TextBox18
        ' 
        TextBox18.Location = New Point(812, 302)
        TextBox18.Multiline = True
        TextBox18.Name = "TextBox18"
        TextBox18.Size = New Size(569, 54)
        TextBox18.TabIndex = 86
        ' 
        ' Label9
        ' 
        Label9.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.WhiteSmoke
        Label9.Location = New Point(16, 548)
        Label9.Name = "Label9"
        Label9.Size = New Size(744, 69)
        Label9.TabIndex = 68
        Label9.Text = "CHASSIS"
        Label9.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' TextBox19
        ' 
        TextBox19.Location = New Point(812, 242)
        TextBox19.Multiline = True
        TextBox19.Name = "TextBox19"
        TextBox19.Size = New Size(569, 54)
        TextBox19.TabIndex = 85
        ' 
        ' txtChassis
        ' 
        txtChassis.Location = New Point(16, 620)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(744, 54)
        txtChassis.TabIndex = 53
        ' 
        ' TextBox20
        ' 
        TextBox20.Location = New Point(812, 182)
        TextBox20.Multiline = True
        TextBox20.Name = "TextBox20"
        TextBox20.Size = New Size(569, 54)
        TextBox20.TabIndex = 84
        ' 
        ' TextBox21
        ' 
        TextBox21.Location = New Point(812, 122)
        TextBox21.Multiline = True
        TextBox21.Name = "TextBox21"
        TextBox21.Size = New Size(569, 54)
        TextBox21.TabIndex = 83
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(812, 50)
        Label1.Name = "Label1"
        Label1.Size = New Size(569, 69)
        Label1.TabIndex = 81
        Label1.Text = "STORAGE"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label12
        ' 
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.WhiteSmoke
        Label12.Location = New Point(812, 372)
        Label12.Name = "Label12"
        Label12.Size = New Size(569, 69)
        Label12.TabIndex = 41
        Label12.Text = "RAM"
        Label12.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.WhiteSmoke
        Label3.Location = New Point(1387, 50)
        Label3.Name = "Label3"
        Label3.Size = New Size(226, 69)
        Label3.TabIndex = 82
        Label3.Text = "QUANTITY"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label19
        ' 
        Label19.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.WhiteSmoke
        Label19.Location = New Point(1387, 372)
        Label19.Name = "Label19"
        Label19.Size = New Size(226, 69)
        Label19.TabIndex = 53
        Label19.Text = "QUANTITY"
        Label19.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label16
        ' 
        Label16.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label16.ForeColor = Color.WhiteSmoke
        Label16.Location = New Point(16, 302)
        Label16.Name = "Label16"
        Label16.Size = New Size(744, 69)
        Label16.TabIndex = 45
        Label16.Text = "GPU"
        Label16.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label14
        ' 
        Label14.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label14.ForeColor = Color.WhiteSmoke
        Label14.Location = New Point(16, 425)
        Label14.Name = "Label14"
        Label14.Size = New Size(744, 69)
        Label14.TabIndex = 43
        Label14.Text = "PSU"
        Label14.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(16, 56)
        Label2.Name = "Label2"
        Label2.Size = New Size(744, 69)
        Label2.TabIndex = 39
        Label2.Text = "MOTHER BOARD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label13
        ' 
        Label13.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label13.ForeColor = Color.WhiteSmoke
        Label13.Location = New Point(16, 179)
        Label13.Name = "Label13"
        Label13.Size = New Size(744, 69)
        Label13.TabIndex = 42
        Label13.Text = "CPU"
        Label13.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.IntegralHeight = False
        ComboBox1.ItemHeight = 106
        ComboBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ComboBox1.Location = New Point(39, 296)
        ComboBox1.MaxDropDownItems = 4
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(309, 114)
        ComboBox1.TabIndex = 61
        ' 
        ' ComboBox3
        ' 
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox3.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox3.FormattingEnabled = True
        ComboBox3.IntegralHeight = False
        ComboBox3.ItemHeight = 46
        ComboBox3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox3.Location = New Point(1387, 504)
        ComboBox3.MaxDropDownItems = 4
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(269, 54)
        ComboBox3.TabIndex = 91
        ' 
        ' ComboBox4
        ' 
        ComboBox4.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox4.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox4.FormattingEnabled = True
        ComboBox4.IntegralHeight = False
        ComboBox4.ItemHeight = 46
        ComboBox4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox4.Location = New Point(1387, 563)
        ComboBox4.MaxDropDownItems = 4
        ComboBox4.Name = "ComboBox4"
        ComboBox4.Size = New Size(269, 54)
        ComboBox4.TabIndex = 92
        ' 
        ' ComboBox5
        ' 
        ComboBox5.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox5.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox5.FormattingEnabled = True
        ComboBox5.IntegralHeight = False
        ComboBox5.ItemHeight = 46
        ComboBox5.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox5.Location = New Point(1387, 624)
        ComboBox5.MaxDropDownItems = 4
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(269, 54)
        ComboBox5.TabIndex = 93
        ' 
        ' Infocreate
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(2379, 1366)
        Controls.Add(btnew)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox2)
        Controls.Add(Button3)
        Controls.Add(groupbox1)
        Controls.Add(ComboBox1)
        Name = "Infocreate"
        Text = "Infocreate"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        groupbox1.ResumeLayout(False)
        groupbox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnew As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents TextBox22 As TextBox
    Friend WithEvents TextBox23 As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents TextBox24 As TextBox
    Friend WithEvents Button3 As Button
    Friend WithEvents groupbox1 As GroupBox
    Friend WithEvents TextBox14 As TextBox
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents TextBox15 As TextBox
    Friend WithEvents TextBox9 As TextBox
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents TextBox8 As TextBox
    Friend WithEvents TextBox16 As TextBox
    Friend WithEvents TextBox7 As TextBox
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents TextBox6 As TextBox
    Friend WithEvents TextBox17 As TextBox
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents TextBox18 As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents TextBox19 As TextBox
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents TextBox20 As TextBox
    Friend WithEvents TextBox21 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents ComboBox5 As ComboBox
    Friend WithEvents ComboBox4 As ComboBox
    Friend WithEvents ComboBox3 As ComboBox
End Class
