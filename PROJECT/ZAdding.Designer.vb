<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZAdding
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
        btnLogout = New Button()
        Panel2 = New Panel()
        contentPanel = New Panel()
        Label37 = New Label()
        btnClear = New Button()
        GroupBox3 = New Panel()
        lblStorageTitle = New Label()
        txtRAM1 = New TextBox()
        txtRAM2 = New TextBox()
        txtRAM4 = New TextBox()
        txtRAM3 = New TextBox()
        Label15 = New Label()
        Label19 = New Label()
        Label20 = New Label()
        Label17 = New Label()
        Label14 = New Label()
        ComboBox1 = New ComboBox()
        cbQuantityStorage4 = New ComboBox()
        Label16 = New Label()
        Label8 = New Label()
        cbCapacityStorage4 = New ComboBox()
        Label11 = New Label()
        ComboBox2 = New ComboBox()
        Label18 = New Label()
        ComboBox9 = New ComboBox()
        txtStorage2 = New TextBox()
        ComboBox5 = New ComboBox()
        txtStorage4 = New TextBox()
        ComboBox3 = New ComboBox()
        cbQuantityStorage3 = New ComboBox()
        cbDriveType4 = New ComboBox()
        ComboBox10 = New ComboBox()
        txtStorage3 = New TextBox()
        ComboBox7 = New ComboBox()
        Label12 = New Label()
        Label13 = New Label()
        ComboBox6 = New ComboBox()
        cbCapacityStorage1 = New ComboBox()
        cbQuantityStorage2 = New ComboBox()
        cbCapacityStorage2 = New ComboBox()
        cbDriveType1 = New ComboBox()
        cbDriveType3 = New ComboBox()
        cbCapacityStorage3 = New ComboBox()
        cbDriveType2 = New ComboBox()
        cbQuantityStorage1 = New ComboBox()
        txtStorage1 = New TextBox()
        btnCreate = New Button()
        GroupBox2 = New Panel()
        lblPeriphTitle = New Label()
        txtMonitor = New TextBox()
        Label7 = New Label()
        txtKeyboard = New TextBox()
        txtMouse = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        GroupBox1 = New Panel()
        lblSysTitle = New Label()
        txtChassis = New TextBox()
        txtPSU = New TextBox()
        Label5 = New Label()
        txtMotherboard = New TextBox()
        Label1 = New Label()
        Label4 = New Label()
        txtCPU = New TextBox()
        txtGPU = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Panel2.SuspendLayout()
        contentPanel.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox2.SuspendLayout()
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
        Panel2.TabIndex = 2
        ' 
        ' contentPanel
        ' 
        contentPanel.BackColor = Color.Transparent
        contentPanel.Controls.Add(Label37)
        contentPanel.Controls.Add(btnClear)
        contentPanel.Controls.Add(GroupBox3)
        contentPanel.Controls.Add(btnCreate)
        contentPanel.Controls.Add(GroupBox2)
        contentPanel.Controls.Add(btnLogout)
        contentPanel.Controls.Add(GroupBox1)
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
        Label37.TabIndex = 17
        Label37.Text = "ADDING"
        Label37.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnCreate
        ' 
        btnCreate.BackColor = Color.FromArgb(182, 246, 184)
        btnCreate.FlatStyle = FlatStyle.Flat
        btnCreate.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnCreate.Location = New Point(810, 382)
        btnCreate.Margin = New Padding(2)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(150, 36)
        btnCreate.TabIndex = 3
        btnCreate.Text = "CREATE"
        btnCreate.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(249, 200, 200)
        btnClear.FlatStyle = FlatStyle.Flat
        btnClear.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnClear.Location = New Point(810, 428)
        btnClear.Margin = New Padding(2)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(150, 36)
        btnClear.TabIndex = 44
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnLogout (BACK button)
        ' 
        btnLogout.BackColor = Color.FromArgb(249, 200, 200)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(810, 474)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(150, 36)
        btnLogout.TabIndex = 2
        btnLogout.Text = "BACK"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox1.Controls.Add(lblSysTitle)
        GroupBox1.Controls.Add(txtChassis)
        GroupBox1.Controls.Add(txtPSU)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(txtMotherboard)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtCPU)
        GroupBox1.Controls.Add(txtGPU)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Location = New Point(0, 44)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(472, 206)
        GroupBox1.TabIndex = 10
        ' 
        ' lblSysTitle
        ' 
        lblSysTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        lblSysTitle.Location = New Point(14, 10)
        lblSysTitle.Name = "lblSysTitle"
        lblSysTitle.Size = New Size(200, 22)
        lblSysTitle.TabIndex = 17
        lblSysTitle.Text = "SYSTEM UNIT"
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.FromArgb(24, 134, 240)
        Label1.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(14, 40)
        Label1.Name = "Label1"
        Label1.Padding = New Padding(6, 0, 0, 0)
        Label1.Size = New Size(116, 25)
        Label1.TabIndex = 4
        Label1.Text = "MOTHER BOARD"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.BorderStyle = BorderStyle.FixedSingle
        txtMotherboard.Font = New Font("Segoe UI", 9.5F)
        txtMotherboard.Location = New Point(131, 40)
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(327, 24)
        txtMotherboard.TabIndex = 7
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.FromArgb(24, 134, 240)
        Label2.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(14, 72)
        Label2.Name = "Label2"
        Label2.Padding = New Padding(6, 0, 0, 0)
        Label2.Size = New Size(116, 25)
        Label2.TabIndex = 11
        Label2.Text = "CPU"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCPU
        ' 
        txtCPU.BorderStyle = BorderStyle.FixedSingle
        txtCPU.Font = New Font("Segoe UI", 9.5F)
        txtCPU.Location = New Point(131, 72)
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(327, 24)
        txtCPU.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.FromArgb(24, 134, 240)
        Label3.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(14, 104)
        Label3.Name = "Label3"
        Label3.Padding = New Padding(6, 0, 0, 0)
        Label3.Size = New Size(116, 25)
        Label3.TabIndex = 12
        Label3.Text = "GPU"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtGPU
        ' 
        txtGPU.BorderStyle = BorderStyle.FixedSingle
        txtGPU.Font = New Font("Segoe UI", 9.5F)
        txtGPU.Location = New Point(131, 104)
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(327, 24)
        txtGPU.TabIndex = 9
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.FromArgb(24, 134, 240)
        Label4.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(14, 136)
        Label4.Name = "Label4"
        Label4.Padding = New Padding(6, 0, 0, 0)
        Label4.Size = New Size(116, 25)
        Label4.TabIndex = 14
        Label4.Text = "PSU"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtPSU
        ' 
        txtPSU.BorderStyle = BorderStyle.FixedSingle
        txtPSU.Font = New Font("Segoe UI", 9.5F)
        txtPSU.Location = New Point(131, 136)
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(327, 24)
        txtPSU.TabIndex = 13
        ' 
        ' Label5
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
        ' txtChassis
        ' 
        txtChassis.BorderStyle = BorderStyle.FixedSingle
        txtChassis.Font = New Font("Segoe UI", 9.5F)
        txtChassis.Location = New Point(131, 168)
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(327, 24)
        txtChassis.TabIndex = 15
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox2.Controls.Add(lblPeriphTitle)
        GroupBox2.Controls.Add(txtMonitor)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtKeyboard)
        GroupBox2.Controls.Add(txtMouse)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Location = New Point(488, 44)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(472, 206)
        GroupBox2.TabIndex = 17
        ' 
        ' lblPeriphTitle
        ' 
        lblPeriphTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        lblPeriphTitle.Location = New Point(14, 10)
        lblPeriphTitle.Name = "lblPeriphTitle"
        lblPeriphTitle.Size = New Size(200, 22)
        lblPeriphTitle.TabIndex = 13
        lblPeriphTitle.Text = "PHERIPHERIALS"
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.FromArgb(24, 134, 240)
        Label7.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(14, 40)
        Label7.Name = "Label7"
        Label7.Padding = New Padding(6, 0, 0, 0)
        Label7.Size = New Size(116, 25)
        Label7.TabIndex = 4
        Label7.Text = "MONITOR"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMonitor
        ' 
        txtMonitor.BorderStyle = BorderStyle.FixedSingle
        txtMonitor.Font = New Font("Segoe UI", 9.5F)
        txtMonitor.Location = New Point(131, 40)
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(327, 24)
        txtMonitor.TabIndex = 7
        ' 
        ' Label10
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
        ' txtKeyboard
        ' 
        txtKeyboard.BorderStyle = BorderStyle.FixedSingle
        txtKeyboard.Font = New Font("Segoe UI", 9.5F)
        txtKeyboard.Location = New Point(131, 72)
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(327, 24)
        txtKeyboard.TabIndex = 8
        ' 
        ' Label9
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
        ' txtMouse
        ' 
        txtMouse.BorderStyle = BorderStyle.FixedSingle
        txtMouse.Font = New Font("Segoe UI", 9.5F)
        txtMouse.Location = New Point(131, 104)
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(327, 24)
        txtMouse.TabIndex = 9
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox3.Controls.Add(lblStorageTitle)
        GroupBox3.Controls.Add(txtRAM1)
        GroupBox3.Controls.Add(txtRAM2)
        GroupBox3.Controls.Add(txtRAM4)
        GroupBox3.Controls.Add(txtRAM3)
        GroupBox3.Controls.Add(Label15)
        GroupBox3.Controls.Add(Label19)
        GroupBox3.Controls.Add(Label20)
        GroupBox3.Controls.Add(Label17)
        GroupBox3.Controls.Add(Label14)
        GroupBox3.Controls.Add(ComboBox1)
        GroupBox3.Controls.Add(cbQuantityStorage4)
        GroupBox3.Controls.Add(Label16)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(cbCapacityStorage4)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(ComboBox2)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(ComboBox9)
        GroupBox3.Controls.Add(txtStorage2)
        GroupBox3.Controls.Add(ComboBox5)
        GroupBox3.Controls.Add(txtStorage4)
        GroupBox3.Controls.Add(ComboBox3)
        GroupBox3.Controls.Add(cbQuantityStorage3)
        GroupBox3.Controls.Add(cbDriveType4)
        GroupBox3.Controls.Add(ComboBox10)
        GroupBox3.Controls.Add(txtStorage3)
        GroupBox3.Controls.Add(ComboBox7)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(Label13)
        GroupBox3.Controls.Add(ComboBox6)
        GroupBox3.Controls.Add(cbCapacityStorage1)
        GroupBox3.Controls.Add(cbQuantityStorage2)
        GroupBox3.Controls.Add(cbCapacityStorage2)
        GroupBox3.Controls.Add(cbDriveType1)
        GroupBox3.Controls.Add(cbDriveType3)
        GroupBox3.Controls.Add(cbCapacityStorage3)
        GroupBox3.Controls.Add(cbDriveType2)
        GroupBox3.Controls.Add(cbQuantityStorage1)
        GroupBox3.Controls.Add(txtStorage1)
        GroupBox3.Location = New Point(0, 268)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(792, 344)
        GroupBox3.TabIndex = 17
        ' 
        ' lblStorageTitle
        ' 
        lblStorageTitle.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageTitle.Location = New Point(14, 10)
        lblStorageTitle.Name = "lblStorageTitle"
        lblStorageTitle.Size = New Size(200, 22)
        lblStorageTitle.TabIndex = 45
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
        ' Label8 (STORAGE 1)
        ' 
        Label8.BackColor = Color.FromArgb(24, 134, 240)
        Label8.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(14, 58)
        Label8.Name = "Label8"
        Label8.Padding = New Padding(6, 0, 0, 0)
        Label8.Size = New Size(94, 25)
        Label8.TabIndex = 4
        Label8.Text = "STORAGE 1"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtStorage1
        ' 
        txtStorage1.BorderStyle = BorderStyle.FixedSingle
        txtStorage1.Font = New Font("Segoe UI", 9.5F)
        txtStorage1.Location = New Point(109, 58)
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(317, 24)
        txtStorage1.TabIndex = 7
        ' 
        ' cbDriveType1
        ' 
        cbDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbDriveType1.FormattingEnabled = True
        cbDriveType1.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType1.Location = New Point(434, 58)
        cbDriveType1.Name = "cbDriveType1"
        cbDriveType1.Size = New Size(108, 23)
        cbDriveType1.TabIndex = 21
        ' 
        ' cbCapacityStorage1
        ' 
        cbCapacityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbCapacityStorage1.FormattingEnabled = True
        cbCapacityStorage1.Items.AddRange(New Object() {"120 GB", "200 GB", "240 GB", "250 GB", "256 GB", "500 GB", "512 GB", "1 TB", "2 TB"})
        cbCapacityStorage1.Location = New Point(550, 58)
        cbCapacityStorage1.Name = "cbCapacityStorage1"
        cbCapacityStorage1.Size = New Size(108, 23)
        cbCapacityStorage1.TabIndex = 23
        ' 
        ' cbQuantityStorage1
        ' 
        cbQuantityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbQuantityStorage1.FormattingEnabled = True
        cbQuantityStorage1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage1.Location = New Point(666, 58)
        cbQuantityStorage1.Name = "cbQuantityStorage1"
        cbQuantityStorage1.Size = New Size(112, 23)
        cbQuantityStorage1.TabIndex = 25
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
        ' txtStorage2
        ' 
        txtStorage2.BorderStyle = BorderStyle.FixedSingle
        txtStorage2.Font = New Font("Segoe UI", 9.5F)
        txtStorage2.Location = New Point(109, 90)
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(317, 24)
        txtStorage2.TabIndex = 8
        ' 
        ' cbDriveType2
        ' 
        cbDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbDriveType2.FormattingEnabled = True
        cbDriveType2.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType2.Location = New Point(434, 90)
        cbDriveType2.Name = "cbDriveType2"
        cbDriveType2.Size = New Size(108, 23)
        cbDriveType2.TabIndex = 34
        ' 
        ' cbCapacityStorage2
        ' 
        cbCapacityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbCapacityStorage2.FormattingEnabled = True
        cbCapacityStorage2.Items.AddRange(New Object() {"120 GB", "200 GB", "240 GB", "250 GB", "256 GB", "500 GB", "512 GB", "1 TB", "2 TB"})
        cbCapacityStorage2.Location = New Point(550, 90)
        cbCapacityStorage2.Name = "cbCapacityStorage2"
        cbCapacityStorage2.Size = New Size(108, 23)
        cbCapacityStorage2.TabIndex = 35
        ' 
        ' cbQuantityStorage2
        ' 
        cbQuantityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbQuantityStorage2.FormattingEnabled = True
        cbQuantityStorage2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage2.Location = New Point(666, 90)
        cbQuantityStorage2.Name = "cbQuantityStorage2"
        cbQuantityStorage2.Size = New Size(112, 23)
        cbQuantityStorage2.TabIndex = 36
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
        ' txtStorage3
        ' 
        txtStorage3.BorderStyle = BorderStyle.FixedSingle
        txtStorage3.Font = New Font("Segoe UI", 9.5F)
        txtStorage3.Location = New Point(109, 122)
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(317, 24)
        txtStorage3.TabIndex = 9
        ' 
        ' cbDriveType3
        ' 
        cbDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbDriveType3.FormattingEnabled = True
        cbDriveType3.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType3.Location = New Point(434, 122)
        cbDriveType3.Name = "cbDriveType3"
        cbDriveType3.Size = New Size(108, 23)
        cbDriveType3.TabIndex = 37
        ' 
        ' cbCapacityStorage3
        ' 
        cbCapacityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbCapacityStorage3.FormattingEnabled = True
        cbCapacityStorage3.Items.AddRange(New Object() {"120 GB", "200 GB", "240 GB", "250 GB", "256 GB", "500 GB", "512 GB", "1 TB", "2 TB"})
        cbCapacityStorage3.Location = New Point(550, 122)
        cbCapacityStorage3.Name = "cbCapacityStorage3"
        cbCapacityStorage3.Size = New Size(108, 23)
        cbCapacityStorage3.TabIndex = 38
        ' 
        ' cbQuantityStorage3
        ' 
        cbQuantityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbQuantityStorage3.FormattingEnabled = True
        cbQuantityStorage3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage3.Location = New Point(666, 122)
        cbQuantityStorage3.Name = "cbQuantityStorage3"
        cbQuantityStorage3.Size = New Size(112, 23)
        cbQuantityStorage3.TabIndex = 39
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
        ' txtStorage4
        ' 
        txtStorage4.BorderStyle = BorderStyle.FixedSingle
        txtStorage4.Font = New Font("Segoe UI", 9.5F)
        txtStorage4.Location = New Point(109, 154)
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(317, 24)
        txtStorage4.TabIndex = 13
        ' 
        ' cbDriveType4
        ' 
        cbDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbDriveType4.FormattingEnabled = True
        cbDriveType4.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType4.Location = New Point(434, 154)
        cbDriveType4.Name = "cbDriveType4"
        cbDriveType4.Size = New Size(108, 23)
        cbDriveType4.TabIndex = 40
        ' 
        ' cbCapacityStorage4
        ' 
        cbCapacityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbCapacityStorage4.FormattingEnabled = True
        cbCapacityStorage4.Items.AddRange(New Object() {"120 GB", "200 GB", "240 GB", "250 GB", "256 GB", "500 GB", "512 GB", "1 TB", "2 TB"})
        cbCapacityStorage4.Location = New Point(550, 154)
        cbCapacityStorage4.Name = "cbCapacityStorage4"
        cbCapacityStorage4.Size = New Size(108, 23)
        cbCapacityStorage4.TabIndex = 41
        ' 
        ' cbQuantityStorage4
        ' 
        cbQuantityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage4.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        cbQuantityStorage4.FormattingEnabled = True
        cbQuantityStorage4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage4.Location = New Point(666, 154)
        cbQuantityStorage4.Name = "cbQuantityStorage4"
        cbQuantityStorage4.Size = New Size(112, 23)
        cbQuantityStorage4.TabIndex = 42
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
        ' txtRAM1
        ' 
        txtRAM1.BorderStyle = BorderStyle.FixedSingle
        txtRAM1.Font = New Font("Segoe UI", 9.5F)
        txtRAM1.Location = New Point(109, 200)
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(433, 24)
        txtRAM1.TabIndex = 7
        ' 
        ' ComboBox10 (RAM 1 Capacity)
        ' 
        ComboBox10.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox10.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox10.FormattingEnabled = True
        ComboBox10.Items.AddRange(New Object() {"4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "250 GB", "500 GB", "1 TB"})
        ComboBox10.Location = New Point(550, 200)
        ComboBox10.Name = "ComboBox10"
        ComboBox10.Size = New Size(108, 23)
        ComboBox10.TabIndex = 23
        ' 
        ' ComboBox9 (RAM 1 Quantity)
        ' 
        ComboBox9.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox9.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox9.FormattingEnabled = True
        ComboBox9.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox9.Location = New Point(666, 200)
        ComboBox9.Name = "ComboBox9"
        ComboBox9.Size = New Size(112, 23)
        ComboBox9.TabIndex = 25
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
        ' txtRAM2
        ' 
        txtRAM2.BorderStyle = BorderStyle.FixedSingle
        txtRAM2.Font = New Font("Segoe UI", 9.5F)
        txtRAM2.Location = New Point(109, 232)
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(433, 24)
        txtRAM2.TabIndex = 8
        ' 
        ' ComboBox7 (RAM 2 Capacity)
        ' 
        ComboBox7.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox7.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox7.FormattingEnabled = True
        ComboBox7.Items.AddRange(New Object() {"4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "250 GB", "500 GB", "1 TB"})
        ComboBox7.Location = New Point(550, 232)
        ComboBox7.Name = "ComboBox7"
        ComboBox7.Size = New Size(108, 23)
        ComboBox7.TabIndex = 35
        ' 
        ' ComboBox5 (RAM 2 Quantity)
        ' 
        ComboBox5.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox5.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox5.FormattingEnabled = True
        ComboBox5.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox5.Location = New Point(666, 232)
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(112, 23)
        ComboBox5.TabIndex = 36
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
        ' txtRAM3
        ' 
        txtRAM3.BorderStyle = BorderStyle.FixedSingle
        txtRAM3.Font = New Font("Segoe UI", 9.5F)
        txtRAM3.Location = New Point(109, 264)
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(433, 24)
        txtRAM3.TabIndex = 9
        ' 
        ' ComboBox6 (RAM 3 Capacity)
        ' 
        ComboBox6.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox6.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox6.FormattingEnabled = True
        ComboBox6.Items.AddRange(New Object() {"4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "250 GB", "500 GB", "1 TB"})
        ComboBox6.Location = New Point(550, 264)
        ComboBox6.Name = "ComboBox6"
        ComboBox6.Size = New Size(108, 23)
        ComboBox6.TabIndex = 38
        ' 
        ' ComboBox3 (RAM 3 Quantity)
        ' 
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox3.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox3.FormattingEnabled = True
        ComboBox3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox3.Location = New Point(666, 264)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(112, 23)
        ComboBox3.TabIndex = 39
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
        ' txtRAM4
        ' 
        txtRAM4.BorderStyle = BorderStyle.FixedSingle
        txtRAM4.Font = New Font("Segoe UI", 9.5F)
        txtRAM4.Location = New Point(109, 296)
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(433, 24)
        txtRAM4.TabIndex = 13
        ' 
        ' ComboBox2 (RAM 4 Capacity)
        ' 
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox2.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "250 GB", "500 GB", "1 TB"})
        ComboBox2.Location = New Point(550, 296)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(108, 23)
        ComboBox2.TabIndex = 41
        ' 
        ' ComboBox1 (RAM 4 Quantity)
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox1.Location = New Point(666, 296)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(112, 23)
        ComboBox1.TabIndex = 42
        ' 
        ' ZAdding
        ' 
        AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1448, 733)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        MaximumSize = New Size(1454, 903)
        MinimumSize = New Size(1279, 687)
        Name = "ZAdding"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZAdding"
        Panel2.ResumeLayout(False)
        contentPanel.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents contentPanel As Panel
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCreate As Button
    Friend WithEvents GroupBox1 As Panel
    Friend WithEvents lblSysTitle As Label
    Friend WithEvents lblPeriphTitle As Label
    Friend WithEvents lblStorageTitle As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents GroupBox2 As Panel
    Friend WithEvents txtMonitor As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtKeyboard As TextBox
    Friend WithEvents txtMouse As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents GroupBox3 As Panel
    Friend WithEvents txtStorage1 As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtStorage2 As TextBox
    Friend WithEvents txtStorage4 As TextBox
    Friend WithEvents txtStorage3 As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents cbQuantityStorage1 As ComboBox
    Friend WithEvents cbCapacityStorage1 As ComboBox
    Friend WithEvents Label18 As Label
    Friend WithEvents cbDriveType1 As ComboBox
    Friend WithEvents cbQuantityStorage4 As ComboBox
    Friend WithEvents cbCapacityStorage4 As ComboBox
    Friend WithEvents cbDriveType4 As ComboBox
    Friend WithEvents cbQuantityStorage3 As ComboBox
    Friend WithEvents cbCapacityStorage3 As ComboBox
    Friend WithEvents cbDriveType3 As ComboBox
    Friend WithEvents cbQuantityStorage2 As ComboBox
    Friend WithEvents cbCapacityStorage2 As ComboBox
    Friend WithEvents cbDriveType2 As ComboBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ComboBox2 As ComboBox
    Friend WithEvents txtRAM1 As TextBox
    Friend WithEvents ComboBox3 As ComboBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents ComboBox5 As ComboBox
    Friend WithEvents txtRAM2 As TextBox
    Friend WithEvents ComboBox6 As ComboBox
    Friend WithEvents txtRAM4 As TextBox
    Friend WithEvents txtRAM3 As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents ComboBox7 As ComboBox
    Friend WithEvents Label20 As Label
    Friend WithEvents ComboBox9 As ComboBox
    Friend WithEvents ComboBox10 As ComboBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents Label37 As Label
End Class
