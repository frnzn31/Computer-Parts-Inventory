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
        GroupBox4 = New GroupBox()
        Label4 = New Label()
        Label5 = New Label()
        Label8 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        txtMotherboard = New TextBox()
        txtCPU = New TextBox()
        txtChassis = New TextBox()
        txtPSU = New TextBox()
        txtGPU = New TextBox()
        GroupBox1 = New GroupBox()
        Label17 = New Label()
        Label15 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label16 = New Label()
        Label19 = New Label()
        Label25 = New Label()
        Label27 = New Label()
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
        GroupBox3 = New GroupBox()
        Label1 = New Label()
        Label3 = New Label()
        Label12 = New Label()
        txtMouse = New TextBox()
        txtKeyboard = New TextBox()
        txtMonitor = New TextBox()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        pnlMenu.SuspendLayout()
        pnlDetails.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox3.SuspendLayout()
        SuspendLayout()
        ' 
        ' Btnew
        ' 
        Btnew.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        Btnew.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btnew.Location = New Point(974, 515)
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
        btnInventory.Location = New Point(546, 17)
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
        btnUpdate.Location = New Point(708, 17)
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
        btnProfile.Location = New Point(1047, 17)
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
        btnDashboard.Location = New Point(384, 17)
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
        btnCreate.Location = New Point(870, 17)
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
        btnLogout.Location = New Point(1183, 17)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(141, 48)
        btnLogout.TabIndex = 116
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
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
        cblabnumber.Location = New Point(1183, 342)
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
        Btclear.Location = New Point(974, 573)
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
        pnlMenu.Size = New Size(1423, 90)
        pnlMenu.TabIndex = 143
        ' 
        ' pnlDetails
        ' 
        pnlDetails.BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        pnlDetails.Controls.Add(GroupBox3)
        pnlDetails.Controls.Add(GroupBox1)
        pnlDetails.Controls.Add(GroupBox4)
        pnlDetails.Controls.Add(lblmessage)
        pnlDetails.Controls.Add(lblpcnumber)
        pnlDetails.Controls.Add(Label6)
        pnlDetails.Controls.Add(Label7)
        pnlDetails.Controls.Add(Btclear)
        pnlDetails.Controls.Add(cblabnumber)
        pnlDetails.Controls.Add(Btnew)
        pnlDetails.Dock = DockStyle.Fill
        pnlDetails.Location = New Point(0, 90)
        pnlDetails.Name = "pnlDetails"
        pnlDetails.Size = New Size(1423, 857)
        pnlDetails.TabIndex = 144
        ' 
        ' lblmessage
        ' 
        lblmessage.BackColor = SystemColors.Window
        lblmessage.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblmessage.ForeColor = Color.Black
        lblmessage.Location = New Point(309, 741)
        lblmessage.Margin = New Padding(2, 0, 2, 0)
        lblmessage.Name = "lblmessage"
        lblmessage.Size = New Size(765, 66)
        lblmessage.TabIndex = 143
        lblmessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblpcnumber
        ' 
        lblpcnumber.BackColor = SystemColors.Window
        lblpcnumber.Font = New Font("Segoe UI", 30F, FontStyle.Bold Or FontStyle.Italic)
        lblpcnumber.ForeColor = Color.Black
        lblpcnumber.Location = New Point(1183, 400)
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
        Label6.Location = New Point(957, 400)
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
        Label7.Location = New Point(957, 342)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(222, 52)
        Label7.TabIndex = 75
        Label7.Text = "LABORATORY"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 3000
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.Transparent
        GroupBox4.Controls.Add(Label4)
        GroupBox4.Controls.Add(Label5)
        GroupBox4.Controls.Add(Label8)
        GroupBox4.Controls.Add(Label10)
        GroupBox4.Controls.Add(Label11)
        GroupBox4.Controls.Add(txtMotherboard)
        GroupBox4.Controls.Add(txtCPU)
        GroupBox4.Controls.Add(txtChassis)
        GroupBox4.Controls.Add(txtPSU)
        GroupBox4.Controls.Add(txtGPU)
        GroupBox4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox4.ForeColor = Color.White
        GroupBox4.Location = New Point(11, 28)
        GroupBox4.Margin = New Padding(2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(2)
        GroupBox4.Size = New Size(549, 265)
        GroupBox4.TabIndex = 144
        GroupBox4.TabStop = False
        GroupBox4.Text = "SYSTEM UNIT"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Gold
        Label4.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(4, 40)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(145, 33)
        Label4.TabIndex = 73
        Label4.Text = "MOTHER BOARD"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.Gold
        Label5.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(4, 82)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(145, 33)
        Label5.TabIndex = 74
        Label5.Text = "CPU"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.Gold
        Label8.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(4, 126)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(145, 33)
        Label8.TabIndex = 76
        Label8.Text = "GPU"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.Gold
        Label10.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(4, 172)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(145, 33)
        Label10.TabIndex = 75
        Label10.Text = "PSU"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.Gold
        Label11.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(4, 215)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(145, 33)
        Label11.TabIndex = 77
        Label11.Text = "CHASSIS"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.BackColor = SystemColors.AppWorkspace
        txtMotherboard.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtMotherboard.Location = New Point(154, 40)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(383, 33)
        txtMotherboard.TabIndex = 72
        ' 
        ' txtCPU
        ' 
        txtCPU.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtCPU.Location = New Point(154, 82)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(383, 33)
        txtCPU.TabIndex = 71
        ' 
        ' txtChassis
        ' 
        txtChassis.BackColor = SystemColors.AppWorkspace
        txtChassis.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtChassis.Location = New Point(153, 215)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(383, 33)
        txtChassis.TabIndex = 53
        ' 
        ' txtPSU
        ' 
        txtPSU.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtPSU.Location = New Point(153, 172)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(383, 33)
        txtPSU.TabIndex = 69
        ' 
        ' txtGPU
        ' 
        txtGPU.BackColor = SystemColors.AppWorkspace
        txtGPU.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtGPU.Location = New Point(154, 126)
        txtGPU.Margin = New Padding(2)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(383, 33)
        txtGPU.TabIndex = 70
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label17)
        GroupBox1.Controls.Add(Label15)
        GroupBox1.Controls.Add(Label13)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(Label16)
        GroupBox1.Controls.Add(Label19)
        GroupBox1.Controls.Add(Label25)
        GroupBox1.Controls.Add(Label27)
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
        GroupBox1.Location = New Point(12, 310)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(916, 405)
        GroupBox1.TabIndex = 145
        GroupBox1.TabStop = False
        GroupBox1.Text = "RAM AND STORAGE"
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.Gold
        Label17.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(5, 354)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(145, 33)
        Label17.TabIndex = 231
        Label17.Text = "RAM"
        Label17.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.Gold
        Label15.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(5, 312)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(145, 33)
        Label15.TabIndex = 230
        Label15.Text = "RAM"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.Gold
        Label13.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(5, 270)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(145, 33)
        Label13.TabIndex = 229
        Label13.Text = "RAM"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Gold
        Label14.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label14.ForeColor = Color.Black
        Label14.Location = New Point(5, 185)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(145, 33)
        Label14.TabIndex = 227
        Label14.Text = "STORAGE"
        Label14.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.Gold
        Label16.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label16.ForeColor = Color.Black
        Label16.Location = New Point(5, 142)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(145, 33)
        Label16.TabIndex = 226
        Label16.Text = "STORAGE"
        Label16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label19
        ' 
        Label19.BackColor = Color.Gold
        Label19.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.Black
        Label19.Location = New Point(5, 100)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(145, 33)
        Label19.TabIndex = 225
        Label19.Text = "STORAGE"
        Label19.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label25
        ' 
        Label25.BackColor = Color.Gold
        Label25.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label25.ForeColor = Color.Black
        Label25.Location = New Point(5, 56)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(145, 33)
        Label25.TabIndex = 224
        Label25.Text = "STORAGE"
        Label25.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label27
        ' 
        Label27.BackColor = Color.Gold
        Label27.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label27.ForeColor = Color.Black
        Label27.Location = New Point(5, 228)
        Label27.Margin = New Padding(2, 0, 2, 0)
        Label27.Name = "Label27"
        Label27.Size = New Size(145, 33)
        Label27.TabIndex = 228
        Label27.Text = "RAM"
        Label27.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamQty4
        ' 
        cmbRamQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty4.Font = New Font("Segoe UI", 12F)
        cmbRamQty4.FormattingEnabled = True
        cmbRamQty4.IntegralHeight = False
        cmbRamQty4.ItemHeight = 21
        cmbRamQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty4.Location = New Point(591, 354)
        cmbRamQty4.Margin = New Padding(2)
        cmbRamQty4.MaxDropDownItems = 5
        cmbRamQty4.Name = "cmbRamQty4"
        cmbRamQty4.Size = New Size(100, 29)
        cmbRamQty4.TabIndex = 113
        ' 
        ' cmbRamQty2
        ' 
        cmbRamQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty2.Font = New Font("Segoe UI", 12F)
        cmbRamQty2.FormattingEnabled = True
        cmbRamQty2.IntegralHeight = False
        cmbRamQty2.ItemHeight = 21
        cmbRamQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty2.Location = New Point(591, 270)
        cmbRamQty2.Margin = New Padding(2)
        cmbRamQty2.MaxDropDownItems = 5
        cmbRamQty2.Name = "cmbRamQty2"
        cmbRamQty2.Size = New Size(100, 29)
        cmbRamQty2.TabIndex = 111
        ' 
        ' cmbRamQty1
        ' 
        cmbRamQty1.BackColor = SystemColors.AppWorkspace
        cmbRamQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty1.Font = New Font("Segoe UI", 12F)
        cmbRamQty1.FormattingEnabled = True
        cmbRamQty1.IntegralHeight = False
        cmbRamQty1.ItemHeight = 21
        cmbRamQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty1.Location = New Point(591, 228)
        cmbRamQty1.Margin = New Padding(2)
        cmbRamQty1.MaxDropDownItems = 5
        cmbRamQty1.Name = "cmbRamQty1"
        cmbRamQty1.Size = New Size(100, 29)
        cmbRamQty1.TabIndex = 110
        ' 
        ' cmbRamQty3
        ' 
        cmbRamQty3.BackColor = SystemColors.AppWorkspace
        cmbRamQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty3.Font = New Font("Segoe UI", 12F)
        cmbRamQty3.FormattingEnabled = True
        cmbRamQty3.IntegralHeight = False
        cmbRamQty3.ItemHeight = 21
        cmbRamQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty3.Location = New Point(591, 312)
        cmbRamQty3.Margin = New Padding(2)
        cmbRamQty3.MaxDropDownItems = 5
        cmbRamQty3.Name = "cmbRamQty3"
        cmbRamQty3.Size = New Size(100, 29)
        cmbRamQty3.TabIndex = 112
        ' 
        ' Label24
        ' 
        Label24.BackColor = Color.Gold
        Label24.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label24.ForeColor = Color.Black
        Label24.Location = New Point(534, 354)
        Label24.Margin = New Padding(2, 0, 2, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(53, 33)
        Label24.TabIndex = 126
        Label24.Text = "QTY"
        Label24.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageQty1
        ' 
        cmbStorageQty1.BackColor = SystemColors.AppWorkspace
        cmbStorageQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty1.Font = New Font("Segoe UI", 12F)
        cmbStorageQty1.FormattingEnabled = True
        cmbStorageQty1.IntegralHeight = False
        cmbStorageQty1.ItemHeight = 21
        cmbStorageQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty1.Location = New Point(800, 56)
        cmbStorageQty1.Margin = New Padding(2)
        cmbStorageQty1.MaxDropDownItems = 5
        cmbStorageQty1.Name = "cmbStorageQty1"
        cmbStorageQty1.Size = New Size(100, 29)
        cmbStorageQty1.TabIndex = 130
        ' 
        ' txtStorage3
        ' 
        txtStorage3.BackColor = SystemColors.AppWorkspace
        txtStorage3.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtStorage3.Location = New Point(154, 142)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(188, 33)
        txtStorage3.TabIndex = 128
        ' 
        ' Label23
        ' 
        Label23.BackColor = Color.Gold
        Label23.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(534, 312)
        Label23.Margin = New Padding(2, 0, 2, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(53, 33)
        Label23.TabIndex = 125
        Label23.Text = "QTY"
        Label23.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label22
        ' 
        Label22.BackColor = Color.Gold
        Label22.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label22.ForeColor = Color.Black
        Label22.Location = New Point(534, 270)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(53, 33)
        Label22.TabIndex = 124
        Label22.Text = "QTY"
        Label22.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtRAM3
        ' 
        txtRAM3.BackColor = SystemColors.AppWorkspace
        txtRAM3.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtRAM3.Location = New Point(154, 312)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(188, 33)
        txtRAM3.TabIndex = 108
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtRAM4.Location = New Point(154, 354)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(188, 33)
        txtRAM4.TabIndex = 109
        ' 
        ' cmbStorageQty4
        ' 
        cmbStorageQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty4.Font = New Font("Segoe UI", 12F)
        cmbStorageQty4.FormattingEnabled = True
        cmbStorageQty4.IntegralHeight = False
        cmbStorageQty4.ItemHeight = 21
        cmbStorageQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty4.Location = New Point(800, 185)
        cmbStorageQty4.Margin = New Padding(2)
        cmbStorageQty4.MaxDropDownItems = 5
        cmbStorageQty4.Name = "cmbStorageQty4"
        cmbStorageQty4.Size = New Size(100, 29)
        cmbStorageQty4.TabIndex = 133
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtRAM2.Location = New Point(154, 270)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(188, 33)
        txtRAM2.TabIndex = 107
        ' 
        ' cmbStorageQty2
        ' 
        cmbStorageQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty2.Font = New Font("Segoe UI", 12F)
        cmbStorageQty2.FormattingEnabled = True
        cmbStorageQty2.IntegralHeight = False
        cmbStorageQty2.ItemHeight = 21
        cmbStorageQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty2.Location = New Point(800, 98)
        cmbStorageQty2.Margin = New Padding(2)
        cmbStorageQty2.MaxDropDownItems = 5
        cmbStorageQty2.Name = "cmbStorageQty2"
        cmbStorageQty2.Size = New Size(100, 29)
        cmbStorageQty2.TabIndex = 131
        ' 
        ' txtStorage1
        ' 
        txtStorage1.BackColor = SystemColors.AppWorkspace
        txtStorage1.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtStorage1.Location = New Point(154, 56)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(188, 33)
        txtStorage1.TabIndex = 126
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtStorage2.Location = New Point(154, 100)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(188, 33)
        txtStorage2.TabIndex = 127
        ' 
        ' txtRAM1
        ' 
        txtRAM1.BackColor = SystemColors.AppWorkspace
        txtRAM1.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtRAM1.Location = New Point(154, 229)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(188, 33)
        txtRAM1.TabIndex = 106
        ' 
        ' Label21
        ' 
        Label21.BackColor = Color.Gold
        Label21.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(534, 228)
        Label21.Margin = New Padding(2, 0, 2, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(53, 33)
        Label21.TabIndex = 123
        Label21.Text = "QTY"
        Label21.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtStorage4.Location = New Point(154, 185)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(188, 33)
        txtStorage4.TabIndex = 129
        ' 
        ' Label20
        ' 
        Label20.BackColor = Color.Gold
        Label20.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label20.ForeColor = Color.Black
        Label20.Location = New Point(743, 185)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(53, 33)
        Label20.TabIndex = 122
        Label20.Text = "QTY"
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Gold
        Label2.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(743, 140)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(53, 33)
        Label2.TabIndex = 121
        Label2.Text = "QTY"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.Gold
        Label18.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(743, 98)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(53, 33)
        Label18.TabIndex = 120
        Label18.Text = "QTY"
        Label18.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageQty3
        ' 
        cmbStorageQty3.BackColor = SystemColors.AppWorkspace
        cmbStorageQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty3.Font = New Font("Segoe UI", 12F)
        cmbStorageQty3.FormattingEnabled = True
        cmbStorageQty3.IntegralHeight = False
        cmbStorageQty3.ItemHeight = 21
        cmbStorageQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty3.Location = New Point(800, 140)
        cmbStorageQty3.Margin = New Padding(2)
        cmbStorageQty3.MaxDropDownItems = 5
        cmbStorageQty3.Name = "cmbStorageQty3"
        cmbStorageQty3.Size = New Size(100, 29)
        cmbStorageQty3.TabIndex = 132
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.Gold
        Label9.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(743, 56)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(53, 33)
        Label9.TabIndex = 82
        Label9.Text = "QTY"
        Label9.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageCapacityCaption1
        ' 
        lblStorageCapacityCaption1.BackColor = Color.Gold
        lblStorageCapacityCaption1.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption1.ForeColor = Color.Black
        lblStorageCapacityCaption1.Location = New Point(559, 56)
        lblStorageCapacityCaption1.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption1.Name = "lblStorageCapacityCaption1"
        lblStorageCapacityCaption1.Size = New Size(76, 33)
        lblStorageCapacityCaption1.TabIndex = 200
        lblStorageCapacityCaption1.Text = "Capacity"
        lblStorageCapacityCaption1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity1
        ' 
        cmbStorageCapacity1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity1.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity1.Font = New Font("Segoe UI", 12F)
        cmbStorageCapacity1.FormattingEnabled = True
        cmbStorageCapacity1.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity1.Location = New Point(639, 56)
        cmbStorageCapacity1.Margin = New Padding(2)
        cmbStorageCapacity1.Name = "cmbStorageCapacity1"
        cmbStorageCapacity1.Size = New Size(100, 29)
        cmbStorageCapacity1.TabIndex = 201
        ' 
        ' lblStorageCapacityCaption2
        ' 
        lblStorageCapacityCaption2.BackColor = Color.Gold
        lblStorageCapacityCaption2.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption2.ForeColor = Color.Black
        lblStorageCapacityCaption2.Location = New Point(559, 100)
        lblStorageCapacityCaption2.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption2.Name = "lblStorageCapacityCaption2"
        lblStorageCapacityCaption2.Size = New Size(76, 33)
        lblStorageCapacityCaption2.TabIndex = 202
        lblStorageCapacityCaption2.Text = "Capacity"
        lblStorageCapacityCaption2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity2
        ' 
        cmbStorageCapacity2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity2.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity2.Font = New Font("Segoe UI", 12F)
        cmbStorageCapacity2.FormattingEnabled = True
        cmbStorageCapacity2.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity2.Location = New Point(639, 100)
        cmbStorageCapacity2.Margin = New Padding(2)
        cmbStorageCapacity2.Name = "cmbStorageCapacity2"
        cmbStorageCapacity2.Size = New Size(100, 29)
        cmbStorageCapacity2.TabIndex = 203
        ' 
        ' lblStorageCapacityCaption3
        ' 
        lblStorageCapacityCaption3.BackColor = Color.Gold
        lblStorageCapacityCaption3.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption3.ForeColor = Color.Black
        lblStorageCapacityCaption3.Location = New Point(559, 142)
        lblStorageCapacityCaption3.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption3.Name = "lblStorageCapacityCaption3"
        lblStorageCapacityCaption3.Size = New Size(76, 33)
        lblStorageCapacityCaption3.TabIndex = 204
        lblStorageCapacityCaption3.Text = "Capacity"
        lblStorageCapacityCaption3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity3
        ' 
        cmbStorageCapacity3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity3.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity3.Font = New Font("Segoe UI", 12F)
        cmbStorageCapacity3.FormattingEnabled = True
        cmbStorageCapacity3.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity3.Location = New Point(639, 142)
        cmbStorageCapacity3.Margin = New Padding(2)
        cmbStorageCapacity3.Name = "cmbStorageCapacity3"
        cmbStorageCapacity3.Size = New Size(100, 29)
        cmbStorageCapacity3.TabIndex = 205
        ' 
        ' lblStorageCapacityCaption4
        ' 
        lblStorageCapacityCaption4.BackColor = Color.Gold
        lblStorageCapacityCaption4.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageCapacityCaption4.ForeColor = Color.Black
        lblStorageCapacityCaption4.Location = New Point(559, 185)
        lblStorageCapacityCaption4.Margin = New Padding(2, 0, 2, 0)
        lblStorageCapacityCaption4.Name = "lblStorageCapacityCaption4"
        lblStorageCapacityCaption4.Size = New Size(76, 33)
        lblStorageCapacityCaption4.TabIndex = 206
        lblStorageCapacityCaption4.Text = "Capacity"
        lblStorageCapacityCaption4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageCapacity4
        ' 
        cmbStorageCapacity4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity4.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity4.Font = New Font("Segoe UI", 12F)
        cmbStorageCapacity4.FormattingEnabled = True
        cmbStorageCapacity4.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity4.Location = New Point(639, 185)
        cmbStorageCapacity4.Margin = New Padding(2)
        cmbStorageCapacity4.Name = "cmbStorageCapacity4"
        cmbStorageCapacity4.Size = New Size(100, 29)
        cmbStorageCapacity4.TabIndex = 207
        ' 
        ' lblRamCapacityCaption1
        ' 
        lblRamCapacityCaption1.BackColor = Color.Gold
        lblRamCapacityCaption1.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption1.ForeColor = Color.Black
        lblRamCapacityCaption1.Location = New Point(350, 229)
        lblRamCapacityCaption1.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption1.Name = "lblRamCapacityCaption1"
        lblRamCapacityCaption1.Size = New Size(76, 33)
        lblRamCapacityCaption1.TabIndex = 208
        lblRamCapacityCaption1.Text = "Capacity"
        lblRamCapacityCaption1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity1
        ' 
        cmbRamCapacity1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity1.FlatStyle = FlatStyle.Popup
        cmbRamCapacity1.Font = New Font("Segoe UI", 12F)
        cmbRamCapacity1.FormattingEnabled = True
        cmbRamCapacity1.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity1.Location = New Point(430, 228)
        cmbRamCapacity1.Margin = New Padding(2)
        cmbRamCapacity1.Name = "cmbRamCapacity1"
        cmbRamCapacity1.Size = New Size(100, 29)
        cmbRamCapacity1.TabIndex = 209
        ' 
        ' lblRamCapacityCaption2
        ' 
        lblRamCapacityCaption2.BackColor = Color.Gold
        lblRamCapacityCaption2.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption2.ForeColor = Color.Black
        lblRamCapacityCaption2.Location = New Point(350, 270)
        lblRamCapacityCaption2.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption2.Name = "lblRamCapacityCaption2"
        lblRamCapacityCaption2.Size = New Size(76, 33)
        lblRamCapacityCaption2.TabIndex = 210
        lblRamCapacityCaption2.Text = "Capacity"
        lblRamCapacityCaption2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity2
        ' 
        cmbRamCapacity2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity2.FlatStyle = FlatStyle.Popup
        cmbRamCapacity2.Font = New Font("Segoe UI", 12F)
        cmbRamCapacity2.FormattingEnabled = True
        cmbRamCapacity2.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity2.Location = New Point(430, 270)
        cmbRamCapacity2.Margin = New Padding(2)
        cmbRamCapacity2.Name = "cmbRamCapacity2"
        cmbRamCapacity2.Size = New Size(100, 29)
        cmbRamCapacity2.TabIndex = 211
        ' 
        ' lblRamCapacityCaption3
        ' 
        lblRamCapacityCaption3.BackColor = Color.Gold
        lblRamCapacityCaption3.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption3.ForeColor = Color.Black
        lblRamCapacityCaption3.Location = New Point(350, 312)
        lblRamCapacityCaption3.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption3.Name = "lblRamCapacityCaption3"
        lblRamCapacityCaption3.Size = New Size(76, 33)
        lblRamCapacityCaption3.TabIndex = 212
        lblRamCapacityCaption3.Text = "Capacity"
        lblRamCapacityCaption3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity3
        ' 
        cmbRamCapacity3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity3.FlatStyle = FlatStyle.Popup
        cmbRamCapacity3.Font = New Font("Segoe UI", 12F)
        cmbRamCapacity3.FormattingEnabled = True
        cmbRamCapacity3.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity3.Location = New Point(430, 312)
        cmbRamCapacity3.Margin = New Padding(2)
        cmbRamCapacity3.Name = "cmbRamCapacity3"
        cmbRamCapacity3.Size = New Size(100, 29)
        cmbRamCapacity3.TabIndex = 213
        ' 
        ' lblRamCapacityCaption4
        ' 
        lblRamCapacityCaption4.BackColor = Color.Gold
        lblRamCapacityCaption4.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityCaption4.ForeColor = Color.Black
        lblRamCapacityCaption4.Location = New Point(350, 354)
        lblRamCapacityCaption4.Margin = New Padding(2, 0, 2, 0)
        lblRamCapacityCaption4.Name = "lblRamCapacityCaption4"
        lblRamCapacityCaption4.Size = New Size(76, 33)
        lblRamCapacityCaption4.TabIndex = 214
        lblRamCapacityCaption4.Text = "Capacity"
        lblRamCapacityCaption4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity4
        ' 
        cmbRamCapacity4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity4.FlatStyle = FlatStyle.Popup
        cmbRamCapacity4.Font = New Font("Segoe UI", 12F)
        cmbRamCapacity4.FormattingEnabled = True
        cmbRamCapacity4.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity4.Location = New Point(430, 354)
        cmbRamCapacity4.Margin = New Padding(2)
        cmbRamCapacity4.Name = "cmbRamCapacity4"
        cmbRamCapacity4.Size = New Size(100, 29)
        cmbRamCapacity4.TabIndex = 215
        ' 
        ' lblStorageDriveTypeCaption1
        ' 
        lblStorageDriveTypeCaption1.BackColor = Color.Gold
        lblStorageDriveTypeCaption1.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption1.ForeColor = Color.Black
        lblStorageDriveTypeCaption1.Location = New Point(347, 56)
        lblStorageDriveTypeCaption1.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption1.Name = "lblStorageDriveTypeCaption1"
        lblStorageDriveTypeCaption1.Size = New Size(104, 33)
        lblStorageDriveTypeCaption1.TabIndex = 216
        lblStorageDriveTypeCaption1.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType1
        ' 
        cmbStorageDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType1.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType1.Font = New Font("Segoe UI", 12F)
        cmbStorageDriveType1.FormattingEnabled = True
        cmbStorageDriveType1.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType1.Location = New Point(455, 56)
        cmbStorageDriveType1.Margin = New Padding(2)
        cmbStorageDriveType1.Name = "cmbStorageDriveType1"
        cmbStorageDriveType1.Size = New Size(100, 29)
        cmbStorageDriveType1.TabIndex = 217
        ' 
        ' lblStorageDriveTypeCaption2
        ' 
        lblStorageDriveTypeCaption2.BackColor = Color.Gold
        lblStorageDriveTypeCaption2.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption2.ForeColor = Color.Black
        lblStorageDriveTypeCaption2.Location = New Point(346, 100)
        lblStorageDriveTypeCaption2.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption2.Name = "lblStorageDriveTypeCaption2"
        lblStorageDriveTypeCaption2.Size = New Size(104, 33)
        lblStorageDriveTypeCaption2.TabIndex = 218
        lblStorageDriveTypeCaption2.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType2
        ' 
        cmbStorageDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType2.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType2.Font = New Font("Segoe UI", 12F)
        cmbStorageDriveType2.FormattingEnabled = True
        cmbStorageDriveType2.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType2.Location = New Point(455, 100)
        cmbStorageDriveType2.Margin = New Padding(2)
        cmbStorageDriveType2.Name = "cmbStorageDriveType2"
        cmbStorageDriveType2.Size = New Size(100, 29)
        cmbStorageDriveType2.TabIndex = 219
        ' 
        ' lblStorageDriveTypeCaption3
        ' 
        lblStorageDriveTypeCaption3.BackColor = Color.Gold
        lblStorageDriveTypeCaption3.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption3.ForeColor = Color.Black
        lblStorageDriveTypeCaption3.Location = New Point(346, 142)
        lblStorageDriveTypeCaption3.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption3.Name = "lblStorageDriveTypeCaption3"
        lblStorageDriveTypeCaption3.Size = New Size(104, 33)
        lblStorageDriveTypeCaption3.TabIndex = 220
        lblStorageDriveTypeCaption3.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType3
        ' 
        cmbStorageDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType3.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType3.Font = New Font("Segoe UI", 12F)
        cmbStorageDriveType3.FormattingEnabled = True
        cmbStorageDriveType3.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType3.Location = New Point(455, 142)
        cmbStorageDriveType3.Margin = New Padding(2)
        cmbStorageDriveType3.Name = "cmbStorageDriveType3"
        cmbStorageDriveType3.Size = New Size(100, 29)
        cmbStorageDriveType3.TabIndex = 221
        ' 
        ' lblStorageDriveTypeCaption4
        ' 
        lblStorageDriveTypeCaption4.BackColor = Color.Gold
        lblStorageDriveTypeCaption4.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDriveTypeCaption4.ForeColor = Color.Black
        lblStorageDriveTypeCaption4.Location = New Point(347, 185)
        lblStorageDriveTypeCaption4.Margin = New Padding(2, 0, 2, 0)
        lblStorageDriveTypeCaption4.Name = "lblStorageDriveTypeCaption4"
        lblStorageDriveTypeCaption4.Size = New Size(104, 33)
        lblStorageDriveTypeCaption4.TabIndex = 222
        lblStorageDriveTypeCaption4.Text = "DRIVE TYPE"
        lblStorageDriveTypeCaption4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageDriveType4
        ' 
        cmbStorageDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType4.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType4.Font = New Font("Segoe UI", 12F)
        cmbStorageDriveType4.FormattingEnabled = True
        cmbStorageDriveType4.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType4.Location = New Point(455, 185)
        cmbStorageDriveType4.Margin = New Padding(2)
        cmbStorageDriveType4.Name = "cmbStorageDriveType4"
        cmbStorageDriveType4.Size = New Size(100, 29)
        cmbStorageDriveType4.TabIndex = 223
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label1)
        GroupBox3.Controls.Add(Label3)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(txtMouse)
        GroupBox3.Controls.Add(txtKeyboard)
        GroupBox3.Controls.Add(txtMonitor)
        GroupBox3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox3.ForeColor = Color.White
        GroupBox3.Location = New Point(624, 90)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(405, 174)
        GroupBox3.TabIndex = 146
        GroupBox3.TabStop = False
        GroupBox3.Text = "PHERIPHERIALS"
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Gold
        Label1.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(5, 40)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(145, 33)
        Label1.TabIndex = 138
        Label1.Text = "MONITOR"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Gold
        Label3.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(5, 84)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(145, 33)
        Label3.TabIndex = 137
        Label3.Text = "KEYBOARD"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.Gold
        Label12.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(5, 126)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(145, 33)
        Label12.TabIndex = 139
        Label12.Text = "MOUSE"
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMouse
        ' 
        txtMouse.BackColor = SystemColors.AppWorkspace
        txtMouse.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtMouse.Location = New Point(154, 126)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(238, 33)
        txtMouse.TabIndex = 136
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtKeyboard.Location = New Point(154, 84)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(238, 33)
        txtKeyboard.TabIndex = 135
        ' 
        ' txtMonitor
        ' 
        txtMonitor.BackColor = SystemColors.AppWorkspace
        txtMonitor.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtMonitor.Location = New Point(154, 40)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(238, 33)
        txtMonitor.TabIndex = 134
        ' 
        ' Infocreate
        ' 
        AutoScaleMode = AutoScaleMode.None
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = SystemColors.ControlLight
        ClientSize = New Size(1423, 947)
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
        pnlMenu.ResumeLayout(False)
        pnlDetails.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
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
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label27 As Label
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
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtMouse As TextBox
    Friend WithEvents txtKeyboard As TextBox
    Friend WithEvents txtMonitor As TextBox
End Class
