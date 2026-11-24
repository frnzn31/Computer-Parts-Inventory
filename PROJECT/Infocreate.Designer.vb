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
        components = New ComponentModel.Container()
        Btnew = New Button()
        btnInventory = New Button()
        btnUpdate = New Button()
        btnProfile = New Button()
        btnDashboard = New Button()
        btnCreate = New Button()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        btnLogout = New Button()
        GroupBox4 = New GroupBox()
        txtMotherboard = New TextBox()
        Label8 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        txtCPU = New TextBox()
        txtChassis = New TextBox()
        txtPSU = New TextBox()
        txtGPU = New TextBox()
        Label15 = New Label()
        Label17 = New Label()
        GroupBox1 = New GroupBox()
        lblStorageCapacityCaption1 = New Label()
        cmbStorageCapacity1 = New ComboBox()
        lblStorageCapacityCaption2 = New Label()
        cmbStorageCapacity2 = New ComboBox()
        lblStorageCapacityCaption3 = New Label()
        cmbStorageCapacity3 = New ComboBox()
        lblStorageCapacityCaption4 = New Label()
        cmbStorageCapacity4 = New ComboBox()
        lblRamCapacityCaption1 = New Label()
        cmbRamCapacity1 = New ComboBox()
        lblRamCapacityCaption2 = New Label()
        cmbRamCapacity2 = New ComboBox()
        lblRamCapacityCaption3 = New Label()
        cmbRamCapacity3 = New ComboBox()
        lblRamCapacityCaption4 = New Label()
        cmbRamCapacity4 = New ComboBox()
        lblStorageDriveTypeCaption1 = New Label()
        cmbStorageDriveType1 = New ComboBox()
        lblStorageDriveTypeCaption2 = New Label()
        cmbStorageDriveType2 = New ComboBox()
        lblStorageDriveTypeCaption3 = New Label()
        cmbStorageDriveType3 = New ComboBox()
        lblStorageDriveTypeCaption4 = New Label()
        cmbStorageDriveType4 = New ComboBox()
        cmbRamQty4 = New ComboBox()
        cmbRamQty2 = New ComboBox()
        cmbRamQty1 = New ComboBox()
        cmbRamQty3 = New ComboBox()
        Label24 = New Label()
        cmbStorageQty1 = New ComboBox()
        txtStorage3 = New TextBox()
        Label23 = New Label()
        Label22 = New Label()
        txtRAM3 = New TextBox()
        txtRAM4 = New TextBox()
        cmbStorageQty4 = New ComboBox()
        txtRAM2 = New TextBox()
        cmbStorageQty2 = New ComboBox()
        txtStorage1 = New TextBox()
        txtStorage2 = New TextBox()
        txtRAM1 = New TextBox()
        Label21 = New Label()
        txtStorage4 = New TextBox()
        Label20 = New Label()
        Label2 = New Label()
        Label18 = New Label()
        cmbStorageQty3 = New ComboBox()
        Label9 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label16 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        Label27 = New Label()
        Label28 = New Label()
        Label29 = New Label()
        GroupBox3 = New GroupBox()
        txtMouse = New TextBox()
        Label1 = New Label()
        txtKeyboard = New TextBox()
        Label3 = New Label()
        txtMonitor = New TextBox()
        Label12 = New Label()
        cblabnumber = New ComboBox()
        Btclear = New Button()
        MySqlCommand1 = New MySql.Data.MySqlClient.MySqlCommand()
        pnlMenu = New Panel()
        pnlDetails = New Panel()
        lblmessage = New Label()
        lblpcnumber = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Timer1 = New Timer(components)
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        GroupBox4.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox3.SuspendLayout()
        pnlMenu.SuspendLayout()
        pnlDetails.SuspendLayout()
        SuspendLayout()
        ' 
        ' Btnew
        ' 
        Btnew.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        Btnew.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btnew.Location = New Point(504, 1152)
        Btnew.Margin = New Padding(2)
        Btnew.Name = "Btnew"
        Btnew.Size = New Size(276, 52)
        Btnew.TabIndex = 67
        Btnew.Text = "CREATE"
        Btnew.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnInventory.Location = New Point(634, 17)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(158, 48)
        btnInventory.TabIndex = 124
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = True
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnUpdate.Location = New Point(796, 17)
        btnUpdate.Margin = New Padding(2)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(158, 48)
        btnUpdate.TabIndex = 123
        btnUpdate.Text = "UPDATE "
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' btnProfile
        ' 
        btnProfile.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnProfile.Location = New Point(1302, 17)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(132, 48)
        btnProfile.TabIndex = 122
        btnProfile.Text = "PROFILE" & vbCrLf
        btnProfile.UseVisualStyleBackColor = True
        ' 
        ' btnDashboard
        ' 
        btnDashboard.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnDashboard.Location = New Point(472, 17)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(158, 48)
        btnDashboard.TabIndex = 120
        btnDashboard.Text = "DASBOARD"
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' btnCreate
        ' 
        btnCreate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnCreate.Location = New Point(958, 17)
        btnCreate.Margin = New Padding(2)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(158, 48)
        btnCreate.TabIndex = 119
        btnCreate.Text = "ADDING"
        btnCreate.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(173, 14)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(199, 61)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 118
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(58, 2)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(92, 83)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 117
        PictureBox1.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnLogout.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(1438, 17)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(141, 48)
        btnLogout.TabIndex = 116
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.Transparent
        GroupBox4.Controls.Add(txtMotherboard)
        GroupBox4.Controls.Add(Label8)
        GroupBox4.Controls.Add(Label10)
        GroupBox4.Controls.Add(Label11)
        GroupBox4.Controls.Add(txtCPU)
        GroupBox4.Controls.Add(txtChassis)
        GroupBox4.Controls.Add(txtPSU)
        GroupBox4.Controls.Add(txtGPU)
        GroupBox4.Controls.Add(Label15)
        GroupBox4.Controls.Add(Label17)
        GroupBox4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox4.ForeColor = Color.White
        GroupBox4.Location = New Point(125, 18)
        GroupBox4.Margin = New Padding(2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(2)
        GroupBox4.Size = New Size(1368, 350)
        GroupBox4.TabIndex = 139
        GroupBox4.TabStop = False
        GroupBox4.Text = "SYSTEM UNIT"
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.BackColor = SystemColors.AppWorkspace
        txtMotherboard.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtMotherboard.Location = New Point(294, 48)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(1054, 46)
        txtMotherboard.TabIndex = 72
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.Gold
        Label8.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(34, 48)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(256, 46)
        Label8.TabIndex = 39
        Label8.Text = "MOTHER BOARD"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.Gold
        Label10.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(34, 104)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(256, 46)
        Label10.TabIndex = 42
        Label10.Text = "CPU"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.Gold
        Label11.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(34, 160)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(256, 46)
        Label11.TabIndex = 45
        Label11.Text = "GPU"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCPU
        ' 
        txtCPU.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtCPU.Location = New Point(294, 104)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(1054, 46)
        txtCPU.TabIndex = 71
        ' 
        ' txtChassis
        ' 
        txtChassis.BackColor = SystemColors.AppWorkspace
        txtChassis.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtChassis.Location = New Point(294, 273)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(1054, 45)
        txtChassis.TabIndex = 53
        ' 
        ' txtPSU
        ' 
        txtPSU.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtPSU.Location = New Point(294, 216)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(1054, 46)
        txtPSU.TabIndex = 69
        ' 
        ' txtGPU
        ' 
        txtGPU.BackColor = SystemColors.AppWorkspace
        txtGPU.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtGPU.Location = New Point(294, 160)
        txtGPU.Margin = New Padding(2)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(1054, 46)
        txtGPU.TabIndex = 70
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.Gold
        Label15.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(34, 216)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(256, 46)
        Label15.TabIndex = 43
        Label15.Text = "PSU"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.Gold
        Label17.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(34, 272)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(256, 46)
        Label17.TabIndex = 68
        Label17.Text = "CHASSIS"
        Label17.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(cmbRamQty4)
        GroupBox1.Controls.Add(cmbRamQty2)
        GroupBox1.Controls.Add(cmbRamQty1)
        GroupBox1.Controls.Add(cmbRamQty3)
        GroupBox1.Controls.Add(Label24)
        GroupBox1.Controls.Add(cmbStorageQty1)
        GroupBox1.Controls.Add(txtStorage3)
        GroupBox1.Controls.Add(Label23)
        GroupBox1.Controls.Add(Label22)
        GroupBox1.Controls.Add(txtRAM3)
        GroupBox1.Controls.Add(txtRAM4)
        GroupBox1.Controls.Add(cmbStorageQty4)
        GroupBox1.Controls.Add(txtRAM2)
        GroupBox1.Controls.Add(cmbStorageQty2)
        GroupBox1.Controls.Add(txtStorage1)
        GroupBox1.Controls.Add(txtStorage2)
        GroupBox1.Controls.Add(txtRAM1)
        GroupBox1.Controls.Add(Label21)
        GroupBox1.Controls.Add(txtStorage4)
        GroupBox1.Controls.Add(Label20)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Controls.Add(Label18)
        GroupBox1.Controls.Add(cmbStorageQty3)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(Label16)
        GroupBox1.Controls.Add(Label25)
        GroupBox1.Controls.Add(Label26)
        GroupBox1.Controls.Add(Label27)
        GroupBox1.Controls.Add(Label28)
        GroupBox1.Controls.Add(Label29)
        GroupBox1.Controls.Add(lblStorageCapacityCaption1)
        GroupBox1.Controls.Add(cmbStorageCapacity1)
        GroupBox1.Controls.Add(lblStorageCapacityCaption2)
        GroupBox1.Controls.Add(cmbStorageCapacity2)
        GroupBox1.Controls.Add(lblStorageCapacityCaption3)
        GroupBox1.Controls.Add(cmbStorageCapacity3)
        GroupBox1.Controls.Add(lblStorageCapacityCaption4)
        GroupBox1.Controls.Add(cmbStorageCapacity4)
        GroupBox1.Controls.Add(lblRamCapacityCaption1)
        GroupBox1.Controls.Add(cmbRamCapacity1)
        GroupBox1.Controls.Add(lblRamCapacityCaption2)
        GroupBox1.Controls.Add(cmbRamCapacity2)
        GroupBox1.Controls.Add(lblRamCapacityCaption3)
        GroupBox1.Controls.Add(cmbRamCapacity3)
        GroupBox1.Controls.Add(lblRamCapacityCaption4)
        GroupBox1.Controls.Add(cmbRamCapacity4)
        GroupBox1.Controls.Add(lblStorageDriveTypeCaption1)
        GroupBox1.Controls.Add(cmbStorageDriveType1)
        GroupBox1.Controls.Add(lblStorageDriveTypeCaption2)
        GroupBox1.Controls.Add(cmbStorageDriveType2)
        GroupBox1.Controls.Add(lblStorageDriveTypeCaption3)
        GroupBox1.Controls.Add(cmbStorageDriveType3)
        GroupBox1.Controls.Add(lblStorageDriveTypeCaption4)
        GroupBox1.Controls.Add(cmbStorageDriveType4)
        GroupBox1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox1.ForeColor = Color.White
        GroupBox1.Location = New Point(125, 373)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(1368, 524)
        GroupBox1.TabIndex = 140
        GroupBox1.TabStop = False
        GroupBox1.Text = "RAM AND STORAGE"
        ' 
        ' cmbRamQty4
        ' 
        cmbRamQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty4.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbRamQty4.FormattingEnabled = True
        cmbRamQty4.IntegralHeight = False
        cmbRamQty4.ItemHeight = 38
        cmbRamQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty4.Location = New Point(1141, 453)
        cmbRamQty4.Margin = New Padding(2)
        cmbRamQty4.MaxDropDownItems = 5
        cmbRamQty4.Name = "cmbRamQty4"
        cmbRamQty4.Size = New Size(207, 46)
        cmbRamQty4.TabIndex = 113
        ' 
        ' cmbRamQty2
        ' 
        cmbRamQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty2.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbRamQty2.FormattingEnabled = True
        cmbRamQty2.IntegralHeight = False
        cmbRamQty2.ItemHeight = 38
        cmbRamQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty2.Location = New Point(1141, 341)
        cmbRamQty2.Margin = New Padding(2)
        cmbRamQty2.MaxDropDownItems = 5
        cmbRamQty2.Name = "cmbRamQty2"
        cmbRamQty2.Size = New Size(207, 46)
        cmbRamQty2.TabIndex = 111
        ' 
        ' cmbRamQty1
        ' 
        cmbRamQty1.BackColor = SystemColors.AppWorkspace
        cmbRamQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty1.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbRamQty1.FormattingEnabled = True
        cmbRamQty1.IntegralHeight = False
        cmbRamQty1.ItemHeight = 38
        cmbRamQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty1.Location = New Point(1141, 285)
        cmbRamQty1.Margin = New Padding(2)
        cmbRamQty1.MaxDropDownItems = 5
        cmbRamQty1.Name = "cmbRamQty1"
        cmbRamQty1.Size = New Size(207, 46)
        cmbRamQty1.TabIndex = 110
        ' 
        ' cmbRamQty3
        ' 
        cmbRamQty3.BackColor = SystemColors.AppWorkspace
        cmbRamQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty3.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbRamQty3.FormattingEnabled = True
        cmbRamQty3.IntegralHeight = False
        cmbRamQty3.ItemHeight = 38
        cmbRamQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty3.Location = New Point(1141, 397)
        cmbRamQty3.Margin = New Padding(2)
        cmbRamQty3.MaxDropDownItems = 5
        cmbRamQty3.Name = "cmbRamQty3"
        cmbRamQty3.Size = New Size(207, 46)
        cmbRamQty3.TabIndex = 112
        ' 
        ' Label24
        ' 
        Label24.BackColor = Color.Gold
        Label24.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label24.ForeColor = Color.Black
        Label24.Location = New Point(1059, 453)
        Label24.Margin = New Padding(2, 0, 2, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(78, 46)
        Label24.TabIndex = 126
        Label24.Text = "QTY"
        Label24.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageQty1
        ' 
        cmbStorageQty1.BackColor = SystemColors.AppWorkspace
        cmbStorageQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty1.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbStorageQty1.FormattingEnabled = True
        cmbStorageQty1.IntegralHeight = False
        cmbStorageQty1.ItemHeight = 38
        cmbStorageQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty1.Location = New Point(1141, 56)
        cmbStorageQty1.Margin = New Padding(2)
        cmbStorageQty1.MaxDropDownItems = 5
        cmbStorageQty1.Name = "cmbStorageQty1"
        cmbStorageQty1.Size = New Size(207, 46)
        cmbStorageQty1.TabIndex = 130
        ' 
        ' txtStorage3
        ' 
        txtStorage3.BackColor = SystemColors.AppWorkspace
        txtStorage3.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtStorage3.Location = New Point(209, 168)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(340, 46)
        txtStorage3.TabIndex = 128
        ' 
        ' Label23
        ' 
        Label23.BackColor = Color.Gold
        Label23.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(1059, 397)
        Label23.Margin = New Padding(2, 0, 2, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(78, 46)
        Label23.TabIndex = 125
        Label23.Text = "QTY"
        Label23.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label22
        ' 
        Label22.BackColor = Color.Gold
        Label22.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label22.ForeColor = Color.Black
        Label22.Location = New Point(1059, 341)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(78, 46)
        Label22.TabIndex = 124
        Label22.Text = "QTY"
        Label22.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtRAM3
        ' 
        txtRAM3.BackColor = SystemColors.AppWorkspace
        txtRAM3.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtRAM3.Location = New Point(209, 397)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(530, 46)
        txtRAM3.TabIndex = 108
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtRAM4.Location = New Point(209, 453)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(530, 46)
        txtRAM4.TabIndex = 109
        ' 
        ' cmbStorageQty4
        ' 
        cmbStorageQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty4.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty4.FormattingEnabled = True
        cmbStorageQty4.IntegralHeight = False
        cmbStorageQty4.ItemHeight = 38
        cmbStorageQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty4.Location = New Point(1141, 224)
        cmbStorageQty4.Margin = New Padding(2)
        cmbStorageQty4.MaxDropDownItems = 5
        cmbStorageQty4.Name = "cmbStorageQty4"
        cmbStorageQty4.Size = New Size(207, 46)
        cmbStorageQty4.TabIndex = 133
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtRAM2.Location = New Point(209, 341)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(530, 46)
        txtRAM2.TabIndex = 107
        ' 
        ' cmbStorageQty2
        ' 
        cmbStorageQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty2.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbStorageQty2.FormattingEnabled = True
        cmbStorageQty2.IntegralHeight = False
        cmbStorageQty2.ItemHeight = 38
        cmbStorageQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty2.Location = New Point(1141, 112)
        cmbStorageQty2.Margin = New Padding(2)
        cmbStorageQty2.MaxDropDownItems = 5
        cmbStorageQty2.Name = "cmbStorageQty2"
        cmbStorageQty2.Size = New Size(207, 46)
        cmbStorageQty2.TabIndex = 131
        ' 
        ' txtStorage1
        ' 
        txtStorage1.BackColor = SystemColors.AppWorkspace
        txtStorage1.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtStorage1.Location = New Point(209, 56)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(340, 46)
        txtStorage1.TabIndex = 126
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtStorage2.Location = New Point(209, 112)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(340, 46)
        txtStorage2.TabIndex = 127
        ' 
        ' txtRAM1
        ' 
        txtRAM1.BackColor = SystemColors.AppWorkspace
        txtRAM1.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtRAM1.Location = New Point(209, 285)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(530, 46)
        txtRAM1.TabIndex = 106
        ' 
        ' Label21
        ' 
        Label21.BackColor = Color.Gold
        Label21.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(1059, 285)
        Label21.Margin = New Padding(2, 0, 2, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(78, 46)
        Label21.TabIndex = 123
        Label21.Text = "QTY"
        Label21.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtStorage4.Location = New Point(209, 224)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(340, 46)
        txtStorage4.TabIndex = 129
        ' 
        ' Label20
        ' 
        Label20.BackColor = Color.Gold
        Label20.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label20.ForeColor = Color.Black
        Label20.Location = New Point(1059, 224)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(78, 46)
        Label20.TabIndex = 122
        Label20.Text = "QTY"
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Gold
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(1059, 168)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(78, 46)
        Label2.TabIndex = 121
        Label2.Text = "QTY"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.Gold
        Label18.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(1059, 112)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(78, 46)
        Label18.TabIndex = 120
        Label18.Text = "QTY"
        Label18.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageQty3
        ' 
        cmbStorageQty3.BackColor = SystemColors.AppWorkspace
        cmbStorageQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty3.Font = New Font("Segoe UI", 21F, FontStyle.Bold Or FontStyle.Italic)
        cmbStorageQty3.FormattingEnabled = True
        cmbStorageQty3.IntegralHeight = False
        cmbStorageQty3.ItemHeight = 38
        cmbStorageQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty3.Location = New Point(1141, 168)
        cmbStorageQty3.Margin = New Padding(2)
        cmbStorageQty3.MaxDropDownItems = 5
        cmbStorageQty3.Name = "cmbStorageQty3"
        cmbStorageQty3.Size = New Size(207, 46)
        cmbStorageQty3.TabIndex = 132
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.Gold
        Label9.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(1059, 56)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(78, 46)
        Label9.TabIndex = 82
        Label9.Text = "QTY"
        Label9.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.Gold
        Label13.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(34, 453)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(171, 46)
        Label13.TabIndex = 113
        Label13.Text = "RAM"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Gold
        Label14.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label14.ForeColor = Color.Black
        Label14.Location = New Point(34, 397)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(171, 46)
        Label14.TabIndex = 112
        Label14.Text = "RAM"
        Label14.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.Gold
        Label16.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label16.ForeColor = Color.Black
        Label16.Location = New Point(34, 341)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(171, 46)
        Label16.TabIndex = 111
        Label16.Text = "RAM"
        Label16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label25
        ' 
        Label25.BackColor = Color.Gold
        Label25.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label25.ForeColor = Color.Black
        Label25.Location = New Point(34, 224)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(171, 46)
        Label25.TabIndex = 105
        Label25.Text = "STORAGE"
        Label25.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label26
        ' 
        Label26.BackColor = Color.Gold
        Label26.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label26.ForeColor = Color.Black
        Label26.Location = New Point(34, 168)
        Label26.Margin = New Padding(2, 0, 2, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(171, 46)
        Label26.TabIndex = 104
        Label26.Text = "STORAGE"
        Label26.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label27
        ' 
        Label27.BackColor = Color.Gold
        Label27.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label27.ForeColor = Color.Black
        Label27.Location = New Point(34, 112)
        Label27.Margin = New Padding(2, 0, 2, 0)
        Label27.Name = "Label27"
        Label27.Size = New Size(171, 46)
        Label27.TabIndex = 103
        Label27.Text = "STORAGE"
        Label27.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label28
        ' 
        Label28.BackColor = Color.Gold
        Label28.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label28.ForeColor = Color.Black
        Label28.Location = New Point(34, 56)
        Label28.Margin = New Padding(2, 0, 2, 0)
        Label28.Name = "Label28"
        Label28.Size = New Size(171, 46)
        Label28.TabIndex = 81
        Label28.Text = "STORAGE"
        Label28.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label29
        ' 
        Label29.BackColor = Color.Gold
        Label29.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label29.ForeColor = Color.Black
        Label29.Location = New Point(34, 285)
        Label29.Margin = New Padding(2, 0, 2, 0)
        Label29.Name = "Label29"
        Label29.Size = New Size(171, 46)
        Label29.TabIndex = 110
        Label29.Text = "RAM"
        Label29.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(txtMouse)
        GroupBox3.Controls.Add(Label1)
        GroupBox3.Controls.Add(txtKeyboard)
        GroupBox3.Controls.Add(Label3)
        GroupBox3.Controls.Add(txtMonitor)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox3.ForeColor = Color.White
        GroupBox3.Location = New Point(125, 902)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(1368, 227)
        GroupBox3.TabIndex = 141
        GroupBox3.TabStop = False
        GroupBox3.Text = "PHERIPHERIALS"
        ' 
        ' txtMouse
        ' 
        txtMouse.BackColor = SystemColors.AppWorkspace
        txtMouse.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtMouse.Location = New Point(209, 162)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(1139, 46)
        txtMouse.TabIndex = 136
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Gold
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(34, 50)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(171, 46)
        Label1.TabIndex = 92
        Label1.Text = "MONITOR"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtKeyboard.Location = New Point(209, 106)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(1139, 46)
        txtKeyboard.TabIndex = 135
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Gold
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(34, 106)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(171, 46)
        Label3.TabIndex = 91
        Label3.Text = "KEYBOARD"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMonitor
        ' 
        txtMonitor.BackColor = SystemColors.AppWorkspace
        txtMonitor.Font = New Font("Segoe UI", 20F, FontStyle.Italic)
        txtMonitor.Location = New Point(209, 50)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(1139, 46)
        txtMonitor.TabIndex = 134
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.Gold
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(34, 162)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(171, 46)
        Label12.TabIndex = 94
        Label12.Text = "MOUSE"
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cblabnumber
        ' 
        cblabnumber.DropDownStyle = ComboBoxStyle.DropDownList
        cblabnumber.FlatStyle = FlatStyle.Popup
        cblabnumber.Font = New Font("Segoe UI", 25F, FontStyle.Bold Or FontStyle.Italic)
        cblabnumber.FormattingEnabled = True
        cblabnumber.IntegralHeight = False
        cblabnumber.ItemHeight = 45
        cblabnumber.Items.AddRange(New Object() {"1", "2", "3"})
        cblabnumber.Location = New Point(290, 1152)
        cblabnumber.Margin = New Padding(2)
        cblabnumber.MaxDropDownItems = 4
        cblabnumber.Name = "cblabnumber"
        cblabnumber.Size = New Size(188, 53)
        cblabnumber.TabIndex = 36
        ' 
        ' Btclear
        ' 
        Btclear.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Btclear.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btclear.Location = New Point(504, 1210)
        Btclear.Margin = New Padding(2)
        Btclear.Name = "Btclear"
        Btclear.Size = New Size(276, 52)
        Btclear.TabIndex = 142
        Btclear.Text = "CLEAR"
        Btclear.UseVisualStyleBackColor = False
        ' 
        ' MySqlCommand1
        ' 
        MySqlCommand1.CacheAge = 0
        MySqlCommand1.Connection = Nothing
        MySqlCommand1.EnableCaching = False
        MySqlCommand1.Transaction = Nothing
        ' 
        ' pnlMenu
        ' 
        pnlMenu.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        pnlMenu.Controls.Add(btnCreate)
        pnlMenu.Controls.Add(btnLogout)
        pnlMenu.Controls.Add(PictureBox1)
        pnlMenu.Controls.Add(btnInventory)
        pnlMenu.Controls.Add(btnDashboard)
        pnlMenu.Controls.Add(btnProfile)
        pnlMenu.Controls.Add(PictureBox2)
        pnlMenu.Controls.Add(btnUpdate)
        pnlMenu.Dock = DockStyle.Top
        pnlMenu.Location = New Point(0, 0)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(1633, 90)
        pnlMenu.TabIndex = 143
        ' 
        ' pnlDetails
        ' 
        pnlDetails.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        pnlDetails.Controls.Add(lblmessage)
        pnlDetails.Controls.Add(GroupBox3)
        pnlDetails.Controls.Add(GroupBox1)
        pnlDetails.Controls.Add(GroupBox4)
        pnlDetails.Controls.Add(lblpcnumber)
        pnlDetails.Controls.Add(Label6)
        pnlDetails.Controls.Add(Label7)
        pnlDetails.Controls.Add(Btclear)
        pnlDetails.Controls.Add(cblabnumber)
        pnlDetails.Controls.Add(Btnew)
        pnlDetails.Dock = DockStyle.Fill
        pnlDetails.Location = New Point(0, 90)
        pnlDetails.Name = "pnlDetails"
        pnlDetails.Size = New Size(1633, 971)
        pnlDetails.TabIndex = 144
        ' 
        ' lblmessage
        ' 
        lblmessage.BackColor = SystemColors.Window
        lblmessage.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblmessage.ForeColor = Color.Black
        lblmessage.Location = New Point(814, 1152)
        lblmessage.Margin = New Padding(2, 0, 2, 0)
        lblmessage.Name = "lblmessage"
        lblmessage.Size = New Size(756, 110)
        lblmessage.TabIndex = 143
        lblmessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblpcnumber
        ' 
        lblpcnumber.BackColor = SystemColors.Window
        lblpcnumber.Font = New Font("Segoe UI", 30F, FontStyle.Bold Or FontStyle.Italic)
        lblpcnumber.ForeColor = Color.Black
        lblpcnumber.Location = New Point(290, 1210)
        lblpcnumber.Margin = New Padding(2, 0, 2, 0)
        lblpcnumber.Name = "lblpcnumber"
        lblpcnumber.Size = New Size(188, 52)
        lblpcnumber.TabIndex = 73
        lblpcnumber.Text = "#"
        lblpcnumber.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Gold
        Label6.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(64, 1210)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(222, 52)
        Label6.TabIndex = 74
        Label6.Text = "PC NUMBER"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.Gold
        Label7.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(64, 1152)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(222, 52)
        Label7.TabIndex = 75
        Label7.Text = "LABORATORY"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageCapacityCaption1
        ' 
        lblStorageCapacityCaption1.BackColor = Color.Gold
        lblStorageCapacityCaption1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption1.ForeColor = Color.Black
        lblStorageCapacityCaption1.Location = New Point(770, 56)
        lblStorageCapacityCaption1.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption1.Name = "lblStorageCapacityCaption1"
        lblStorageCapacityCaption1.Size = New Size(120, 46)
        lblStorageCapacityCaption1.TabIndex = 200
        lblStorageCapacityCaption1.Text = "Capacity"
        lblStorageCapacityCaption1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity1
        ' 
        cmbStorageCapacity1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity1.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity1.Font = New Font("Segoe UI", 16F)
        cmbStorageCapacity1.FormattingEnabled = True
        cmbStorageCapacity1.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity1.Location = New Point(899, 56)
        cmbStorageCapacity1.Margin = New Padding(2)
        cmbStorageCapacity1.Name = "cmbStorageCapacity1"
        cmbStorageCapacity1.Size = New Size(150, 44)
        cmbStorageCapacity1.TabIndex = 201
        ' 
        ' lblStorageCapacityCaption2
        ' 
        lblStorageCapacityCaption2.BackColor = Color.Gold
        lblStorageCapacityCaption2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption2.ForeColor = Color.Black
        lblStorageCapacityCaption2.Location = New Point(770, 112)
        lblStorageCapacityCaption2.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption2.Name = "lblStorageCapacityCaption2"
        lblStorageCapacityCaption2.Size = New Size(120, 46)
        lblStorageCapacityCaption2.TabIndex = 202
        lblStorageCapacityCaption2.Text = "Capacity"
        lblStorageCapacityCaption2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity2
        ' 
        cmbStorageCapacity2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity2.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity2.Font = New Font("Segoe UI", 16F)
        cmbStorageCapacity2.FormattingEnabled = True
        cmbStorageCapacity2.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity2.Location = New Point(899, 112)
        cmbStorageCapacity2.Margin = New Padding(2)
        cmbStorageCapacity2.Name = "cmbStorageCapacity2"
        cmbStorageCapacity2.Size = New Size(150, 44)
        cmbStorageCapacity2.TabIndex = 203
        ' 
        ' lblStorageCapacityCaption3
        ' 
        lblStorageCapacityCaption3.BackColor = Color.Gold
        lblStorageCapacityCaption3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption3.ForeColor = Color.Black
        lblStorageCapacityCaption3.Location = New Point(770, 168)
        lblStorageCapacityCaption3.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption3.Name = "lblStorageCapacityCaption3"
        lblStorageCapacityCaption3.Size = New Size(120, 46)
        lblStorageCapacityCaption3.TabIndex = 204
        lblStorageCapacityCaption3.Text = "Capacity"
        lblStorageCapacityCaption3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity3
        ' 
        cmbStorageCapacity3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity3.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity3.Font = New Font("Segoe UI", 16F)
        cmbStorageCapacity3.FormattingEnabled = True
        cmbStorageCapacity3.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity3.Location = New Point(899, 168)
        cmbStorageCapacity3.Margin = New Padding(2)
        cmbStorageCapacity3.Name = "cmbStorageCapacity3"
        cmbStorageCapacity3.Size = New Size(150, 44)
        cmbStorageCapacity3.TabIndex = 205
        ' 
        ' lblStorageCapacityCaption4
        ' 
        lblStorageCapacityCaption4.BackColor = Color.Gold
        lblStorageCapacityCaption4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption4.ForeColor = Color.Black
        lblStorageCapacityCaption4.Location = New Point(770, 224)
        lblStorageCapacityCaption4.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption4.Name = "lblStorageCapacityCaption4"
        lblStorageCapacityCaption4.Size = New Size(120, 46)
        lblStorageCapacityCaption4.TabIndex = 206
        lblStorageCapacityCaption4.Text = "Capacity"
        lblStorageCapacityCaption4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity4
        ' 
        cmbStorageCapacity4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity4.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity4.Font = New Font("Segoe UI", 16F)
        cmbStorageCapacity4.FormattingEnabled = True
        cmbStorageCapacity4.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity4.Location = New Point(899, 224)
        cmbStorageCapacity4.Margin = New Padding(2)
        cmbStorageCapacity4.Name = "cmbStorageCapacity4"
        cmbStorageCapacity4.Size = New Size(150, 44)
        cmbStorageCapacity4.TabIndex = 207
        ' 
        ' lblRamCapacityCaption1
        ' 
        lblRamCapacityCaption1.BackColor = Color.Gold
        lblRamCapacityCaption1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption1.ForeColor = Color.Black
        lblRamCapacityCaption1.Location = New Point(754, 285)
        lblRamCapacityCaption1.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption1.Name = "lblRamCapacityCaption1"
        lblRamCapacityCaption1.Size = New Size(140, 46)
        lblRamCapacityCaption1.TabIndex = 208
        lblRamCapacityCaption1.Text = "Capacity"
        lblRamCapacityCaption1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity1
        ' 
        cmbRamCapacity1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity1.FlatStyle = FlatStyle.Popup
        cmbRamCapacity1.Font = New Font("Segoe UI", 16F)
        cmbRamCapacity1.FormattingEnabled = True
        cmbRamCapacity1.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity1.Location = New Point(899, 285)
        cmbRamCapacity1.Margin = New Padding(2)
        cmbRamCapacity1.Name = "cmbRamCapacity1"
        cmbRamCapacity1.Size = New Size(150, 44)
        cmbRamCapacity1.TabIndex = 209
        ' 
        ' lblRamCapacityCaption2
        ' 
        lblRamCapacityCaption2.BackColor = Color.Gold
        lblRamCapacityCaption2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption2.ForeColor = Color.Black
        lblRamCapacityCaption2.Location = New Point(754, 341)
        lblRamCapacityCaption2.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption2.Name = "lblRamCapacityCaption2"
        lblRamCapacityCaption2.Size = New Size(140, 46)
        lblRamCapacityCaption2.TabIndex = 210
        lblRamCapacityCaption2.Text = "Capacity"
        lblRamCapacityCaption2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity2
        ' 
        cmbRamCapacity2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity2.FlatStyle = FlatStyle.Popup
        cmbRamCapacity2.Font = New Font("Segoe UI", 16F)
        cmbRamCapacity2.FormattingEnabled = True
        cmbRamCapacity2.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity2.Location = New Point(899, 341)
        cmbRamCapacity2.Margin = New Padding(2)
        cmbRamCapacity2.Name = "cmbRamCapacity2"
        cmbRamCapacity2.Size = New Size(150, 44)
        cmbRamCapacity2.TabIndex = 211
        ' 
        ' lblRamCapacityCaption3
        ' 
        lblRamCapacityCaption3.BackColor = Color.Gold
        lblRamCapacityCaption3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption3.ForeColor = Color.Black
        lblRamCapacityCaption3.Location = New Point(754, 397)
        lblRamCapacityCaption3.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption3.Name = "lblRamCapacityCaption3"
        lblRamCapacityCaption3.Size = New Size(140, 46)
        lblRamCapacityCaption3.TabIndex = 212
        lblRamCapacityCaption3.Text = "Capacity"
        lblRamCapacityCaption3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity3
        ' 
        cmbRamCapacity3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity3.FlatStyle = FlatStyle.Popup
        cmbRamCapacity3.Font = New Font("Segoe UI", 16F)
        cmbRamCapacity3.FormattingEnabled = True
        cmbRamCapacity3.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity3.Location = New Point(899, 397)
        cmbRamCapacity3.Margin = New Padding(2)
        cmbRamCapacity3.Name = "cmbRamCapacity3"
        cmbRamCapacity3.Size = New Size(150, 44)
        cmbRamCapacity3.TabIndex = 213
        ' 
        ' lblRamCapacityCaption4
        ' 
        lblRamCapacityCaption4.BackColor = Color.Gold
        lblRamCapacityCaption4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption4.ForeColor = Color.Black
        lblRamCapacityCaption4.Location = New Point(754, 453)
        lblRamCapacityCaption4.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption4.Name = "lblRamCapacityCaption4"
        lblRamCapacityCaption4.Size = New Size(140, 46)
        lblRamCapacityCaption4.TabIndex = 214
        lblRamCapacityCaption4.Text = "Capacity"
        lblRamCapacityCaption4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity4
        ' 
        cmbRamCapacity4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity4.FlatStyle = FlatStyle.Popup
        cmbRamCapacity4.Font = New Font("Segoe UI", 16F)
        cmbRamCapacity4.FormattingEnabled = True
        cmbRamCapacity4.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity4.Location = New Point(899, 453)
        cmbRamCapacity4.Margin = New Padding(2)
        cmbRamCapacity4.Name = "cmbRamCapacity4"
        cmbRamCapacity4.Size = New Size(150, 44)
        cmbRamCapacity4.TabIndex = 215
        ' 
        ' lblStorageDriveTypeCaption1
        ' 
        lblStorageDriveTypeCaption1.BackColor = Color.Gold
        lblStorageDriveTypeCaption1.Font = New Font("Segoe UI", 12.5F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption1.ForeColor = Color.Black
        lblStorageDriveTypeCaption1.Location = New Point(558, 56)
        lblStorageDriveTypeCaption1.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption1.Name = "lblStorageDriveTypeCaption1"
        lblStorageDriveTypeCaption1.Size = New Size(100, 46)
        lblStorageDriveTypeCaption1.TabIndex = 216
        lblStorageDriveTypeCaption1.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType1
        ' 
        cmbStorageDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType1.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType1.Font = New Font("Segoe UI", 16F)
        cmbStorageDriveType1.FormattingEnabled = True
        cmbStorageDriveType1.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType1.Location = New Point(660, 56)
        cmbStorageDriveType1.Margin = New Padding(2)
        cmbStorageDriveType1.Name = "cmbStorageDriveType1"
        cmbStorageDriveType1.Size = New Size(100, 44)
        cmbStorageDriveType1.TabIndex = 217
        ' 
        ' lblStorageDriveTypeCaption2
        ' 
        lblStorageDriveTypeCaption2.BackColor = Color.Gold
        lblStorageDriveTypeCaption2.Font = New Font("Segoe UI", 12.5F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption2.ForeColor = Color.Black
        lblStorageDriveTypeCaption2.Location = New Point(558, 112)
        lblStorageDriveTypeCaption2.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption2.Name = "lblStorageDriveTypeCaption2"
        lblStorageDriveTypeCaption2.Size = New Size(100, 46)
        lblStorageDriveTypeCaption2.TabIndex = 218
        lblStorageDriveTypeCaption2.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType2
        ' 
        cmbStorageDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType2.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType2.Font = New Font("Segoe UI", 16F)
        cmbStorageDriveType2.FormattingEnabled = True
        cmbStorageDriveType2.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType2.Location = New Point(660, 112)
        cmbStorageDriveType2.Margin = New Padding(2)
        cmbStorageDriveType2.Name = "cmbStorageDriveType2"
        cmbStorageDriveType2.Size = New Size(100, 44)
        cmbStorageDriveType2.TabIndex = 219
        ' 
        ' lblStorageDriveTypeCaption3
        ' 
        lblStorageDriveTypeCaption3.BackColor = Color.Gold
        lblStorageDriveTypeCaption3.Font = New Font("Segoe UI", 12.5F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption3.ForeColor = Color.Black
        lblStorageDriveTypeCaption3.Location = New Point(558, 168)
        lblStorageDriveTypeCaption3.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption3.Name = "lblStorageDriveTypeCaption3"
        lblStorageDriveTypeCaption3.Size = New Size(100, 46)
        lblStorageDriveTypeCaption3.TabIndex = 220
        lblStorageDriveTypeCaption3.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType3
        ' 
        cmbStorageDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType3.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType3.Font = New Font("Segoe UI", 16F)
        cmbStorageDriveType3.FormattingEnabled = True
        cmbStorageDriveType3.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType3.Location = New Point(660, 168)
        cmbStorageDriveType3.Margin = New Padding(2)
        cmbStorageDriveType3.Name = "cmbStorageDriveType3"
        cmbStorageDriveType3.Size = New Size(100, 44)
        cmbStorageDriveType3.TabIndex = 221
        ' 
        ' lblStorageDriveTypeCaption4
        ' 
        lblStorageDriveTypeCaption4.BackColor = Color.Gold
        lblStorageDriveTypeCaption4.Font = New Font("Segoe UI", 12.5F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption4.ForeColor = Color.Black
        lblStorageDriveTypeCaption4.Location = New Point(558, 224)
        lblStorageDriveTypeCaption4.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption4.Name = "lblStorageDriveTypeCaption4"
        lblStorageDriveTypeCaption4.Size = New Size(100, 46)
        lblStorageDriveTypeCaption4.TabIndex = 222
        lblStorageDriveTypeCaption4.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType4
        ' 
        cmbStorageDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType4.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType4.Font = New Font("Segoe UI", 16F)
        cmbStorageDriveType4.FormattingEnabled = True
        cmbStorageDriveType4.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType4.Location = New Point(660, 224)
        cmbStorageDriveType4.Margin = New Padding(2)
        cmbStorageDriveType4.Name = "cmbStorageDriveType4"
        cmbStorageDriveType4.Size = New Size(100, 44)
        cmbStorageDriveType4.TabIndex = 223
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 3000
        ' 
        ' Infocreate
        ' 
        AutoScaleMode = AutoScaleMode.None
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = SystemColors.ControlLight
        ClientSize = New Size(1633, 1061)
        Controls.Add(pnlDetails)
        Controls.Add(pnlMenu)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        MaximizeBox = False
        Name = "Infocreate"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Universal University Computers Management - ADDING PAGE"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        InitializeCapacityControlsForDesigner()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        pnlMenu.ResumeLayout(False)
        pnlDetails.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Btnew As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnUpdate As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnCreate As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnLogout As Button
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents lblStorageCapacityCaption1 As Label
    Friend WithEvents cmbStorageCapacity1 As ComboBox
    Friend WithEvents lblStorageCapacityCaption2 As Label
    Friend WithEvents cmbStorageCapacity2 As ComboBox
    Friend WithEvents lblStorageCapacityCaption3 As Label
    Friend WithEvents cmbStorageCapacity3 As ComboBox
    Friend WithEvents lblStorageCapacityCaption4 As Label
    Friend WithEvents cmbStorageCapacity4 As ComboBox
    Friend WithEvents lblRamCapacityCaption1 As Label
    Friend WithEvents cmbRamCapacity1 As ComboBox
    Friend WithEvents lblRamCapacityCaption2 As Label
    Friend WithEvents cmbRamCapacity2 As ComboBox
    Friend WithEvents lblRamCapacityCaption3 As Label
    Friend WithEvents cmbRamCapacity3 As ComboBox
    Friend WithEvents lblRamCapacityCaption4 As Label
    Friend WithEvents cmbRamCapacity4 As ComboBox
    Friend WithEvents lblStorageDriveTypeCaption1 As Label
    Friend WithEvents cmbStorageDriveType1 As ComboBox
    Friend WithEvents lblStorageDriveTypeCaption2 As Label
    Friend WithEvents cmbStorageDriveType2 As ComboBox
    Friend WithEvents lblStorageDriveTypeCaption3 As Label
    Friend WithEvents cmbStorageDriveType3 As ComboBox
    Friend WithEvents lblStorageDriveTypeCaption4 As Label
    Friend WithEvents cmbStorageDriveType4 As ComboBox
    Friend WithEvents cmbRamQty4 As ComboBox
    Friend WithEvents cmbRamQty2 As ComboBox
    Friend WithEvents cmbRamQty1 As ComboBox
    Friend WithEvents cmbRamQty3 As ComboBox
    Friend WithEvents Label24 As Label
    Friend WithEvents cmbStorageQty1 As ComboBox
    Friend WithEvents txtStorage3 As TextBox
    Friend WithEvents Label23 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents txtRAM3 As TextBox
    Friend WithEvents txtRAM4 As TextBox
    Friend WithEvents cmbStorageQty4 As ComboBox
    Friend WithEvents txtRAM2 As TextBox
    Friend WithEvents cmbStorageQty2 As ComboBox
    Friend WithEvents txtStorage1 As TextBox
    Friend WithEvents txtStorage2 As TextBox
    Friend WithEvents txtRAM1 As TextBox
    Friend WithEvents Label21 As Label
    Friend WithEvents txtStorage4 As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents cmbStorageQty3 As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents txtMouse As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents txtKeyboard As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtMonitor As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents cblabnumber As ComboBox
    Friend WithEvents Btclear As Button
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents pnlDetails As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents lblpcnumber As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lblmessage As Label
    Friend WithEvents Timer1 As Timer
End Class
