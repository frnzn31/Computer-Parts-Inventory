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
        Label37 = New Label()
        btnClear = New Button()
        tabMain = New TabControl()
        tabComputer = New TabPage()
        GroupBox1 = New GroupBox()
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
        GroupBox2 = New GroupBox()
        txtMonitor = New TextBox()
        Label7 = New Label()
        txtKeyboard = New TextBox()
        txtMouse = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        tabRamStorage = New TabPage()
        GroupBox3 = New GroupBox()
        Label6 = New Label()
        cbRamType1 = New ComboBox()
        cbRamType2 = New ComboBox()
        cbRamType3 = New ComboBox()
        cbRamType4 = New ComboBox()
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
        lblStorageDescriptionHeader = New Label()
        lblRamDescriptionHeader = New Label()
        lblRamTypeHeader = New Label()
        lblRamCapacityHeader = New Label()
        lblRamQuantityHeader = New Label()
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
        tabLifecycle = New TabPage()
        GroupBox4 = New GroupBox()
        Label21 = New Label()
        lblDateValidation = New Label()
        dtMaintenance = New DateTimePicker()
        lblChangeLaboratory = New Label()
        cbChangeLaboratory = New ComboBox()
        dtWarranty = New DateTimePicker()
        dtPurchase = New DateTimePicker()
        lblMaintenanceDateCaption = New Label()
        lblWarrantyDateCaption = New Label()
        lblPurchaseDateCaption = New Label()
        cbLifecycleStatus = New ComboBox()
        lblLifecycleStatus = New Label()
        tabReview = New TabPage()
        lblReviewIdentifier = New Label()
        gbReviewSystem = New GroupBox()
        txtReviewSystem = New TextBox()
        gbReviewPeripherals = New GroupBox()
        txtReviewPeripherals = New TextBox()
        gbReviewRamStorage = New GroupBox()
        txtReviewRamStorage = New TextBox()
        gbReviewLifecycle = New GroupBox()
        txtReviewLifecycle = New TextBox()
        btnCreate = New Button()
        btnPrevious = New Button()
        btnNext = New Button()
        Panel2.SuspendLayout()
        tabMain.SuspendLayout()
        tabComputer.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        tabRamStorage.SuspendLayout()
        GroupBox3.SuspendLayout()
        tabLifecycle.SuspendLayout()
        GroupBox4.SuspendLayout()
        tabReview.SuspendLayout()
        gbReviewSystem.SuspendLayout()
        gbReviewPeripherals.SuspendLayout()
        gbReviewRamStorage.SuspendLayout()
        gbReviewLifecycle.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(805, 724)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(174, 37)
        btnLogout.TabIndex = 2
        btnLogout.Text = "BACK"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel2.Controls.Add(Label37)
        Panel2.Controls.Add(btnClear)
        Panel2.Controls.Add(tabMain)
        Panel2.Controls.Add(btnCreate)
        Panel2.Controls.Add(btnLogout)
        Panel2.Controls.Add(btnPrevious)
        Panel2.Controls.Add(btnNext)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 0)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1513, 784)
        Panel2.TabIndex = 2
        ' 
        ' Label37
        ' 
        Label37.BackColor = Color.Transparent
        Label37.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        Label37.ForeColor = SystemColors.Window
        Label37.Location = New Point(21, 9)
        Label37.Margin = New Padding(2, 0, 2, 0)
        Label37.Name = "Label37"
        Label37.Size = New Size(209, 39)
        Label37.TabIndex = 17
        Label37.Text = "ADD COMPUTER"
        Label37.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnClear.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnClear.Location = New Point(991, 724)
        btnClear.Margin = New Padding(2)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(174, 37)
        btnClear.TabIndex = 44
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' tabMain
        ' 
        tabMain.Appearance = TabAppearance.Buttons
        tabMain.Controls.Add(tabComputer)
        tabMain.Controls.Add(tabRamStorage)
        tabMain.Controls.Add(tabLifecycle)
        tabMain.Controls.Add(tabReview)
        tabMain.DrawMode = TabDrawMode.OwnerDrawFixed
        tabMain.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
        tabMain.ItemSize = New Size(355, 40)
        tabMain.Location = New Point(35, 54)
        tabMain.Name = "tabMain"
        tabMain.SelectedIndex = 0
        tabMain.Size = New Size(1440, 650)
        tabMain.SizeMode = TabSizeMode.Fixed
        tabMain.TabIndex = 60
        ' 
        ' tabComputer
        ' 
        tabComputer.BackColor = Color.Silver
        tabComputer.Controls.Add(GroupBox1)
        tabComputer.Controls.Add(GroupBox2)
        tabComputer.Location = New Point(4, 44)
        tabComputer.Name = "tabComputer"
        tabComputer.Padding = New Padding(8)
        tabComputer.Size = New Size(1432, 602)
        tabComputer.TabIndex = 0
        tabComputer.Text = "1  Computer"
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Silver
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
        GroupBox1.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(20, 75)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(686, 390)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        GroupBox1.Text = "SYSTEM UNIT"
        ' 
        ' txtChassis
        ' 
        txtChassis.Font = New Font("Segoe UI", 15.75F)
        txtChassis.Location = New Point(221, 315)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(364, 33)
        txtChassis.TabIndex = 15
        ' 
        ' txtPSU
        ' 
        txtPSU.Font = New Font("Segoe UI", 15.75F)
        txtPSU.Location = New Point(221, 250)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(364, 33)
        txtPSU.TabIndex = 13
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.DodgerBlue
        Label5.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(27, 315)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(190, 32)
        Label5.TabIndex = 16
        Label5.Text = "CHASSIS"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.Font = New Font("Segoe UI", 15.75F)
        txtMotherboard.Location = New Point(221, 55)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(364, 33)
        txtMotherboard.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.DodgerBlue
        Label1.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(27, 55)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 32)
        Label1.TabIndex = 4
        Label1.Text = "MOTHER BOARD"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.DodgerBlue
        Label4.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(27, 250)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(190, 32)
        Label4.TabIndex = 14
        Label4.Text = "PSU"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCPU
        ' 
        txtCPU.Font = New Font("Segoe UI", 15.75F)
        txtCPU.Location = New Point(221, 120)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(364, 33)
        txtCPU.TabIndex = 8
        ' 
        ' txtGPU
        ' 
        txtGPU.Font = New Font("Segoe UI", 15.75F)
        txtGPU.Location = New Point(221, 185)
        txtGPU.Margin = New Padding(2)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(364, 33)
        txtGPU.TabIndex = 9
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.DodgerBlue
        Label3.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(27, 185)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(190, 32)
        Label3.TabIndex = 12
        Label3.Text = "GPU"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.DodgerBlue
        Label2.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(27, 120)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(190, 32)
        Label2.TabIndex = 11
        Label2.Text = "CPU"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Silver
        GroupBox2.Controls.Add(txtMonitor)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtKeyboard)
        GroupBox2.Controls.Add(txtMouse)
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label10)
        GroupBox2.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox2.Location = New Point(710, 75)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(662, 390)
        GroupBox2.TabIndex = 17
        GroupBox2.TabStop = False
        GroupBox2.Text = "PERIPHERALS"
        ' 
        ' txtMonitor
        ' 
        txtMonitor.Font = New Font("Segoe UI", 15.75F)
        txtMonitor.Location = New Point(241, 82)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(391, 42)
        txtMonitor.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.DodgerBlue
        Label7.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(30, 82)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(190, 41)
        Label7.TabIndex = 4
        Label7.Text = "MONITOR"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.Font = New Font("Segoe UI", 15.75F)
        txtKeyboard.Location = New Point(241, 182)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(391, 42)
        txtKeyboard.TabIndex = 8
        ' 
        ' txtMouse
        ' 
        txtMouse.Font = New Font("Segoe UI", 15.75F)
        txtMouse.Location = New Point(241, 282)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(391, 42)
        txtMouse.TabIndex = 9
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.DodgerBlue
        Label9.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label9.Location = New Point(30, 282)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(190, 41)
        Label9.TabIndex = 12
        Label9.Text = "MOUSE"
        Label9.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.DodgerBlue
        Label10.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label10.Location = New Point(30, 182)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(190, 41)
        Label10.TabIndex = 11
        Label10.Text = "KEYBOARD"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' tabRamStorage
        ' 
        tabRamStorage.BackColor = Color.Silver
        tabRamStorage.Controls.Add(GroupBox3)
        tabRamStorage.Location = New Point(4, 44)
        tabRamStorage.Name = "tabRamStorage"
        tabRamStorage.Padding = New Padding(8)
        tabRamStorage.Size = New Size(1432, 602)
        tabRamStorage.TabIndex = 1
        tabRamStorage.Text = "2  RAM & Storage"
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.Silver
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(cbRamType1)
        GroupBox3.Controls.Add(cbRamType2)
        GroupBox3.Controls.Add(cbRamType3)
        GroupBox3.Controls.Add(cbRamType4)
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
        GroupBox3.Controls.Add(lblStorageDescriptionHeader)
        GroupBox3.Controls.Add(lblRamDescriptionHeader)
        GroupBox3.Controls.Add(lblRamTypeHeader)
        GroupBox3.Controls.Add(lblRamCapacityHeader)
        GroupBox3.Controls.Add(lblRamQuantityHeader)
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
        GroupBox3.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox3.Location = New Point(25, 20)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(1397, 469)
        GroupBox3.TabIndex = 17
        GroupBox3.TabStop = False
        GroupBox3.Text = "STORAGE"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(19, 245)
        Label6.Name = "Label6"
        Label6.Size = New Size(67, 32)
        Label6.TabIndex = 59
        Label6.Text = "RAM"
        ' 
        ' cbRamType1
        ' 
        cbRamType1.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType1.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType1.FormattingEnabled = True
        cbRamType1.Items.AddRange(New Object() {"DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType1.Location = New Point(640, 298)
        cbRamType1.Margin = New Padding(2)
        cbRamType1.Name = "cbRamType1"
        cbRamType1.Size = New Size(190, 26)
        cbRamType1.TabIndex = 50
        ' 
        ' cbRamType2
        ' 
        cbRamType2.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType2.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType2.FormattingEnabled = True
        cbRamType2.Items.AddRange(New Object() {"DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType2.Location = New Point(640, 338)
        cbRamType2.Margin = New Padding(2)
        cbRamType2.Name = "cbRamType2"
        cbRamType2.Size = New Size(190, 26)
        cbRamType2.TabIndex = 51
        ' 
        ' cbRamType3
        ' 
        cbRamType3.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType3.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType3.FormattingEnabled = True
        cbRamType3.Items.AddRange(New Object() {"DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType3.Location = New Point(640, 378)
        cbRamType3.Margin = New Padding(2)
        cbRamType3.Name = "cbRamType3"
        cbRamType3.Size = New Size(190, 26)
        cbRamType3.TabIndex = 52
        ' 
        ' cbRamType4
        ' 
        cbRamType4.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType4.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType4.FormattingEnabled = True
        cbRamType4.Items.AddRange(New Object() {"DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType4.Location = New Point(640, 418)
        cbRamType4.Margin = New Padding(2)
        cbRamType4.Name = "cbRamType4"
        cbRamType4.Size = New Size(190, 26)
        cbRamType4.TabIndex = 53
        ' 
        ' txtRAM1
        ' 
        txtRAM1.Font = New Font("Segoe UI", 12F)
        txtRAM1.Location = New Point(200, 298)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(420, 36)
        txtRAM1.TabIndex = 7
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Segoe UI", 12F)
        txtRAM2.Location = New Point(200, 338)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(420, 36)
        txtRAM2.TabIndex = 8
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Segoe UI", 12F)
        txtRAM4.Location = New Point(200, 418)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(420, 36)
        txtRAM4.TabIndex = 13
        ' 
        ' txtRAM3
        ' 
        txtRAM3.Font = New Font("Segoe UI", 12F)
        txtRAM3.Location = New Point(200, 378)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(420, 36)
        txtRAM3.TabIndex = 9
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.DodgerBlue
        Label15.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label15.Location = New Point(61, 293)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(131, 36)
        Label15.TabIndex = 4
        Label15.Text = "RAM 1"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label19
        ' 
        Label19.BackColor = Color.DodgerBlue
        Label19.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label19.Location = New Point(61, 373)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(131, 37)
        Label19.TabIndex = 12
        Label19.Text = "RAM 3"
        Label19.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label20
        ' 
        Label20.BackColor = Color.DodgerBlue
        Label20.Font = New Font("Segoe UI", 12.75F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label20.Location = New Point(61, 333)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(131, 36)
        Label20.TabIndex = 11
        Label20.Text = "RAM 2"
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.Transparent
        Label17.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label17.Location = New Point(1060, 29)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(190, 24)
        Label17.TabIndex = 44
        Label17.Text = "QUANTITY"
        Label17.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label14.Location = New Point(850, 29)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(190, 24)
        Label14.TabIndex = 43
        Label14.Text = "CAPACITY"
        Label14.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox1.Location = New Point(1060, 418)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(190, 26)
        ComboBox1.TabIndex = 42
        ' 
        ' cbQuantityStorage4
        ' 
        cbQuantityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage4.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage4.FormattingEnabled = True
        cbQuantityStorage4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage4.Location = New Point(1060, 185)
        cbQuantityStorage4.Margin = New Padding(2)
        cbQuantityStorage4.Name = "cbQuantityStorage4"
        cbQuantityStorage4.Size = New Size(190, 26)
        cbQuantityStorage4.TabIndex = 42
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.DodgerBlue
        Label16.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label16.Location = New Point(61, 413)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(131, 36)
        Label16.TabIndex = 14
        Label16.Text = "RAM 4"
        Label16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.DodgerBlue
        Label8.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label8.Location = New Point(61, 47)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(131, 36)
        Label8.TabIndex = 4
        Label8.Text = "STORAGE 1"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cbCapacityStorage4
        ' 
        cbCapacityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage4.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage4.FormattingEnabled = True
        cbCapacityStorage4.Items.AddRange(New Object() {"128GB", "256GB", "512GB", "1TB", "2TB"})
        cbCapacityStorage4.Location = New Point(850, 185)
        cbCapacityStorage4.Margin = New Padding(2)
        cbCapacityStorage4.Name = "cbCapacityStorage4"
        cbCapacityStorage4.Size = New Size(190, 26)
        cbCapacityStorage4.TabIndex = 41
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.DodgerBlue
        Label11.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label11.Location = New Point(61, 181)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(131, 36)
        Label11.TabIndex = 14
        Label11.Text = "STORAGE 4"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ComboBox2
        ' 
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox2.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"4GB", "8GB", "12GB", "16GB"})
        ComboBox2.Location = New Point(850, 418)
        ComboBox2.Margin = New Padding(2)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(190, 26)
        ComboBox2.TabIndex = 41
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label18.Location = New Point(640, 29)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(190, 24)
        Label18.TabIndex = 22
        Label18.Text = "DRIVE TYPE"
        Label18.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox9
        ' 
        ComboBox9.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox9.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox9.FormattingEnabled = True
        ComboBox9.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox9.Location = New Point(1060, 298)
        ComboBox9.Margin = New Padding(2)
        ComboBox9.Name = "ComboBox9"
        ComboBox9.Size = New Size(190, 26)
        ComboBox9.TabIndex = 25
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 12F)
        txtStorage2.Location = New Point(200, 97)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(420, 36)
        txtStorage2.TabIndex = 8
        ' 
        ' ComboBox5
        ' 
        ComboBox5.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox5.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox5.FormattingEnabled = True
        ComboBox5.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox5.Location = New Point(1060, 338)
        ComboBox5.Margin = New Padding(2)
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(190, 26)
        ComboBox5.TabIndex = 36
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 12F)
        txtStorage4.Location = New Point(200, 185)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(420, 36)
        txtStorage4.TabIndex = 13
        ' 
        ' ComboBox3
        ' 
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox3.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox3.FormattingEnabled = True
        ComboBox3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox3.Location = New Point(1060, 378)
        ComboBox3.Margin = New Padding(2)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(190, 26)
        ComboBox3.TabIndex = 39
        ' 
        ' cbQuantityStorage3
        ' 
        cbQuantityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage3.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage3.FormattingEnabled = True
        cbQuantityStorage3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage3.Location = New Point(1060, 143)
        cbQuantityStorage3.Margin = New Padding(2)
        cbQuantityStorage3.Name = "cbQuantityStorage3"
        cbQuantityStorage3.Size = New Size(190, 26)
        cbQuantityStorage3.TabIndex = 39
        ' 
        ' cbDriveType4
        ' 
        cbDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType4.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType4.FormattingEnabled = True
        cbDriveType4.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType4.Location = New Point(640, 185)
        cbDriveType4.Margin = New Padding(2)
        cbDriveType4.Name = "cbDriveType4"
        cbDriveType4.Size = New Size(190, 26)
        cbDriveType4.TabIndex = 40
        ' 
        ' ComboBox10
        ' 
        ComboBox10.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox10.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox10.FormattingEnabled = True
        ComboBox10.Items.AddRange(New Object() {"4GB", "8GB", "12GB", "16GB"})
        ComboBox10.Location = New Point(850, 298)
        ComboBox10.Margin = New Padding(2)
        ComboBox10.Name = "ComboBox10"
        ComboBox10.Size = New Size(190, 26)
        ComboBox10.TabIndex = 23
        ' 
        ' txtStorage3
        ' 
        txtStorage3.Font = New Font("Segoe UI", 12F)
        txtStorage3.Location = New Point(200, 141)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(420, 36)
        txtStorage3.TabIndex = 9
        ' 
        ' ComboBox7
        ' 
        ComboBox7.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox7.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox7.FormattingEnabled = True
        ComboBox7.Items.AddRange(New Object() {"4GB", "8GB", "12GB", "16GB"})
        ComboBox7.Location = New Point(850, 338)
        ComboBox7.Margin = New Padding(2)
        ComboBox7.Name = "ComboBox7"
        ComboBox7.Size = New Size(190, 26)
        ComboBox7.TabIndex = 35
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.DodgerBlue
        Label12.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label12.Location = New Point(61, 137)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(131, 36)
        Label12.TabIndex = 12
        Label12.Text = "STORAGE 3"
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.DodgerBlue
        Label13.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label13.Location = New Point(61, 93)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(131, 36)
        Label13.TabIndex = 11
        Label13.Text = "STORAGE 2"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageDescriptionHeader
        ' 
        lblStorageDescriptionHeader.BackColor = Color.Transparent
        lblStorageDescriptionHeader.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageDescriptionHeader.Location = New Point(200, 29)
        lblStorageDescriptionHeader.Name = "lblStorageDescriptionHeader"
        lblStorageDescriptionHeader.Size = New Size(420, 24)
        lblStorageDescriptionHeader.TabIndex = 54
        lblStorageDescriptionHeader.Text = "BRAND NAME"
        lblStorageDescriptionHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRamDescriptionHeader
        ' 
        lblRamDescriptionHeader.BackColor = Color.Transparent
        lblRamDescriptionHeader.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblRamDescriptionHeader.Location = New Point(200, 269)
        lblRamDescriptionHeader.Name = "lblRamDescriptionHeader"
        lblRamDescriptionHeader.Size = New Size(420, 24)
        lblRamDescriptionHeader.TabIndex = 55
        lblRamDescriptionHeader.Text = "BRAND NAME"
        lblRamDescriptionHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRamTypeHeader
        ' 
        lblRamTypeHeader.BackColor = Color.Transparent
        lblRamTypeHeader.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblRamTypeHeader.Location = New Point(640, 269)
        lblRamTypeHeader.Name = "lblRamTypeHeader"
        lblRamTypeHeader.Size = New Size(190, 24)
        lblRamTypeHeader.TabIndex = 56
        lblRamTypeHeader.Text = "RAM TYPE"
        lblRamTypeHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRamCapacityHeader
        ' 
        lblRamCapacityHeader.BackColor = Color.Transparent
        lblRamCapacityHeader.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblRamCapacityHeader.Location = New Point(850, 269)
        lblRamCapacityHeader.Name = "lblRamCapacityHeader"
        lblRamCapacityHeader.Size = New Size(190, 24)
        lblRamCapacityHeader.TabIndex = 57
        lblRamCapacityHeader.Text = "CAPACITY"
        lblRamCapacityHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRamQuantityHeader
        ' 
        lblRamQuantityHeader.BackColor = Color.Transparent
        lblRamQuantityHeader.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQuantityHeader.Location = New Point(1060, 269)
        lblRamQuantityHeader.Name = "lblRamQuantityHeader"
        lblRamQuantityHeader.Size = New Size(190, 24)
        lblRamQuantityHeader.TabIndex = 58
        lblRamQuantityHeader.Text = "QUANTITY"
        lblRamQuantityHeader.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox6
        ' 
        ComboBox6.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox6.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox6.FormattingEnabled = True
        ComboBox6.Items.AddRange(New Object() {"4GB", "8GB", "12GB", "16GB"})
        ComboBox6.Location = New Point(850, 378)
        ComboBox6.Margin = New Padding(2)
        ComboBox6.Name = "ComboBox6"
        ComboBox6.Size = New Size(190, 26)
        ComboBox6.TabIndex = 38
        ' 
        ' cbCapacityStorage1
        ' 
        cbCapacityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage1.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage1.FormattingEnabled = True
        cbCapacityStorage1.Items.AddRange(New Object() {"128GB", "256GB", "512GB", "1TB", "2TB"})
        cbCapacityStorage1.Location = New Point(850, 59)
        cbCapacityStorage1.Margin = New Padding(2)
        cbCapacityStorage1.Name = "cbCapacityStorage1"
        cbCapacityStorage1.Size = New Size(190, 26)
        cbCapacityStorage1.TabIndex = 23
        ' 
        ' cbQuantityStorage2
        ' 
        cbQuantityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage2.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage2.FormattingEnabled = True
        cbQuantityStorage2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage2.Location = New Point(1060, 100)
        cbQuantityStorage2.Margin = New Padding(2)
        cbQuantityStorage2.Name = "cbQuantityStorage2"
        cbQuantityStorage2.Size = New Size(190, 26)
        cbQuantityStorage2.TabIndex = 36
        ' 
        ' cbCapacityStorage2
        ' 
        cbCapacityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage2.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage2.FormattingEnabled = True
        cbCapacityStorage2.Items.AddRange(New Object() {"128GB", "256GB", "512GB", "1TB", "2TB"})
        cbCapacityStorage2.Location = New Point(850, 100)
        cbCapacityStorage2.Margin = New Padding(2)
        cbCapacityStorage2.Name = "cbCapacityStorage2"
        cbCapacityStorage2.Size = New Size(190, 26)
        cbCapacityStorage2.TabIndex = 35
        ' 
        ' cbDriveType1
        ' 
        cbDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType1.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType1.FormattingEnabled = True
        cbDriveType1.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType1.Location = New Point(640, 59)
        cbDriveType1.Margin = New Padding(2)
        cbDriveType1.Name = "cbDriveType1"
        cbDriveType1.Size = New Size(190, 26)
        cbDriveType1.TabIndex = 21
        ' 
        ' cbDriveType3
        ' 
        cbDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType3.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType3.FormattingEnabled = True
        cbDriveType3.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType3.Location = New Point(640, 143)
        cbDriveType3.Margin = New Padding(2)
        cbDriveType3.Name = "cbDriveType3"
        cbDriveType3.Size = New Size(190, 26)
        cbDriveType3.TabIndex = 37
        ' 
        ' cbCapacityStorage3
        ' 
        cbCapacityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage3.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage3.FormattingEnabled = True
        cbCapacityStorage3.Items.AddRange(New Object() {"128GB", "256GB", "512GB", "1TB", "2TB"})
        cbCapacityStorage3.Location = New Point(850, 143)
        cbCapacityStorage3.Margin = New Padding(2)
        cbCapacityStorage3.Name = "cbCapacityStorage3"
        cbCapacityStorage3.Size = New Size(190, 26)
        cbCapacityStorage3.TabIndex = 38
        ' 
        ' cbDriveType2
        ' 
        cbDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType2.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType2.FormattingEnabled = True
        cbDriveType2.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType2.Location = New Point(640, 100)
        cbDriveType2.Margin = New Padding(2)
        cbDriveType2.Name = "cbDriveType2"
        cbDriveType2.Size = New Size(190, 26)
        cbDriveType2.TabIndex = 34
        ' 
        ' cbQuantityStorage1
        ' 
        cbQuantityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage1.Font = New Font("Verdana", 12F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage1.FormattingEnabled = True
        cbQuantityStorage1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage1.Location = New Point(1060, 59)
        cbQuantityStorage1.Margin = New Padding(2)
        cbQuantityStorage1.Name = "cbQuantityStorage1"
        cbQuantityStorage1.Size = New Size(190, 26)
        cbQuantityStorage1.TabIndex = 25
        ' 
        ' txtStorage1
        ' 
        txtStorage1.Font = New Font("Segoe UI", 12F)
        txtStorage1.Location = New Point(200, 53)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(420, 36)
        txtStorage1.TabIndex = 7
        ' 
        ' tabLifecycle
        ' 
        tabLifecycle.BackColor = Color.Silver
        tabLifecycle.Controls.Add(GroupBox4)
        tabLifecycle.Location = New Point(4, 44)
        tabLifecycle.Name = "tabLifecycle"
        tabLifecycle.Padding = New Padding(8)
        tabLifecycle.Size = New Size(1432, 602)
        tabLifecycle.TabIndex = 2
        tabLifecycle.Text = "3  Lifecycle"
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.Silver
        GroupBox4.Controls.Add(Label21)
        GroupBox4.Controls.Add(lblDateValidation)
        GroupBox4.Controls.Add(dtMaintenance)
        GroupBox4.Controls.Add(lblChangeLaboratory)
        GroupBox4.Controls.Add(cbChangeLaboratory)
        GroupBox4.Controls.Add(dtWarranty)
        GroupBox4.Controls.Add(dtPurchase)
        GroupBox4.Controls.Add(lblMaintenanceDateCaption)
        GroupBox4.Controls.Add(lblWarrantyDateCaption)
        GroupBox4.Controls.Add(lblPurchaseDateCaption)
        GroupBox4.Controls.Add(cbLifecycleStatus)
        GroupBox4.Controls.Add(lblLifecycleStatus)
        GroupBox4.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox4.ForeColor = Color.Black
        GroupBox4.Location = New Point(542, 74)
        GroupBox4.Margin = New Padding(2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(2)
        GroupBox4.Size = New Size(465, 474)
        GroupBox4.TabIndex = 55
        GroupBox4.TabStop = False
        GroupBox4.Text = "LIFECYCLE INFORMATION"
        ' 
        ' Label21
        ' 
        Label21.AutoSize = True
        Label21.Font = New Font("Segoe UI", 9.75F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label21.Location = New Point(78, 447)
        Label21.Name = "Label21"
        Label21.Size = New Size(321, 17)
        Label21.TabIndex = 65
        Label21.Text = "Click and Check the checkbox to apply the related dates!"
        ' 
        ' lblDateValidation
        ' 
        lblDateValidation.AutoSize = True
        lblDateValidation.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        lblDateValidation.ForeColor = Color.Firebrick
        lblDateValidation.Location = New Point(40, 373)
        lblDateValidation.Name = "lblDateValidation"
        lblDateValidation.Size = New Size(0, 15)
        lblDateValidation.TabIndex = 64
        ' 
        ' dtMaintenance
        ' 
        dtMaintenance.Checked = False
        dtMaintenance.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        dtMaintenance.Format = DateTimePickerFormat.Short
        dtMaintenance.Location = New Point(78, 340)
        dtMaintenance.Name = "dtMaintenance"
        dtMaintenance.ShowCheckBox = True
        dtMaintenance.Size = New Size(320, 25)
        dtMaintenance.TabIndex = 63
        ' 
        ' lblChangeLaboratory
        '
        lblChangeLaboratory.AutoSize = True
        lblChangeLaboratory.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblChangeLaboratory.Location = New Point(40, 378)
        lblChangeLaboratory.Name = "lblChangeLaboratory"
        lblChangeLaboratory.Size = New Size(177, 21)
        lblChangeLaboratory.TabIndex = 66
        lblChangeLaboratory.Text = "CHANGE LABORATORIES"
        '
        ' cbChangeLaboratory
        '
        cbChangeLaboratory.DropDownStyle = ComboBoxStyle.DropDownList
        cbChangeLaboratory.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbChangeLaboratory.FormattingEnabled = True
        cbChangeLaboratory.Location = New Point(78, 407)
        cbChangeLaboratory.Name = "cbChangeLaboratory"
        cbChangeLaboratory.Size = New Size(320, 25)
        cbChangeLaboratory.TabIndex = 67
        '
        ' dtWarranty
        ' 
        dtWarranty.Checked = False
        dtWarranty.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        dtWarranty.Format = DateTimePickerFormat.Short
        dtWarranty.Location = New Point(78, 252)
        dtWarranty.Name = "dtWarranty"
        dtWarranty.ShowCheckBox = True
        dtWarranty.Size = New Size(320, 25)
        dtWarranty.TabIndex = 61
        ' 
        ' dtPurchase
        ' 
        dtPurchase.Checked = False
        dtPurchase.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        dtPurchase.Format = DateTimePickerFormat.Short
        dtPurchase.Location = New Point(78, 160)
        dtPurchase.Name = "dtPurchase"
        dtPurchase.ShowCheckBox = True
        dtPurchase.Size = New Size(320, 25)
        dtPurchase.TabIndex = 59
        ' 
        ' lblMaintenanceDateCaption
        ' 
        lblMaintenanceDateCaption.AutoSize = True
        lblMaintenanceDateCaption.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblMaintenanceDateCaption.Location = New Point(40, 306)
        lblMaintenanceDateCaption.Name = "lblMaintenanceDateCaption"
        lblMaintenanceDateCaption.Size = New Size(166, 21)
        lblMaintenanceDateCaption.TabIndex = 62
        lblMaintenanceDateCaption.Text = "LAST MAINTENANCE"
        ' 
        ' lblWarrantyDateCaption
        ' 
        lblWarrantyDateCaption.AutoSize = True
        lblWarrantyDateCaption.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblWarrantyDateCaption.Location = New Point(40, 217)
        lblWarrantyDateCaption.Name = "lblWarrantyDateCaption"
        lblWarrantyDateCaption.Size = New Size(181, 21)
        lblWarrantyDateCaption.TabIndex = 60
        lblWarrantyDateCaption.Text = "WARRANTY END DATE"
        ' 
        ' lblPurchaseDateCaption
        ' 
        lblPurchaseDateCaption.AutoSize = True
        lblPurchaseDateCaption.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblPurchaseDateCaption.Location = New Point(40, 128)
        lblPurchaseDateCaption.Name = "lblPurchaseDateCaption"
        lblPurchaseDateCaption.Size = New Size(136, 21)
        lblPurchaseDateCaption.TabIndex = 58
        lblPurchaseDateCaption.Text = "PURCHASE DATE"
        ' 
        ' cbLifecycleStatus
        ' 
        cbLifecycleStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbLifecycleStatus.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbLifecycleStatus.FormattingEnabled = True
        cbLifecycleStatus.Items.AddRange(New Object() {"In Use", "Spare", "Under Repair", "Retired"})
        cbLifecycleStatus.Location = New Point(78, 80)
        cbLifecycleStatus.Name = "cbLifecycleStatus"
        cbLifecycleStatus.Size = New Size(320, 25)
        cbLifecycleStatus.TabIndex = 57
        ' 
        ' lblLifecycleStatus
        ' 
        lblLifecycleStatus.AutoSize = True
        lblLifecycleStatus.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        lblLifecycleStatus.Location = New Point(40, 51)
        lblLifecycleStatus.Name = "lblLifecycleStatus"
        lblLifecycleStatus.Size = New Size(69, 21)
        lblLifecycleStatus.TabIndex = 56
        lblLifecycleStatus.Text = "STATUS"
        ' 
        ' tabReview
        ' 
        tabReview.BackColor = Color.Silver
        tabReview.Controls.Add(lblReviewIdentifier)
        tabReview.Controls.Add(gbReviewSystem)
        tabReview.Controls.Add(gbReviewPeripherals)
        tabReview.Controls.Add(gbReviewRamStorage)
        tabReview.Controls.Add(gbReviewLifecycle)
        tabReview.Location = New Point(4, 44)
        tabReview.Name = "tabReview"
        tabReview.Padding = New Padding(8)
        tabReview.Size = New Size(1432, 602)
        tabReview.TabIndex = 3
        tabReview.Text = "4  Review"
        ' 
        ' lblReviewIdentifier
        ' 
        lblReviewIdentifier.BackColor = Color.White
        lblReviewIdentifier.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblReviewIdentifier.Location = New Point(20, 12)
        lblReviewIdentifier.Name = "lblReviewIdentifier"
        lblReviewIdentifier.Size = New Size(1360, 34)
        lblReviewIdentifier.TabIndex = 0
        lblReviewIdentifier.Text = "Review the details before saving."
        lblReviewIdentifier.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' gbReviewSystem
        ' 
        gbReviewSystem.BackColor = Color.Silver
        gbReviewSystem.Controls.Add(txtReviewSystem)
        gbReviewSystem.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        gbReviewSystem.Location = New Point(20, 58)
        gbReviewSystem.Name = "gbReviewSystem"
        gbReviewSystem.Size = New Size(660, 170)
        gbReviewSystem.TabIndex = 1
        gbReviewSystem.TabStop = False
        gbReviewSystem.Text = "SYSTEM UNIT"
        ' 
        ' txtReviewSystem
        ' 
        txtReviewSystem.BackColor = Color.White
        txtReviewSystem.BorderStyle = BorderStyle.FixedSingle
        txtReviewSystem.Font = New Font("Segoe UI", 11F)
        txtReviewSystem.Location = New Point(16, 30)
        txtReviewSystem.Multiline = True
        txtReviewSystem.Name = "txtReviewSystem"
        txtReviewSystem.ReadOnly = True
        txtReviewSystem.ScrollBars = ScrollBars.Vertical
        txtReviewSystem.Size = New Size(626, 128)
        txtReviewSystem.TabIndex = 0
        txtReviewSystem.TabStop = False
        ' 
        ' gbReviewPeripherals
        ' 
        gbReviewPeripherals.BackColor = Color.Silver
        gbReviewPeripherals.Controls.Add(txtReviewPeripherals)
        gbReviewPeripherals.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        gbReviewPeripherals.Location = New Point(700, 58)
        gbReviewPeripherals.Name = "gbReviewPeripherals"
        gbReviewPeripherals.Size = New Size(700, 170)
        gbReviewPeripherals.TabIndex = 2
        gbReviewPeripherals.TabStop = False
        gbReviewPeripherals.Text = "PERIPHERALS"
        ' 
        ' txtReviewPeripherals
        ' 
        txtReviewPeripherals.BackColor = Color.White
        txtReviewPeripherals.BorderStyle = BorderStyle.FixedSingle
        txtReviewPeripherals.Font = New Font("Segoe UI", 11F)
        txtReviewPeripherals.Location = New Point(16, 30)
        txtReviewPeripherals.Multiline = True
        txtReviewPeripherals.Name = "txtReviewPeripherals"
        txtReviewPeripherals.ReadOnly = True
        txtReviewPeripherals.ScrollBars = ScrollBars.Vertical
        txtReviewPeripherals.Size = New Size(666, 128)
        txtReviewPeripherals.TabIndex = 0
        txtReviewPeripherals.TabStop = False
        ' 
        ' gbReviewRamStorage
        ' 
        gbReviewRamStorage.BackColor = Color.Silver
        gbReviewRamStorage.Controls.Add(txtReviewRamStorage)
        gbReviewRamStorage.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        gbReviewRamStorage.Location = New Point(20, 245)
        gbReviewRamStorage.Name = "gbReviewRamStorage"
        gbReviewRamStorage.Size = New Size(820, 280)
        gbReviewRamStorage.TabIndex = 3
        gbReviewRamStorage.TabStop = False
        gbReviewRamStorage.Text = "RAM & STORAGE"
        ' 
        ' txtReviewRamStorage
        ' 
        txtReviewRamStorage.BackColor = Color.White
        txtReviewRamStorage.BorderStyle = BorderStyle.FixedSingle
        txtReviewRamStorage.Font = New Font("Segoe UI", 11F)
        txtReviewRamStorage.Location = New Point(16, 30)
        txtReviewRamStorage.Multiline = True
        txtReviewRamStorage.Name = "txtReviewRamStorage"
        txtReviewRamStorage.ReadOnly = True
        txtReviewRamStorage.ScrollBars = ScrollBars.Vertical
        txtReviewRamStorage.Size = New Size(786, 238)
        txtReviewRamStorage.TabIndex = 0
        txtReviewRamStorage.TabStop = False
        ' 
        ' gbReviewLifecycle
        ' 
        gbReviewLifecycle.BackColor = Color.Silver
        gbReviewLifecycle.Controls.Add(txtReviewLifecycle)
        gbReviewLifecycle.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        gbReviewLifecycle.Location = New Point(860, 245)
        gbReviewLifecycle.Name = "gbReviewLifecycle"
        gbReviewLifecycle.Size = New Size(540, 280)
        gbReviewLifecycle.TabIndex = 4
        gbReviewLifecycle.TabStop = False
        gbReviewLifecycle.Text = "LIFECYCLE INFORMATION"
        ' 
        ' txtReviewLifecycle
        ' 
        txtReviewLifecycle.BackColor = Color.White
        txtReviewLifecycle.BorderStyle = BorderStyle.FixedSingle
        txtReviewLifecycle.Font = New Font("Segoe UI", 11F)
        txtReviewLifecycle.Location = New Point(16, 30)
        txtReviewLifecycle.Multiline = True
        txtReviewLifecycle.Name = "txtReviewLifecycle"
        txtReviewLifecycle.ReadOnly = True
        txtReviewLifecycle.ScrollBars = ScrollBars.Vertical
        txtReviewLifecycle.Size = New Size(506, 238)
        txtReviewLifecycle.TabIndex = 0
        txtReviewLifecycle.TabStop = False
        ' 
        ' btnCreate
        ' 
        btnCreate.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnCreate.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnCreate.Location = New Point(1309, 724)
        btnCreate.Margin = New Padding(2)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(174, 38)
        btnCreate.TabIndex = 3
        btnCreate.Text = "CREATE"
        btnCreate.UseVisualStyleBackColor = False
        btnCreate.Visible = False
        ' 
        ' btnPrevious
        ' 
        btnPrevious.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnPrevious.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        btnPrevious.Location = New Point(1177, 724)
        btnPrevious.Name = "btnPrevious"
        btnPrevious.Size = New Size(120, 38)
        btnPrevious.TabIndex = 61
        btnPrevious.Text = "PREVIOUS"
        btnPrevious.UseVisualStyleBackColor = False
        ' 
        ' btnNext
        ' 
        btnNext.BackColor = Color.DodgerBlue
        btnNext.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        btnNext.ForeColor = Color.White
        btnNext.Location = New Point(1309, 724)
        btnNext.Name = "btnNext"
        btnNext.Size = New Size(120, 38)
        btnNext.TabIndex = 62
        btnNext.Text = "NEXT"
        btnNext.UseVisualStyleBackColor = False
        ' 
        ' ZAdding
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1513, 784)
        MaximizeBox = False
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        Name = "ZAdding"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZAdding"
        Panel2.ResumeLayout(False)
        tabMain.ResumeLayout(False)
        tabComputer.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        tabRamStorage.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        tabLifecycle.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        tabReview.ResumeLayout(False)
        gbReviewSystem.ResumeLayout(False)
        gbReviewSystem.PerformLayout()
        gbReviewPeripherals.ResumeLayout(False)
        gbReviewPeripherals.PerformLayout()
        gbReviewRamStorage.ResumeLayout(False)
        gbReviewRamStorage.PerformLayout()
        gbReviewLifecycle.ResumeLayout(False)
        gbReviewLifecycle.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents tabMain As TabControl
    Friend WithEvents tabComputer As TabPage
    Friend WithEvents tabRamStorage As TabPage
    Friend WithEvents tabLifecycle As TabPage
    Friend WithEvents tabReview As TabPage
    Friend WithEvents lblReviewIdentifier As Label
    Friend WithEvents gbReviewSystem As GroupBox
    Friend WithEvents gbReviewPeripherals As GroupBox
    Friend WithEvents gbReviewRamStorage As GroupBox
    Friend WithEvents gbReviewLifecycle As GroupBox
    Friend WithEvents txtReviewSystem As TextBox
    Friend WithEvents txtReviewPeripherals As TextBox
    Friend WithEvents txtReviewRamStorage As TextBox
    Friend WithEvents txtReviewLifecycle As TextBox
    Friend WithEvents lblStorageDescriptionHeader As Label
    Friend WithEvents lblRamDescriptionHeader As Label
    Friend WithEvents lblRamTypeHeader As Label
    Friend WithEvents lblRamCapacityHeader As Label
    Friend WithEvents lblRamQuantityHeader As Label
    Friend WithEvents btnPrevious As Button
    Friend WithEvents btnNext As Button
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnCreate As Button
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtMonitor As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtKeyboard As TextBox
    Friend WithEvents txtMouse As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents cbLifecycleStatus As ComboBox
    Friend WithEvents dtPurchase As DateTimePicker
    Friend WithEvents dtWarranty As DateTimePicker
    Friend WithEvents dtMaintenance As DateTimePicker
    Friend WithEvents lblLifecycleStatus As Label
    Friend WithEvents lblPurchaseDateCaption As Label
    Friend WithEvents lblWarrantyDateCaption As Label
    Friend WithEvents lblMaintenanceDateCaption As Label
    Friend WithEvents lblDateValidation As Label
    Friend WithEvents lblChangeLaboratory As Label
    Friend WithEvents cbChangeLaboratory As ComboBox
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
    Friend WithEvents cbRamType1 As ComboBox
    Friend WithEvents cbRamType2 As ComboBox
    Friend WithEvents cbRamType3 As ComboBox
    Friend WithEvents cbRamType4 As ComboBox
    Friend WithEvents Label17 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents Label37 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label21 As Label
End Class
