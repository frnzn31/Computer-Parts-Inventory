<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZView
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
        btnBack = New Button()
        Panel2 = New Panel()
        contentPanel = New Panel()
        Label37 = New Label()
        GroupBox2 = New Panel()
        lblPeriphTitle = New Label()
        lblMouse = New Label()
        lblKeyboard = New Label()
        lblMonitor = New Label()
        Label3 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        lblQuantityRAM4 = New Label()
        lblQuantityRAM3 = New Label()
        lblQuantityRAM2 = New Label()
        lblCapacityRAM4 = New Label()
        lblCapacityRAM3 = New Label()
        lblCapacityRAM2 = New Label()
        lblQuantityRAM1 = New Label()
        lblCapacityRAM1 = New Label()
        lblRAM4 = New Label()
        lblRAM3 = New Label()
        lblRAM2 = New Label()
        lblRAM1 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        Label19 = New Label()
        Label20 = New Label()
        GroupBox3 = New Panel()
        lblStorageTitle = New Label()
        lblQuantityStorage4 = New Label()
        lblQuantityStorage3 = New Label()
        lblQuantityStorage2 = New Label()
        lblCapacityStorage4 = New Label()
        lblCapacityStorage3 = New Label()
        lblCapacityStorage2 = New Label()
        lblQuantityStorage1 = New Label()
        lblDriveType4 = New Label()
        lblDriveType3 = New Label()
        lblDriveType2 = New Label()
        lblCapacityStorage1 = New Label()
        lblDriveType1 = New Label()
        lblStorage4 = New Label()
        lblStorage1 = New Label()
        lblStorage3 = New Label()
        lblStorage2 = New Label()
        Label17 = New Label()
        Label14 = New Label()
        Label1 = New Label()
        Label11 = New Label()
        Label18 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        GroupBox1 = New Panel()
        lblSysTitle = New Label()
        lblChassis = New Label()
        lblPSU = New Label()
        Label5 = New Label()
        Label4 = New Label()
        lblCPU = New Label()
        lblGPU = New Label()
        Label6 = New Label()
        lblMotherboard = New Label()
        Label8 = New Label()
        Label7 = New Label()
        btnEdit = New Button()
        Panel2.SuspendLayout()
        contentPanel.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(8, 13, 36)
        Panel2.Controls.Add(contentPanel)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 0)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1448, 733)
        Panel2.TabIndex = 3
        ' 
        ' contentPanel
        ' 
        contentPanel.BackColor = Color.Transparent
        contentPanel.Controls.Add(Label37)
        contentPanel.Controls.Add(GroupBox2)
        contentPanel.Controls.Add(GroupBox3)
        contentPanel.Controls.Add(GroupBox1)
        contentPanel.Controls.Add(btnBack)
        contentPanel.Controls.Add(btnEdit)
        contentPanel.Location = New Point(244, 24)
        contentPanel.Name = "contentPanel"
        contentPanel.Size = New Size(960, 624)
        contentPanel.TabIndex = 0
        ' 
        ' Label37
        ' 
        Label37.BackColor = Color.Transparent
        Label37.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold Or FontStyle.Italic)
        Label37.ForeColor = Color.White
        Label37.Location = New Point(0, 6)
        Label37.Margin = New Padding(2, 0, 2, 0)
        Label37.Name = "Label37"
        Label37.Size = New Size(220, 30)
        Label37.TabIndex = 46
        Label37.Text = "VIEW"
        Label37.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.FromArgb(179, 221, 255)
        btnEdit.FlatStyle = FlatStyle.Flat
        btnEdit.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnEdit.Location = New Point(810, 405)
        btnEdit.Margin = New Padding(2)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(150, 36)
        btnEdit.TabIndex = 3
        btnEdit.Text = "EDIT"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(249, 200, 200)
        btnBack.FlatStyle = FlatStyle.Flat
        btnBack.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnBack.Location = New Point(810, 451)
        btnBack.Margin = New Padding(2)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(150, 36)
        btnBack.TabIndex = 2
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox1.Controls.Add(lblSysTitle)
        GroupBox1.Controls.Add(lblChassis)
        GroupBox1.Controls.Add(lblPSU)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(lblCPU)
        GroupBox1.Controls.Add(lblGPU)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Controls.Add(lblMotherboard)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Location = New Point(0, 44)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(472, 206)
        GroupBox1.TabIndex = 11
        ' 
        ' lblSysTitle
        ' 
        lblSysTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        lblSysTitle.Location = New Point(14, 10)
        lblSysTitle.Name = "lblSysTitle"
        lblSysTitle.Size = New Size(200, 22)
        lblSysTitle.TabIndex = 19
        lblSysTitle.Text = "SYSTEM UNIT"
        ' 
        ' Label4 (MOTHER BOARD)
        ' 
        Label4.BackColor = Color.FromArgb(24, 134, 240)
        Label4.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(14, 40)
        Label4.Name = "Label4"
        Label4.Padding = New Padding(6, 0, 0, 0)
        Label4.Size = New Size(116, 25)
        Label4.TabIndex = 4
        Label4.Text = "MOTHER BOARD"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMotherboard
        ' 
        lblMotherboard.BackColor = Color.White
        lblMotherboard.BorderStyle = BorderStyle.FixedSingle
        lblMotherboard.Font = New Font("Segoe UI", 9.5F)
        lblMotherboard.Location = New Point(131, 40)
        lblMotherboard.Name = "lblMotherboard"
        lblMotherboard.Padding = New Padding(4, 0, 0, 0)
        lblMotherboard.Size = New Size(327, 25)
        lblMotherboard.TabIndex = 0
        lblMotherboard.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label8 (CPU)
        ' 
        Label8.BackColor = Color.FromArgb(24, 134, 240)
        Label8.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(14, 72)
        Label8.Name = "Label8"
        Label8.Padding = New Padding(6, 0, 0, 0)
        Label8.Size = New Size(116, 25)
        Label8.TabIndex = 11
        Label8.Text = "CPU"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCPU
        ' 
        lblCPU.BackColor = Color.White
        lblCPU.BorderStyle = BorderStyle.FixedSingle
        lblCPU.Font = New Font("Segoe UI", 9.5F)
        lblCPU.Location = New Point(131, 72)
        lblCPU.Name = "lblCPU"
        lblCPU.Padding = New Padding(4, 0, 0, 0)
        lblCPU.Size = New Size(327, 25)
        lblCPU.TabIndex = 4
        lblCPU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label7 (GPU)
        ' 
        Label7.BackColor = Color.FromArgb(24, 134, 240)
        Label7.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(14, 104)
        Label7.Name = "Label7"
        Label7.Padding = New Padding(6, 0, 0, 0)
        Label7.Size = New Size(116, 25)
        Label7.TabIndex = 12
        Label7.Text = "GPU"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblGPU
        ' 
        lblGPU.BackColor = Color.White
        lblGPU.BorderStyle = BorderStyle.FixedSingle
        lblGPU.Font = New Font("Segoe UI", 9.5F)
        lblGPU.Location = New Point(131, 104)
        lblGPU.Name = "lblGPU"
        lblGPU.Padding = New Padding(4, 0, 0, 0)
        lblGPU.Size = New Size(327, 25)
        lblGPU.TabIndex = 5
        lblGPU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label6 (PSU)
        ' 
        Label6.BackColor = Color.FromArgb(24, 134, 240)
        Label6.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(14, 136)
        Label6.Name = "Label6"
        Label6.Padding = New Padding(6, 0, 0, 0)
        Label6.Size = New Size(116, 25)
        Label6.TabIndex = 14
        Label6.Text = "PSU"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblPSU
        ' 
        lblPSU.BackColor = Color.White
        lblPSU.BorderStyle = BorderStyle.FixedSingle
        lblPSU.Font = New Font("Segoe UI", 9.5F)
        lblPSU.Location = New Point(131, 136)
        lblPSU.Name = "lblPSU"
        lblPSU.Padding = New Padding(4, 0, 0, 0)
        lblPSU.Size = New Size(327, 25)
        lblPSU.TabIndex = 17
        lblPSU.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5 (CHASSIS)
        ' 
        Label5.BackColor = Color.FromArgb(24, 134, 240)
        Label5.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(14, 168)
        Label5.Name = "Label5"
        Label5.Padding = New Padding(6, 0, 0, 0)
        Label5.Size = New Size(116, 25)
        Label5.TabIndex = 16
        Label5.Text = "CHASSIS"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblChassis
        ' 
        lblChassis.BackColor = Color.White
        lblChassis.BorderStyle = BorderStyle.FixedSingle
        lblChassis.Font = New Font("Segoe UI", 9.5F)
        lblChassis.Location = New Point(131, 168)
        lblChassis.Name = "lblChassis"
        lblChassis.Padding = New Padding(4, 0, 0, 0)
        lblChassis.Size = New Size(327, 25)
        lblChassis.TabIndex = 18
        lblChassis.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox2.Controls.Add(lblPeriphTitle)
        GroupBox2.Controls.Add(lblMouse)
        GroupBox2.Controls.Add(lblKeyboard)
        GroupBox2.Controls.Add(lblMonitor)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Location = New Point(488, 44)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(472, 206)
        GroupBox2.TabIndex = 45
        ' 
        ' lblPeriphTitle
        ' 
        lblPeriphTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        lblPeriphTitle.Location = New Point(14, 10)
        lblPeriphTitle.Name = "lblPeriphTitle"
        lblPeriphTitle.Size = New Size(200, 22)
        lblPeriphTitle.TabIndex = 22
        lblPeriphTitle.Text = "PHERIPHERIALS"
        ' 
        ' Label3 (MONITOR)
        ' 
        Label3.BackColor = Color.FromArgb(24, 134, 240)
        Label3.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(14, 40)
        Label3.Name = "Label3"
        Label3.Padding = New Padding(6, 0, 0, 0)
        Label3.Size = New Size(116, 25)
        Label3.TabIndex = 4
        Label3.Text = "MONITOR"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMonitor
        ' 
        lblMonitor.BackColor = Color.White
        lblMonitor.BorderStyle = BorderStyle.FixedSingle
        lblMonitor.Font = New Font("Segoe UI", 9.5F)
        lblMonitor.Location = New Point(131, 40)
        lblMonitor.Name = "lblMonitor"
        lblMonitor.Padding = New Padding(4, 0, 0, 0)
        lblMonitor.Size = New Size(327, 25)
        lblMonitor.TabIndex = 19
        lblMonitor.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label10 (KEYBOARD)
        ' 
        Label10.BackColor = Color.FromArgb(24, 134, 240)
        Label10.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label10.ForeColor = Color.White
        Label10.Location = New Point(14, 72)
        Label10.Name = "Label10"
        Label10.Padding = New Padding(6, 0, 0, 0)
        Label10.Size = New Size(116, 25)
        Label10.TabIndex = 11
        Label10.Text = "KEYBOARD"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblKeyboard
        ' 
        lblKeyboard.BackColor = Color.White
        lblKeyboard.BorderStyle = BorderStyle.FixedSingle
        lblKeyboard.Font = New Font("Segoe UI", 9.5F)
        lblKeyboard.Location = New Point(131, 72)
        lblKeyboard.Name = "lblKeyboard"
        lblKeyboard.Padding = New Padding(4, 0, 0, 0)
        lblKeyboard.Size = New Size(327, 25)
        lblKeyboard.TabIndex = 20
        lblKeyboard.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label9 (MOUSE)
        ' 
        Label9.BackColor = Color.FromArgb(24, 134, 240)
        Label9.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(14, 104)
        Label9.Name = "Label9"
        Label9.Padding = New Padding(6, 0, 0, 0)
        Label9.Size = New Size(116, 25)
        Label9.TabIndex = 12
        Label9.Text = "MOUSE"
        Label9.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMouse
        ' 
        lblMouse.BackColor = Color.White
        lblMouse.BorderStyle = BorderStyle.FixedSingle
        lblMouse.Font = New Font("Segoe UI", 9.5F)
        lblMouse.Location = New Point(131, 104)
        lblMouse.Name = "lblMouse"
        lblMouse.Padding = New Padding(4, 0, 0, 0)
        lblMouse.Size = New Size(327, 25)
        lblMouse.TabIndex = 21
        lblMouse.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox3.Controls.Add(lblStorageTitle)
        GroupBox3.Controls.Add(lblQuantityRAM4)
        GroupBox3.Controls.Add(lblQuantityStorage4)
        GroupBox3.Controls.Add(lblQuantityRAM3)
        GroupBox3.Controls.Add(lblQuantityStorage3)
        GroupBox3.Controls.Add(lblQuantityRAM2)
        GroupBox3.Controls.Add(lblQuantityStorage2)
        GroupBox3.Controls.Add(Label16)
        GroupBox3.Controls.Add(Label19)
        GroupBox3.Controls.Add(lblCapacityRAM4)
        GroupBox3.Controls.Add(lblCapacityStorage4)
        GroupBox3.Controls.Add(lblCapacityRAM3)
        GroupBox3.Controls.Add(lblCapacityStorage3)
        GroupBox3.Controls.Add(lblCapacityRAM2)
        GroupBox3.Controls.Add(lblCapacityStorage2)
        GroupBox3.Controls.Add(lblQuantityRAM1)
        GroupBox3.Controls.Add(lblQuantityStorage1)
        GroupBox3.Controls.Add(lblCapacityRAM1)
        GroupBox3.Controls.Add(lblDriveType4)
        GroupBox3.Controls.Add(lblRAM4)
        GroupBox3.Controls.Add(lblDriveType3)
        GroupBox3.Controls.Add(lblRAM3)
        GroupBox3.Controls.Add(lblDriveType2)
        GroupBox3.Controls.Add(lblRAM2)
        GroupBox3.Controls.Add(lblCapacityStorage1)
        GroupBox3.Controls.Add(lblRAM1)
        GroupBox3.Controls.Add(lblDriveType1)
        GroupBox3.Controls.Add(lblStorage4)
        GroupBox3.Controls.Add(Label15)
        GroupBox3.Controls.Add(lblStorage1)
        GroupBox3.Controls.Add(lblStorage3)
        GroupBox3.Controls.Add(lblStorage2)
        GroupBox3.Controls.Add(Label20)
        GroupBox3.Controls.Add(Label17)
        GroupBox3.Controls.Add(Label14)
        GroupBox3.Controls.Add(Label1)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(Label13)
        GroupBox3.Location = New Point(0, 268)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(792, 344)
        GroupBox3.TabIndex = 18
        ' 
        ' lblStorageTitle
        ' 
        lblStorageTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageTitle.Location = New Point(14, 10)
        lblStorageTitle.Name = "lblStorageTitle"
        lblStorageTitle.Size = New Size(200, 22)
        lblStorageTitle.TabIndex = 78
        lblStorageTitle.Text = "STORAGE"
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label18.Location = New Point(434, 34)
        Label18.Name = "Label18"
        Label18.Size = New Size(108, 18)
        Label18.TabIndex = 22
        Label18.Text = "DRIVE TYPE"
        Label18.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label14.Location = New Point(550, 34)
        Label14.Name = "Label14"
        Label14.Size = New Size(108, 18)
        Label14.TabIndex = 43
        Label14.Text = "CAPACITY"
        Label14.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.Transparent
        Label17.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label17.Location = New Point(666, 34)
        Label17.Name = "Label17"
        Label17.Size = New Size(112, 18)
        Label17.TabIndex = 44
        Label17.Text = "QUANTITY"
        Label17.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1 (STORAGE 1)
        ' 
        Label1.BackColor = Color.FromArgb(24, 134, 240)
        Label1.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(14, 58)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(6, 0, 0, 0)
        Label1.Size = New Size(94, 25)
        Label1.TabIndex = 4
        Label1.Text = "STORAGE 1"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage1
        ' 
        lblStorage1.BackColor = Color.White
        lblStorage1.BorderStyle = BorderStyle.FixedSingle
        lblStorage1.Font = New Font("Segoe UI", 9.5F)
        lblStorage1.Location = New Point(109, 58)
        lblStorage1.Name = "lblStorage1"
        lblStorage1.Padding = New Padding(4, 0, 0, 0)
        lblStorage1.Size = New Size(317, 25)
        lblStorage1.TabIndex = 19
        lblStorage1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDriveType1
        ' 
        lblDriveType1.BackColor = Color.White
        lblDriveType1.BorderStyle = BorderStyle.FixedSingle
        lblDriveType1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDriveType1.Location = New Point(434, 58)
        lblDriveType1.Name = "lblDriveType1"
        lblDriveType1.Size = New Size(108, 25)
        lblDriveType1.TabIndex = 57
        lblDriveType1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCapacityStorage1
        ' 
        lblCapacityStorage1.BackColor = Color.White
        lblCapacityStorage1.BorderStyle = BorderStyle.FixedSingle
        lblCapacityStorage1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityStorage1.Location = New Point(550, 58)
        lblCapacityStorage1.Name = "lblCapacityStorage1"
        lblCapacityStorage1.Size = New Size(108, 25)
        lblCapacityStorage1.TabIndex = 58
        lblCapacityStorage1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityStorage1
        ' 
        lblQuantityStorage1.BackColor = Color.White
        lblQuantityStorage1.BorderStyle = BorderStyle.FixedSingle
        lblQuantityStorage1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityStorage1.Location = New Point(666, 58)
        lblQuantityStorage1.Name = "lblQuantityStorage1"
        lblQuantityStorage1.Size = New Size(112, 25)
        lblQuantityStorage1.TabIndex = 63
        lblQuantityStorage1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label13 (STORAGE 2)
        ' 
        Label13.BackColor = Color.FromArgb(24, 134, 240)
        Label13.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label13.ForeColor = Color.White
        Label13.Location = New Point(14, 90)
        Label13.Name = "Label13"
        Label13.Padding = New Padding(6, 0, 0, 0)
        Label13.Size = New Size(94, 25)
        Label13.TabIndex = 11
        Label13.Text = "STORAGE 2"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage2
        ' 
        lblStorage2.BackColor = Color.White
        lblStorage2.BorderStyle = BorderStyle.FixedSingle
        lblStorage2.Font = New Font("Segoe UI", 9.5F)
        lblStorage2.Location = New Point(109, 90)
        lblStorage2.Name = "lblStorage2"
        lblStorage2.Padding = New Padding(4, 0, 0, 0)
        lblStorage2.Size = New Size(317, 25)
        lblStorage2.TabIndex = 54
        lblStorage2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDriveType2
        ' 
        lblDriveType2.BackColor = Color.White
        lblDriveType2.BorderStyle = BorderStyle.FixedSingle
        lblDriveType2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDriveType2.Location = New Point(434, 90)
        lblDriveType2.Name = "lblDriveType2"
        lblDriveType2.Size = New Size(108, 25)
        lblDriveType2.TabIndex = 60
        lblDriveType2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCapacityStorage2
        ' 
        lblCapacityStorage2.BackColor = Color.White
        lblCapacityStorage2.BorderStyle = BorderStyle.FixedSingle
        lblCapacityStorage2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityStorage2.Location = New Point(550, 90)
        lblCapacityStorage2.Name = "lblCapacityStorage2"
        lblCapacityStorage2.Size = New Size(108, 25)
        lblCapacityStorage2.TabIndex = 64
        lblCapacityStorage2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityStorage2
        ' 
        lblQuantityStorage2.BackColor = Color.White
        lblQuantityStorage2.BorderStyle = BorderStyle.FixedSingle
        lblQuantityStorage2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityStorage2.Location = New Point(666, 90)
        lblQuantityStorage2.Name = "lblQuantityStorage2"
        lblQuantityStorage2.Size = New Size(112, 25)
        lblQuantityStorage2.TabIndex = 67
        lblQuantityStorage2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label12 (STORAGE 3)
        ' 
        Label12.BackColor = Color.FromArgb(24, 134, 240)
        Label12.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.White
        Label12.Location = New Point(14, 122)
        Label12.Name = "Label12"
        Label12.Padding = New Padding(6, 0, 0, 0)
        Label12.Size = New Size(94, 25)
        Label12.TabIndex = 12
        Label12.Text = "STORAGE 3"
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage3
        ' 
        lblStorage3.BackColor = Color.White
        lblStorage3.BorderStyle = BorderStyle.FixedSingle
        lblStorage3.Font = New Font("Segoe UI", 9.5F)
        lblStorage3.Location = New Point(109, 122)
        lblStorage3.Name = "lblStorage3"
        lblStorage3.Padding = New Padding(4, 0, 0, 0)
        lblStorage3.Size = New Size(317, 25)
        lblStorage3.TabIndex = 55
        lblStorage3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDriveType3
        ' 
        lblDriveType3.BackColor = Color.White
        lblDriveType3.BorderStyle = BorderStyle.FixedSingle
        lblDriveType3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDriveType3.Location = New Point(434, 122)
        lblDriveType3.Name = "lblDriveType3"
        lblDriveType3.Size = New Size(108, 25)
        lblDriveType3.TabIndex = 61
        lblDriveType3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCapacityStorage3
        ' 
        lblCapacityStorage3.BackColor = Color.White
        lblCapacityStorage3.BorderStyle = BorderStyle.FixedSingle
        lblCapacityStorage3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityStorage3.Location = New Point(550, 122)
        lblCapacityStorage3.Name = "lblCapacityStorage3"
        lblCapacityStorage3.Size = New Size(108, 25)
        lblCapacityStorage3.TabIndex = 65
        lblCapacityStorage3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityStorage3
        ' 
        lblQuantityStorage3.BackColor = Color.White
        lblQuantityStorage3.BorderStyle = BorderStyle.FixedSingle
        lblQuantityStorage3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityStorage3.Location = New Point(666, 122)
        lblQuantityStorage3.Name = "lblQuantityStorage3"
        lblQuantityStorage3.Size = New Size(112, 25)
        lblQuantityStorage3.TabIndex = 68
        lblQuantityStorage3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label11 (STORAGE 4)
        ' 
        Label11.BackColor = Color.FromArgb(24, 134, 240)
        Label11.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label11.ForeColor = Color.White
        Label11.Location = New Point(14, 154)
        Label11.Name = "Label11"
        Label11.Padding = New Padding(6, 0, 0, 0)
        Label11.Size = New Size(94, 25)
        Label11.TabIndex = 14
        Label11.Text = "STORAGE 4"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage4
        ' 
        lblStorage4.BackColor = Color.White
        lblStorage4.BorderStyle = BorderStyle.FixedSingle
        lblStorage4.Font = New Font("Segoe UI", 9.5F)
        lblStorage4.Location = New Point(109, 154)
        lblStorage4.Name = "lblStorage4"
        lblStorage4.Padding = New Padding(4, 0, 0, 0)
        lblStorage4.Size = New Size(317, 25)
        lblStorage4.TabIndex = 56
        lblStorage4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblDriveType4
        ' 
        lblDriveType4.BackColor = Color.White
        lblDriveType4.BorderStyle = BorderStyle.FixedSingle
        lblDriveType4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDriveType4.Location = New Point(434, 154)
        lblDriveType4.Name = "lblDriveType4"
        lblDriveType4.Size = New Size(108, 25)
        lblDriveType4.TabIndex = 62
        lblDriveType4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblCapacityStorage4
        ' 
        lblCapacityStorage4.BackColor = Color.White
        lblCapacityStorage4.BorderStyle = BorderStyle.FixedSingle
        lblCapacityStorage4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityStorage4.Location = New Point(550, 154)
        lblCapacityStorage4.Name = "lblCapacityStorage4"
        lblCapacityStorage4.Size = New Size(108, 25)
        lblCapacityStorage4.TabIndex = 66
        lblCapacityStorage4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityStorage4
        ' 
        lblQuantityStorage4.BackColor = Color.White
        lblQuantityStorage4.BorderStyle = BorderStyle.FixedSingle
        lblQuantityStorage4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityStorage4.Location = New Point(666, 154)
        lblQuantityStorage4.Name = "lblQuantityStorage4"
        lblQuantityStorage4.Size = New Size(112, 25)
        lblQuantityStorage4.TabIndex = 69
        lblQuantityStorage4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label15 (RAM 1)
        ' 
        Label15.BackColor = Color.FromArgb(24, 134, 240)
        Label15.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label15.ForeColor = Color.White
        Label15.Location = New Point(14, 200)
        Label15.Name = "Label15"
        Label15.Padding = New Padding(6, 0, 0, 0)
        Label15.Size = New Size(94, 25)
        Label15.TabIndex = 4
        Label15.Text = "RAM 1"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM1
        ' 
        lblRAM1.BackColor = Color.White
        lblRAM1.BorderStyle = BorderStyle.FixedSingle
        lblRAM1.Font = New Font("Segoe UI", 9.5F)
        lblRAM1.Location = New Point(109, 200)
        lblRAM1.Name = "lblRAM1"
        lblRAM1.Padding = New Padding(4, 0, 0, 0)
        lblRAM1.Size = New Size(433, 25)
        lblRAM1.TabIndex = 19
        lblRAM1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCapacityRAM1
        ' 
        lblCapacityRAM1.BackColor = Color.White
        lblCapacityRAM1.BorderStyle = BorderStyle.FixedSingle
        lblCapacityRAM1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityRAM1.Location = New Point(550, 200)
        lblCapacityRAM1.Name = "lblCapacityRAM1"
        lblCapacityRAM1.Size = New Size(108, 25)
        lblCapacityRAM1.TabIndex = 70
        lblCapacityRAM1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityRAM1
        ' 
        lblQuantityRAM1.BackColor = Color.White
        lblQuantityRAM1.BorderStyle = BorderStyle.FixedSingle
        lblQuantityRAM1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityRAM1.Location = New Point(666, 200)
        lblQuantityRAM1.Name = "lblQuantityRAM1"
        lblQuantityRAM1.Size = New Size(112, 25)
        lblQuantityRAM1.TabIndex = 71
        lblQuantityRAM1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label20 (RAM 2)
        ' 
        Label20.BackColor = Color.FromArgb(24, 134, 240)
        Label20.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label20.ForeColor = Color.White
        Label20.Location = New Point(14, 232)
        Label20.Name = "Label20"
        Label20.Padding = New Padding(6, 0, 0, 0)
        Label20.Size = New Size(94, 25)
        Label20.TabIndex = 11
        Label20.Text = "RAM 2"
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM2
        ' 
        lblRAM2.BackColor = Color.White
        lblRAM2.BorderStyle = BorderStyle.FixedSingle
        lblRAM2.Font = New Font("Segoe UI", 9.5F)
        lblRAM2.Location = New Point(109, 232)
        lblRAM2.Name = "lblRAM2"
        lblRAM2.Padding = New Padding(4, 0, 0, 0)
        lblRAM2.Size = New Size(433, 25)
        lblRAM2.TabIndex = 62
        lblRAM2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCapacityRAM2
        ' 
        lblCapacityRAM2.BackColor = Color.White
        lblCapacityRAM2.BorderStyle = BorderStyle.FixedSingle
        lblCapacityRAM2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityRAM2.Location = New Point(550, 232)
        lblCapacityRAM2.Name = "lblCapacityRAM2"
        lblCapacityRAM2.Size = New Size(108, 25)
        lblCapacityRAM2.TabIndex = 72
        lblCapacityRAM2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityRAM2
        ' 
        lblQuantityRAM2.BackColor = Color.White
        lblQuantityRAM2.BorderStyle = BorderStyle.FixedSingle
        lblQuantityRAM2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityRAM2.Location = New Point(666, 232)
        lblQuantityRAM2.Name = "lblQuantityRAM2"
        lblQuantityRAM2.Size = New Size(112, 25)
        lblQuantityRAM2.TabIndex = 75
        lblQuantityRAM2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label19 (RAM 3)
        ' 
        Label19.BackColor = Color.FromArgb(24, 134, 240)
        Label19.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.White
        Label19.Location = New Point(14, 264)
        Label19.Name = "Label19"
        Label19.Padding = New Padding(6, 0, 0, 0)
        Label19.Size = New Size(94, 25)
        Label19.TabIndex = 12
        Label19.Text = "RAM 3"
        Label19.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM3
        ' 
        lblRAM3.BackColor = Color.White
        lblRAM3.BorderStyle = BorderStyle.FixedSingle
        lblRAM3.Font = New Font("Segoe UI", 9.5F)
        lblRAM3.Location = New Point(109, 264)
        lblRAM3.Name = "lblRAM3"
        lblRAM3.Padding = New Padding(4, 0, 0, 0)
        lblRAM3.Size = New Size(433, 25)
        lblRAM3.TabIndex = 63
        lblRAM3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCapacityRAM3
        ' 
        lblCapacityRAM3.BackColor = Color.White
        lblCapacityRAM3.BorderStyle = BorderStyle.FixedSingle
        lblCapacityRAM3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityRAM3.Location = New Point(550, 264)
        lblCapacityRAM3.Name = "lblCapacityRAM3"
        lblCapacityRAM3.Size = New Size(108, 25)
        lblCapacityRAM3.TabIndex = 73
        lblCapacityRAM3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityRAM3
        ' 
        lblQuantityRAM3.BackColor = Color.White
        lblQuantityRAM3.BorderStyle = BorderStyle.FixedSingle
        lblQuantityRAM3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityRAM3.Location = New Point(666, 264)
        lblQuantityRAM3.Name = "lblQuantityRAM3"
        lblQuantityRAM3.Size = New Size(112, 25)
        lblQuantityRAM3.TabIndex = 76
        lblQuantityRAM3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label16 (RAM 4)
        ' 
        Label16.BackColor = Color.FromArgb(24, 134, 240)
        Label16.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label16.ForeColor = Color.White
        Label16.Location = New Point(14, 296)
        Label16.Name = "Label16"
        Label16.Padding = New Padding(6, 0, 0, 0)
        Label16.Size = New Size(94, 25)
        Label16.TabIndex = 14
        Label16.Text = "RAM 4"
        Label16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM4
        ' 
        lblRAM4.BackColor = Color.White
        lblRAM4.BorderStyle = BorderStyle.FixedSingle
        lblRAM4.Font = New Font("Segoe UI", 9.5F)
        lblRAM4.Location = New Point(109, 296)
        lblRAM4.Name = "lblRAM4"
        lblRAM4.Padding = New Padding(4, 0, 0, 0)
        lblRAM4.Size = New Size(433, 25)
        lblRAM4.TabIndex = 64
        lblRAM4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblCapacityRAM4
        ' 
        lblCapacityRAM4.BackColor = Color.White
        lblCapacityRAM4.BorderStyle = BorderStyle.FixedSingle
        lblCapacityRAM4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblCapacityRAM4.Location = New Point(550, 296)
        lblCapacityRAM4.Name = "lblCapacityRAM4"
        lblCapacityRAM4.Size = New Size(108, 25)
        lblCapacityRAM4.TabIndex = 74
        lblCapacityRAM4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblQuantityRAM4
        ' 
        lblQuantityRAM4.BackColor = Color.White
        lblQuantityRAM4.BorderStyle = BorderStyle.FixedSingle
        lblQuantityRAM4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblQuantityRAM4.Location = New Point(666, 296)
        lblQuantityRAM4.Name = "lblQuantityRAM4"
        lblQuantityRAM4.Size = New Size(112, 25)
        lblQuantityRAM4.TabIndex = 77
        lblQuantityRAM4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ZView
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1448, 733)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        MaximumSize = New Size(1454, 903)
        MinimumSize = New Size(1279, 687)
        Name = "ZView"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZView"
        Panel2.ResumeLayout(False)
        contentPanel.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnBack As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents contentPanel As Panel
    Friend WithEvents lblMotherboard As Label
    Friend WithEvents lblGPU As Label
    Friend WithEvents lblCPU As Label
    Friend WithEvents btnEdit As Button
    Friend WithEvents GroupBox1 As Panel
    Friend WithEvents lblSysTitle As Label
    Friend WithEvents lblPeriphTitle As Label
    Friend WithEvents lblStorageTitle As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents lblChassis As Label
    Friend WithEvents lblPSU As Label
    Friend WithEvents lblStorage2 As Label
    Friend WithEvents GroupBox3 As Panel
    Friend WithEvents lblStorage1 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents lblStorage4 As Label
    Friend WithEvents lblStorage3 As Label
    Friend WithEvents lblDriveType1 As Label
    Friend WithEvents lblDriveType4 As Label
    Friend WithEvents lblDriveType3 As Label
    Friend WithEvents lblDriveType2 As Label
    Friend WithEvents lblRAM3 As Label
    Friend WithEvents lblCapacityStorage1 As Label
    Friend WithEvents lblQuantityStorage4 As Label
    Friend WithEvents lblQuantityStorage3 As Label
    Friend WithEvents lblQuantityStorage2 As Label
    Friend WithEvents lblCapacityStorage4 As Label
    Friend WithEvents lblCapacityStorage3 As Label
    Friend WithEvents lblCapacityStorage2 As Label
    Friend WithEvents lblQuantityStorage1 As Label
    Friend WithEvents lblRAM4 As Label
    Friend WithEvents lblRAM2 As Label
    Friend WithEvents lblRAM1 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents lblQuantityRAM4 As Label
    Friend WithEvents lblQuantityRAM3 As Label
    Friend WithEvents lblQuantityRAM2 As Label
    Friend WithEvents lblCapacityRAM4 As Label
    Friend WithEvents lblCapacityRAM3 As Label
    Friend WithEvents lblCapacityRAM2 As Label
    Friend WithEvents lblQuantityRAM1 As Label
    Friend WithEvents lblCapacityRAM1 As Label
    Friend WithEvents GroupBox2 As Panel
    Friend WithEvents lblMouse As Label
    Friend WithEvents lblKeyboard As Label
    Friend WithEvents lblMonitor As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label37 As Label
End Class
