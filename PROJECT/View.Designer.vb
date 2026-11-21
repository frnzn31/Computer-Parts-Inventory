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
        lblMotherboard = New Label()
        lblGPU = New Label()
        lblPSU = New Label()
        lblChassis = New Label()
        lblCPU = New Label()
        Label9 = New Label()
        lblRamQty4 = New Label()
        lblRAM4 = New Label()
        lblRamQty2 = New Label()
        lblRamQty3 = New Label()
        lblRAM2 = New Label()
        lblRAM1 = New Label()
        lblRAM3 = New Label()
        Label27 = New Label()
        lblRamQty1 = New Label()
        lblStorageQty4 = New Label()
        lblStorage4 = New Label()
        lblStorageQty2 = New Label()
        lblStorageQty3 = New Label()
        lblStorage2 = New Label()
        lblStorage1 = New Label()
        Label3 = New Label()
        lblStorage3 = New Label()
        Label1 = New Label()
        lblStorageQty1 = New Label()
        Button3 = New Button()
        GroupBox2 = New GroupBox()
        lblMouse = New Label()
        Label5 = New Label()
        Label6 = New Label()
        lblKeyboard = New Label()
        Label4 = New Label()
        lblMonitor = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        btcreate = New Button()
        btupdate = New Button()
        Button1 = New Button()
        Label7 = New Label()
        GroupBox3 = New GroupBox()
        Label24 = New Label()
        Label23 = New Label()
        Label22 = New Label()
        Label21 = New Label()
        Label20 = New Label()
        Label19 = New Label()
        Label18 = New Label()
        Label17 = New Label()
        Label15 = New Label()
        Label12 = New Label()
        Label11 = New Label()
        Label10 = New Label()
        Label8 = New Label()
        Button4 = New Button()
        Button5 = New Button()
        Button6 = New Button()
        Label25 = New Label()
        GroupBox4 = New GroupBox()
        groupbox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.IntegralHeight = False
        ComboBox1.ItemHeight = 71
        ComboBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ComboBox1.Location = New Point(234, 19)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.MaxDropDownItems = 4
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(207, 79)
        ComboBox1.TabIndex = 36
        ' 
        ' Label2
        ' 
        Label2.BackColor = SystemColors.GrayText
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(34, 48)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(256, 46)
        Label2.TabIndex = 39
        Label2.Text = "MOTHER BOARD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label13
        ' 
        Label13.BackColor = SystemColors.GrayText
        Label13.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label13.ForeColor = Color.WhiteSmoke
        Label13.Location = New Point(34, 104)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(256, 46)
        Label13.TabIndex = 42
        Label13.Text = "CPU"
        Label13.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label14
        ' 
        Label14.BackColor = SystemColors.GrayText
        Label14.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label14.ForeColor = Color.WhiteSmoke
        Label14.Location = New Point(34, 216)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(256, 46)
        Label14.TabIndex = 43
        Label14.Text = "PSU"
        Label14.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label16
        ' 
        Label16.BackColor = SystemColors.GrayText
        Label16.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label16.ForeColor = Color.WhiteSmoke
        Label16.Location = New Point(34, 160)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(256, 46)
        Label16.TabIndex = 45
        Label16.Text = "GPU"
        Label16.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' groupbox1
        ' 
        groupbox1.Controls.Add(lblMotherboard)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(Label13)
        groupbox1.Controls.Add(lblGPU)
        groupbox1.Controls.Add(lblPSU)
        groupbox1.Controls.Add(lblChassis)
        groupbox1.Controls.Add(lblCPU)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(Label9)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(292, 11)
        groupbox1.Margin = New Padding(2)
        groupbox1.Name = "groupbox1"
        groupbox1.Padding = New Padding(2)
        groupbox1.Size = New Size(1368, 350)
        groupbox1.TabIndex = 46
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
        ' 
        ' lblMotherboard
        ' 
        lblMotherboard.BackColor = Color.WhiteSmoke
        lblMotherboard.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblMotherboard.ForeColor = Color.Black
        lblMotherboard.Location = New Point(294, 48)
        lblMotherboard.Margin = New Padding(2, 0, 2, 0)
        lblMotherboard.Name = "lblMotherboard"
        lblMotherboard.Size = New Size(1054, 46)
        lblMotherboard.TabIndex = 101
        lblMotherboard.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblGPU
        ' 
        lblGPU.BackColor = Color.WhiteSmoke
        lblGPU.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblGPU.ForeColor = Color.Black
        lblGPU.Location = New Point(294, 160)
        lblGPU.Margin = New Padding(2, 0, 2, 0)
        lblGPU.Name = "lblGPU"
        lblGPU.Size = New Size(1054, 46)
        lblGPU.TabIndex = 99
        lblGPU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPSU
        ' 
        lblPSU.BackColor = Color.WhiteSmoke
        lblPSU.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblPSU.ForeColor = Color.Black
        lblPSU.Location = New Point(294, 216)
        lblPSU.Margin = New Padding(2, 0, 2, 0)
        lblPSU.Name = "lblPSU"
        lblPSU.Size = New Size(1054, 46)
        lblPSU.TabIndex = 98
        lblPSU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblChassis
        ' 
        lblChassis.BackColor = Color.WhiteSmoke
        lblChassis.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblChassis.ForeColor = Color.Black
        lblChassis.Location = New Point(294, 272)
        lblChassis.Margin = New Padding(2, 0, 2, 0)
        lblChassis.Name = "lblChassis"
        lblChassis.Size = New Size(1054, 46)
        lblChassis.TabIndex = 97
        lblChassis.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCPU
        ' 
        lblCPU.BackColor = Color.WhiteSmoke
        lblCPU.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblCPU.ForeColor = Color.Black
        lblCPU.Location = New Point(294, 104)
        lblCPU.Margin = New Padding(2, 0, 2, 0)
        lblCPU.Name = "lblCPU"
        lblCPU.Size = New Size(1054, 46)
        lblCPU.TabIndex = 100
        lblCPU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label9
        ' 
        Label9.BackColor = SystemColors.GrayText
        Label9.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.WhiteSmoke
        Label9.Location = New Point(34, 272)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(256, 46)
        Label9.TabIndex = 68
        Label9.Text = "CHASSIS"
        Label9.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblRamQty4
        ' 
        lblRamQty4.BackColor = Color.WhiteSmoke
        lblRamQty4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty4.ForeColor = Color.Black
        lblRamQty4.Location = New Point(1141, 453)
        lblRamQty4.Margin = New Padding(2, 0, 2, 0)
        lblRamQty4.Name = "lblRamQty4"
        lblRamQty4.Size = New Size(207, 46)
        lblRamQty4.TabIndex = 119
        lblRamQty4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM4
        ' 
        lblRAM4.BackColor = Color.WhiteSmoke
        lblRAM4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM4.ForeColor = Color.Black
        lblRAM4.Location = New Point(209, 453)
        lblRAM4.Margin = New Padding(2, 0, 2, 0)
        lblRAM4.Name = "lblRAM4"
        lblRAM4.Size = New Size(846, 46)
        lblRAM4.TabIndex = 118
        lblRAM4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRamQty2
        ' 
        lblRamQty2.BackColor = Color.WhiteSmoke
        lblRamQty2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty2.ForeColor = Color.Black
        lblRamQty2.Location = New Point(1141, 341)
        lblRamQty2.Margin = New Padding(2, 0, 2, 0)
        lblRamQty2.Name = "lblRamQty2"
        lblRamQty2.Size = New Size(207, 46)
        lblRamQty2.TabIndex = 115
        lblRamQty2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRamQty3
        ' 
        lblRamQty3.BackColor = Color.WhiteSmoke
        lblRamQty3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty3.ForeColor = Color.Black
        lblRamQty3.Location = New Point(1141, 397)
        lblRamQty3.Margin = New Padding(2, 0, 2, 0)
        lblRamQty3.Name = "lblRamQty3"
        lblRamQty3.Size = New Size(207, 46)
        lblRamQty3.TabIndex = 117
        lblRamQty3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM2
        ' 
        lblRAM2.BackColor = Color.WhiteSmoke
        lblRAM2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM2.ForeColor = Color.Black
        lblRAM2.Location = New Point(209, 341)
        lblRAM2.Margin = New Padding(2, 0, 2, 0)
        lblRAM2.Name = "lblRAM2"
        lblRAM2.Size = New Size(846, 46)
        lblRAM2.TabIndex = 114
        lblRAM2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM1
        ' 
        lblRAM1.BackColor = Color.WhiteSmoke
        lblRAM1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM1.ForeColor = Color.Black
        lblRAM1.Location = New Point(209, 285)
        lblRAM1.Margin = New Padding(2, 0, 2, 0)
        lblRAM1.Name = "lblRAM1"
        lblRAM1.Size = New Size(846, 46)
        lblRAM1.TabIndex = 112
        lblRAM1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM3
        ' 
        lblRAM3.BackColor = Color.WhiteSmoke
        lblRAM3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM3.ForeColor = Color.Black
        lblRAM3.Location = New Point(209, 397)
        lblRAM3.Margin = New Padding(2, 0, 2, 0)
        lblRAM3.Name = "lblRAM3"
        lblRAM3.Size = New Size(846, 46)
        lblRAM3.TabIndex = 116
        lblRAM3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label27
        ' 
        Label27.BackColor = SystemColors.GrayText
        Label27.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label27.ForeColor = Color.WhiteSmoke
        Label27.Location = New Point(34, 285)
        Label27.Margin = New Padding(2, 0, 2, 0)
        Label27.Name = "Label27"
        Label27.Size = New Size(171, 46)
        Label27.TabIndex = 110
        Label27.Text = "RAM"
        Label27.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblRamQty1
        ' 
        lblRamQty1.BackColor = Color.WhiteSmoke
        lblRamQty1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty1.ForeColor = Color.Black
        lblRamQty1.Location = New Point(1141, 285)
        lblRamQty1.Margin = New Padding(2, 0, 2, 0)
        lblRamQty1.Name = "lblRamQty1"
        lblRamQty1.Size = New Size(207, 46)
        lblRamQty1.TabIndex = 113
        lblRamQty1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageQty4
        ' 
        lblStorageQty4.BackColor = Color.WhiteSmoke
        lblStorageQty4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty4.ForeColor = Color.Black
        lblStorageQty4.Location = New Point(1141, 224)
        lblStorageQty4.Margin = New Padding(2, 0, 2, 0)
        lblStorageQty4.Name = "lblStorageQty4"
        lblStorageQty4.Size = New Size(207, 46)
        lblStorageQty4.TabIndex = 109
        lblStorageQty4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage4
        ' 
        lblStorage4.BackColor = Color.WhiteSmoke
        lblStorage4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage4.ForeColor = Color.Black
        lblStorage4.Location = New Point(209, 224)
        lblStorage4.Margin = New Padding(2, 0, 2, 0)
        lblStorage4.Name = "lblStorage4"
        lblStorage4.Size = New Size(846, 46)
        lblStorage4.TabIndex = 108
        lblStorage4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageQty2
        ' 
        lblStorageQty2.BackColor = Color.WhiteSmoke
        lblStorageQty2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty2.ForeColor = Color.Black
        lblStorageQty2.Location = New Point(1141, 112)
        lblStorageQty2.Margin = New Padding(2, 0, 2, 0)
        lblStorageQty2.Name = "lblStorageQty2"
        lblStorageQty2.Size = New Size(207, 46)
        lblStorageQty2.TabIndex = 105
        lblStorageQty2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageQty3
        ' 
        lblStorageQty3.BackColor = Color.WhiteSmoke
        lblStorageQty3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty3.ForeColor = Color.Black
        lblStorageQty3.Location = New Point(1141, 168)
        lblStorageQty3.Margin = New Padding(2, 0, 2, 0)
        lblStorageQty3.Name = "lblStorageQty3"
        lblStorageQty3.Size = New Size(207, 46)
        lblStorageQty3.TabIndex = 107
        lblStorageQty3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage2
        ' 
        lblStorage2.BackColor = Color.WhiteSmoke
        lblStorage2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage2.ForeColor = Color.Black
        lblStorage2.Location = New Point(209, 112)
        lblStorage2.Margin = New Padding(2, 0, 2, 0)
        lblStorage2.Name = "lblStorage2"
        lblStorage2.Size = New Size(846, 46)
        lblStorage2.TabIndex = 104
        lblStorage2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage1
        ' 
        lblStorage1.BackColor = Color.WhiteSmoke
        lblStorage1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage1.ForeColor = Color.Black
        lblStorage1.Location = New Point(209, 56)
        lblStorage1.Margin = New Padding(2, 0, 2, 0)
        lblStorage1.Name = "lblStorage1"
        lblStorage1.Size = New Size(846, 46)
        lblStorage1.TabIndex = 102
        lblStorage1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.BackColor = SystemColors.GrayText
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.WhiteSmoke
        Label3.Location = New Point(1059, 56)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 46)
        Label3.TabIndex = 82
        Label3.Text = "QTY"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblStorage3
        ' 
        lblStorage3.BackColor = Color.WhiteSmoke
        lblStorage3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage3.ForeColor = Color.Black
        lblStorage3.Location = New Point(209, 168)
        lblStorage3.Margin = New Padding(2, 0, 2, 0)
        lblStorage3.Name = "lblStorage3"
        lblStorage3.Size = New Size(846, 46)
        lblStorage3.TabIndex = 106
        lblStorage3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label1
        ' 
        Label1.BackColor = SystemColors.GrayText
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(34, 56)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(171, 46)
        Label1.TabIndex = 81
        Label1.Text = "STORAGE"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblStorageQty1
        ' 
        lblStorageQty1.BackColor = Color.WhiteSmoke
        lblStorageQty1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty1.ForeColor = Color.Black
        lblStorageQty1.Location = New Point(1141, 56)
        lblStorageQty1.Margin = New Padding(2, 0, 2, 0)
        lblStorageQty1.Name = "lblStorageQty1"
        lblStorageQty1.Size = New Size(207, 46)
        lblStorageQty1.TabIndex = 103
        lblStorageQty1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Button3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(11, 1201)
        Button3.Margin = New Padding(2)
        Button3.Name = "Button3"
        Button3.Size = New Size(223, 61)
        Button3.TabIndex = 47
        Button3.Text = "LOG OUT"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(lblMouse)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(lblKeyboard)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(lblMonitor)
        GroupBox2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(292, 895)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(1368, 227)
        GroupBox2.TabIndex = 48
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' lblMouse
        ' 
        lblMouse.BackColor = Color.WhiteSmoke
        lblMouse.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblMouse.ForeColor = Color.Black
        lblMouse.Location = New Point(209, 155)
        lblMouse.Margin = New Padding(2, 0, 2, 0)
        lblMouse.Name = "lblMouse"
        lblMouse.Size = New Size(1139, 46)
        lblMouse.TabIndex = 122
        lblMouse.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = SystemColors.GrayText
        Label5.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label5.ForeColor = Color.WhiteSmoke
        Label5.Location = New Point(34, 43)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(171, 46)
        Label5.TabIndex = 92
        Label5.Text = "MONITOR"
        Label5.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label6
        ' 
        Label6.BackColor = SystemColors.GrayText
        Label6.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label6.ForeColor = Color.WhiteSmoke
        Label6.Location = New Point(34, 99)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(171, 46)
        Label6.TabIndex = 91
        Label6.Text = "KEYBOARD"
        Label6.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblKeyboard
        ' 
        lblKeyboard.BackColor = Color.WhiteSmoke
        lblKeyboard.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblKeyboard.ForeColor = Color.Black
        lblKeyboard.Location = New Point(209, 99)
        lblKeyboard.Margin = New Padding(2, 0, 2, 0)
        lblKeyboard.Name = "lblKeyboard"
        lblKeyboard.Size = New Size(1139, 46)
        lblKeyboard.TabIndex = 121
        lblKeyboard.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.BackColor = SystemColors.GrayText
        Label4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.WhiteSmoke
        Label4.Location = New Point(34, 155)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(171, 46)
        Label4.TabIndex = 94
        Label4.Text = "MOUSE"
        Label4.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' lblMonitor
        ' 
        lblMonitor.BackColor = Color.WhiteSmoke
        lblMonitor.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblMonitor.ForeColor = Color.Black
        lblMonitor.Location = New Point(209, 43)
        lblMonitor.Margin = New Padding(2, 0, 2, 0)
        lblMonitor.Name = "lblMonitor"
        lblMonitor.Size = New Size(1139, 46)
        lblMonitor.TabIndex = 120
        lblMonitor.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.GrayText
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(38, 11)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(169, 154)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 49
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.GrayText
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(11, 169)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(233, 67)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 50
        PictureBox2.TabStop = False
        ' 
        ' btcreate
        ' 
        btcreate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btcreate.Location = New Point(11, 387)
        btcreate.Margin = New Padding(2)
        btcreate.Name = "btcreate"
        btcreate.Size = New Size(223, 61)
        btcreate.TabIndex = 51
        btcreate.Text = "CREATE PAGE"
        btcreate.UseVisualStyleBackColor = True
        ' 
        ' btupdate
        ' 
        btupdate.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btupdate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btupdate.ForeColor = SystemColors.ControlDarkDark
        btupdate.Location = New Point(461, 30)
        btupdate.Margin = New Padding(2)
        btupdate.Name = "btupdate"
        btupdate.Size = New Size(218, 62)
        btupdate.TabIndex = 52
        btupdate.Text = "UPDATE"
        btupdate.UseVisualStyleBackColor = False
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(11, 309)
        Button1.Margin = New Padding(2)
        Button1.Name = "Button1"
        Button1.Size = New Size(223, 61)
        Button1.TabIndex = 53
        Button1.Text = "DASBOARD PAGE"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.BackColor = SystemColors.GrayText
        Label7.Font = New Font("Calibri", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.LightGray
        Label7.Location = New Point(0, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(255, 1320)
        Label7.TabIndex = 54
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label24)
        GroupBox3.Controls.Add(Label23)
        GroupBox3.Controls.Add(Label22)
        GroupBox3.Controls.Add(Label21)
        GroupBox3.Controls.Add(Label20)
        GroupBox3.Controls.Add(Label19)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(lblRamQty4)
        GroupBox3.Controls.Add(Label3)
        GroupBox3.Controls.Add(Label17)
        GroupBox3.Controls.Add(Label15)
        GroupBox3.Controls.Add(lblRamQty3)
        GroupBox3.Controls.Add(lblRamQty2)
        GroupBox3.Controls.Add(lblStorageQty1)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(Label10)
        GroupBox3.Controls.Add(lblRAM4)
        GroupBox3.Controls.Add(lblStorageQty3)
        GroupBox3.Controls.Add(lblRamQty1)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(Label1)
        GroupBox3.Controls.Add(lblStorageQty4)
        GroupBox3.Controls.Add(lblStorageQty2)
        GroupBox3.Controls.Add(lblStorage1)
        GroupBox3.Controls.Add(lblStorage2)
        GroupBox3.Controls.Add(lblStorage3)
        GroupBox3.Controls.Add(lblStorage4)
        GroupBox3.Controls.Add(Label27)
        GroupBox3.Controls.Add(lblRAM2)
        GroupBox3.Controls.Add(lblRAM3)
        GroupBox3.Controls.Add(lblRAM1)
        GroupBox3.Font = New Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        GroupBox3.ForeColor = Color.White
        GroupBox3.Location = New Point(292, 366)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(1368, 524)
        GroupBox3.TabIndex = 55
        GroupBox3.TabStop = False
        GroupBox3.Text = "RAM AND STORAGE"
        ' 
        ' Label24
        ' 
        Label24.BackColor = SystemColors.GrayText
        Label24.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label24.ForeColor = Color.WhiteSmoke
        Label24.Location = New Point(1059, 453)
        Label24.Margin = New Padding(2, 0, 2, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(78, 46)
        Label24.TabIndex = 126
        Label24.Text = "QTY"
        Label24.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label23
        ' 
        Label23.BackColor = SystemColors.GrayText
        Label23.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label23.ForeColor = Color.WhiteSmoke
        Label23.Location = New Point(1059, 397)
        Label23.Margin = New Padding(2, 0, 2, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(78, 46)
        Label23.TabIndex = 125
        Label23.Text = "QTY"
        Label23.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label22
        ' 
        Label22.BackColor = SystemColors.GrayText
        Label22.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label22.ForeColor = Color.WhiteSmoke
        Label22.Location = New Point(1059, 341)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(78, 46)
        Label22.TabIndex = 124
        Label22.Text = "QTY"
        Label22.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label21
        ' 
        Label21.BackColor = SystemColors.GrayText
        Label21.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label21.ForeColor = Color.WhiteSmoke
        Label21.Location = New Point(1059, 285)
        Label21.Margin = New Padding(2, 0, 2, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(78, 46)
        Label21.TabIndex = 123
        Label21.Text = "QTY"
        Label21.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label20
        ' 
        Label20.BackColor = SystemColors.GrayText
        Label20.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label20.ForeColor = Color.WhiteSmoke
        Label20.Location = New Point(1059, 224)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(78, 46)
        Label20.TabIndex = 122
        Label20.Text = "QTY"
        Label20.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label19
        ' 
        Label19.BackColor = SystemColors.GrayText
        Label19.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.WhiteSmoke
        Label19.Location = New Point(1059, 168)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(78, 46)
        Label19.TabIndex = 121
        Label19.Text = "QTY"
        Label19.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label18
        ' 
        Label18.BackColor = SystemColors.GrayText
        Label18.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label18.ForeColor = Color.WhiteSmoke
        Label18.Location = New Point(1059, 112)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(78, 46)
        Label18.TabIndex = 120
        Label18.Text = "QTY"
        Label18.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label17
        ' 
        Label17.BackColor = SystemColors.GrayText
        Label17.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label17.ForeColor = Color.WhiteSmoke
        Label17.Location = New Point(34, 453)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(171, 46)
        Label17.TabIndex = 113
        Label17.Text = "RAM"
        Label17.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label15
        ' 
        Label15.BackColor = SystemColors.GrayText
        Label15.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label15.ForeColor = Color.WhiteSmoke
        Label15.Location = New Point(34, 397)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(171, 46)
        Label15.TabIndex = 112
        Label15.Text = "RAM"
        Label15.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label12
        ' 
        Label12.BackColor = SystemColors.GrayText
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.WhiteSmoke
        Label12.Location = New Point(34, 341)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(171, 46)
        Label12.TabIndex = 111
        Label12.Text = "RAM"
        Label12.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label11
        ' 
        Label11.BackColor = SystemColors.GrayText
        Label11.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label11.ForeColor = Color.WhiteSmoke
        Label11.Location = New Point(34, 224)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(171, 46)
        Label11.TabIndex = 105
        Label11.Text = "STORAGE"
        Label11.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = SystemColors.GrayText
        Label10.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label10.ForeColor = Color.WhiteSmoke
        Label10.Location = New Point(34, 168)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(171, 46)
        Label10.TabIndex = 104
        Label10.Text = "STORAGE"
        Label10.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label8
        ' 
        Label8.BackColor = SystemColors.GrayText
        Label8.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label8.ForeColor = Color.WhiteSmoke
        Label8.Location = New Point(34, 112)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(171, 46)
        Label8.TabIndex = 103
        Label8.Text = "STORAGE"
        Label8.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(11, 1136)
        Button4.Margin = New Padding(2)
        Button4.Name = "Button4"
        Button4.Size = New Size(223, 61)
        Button4.TabIndex = 104
        Button4.Text = "ADMIN PROFILE"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button5.Location = New Point(11, 464)
        Button5.Margin = New Padding(2)
        Button5.Name = "Button5"
        Button5.Size = New Size(223, 61)
        Button5.TabIndex = 105
        Button5.Text = "UPDATE PAGE"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button6.Location = New Point(11, 540)
        Button6.Margin = New Padding(2)
        Button6.Name = "Button6"
        Button6.Size = New Size(223, 61)
        Button6.TabIndex = 106
        Button6.Text = "INVENTORY PAGE"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Label25
        ' 
        Label25.BackColor = SystemColors.GrayText
        Label25.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label25.ForeColor = Color.WhiteSmoke
        Label25.Location = New Point(34, 19)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(180, 79)
        Label25.TabIndex = 127
        Label25.Text = "PC NUMBER"
        Label25.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' GroupBox4
        ' 
        GroupBox4.Controls.Add(Label25)
        GroupBox4.Controls.Add(ComboBox1)
        GroupBox4.Controls.Add(btupdate)
        GroupBox4.Location = New Point(292, 1128)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(692, 113)
        GroupBox4.TabIndex = 128
        GroupBox4.TabStop = False
        ' 
        ' View
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        AutoScroll = True
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(2455, 1318)
        Controls.Add(GroupBox4)
        Controls.Add(Button6)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(GroupBox3)
        Controls.Add(Button1)
        Controls.Add(btcreate)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(GroupBox2)
        Controls.Add(Button3)
        Controls.Add(groupbox1)
        Controls.Add(Label7)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Margin = New Padding(2)
        Name = "View"
        StartPosition = FormStartPosition.CenterScreen
        Text = "View"
        groupbox1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        GroupBox3.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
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
    Friend WithEvents lblRamQty4 As Label
    Friend WithEvents lblRAM4 As Label
    Friend WithEvents lblRamQty2 As Label
    Friend WithEvents lblRamQty3 As Label
    Friend WithEvents lblRAM2 As Label
    Friend WithEvents lblRAM1 As Label
    Friend WithEvents lblRAM3 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents lblRamQty1 As Label
    Friend WithEvents lblStorageQty4 As Label
    Friend WithEvents lblStorage4 As Label
    Friend WithEvents lblStorageQty2 As Label
    Friend WithEvents lblStorageQty3 As Label
    Friend WithEvents lblStorage2 As Label
    Friend WithEvents lblStorage1 As Label
    Friend WithEvents lblStorage3 As Label
    Friend WithEvents lblStorageQty1 As Label
    Friend WithEvents lblMouse As Label
    Friend WithEvents lblKeyboard As Label
    Friend WithEvents lblMonitor As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Label25 As Label
    Friend WithEvents GroupBox4 As GroupBox
End Class
