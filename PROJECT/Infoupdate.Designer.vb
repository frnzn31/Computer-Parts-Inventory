<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Infoupdate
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
        btsave = New Button()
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
        Label1 = New Label()
        Label12 = New Label()
        Label3 = New Label()
        Label19 = New Label()
        txtMotherboard = New TextBox()
        txtCPU = New TextBox()
        txtGPU = New TextBox()
        txtPSU = New TextBox()
        Label9 = New Label()
        txtChassis = New TextBox()
        Label16 = New Label()
        Label14 = New Label()
        Label2 = New Label()
        Label13 = New Label()
        ComboBox1 = New ComboBox()
        cmbStorageQty4 = New ComboBox()
        cmbStorageQty3 = New ComboBox()
        cmbStorageQty2 = New ComboBox()
        cmbStorageQty1 = New ComboBox()
        txtStorage1 = New TextBox()
        txtStorage4 = New TextBox()
        txtStorage2 = New TextBox()
        txtStorage3 = New TextBox()
        cmbRamQty4 = New ComboBox()
        cmbRamQty3 = New ComboBox()
        cmbRamQty2 = New ComboBox()
        cmbRamQty1 = New ComboBox()
        txtRAM1 = New TextBox()
        txtRAM4 = New TextBox()
        txtRAM2 = New TextBox()
        txtRAM3 = New TextBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox2.SuspendLayout()
        groupbox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btsave
        ' 
        btsave.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btsave.Location = New Point(34, 666)
        btsave.Name = "btsave"
        btsave.Size = New Size(335, 63)
        btsave.TabIndex = 60
        btsave.Text = "SAVE"
        btsave.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(19, 190)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(350, 100)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 58
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(105, 30)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(171, 152)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 57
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
        GroupBox2.Location = New Point(481, 844)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(819, 449)
        GroupBox2.TabIndex = 56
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
        Button3.Location = New Point(34, 596)
        Button3.Name = "Button3"
        Button3.Size = New Size(335, 63)
        Button3.TabIndex = 55
        Button3.Text = "BACK"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' groupbox1
        ' 
        groupbox1.Controls.Add(cmbRamQty4)
        groupbox1.Controls.Add(cmbStorageQty4)
        groupbox1.Controls.Add(cmbRamQty3)
        groupbox1.Controls.Add(cmbStorageQty3)
        groupbox1.Controls.Add(cmbRamQty2)
        groupbox1.Controls.Add(cmbStorageQty2)
        groupbox1.Controls.Add(cmbRamQty1)
        groupbox1.Controls.Add(cmbStorageQty1)
        groupbox1.Controls.Add(txtRAM1)
        groupbox1.Controls.Add(txtRAM4)
        groupbox1.Controls.Add(txtStorage1)
        groupbox1.Controls.Add(txtRAM2)
        groupbox1.Controls.Add(txtStorage4)
        groupbox1.Controls.Add(txtRAM3)
        groupbox1.Controls.Add(txtStorage2)
        groupbox1.Controls.Add(txtStorage3)
        groupbox1.Controls.Add(Label1)
        groupbox1.Controls.Add(Label12)
        groupbox1.Controls.Add(Label3)
        groupbox1.Controls.Add(Label19)
        groupbox1.Controls.Add(txtMotherboard)
        groupbox1.Controls.Add(txtCPU)
        groupbox1.Controls.Add(txtGPU)
        groupbox1.Controls.Add(txtPSU)
        groupbox1.Controls.Add(Label9)
        groupbox1.Controls.Add(txtChassis)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(Label13)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(481, 42)
        groupbox1.Name = "groupbox1"
        groupbox1.Size = New Size(1709, 778)
        groupbox1.TabIndex = 54
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(808, 56)
        Label1.Name = "Label1"
        Label1.Size = New Size(569, 69)
        Label1.TabIndex = 108
        Label1.Text = "STORAGE"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label12
        ' 
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.WhiteSmoke
        Label12.Location = New Point(808, 406)
        Label12.Name = "Label12"
        Label12.Size = New Size(569, 69)
        Label12.TabIndex = 106
        Label12.Text = "RAM"
        Label12.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.WhiteSmoke
        Label3.Location = New Point(1383, 56)
        Label3.Name = "Label3"
        Label3.Size = New Size(226, 69)
        Label3.TabIndex = 109
        Label3.Text = "QUANTITY"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label19
        ' 
        Label19.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.WhiteSmoke
        Label19.Location = New Point(1383, 406)
        Label19.Name = "Label19"
        Label19.Size = New Size(226, 69)
        Label19.TabIndex = 107
        Label19.Text = "QUANTITY"
        Label19.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.Location = New Point(16, 122)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(744, 54)
        txtMotherboard.TabIndex = 72
        ' 
        ' txtCPU
        ' 
        txtCPU.Location = New Point(16, 245)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(744, 54)
        txtCPU.TabIndex = 71
        ' 
        ' txtGPU
        ' 
        txtGPU.Location = New Point(16, 368)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(744, 54)
        txtGPU.TabIndex = 70
        ' 
        ' txtPSU
        ' 
        txtPSU.Location = New Point(16, 491)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(744, 54)
        txtPSU.TabIndex = 69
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
        ' txtChassis
        ' 
        txtChassis.Location = New Point(16, 620)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(744, 54)
        txtChassis.TabIndex = 53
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
        ComboBox1.Location = New Point(44, 314)
        ComboBox1.MaxDropDownItems = 4
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(309, 114)
        ComboBox1.TabIndex = 53
        ' 
        ' cmbStorageQty4
        ' 
        cmbStorageQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty4.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty4.FormattingEnabled = True
        cmbStorageQty4.IntegralHeight = False
        cmbStorageQty4.ItemHeight = 46
        cmbStorageQty4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbStorageQty4.Location = New Point(1383, 338)
        cmbStorageQty4.MaxDropDownItems = 4
        cmbStorageQty4.Name = "cmbStorageQty4"
        cmbStorageQty4.Size = New Size(269, 54)
        cmbStorageQty4.TabIndex = 133
        ' 
        ' cmbStorageQty3
        ' 
        cmbStorageQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty3.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty3.FormattingEnabled = True
        cmbStorageQty3.IntegralHeight = False
        cmbStorageQty3.ItemHeight = 46
        cmbStorageQty3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbStorageQty3.Location = New Point(1383, 266)
        cmbStorageQty3.MaxDropDownItems = 4
        cmbStorageQty3.Name = "cmbStorageQty3"
        cmbStorageQty3.Size = New Size(269, 54)
        cmbStorageQty3.TabIndex = 132
        ' 
        ' cmbStorageQty2
        ' 
        cmbStorageQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty2.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty2.FormattingEnabled = True
        cmbStorageQty2.IntegralHeight = False
        cmbStorageQty2.ItemHeight = 46
        cmbStorageQty2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbStorageQty2.Location = New Point(1383, 194)
        cmbStorageQty2.MaxDropDownItems = 4
        cmbStorageQty2.Name = "cmbStorageQty2"
        cmbStorageQty2.Size = New Size(269, 54)
        cmbStorageQty2.TabIndex = 131
        ' 
        ' cmbStorageQty1
        ' 
        cmbStorageQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty1.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty1.FormattingEnabled = True
        cmbStorageQty1.IntegralHeight = False
        cmbStorageQty1.ItemHeight = 46
        cmbStorageQty1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbStorageQty1.Location = New Point(1383, 122)
        cmbStorageQty1.MaxDropDownItems = 4
        cmbStorageQty1.Name = "cmbStorageQty1"
        cmbStorageQty1.Size = New Size(269, 54)
        cmbStorageQty1.TabIndex = 130
        ' 
        ' txtStorage1
        ' 
        txtStorage1.Font = New Font("Segoe UI", 20F)
        txtStorage1.Location = New Point(808, 122)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(569, 63)
        txtStorage1.TabIndex = 126
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 20F)
        txtStorage4.Location = New Point(808, 338)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(569, 63)
        txtStorage4.TabIndex = 129
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 20F)
        txtStorage2.Location = New Point(808, 194)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(569, 63)
        txtStorage2.TabIndex = 127
        ' 
        ' txtStorage3
        ' 
        txtStorage3.Font = New Font("Segoe UI", 20F)
        txtStorage3.Location = New Point(808, 266)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(569, 63)
        txtStorage3.TabIndex = 128
        ' 
        ' cmbRamQty4
        ' 
        cmbRamQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty4.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty4.FormattingEnabled = True
        cmbRamQty4.IntegralHeight = False
        cmbRamQty4.ItemHeight = 46
        cmbRamQty4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbRamQty4.Location = New Point(1383, 694)
        cmbRamQty4.MaxDropDownItems = 4
        cmbRamQty4.Name = "cmbRamQty4"
        cmbRamQty4.Size = New Size(269, 54)
        cmbRamQty4.TabIndex = 113
        ' 
        ' cmbRamQty3
        ' 
        cmbRamQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty3.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty3.FormattingEnabled = True
        cmbRamQty3.IntegralHeight = False
        cmbRamQty3.ItemHeight = 46
        cmbRamQty3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbRamQty3.Location = New Point(1383, 622)
        cmbRamQty3.MaxDropDownItems = 4
        cmbRamQty3.Name = "cmbRamQty3"
        cmbRamQty3.Size = New Size(269, 54)
        cmbRamQty3.TabIndex = 112
        ' 
        ' cmbRamQty2
        ' 
        cmbRamQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty2.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty2.FormattingEnabled = True
        cmbRamQty2.IntegralHeight = False
        cmbRamQty2.ItemHeight = 46
        cmbRamQty2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbRamQty2.Location = New Point(1383, 550)
        cmbRamQty2.MaxDropDownItems = 4
        cmbRamQty2.Name = "cmbRamQty2"
        cmbRamQty2.Size = New Size(269, 54)
        cmbRamQty2.TabIndex = 111
        ' 
        ' cmbRamQty1
        ' 
        cmbRamQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty1.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty1.FormattingEnabled = True
        cmbRamQty1.IntegralHeight = False
        cmbRamQty1.ItemHeight = 46
        cmbRamQty1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cmbRamQty1.Location = New Point(1383, 478)
        cmbRamQty1.MaxDropDownItems = 4
        cmbRamQty1.Name = "cmbRamQty1"
        cmbRamQty1.Size = New Size(269, 54)
        cmbRamQty1.TabIndex = 110
        ' 
        ' txtRAM1
        ' 
        txtRAM1.Font = New Font("Segoe UI", 20F)
        txtRAM1.Location = New Point(808, 478)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(569, 63)
        txtRAM1.TabIndex = 106
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Segoe UI", 20F)
        txtRAM4.Location = New Point(808, 694)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(569, 63)
        txtRAM4.TabIndex = 109
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Segoe UI", 20F)
        txtRAM2.Location = New Point(808, 550)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(569, 63)
        txtRAM2.TabIndex = 107
        ' 
        ' txtRAM3
        ' 
        txtRAM3.Font = New Font("Segoe UI", 20F)
        txtRAM3.Location = New Point(808, 622)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(569, 63)
        txtRAM3.TabIndex = 108
        ' 
        ' Infoupdate
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(2379, 1366)
        Controls.Add(btsave)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox2)
        Controls.Add(Button3)
        Controls.Add(groupbox1)
        Controls.Add(ComboBox1)
        Name = "Infoupdate"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        groupbox1.ResumeLayout(False)
        groupbox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btsave As Button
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
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents Label16 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents cmbStorageQty4 As ComboBox
    Friend WithEvents cmbStorageQty3 As ComboBox
    Friend WithEvents cmbStorageQty2 As ComboBox
    Friend WithEvents cmbStorageQty1 As ComboBox
    Friend WithEvents txtStorage1 As TextBox
    Friend WithEvents txtStorage4 As TextBox
    Friend WithEvents txtStorage2 As TextBox
    Friend WithEvents txtStorage3 As TextBox
    Friend WithEvents cmbRamQty4 As ComboBox
    Friend WithEvents cmbRamQty3 As ComboBox
    Friend WithEvents cmbRamQty2 As ComboBox
    Friend WithEvents cmbRamQty1 As ComboBox
    Friend WithEvents txtRAM1 As TextBox
    Friend WithEvents txtRAM4 As TextBox
    Friend WithEvents txtRAM2 As TextBox
    Friend WithEvents txtRAM3 As TextBox
End Class
