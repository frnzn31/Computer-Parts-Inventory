<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class View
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
        ComboBox1 = New ComboBox()
        Label2 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label16 = New Label()
        groupbox1 = New GroupBox()
        Label19 = New Label()
        Label20 = New Label()
        Label21 = New Label()
        Label22 = New Label()
        Label23 = New Label()
        Label24 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        Label27 = New Label()
        Label28 = New Label()
        Label12 = New Label()
        lblMotherboard = New Label()
        lblCPU = New Label()
        lblGPU = New Label()
        lblPSU = New Label()
        Label15 = New Label()
        lblChassis = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label17 = New Label()
        Label11 = New Label()
        Label7 = New Label()
        Label3 = New Label()
        Label18 = New Label()
        Label1 = New Label()
        Label8 = New Label()
        Button3 = New Button()
        GroupBox2 = New GroupBox()
        Label31 = New Label()
        Label30 = New Label()
        Label29 = New Label()
        Label6 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        btcreate = New Button()
        btupdate = New Button()
        groupbox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.IntegralHeight = False
        ComboBox1.ItemHeight = 106
        ComboBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ComboBox1.Location = New Point(49, 296)
        ComboBox1.MaxDropDownItems = 4
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(309, 114)
        ComboBox1.TabIndex = 36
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
        ' groupbox1
        ' 
        groupbox1.Controls.Add(Label19)
        groupbox1.Controls.Add(Label20)
        groupbox1.Controls.Add(Label21)
        groupbox1.Controls.Add(Label22)
        groupbox1.Controls.Add(Label23)
        groupbox1.Controls.Add(Label24)
        groupbox1.Controls.Add(Label25)
        groupbox1.Controls.Add(Label26)
        groupbox1.Controls.Add(Label27)
        groupbox1.Controls.Add(Label28)
        groupbox1.Controls.Add(Label12)
        groupbox1.Controls.Add(lblMotherboard)
        groupbox1.Controls.Add(lblCPU)
        groupbox1.Controls.Add(lblGPU)
        groupbox1.Controls.Add(lblPSU)
        groupbox1.Controls.Add(Label15)
        groupbox1.Controls.Add(lblChassis)
        groupbox1.Controls.Add(Label9)
        groupbox1.Controls.Add(Label10)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(Label17)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(Label11)
        groupbox1.Controls.Add(Label13)
        groupbox1.Controls.Add(Label7)
        groupbox1.Controls.Add(Label3)
        groupbox1.Controls.Add(Label18)
        groupbox1.Controls.Add(Label1)
        groupbox1.Controls.Add(Label8)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(486, 24)
        groupbox1.Name = "groupbox1"
        groupbox1.Size = New Size(1668, 730)
        groupbox1.TabIndex = 46
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
        ' 
        ' Label19
        ' 
        Label19.BackColor = Color.WhiteSmoke
        Label19.Enabled = False
        Label19.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.Black
        Label19.Location = New Point(1369, 631)
        Label19.Name = "Label19"
        Label19.Size = New Size(269, 54)
        Label19.TabIndex = 119
        Label19.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label20
        ' 
        Label20.BackColor = Color.WhiteSmoke
        Label20.Enabled = False
        Label20.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label20.ForeColor = Color.Black
        Label20.Location = New Point(794, 631)
        Label20.Name = "Label20"
        Label20.Size = New Size(569, 54)
        Label20.TabIndex = 118
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label21
        ' 
        Label21.BackColor = Color.WhiteSmoke
        Label21.Enabled = False
        Label21.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(1369, 504)
        Label21.Name = "Label21"
        Label21.Size = New Size(269, 54)
        Label21.TabIndex = 115
        Label21.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label22
        ' 
        Label22.BackColor = Color.WhiteSmoke
        Label22.Enabled = False
        Label22.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label22.ForeColor = Color.Black
        Label22.Location = New Point(1369, 568)
        Label22.Name = "Label22"
        Label22.Size = New Size(269, 54)
        Label22.TabIndex = 117
        Label22.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label23
        ' 
        Label23.BackColor = Color.WhiteSmoke
        Label23.Enabled = False
        Label23.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(794, 504)
        Label23.Name = "Label23"
        Label23.Size = New Size(569, 54)
        Label23.TabIndex = 114
        Label23.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label24
        ' 
        Label24.BackColor = Color.WhiteSmoke
        Label24.Enabled = False
        Label24.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label24.ForeColor = Color.Black
        Label24.Location = New Point(794, 440)
        Label24.Name = "Label24"
        Label24.Size = New Size(569, 54)
        Label24.TabIndex = 112
        Label24.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label25
        ' 
        Label25.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label25.ForeColor = Color.WhiteSmoke
        Label25.Location = New Point(1369, 371)
        Label25.Name = "Label25"
        Label25.Size = New Size(226, 69)
        Label25.TabIndex = 111
        Label25.Text = "QUANTITY"
        Label25.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label26
        ' 
        Label26.BackColor = Color.WhiteSmoke
        Label26.Enabled = False
        Label26.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label26.ForeColor = Color.Black
        Label26.Location = New Point(794, 568)
        Label26.Name = "Label26"
        Label26.Size = New Size(569, 54)
        Label26.TabIndex = 116
        Label26.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label27
        ' 
        Label27.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label27.ForeColor = Color.WhiteSmoke
        Label27.Location = New Point(794, 371)
        Label27.Name = "Label27"
        Label27.Size = New Size(569, 69)
        Label27.TabIndex = 110
        Label27.Text = "RAM"
        Label27.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label28
        ' 
        Label28.BackColor = Color.WhiteSmoke
        Label28.Enabled = False
        Label28.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label28.ForeColor = Color.Black
        Label28.Location = New Point(1369, 440)
        Label28.Name = "Label28"
        Label28.Size = New Size(269, 54)
        Label28.TabIndex = 113
        Label28.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.WhiteSmoke
        Label12.Enabled = False
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(1369, 316)
        Label12.Name = "Label12"
        Label12.Size = New Size(269, 54)
        Label12.TabIndex = 109
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMotherboard
        ' 
        lblMotherboard.BackColor = Color.WhiteSmoke
        lblMotherboard.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblMotherboard.ForeColor = Color.Black
        lblMotherboard.Location = New Point(16, 125)
        lblMotherboard.Name = "lblMotherboard"
        lblMotherboard.Size = New Size(744, 54)
        lblMotherboard.TabIndex = 101
        lblMotherboard.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCPU
        ' 
        lblCPU.BackColor = Color.WhiteSmoke
        lblCPU.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblCPU.ForeColor = Color.Black
        lblCPU.Location = New Point(16, 248)
        lblCPU.Name = "lblCPU"
        lblCPU.Size = New Size(744, 54)
        lblCPU.TabIndex = 100
        lblCPU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblGPU
        ' 
        lblGPU.BackColor = Color.WhiteSmoke
        lblGPU.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblGPU.ForeColor = Color.Black
        lblGPU.Location = New Point(16, 371)
        lblGPU.Name = "lblGPU"
        lblGPU.Size = New Size(744, 54)
        lblGPU.TabIndex = 99
        lblGPU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPSU
        ' 
        lblPSU.BackColor = Color.WhiteSmoke
        lblPSU.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblPSU.ForeColor = Color.Black
        lblPSU.Location = New Point(16, 494)
        lblPSU.Name = "lblPSU"
        lblPSU.Size = New Size(744, 54)
        lblPSU.TabIndex = 98
        lblPSU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.WhiteSmoke
        Label15.Enabled = False
        Label15.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(794, 316)
        Label15.Name = "Label15"
        Label15.Size = New Size(569, 54)
        Label15.TabIndex = 108
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblChassis
        ' 
        lblChassis.BackColor = Color.WhiteSmoke
        lblChassis.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblChassis.ForeColor = Color.Black
        lblChassis.Location = New Point(16, 617)
        lblChassis.Name = "lblChassis"
        lblChassis.Size = New Size(744, 54)
        lblChassis.TabIndex = 97
        lblChassis.TextAlign = ContentAlignment.MiddleLeft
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
        ' Label10
        ' 
        Label10.BackColor = Color.WhiteSmoke
        Label10.Enabled = False
        Label10.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(1369, 189)
        Label10.Name = "Label10"
        Label10.Size = New Size(269, 54)
        Label10.TabIndex = 105
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.WhiteSmoke
        Label17.Enabled = False
        Label17.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(1369, 253)
        Label17.Name = "Label17"
        Label17.Size = New Size(269, 54)
        Label17.TabIndex = 107
        Label17.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.WhiteSmoke
        Label11.Enabled = False
        Label11.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(794, 189)
        Label11.Name = "Label11"
        Label11.Size = New Size(569, 54)
        Label11.TabIndex = 104
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.WhiteSmoke
        Label7.Enabled = False
        Label7.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(794, 125)
        Label7.Name = "Label7"
        Label7.Size = New Size(569, 54)
        Label7.TabIndex = 102
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.WhiteSmoke
        Label3.Location = New Point(1369, 56)
        Label3.Name = "Label3"
        Label3.Size = New Size(226, 69)
        Label3.TabIndex = 82
        Label3.Text = "QUANTITY"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.WhiteSmoke
        Label18.Enabled = False
        Label18.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(794, 253)
        Label18.Name = "Label18"
        Label18.Size = New Size(569, 54)
        Label18.TabIndex = 106
        Label18.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(794, 56)
        Label1.Name = "Label1"
        Label1.Size = New Size(569, 69)
        Label1.TabIndex = 81
        Label1.Text = "STORAGE"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.WhiteSmoke
        Label8.Enabled = False
        Label8.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(1369, 125)
        Label8.Name = "Label8"
        Label8.Size = New Size(269, 54)
        Label8.TabIndex = 103
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(39, 578)
        Button3.Name = "Button3"
        Button3.Size = New Size(335, 63)
        Button3.TabIndex = 47
        Button3.Text = "BACK"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(Label31)
        GroupBox2.Controls.Add(Label30)
        GroupBox2.Controls.Add(Label29)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(486, 782)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(819, 449)
        GroupBox2.TabIndex = 48
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' Label31
        ' 
        Label31.BackColor = Color.WhiteSmoke
        Label31.Enabled = False
        Label31.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label31.ForeColor = Color.Black
        Label31.Location = New Point(40, 369)
        Label31.Name = "Label31"
        Label31.Size = New Size(744, 54)
        Label31.TabIndex = 122
        Label31.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label30
        ' 
        Label30.BackColor = Color.WhiteSmoke
        Label30.Enabled = False
        Label30.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label30.ForeColor = Color.Black
        Label30.Location = New Point(40, 246)
        Label30.Name = "Label30"
        Label30.Size = New Size(744, 54)
        Label30.TabIndex = 121
        Label30.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label29
        ' 
        Label29.BackColor = Color.WhiteSmoke
        Label29.Enabled = False
        Label29.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label29.ForeColor = Color.Black
        Label29.Location = New Point(40, 123)
        Label29.Name = "Label29"
        Label29.Size = New Size(744, 54)
        Label29.TabIndex = 120
        Label29.TextAlign = ContentAlignment.MiddleLeft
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
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(110, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(171, 152)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 49
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(24, 172)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(350, 100)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 50
        PictureBox2.TabStop = False
        ' 
        ' btcreate
        ' 
        btcreate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btcreate.Location = New Point(39, 662)
        btcreate.Name = "btcreate"
        btcreate.Size = New Size(335, 63)
        btcreate.TabIndex = 51
        btcreate.Text = "CREATE"
        btcreate.UseVisualStyleBackColor = True
        ' 
        ' btupdate
        ' 
        btupdate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btupdate.Location = New Point(39, 746)
        btupdate.Name = "btupdate"
        btupdate.Size = New Size(335, 63)
        btupdate.TabIndex = 52
        btupdate.Text = "UPDATE"
        btupdate.UseVisualStyleBackColor = True
        ' 
        ' View
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(2379, 1366)
        Controls.Add(btupdate)
        Controls.Add(btcreate)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox2)
        Controls.Add(Button3)
        Controls.Add(groupbox1)
        Controls.Add(ComboBox1)
        Name = "View"
        StartPosition = FormStartPosition.CenterScreen
        Text = "View"
        groupbox1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents groupbox1 As GroupBox
    Friend WithEvents Button3 As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btcreate As Button
    Friend WithEvents btupdate As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents lblChassis As Label
    Friend WithEvents lblMotherboard As Label
    Friend WithEvents lblCPU As Label
    Friend WithEvents lblGPU As Label
    Friend WithEvents lblPSU As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label29 As Label
End Class
