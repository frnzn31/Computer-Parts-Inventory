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
        GroupBox3 = New GroupBox()
        GroupBox4 = New GroupBox()
        cbLifecycleStatus = New ComboBox()
        dtPurchase = New DateTimePicker()
        dtWarranty = New DateTimePicker()
        dtMaintenance = New DateTimePicker()
        lblLifecycleStatus = New Label()
        lblPurchaseDateCaption = New Label()
        lblWarrantyDateCaption = New Label()
        lblMaintenanceDateCaption = New Label()
        lblDateValidation = New Label()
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
        GroupBox2 = New GroupBox()
        txtMonitor = New TextBox()
        Label7 = New Label()
        txtKeyboard = New TextBox()
        txtMouse = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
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
        Panel2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1231, 541)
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
        Panel2.Controls.Add(GroupBox3)
        Panel2.Controls.Add(GroupBox4)
        Panel2.Controls.Add(btnCreate)
        Panel2.Controls.Add(GroupBox2)
        Panel2.Controls.Add(btnLogout)
        Panel2.Controls.Add(GroupBox1)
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
        Label37.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold Or FontStyle.Italic)
        Label37.ForeColor = SystemColors.Window
        Label37.Location = New Point(21, 9)
        Label37.Margin = New Padding(2, 0, 2, 0)
        Label37.Name = "Label37"
        Label37.Size = New Size(209, 39)
        Label37.TabIndex = 17
        Label37.Text = "ADDING"
        Label37.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnClear.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold Or FontStyle.Italic)
        btnClear.Location = New Point(1231, 500)
        btnClear.Margin = New Padding(2)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(174, 37)
        btnClear.TabIndex = 44
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.Silver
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
        GroupBox3.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox3.Location = New Point(55, 337)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(750, 436)
        GroupBox3.TabIndex = 17
        GroupBox3.TabStop = False
        GroupBox3.Text = "STORAGE"
        ' 
        ' GroupBox4
        '
        GroupBox4.BackColor = Color.Silver
        GroupBox4.Controls.Add(lblDateValidation)
        GroupBox4.Controls.Add(dtMaintenance)
        GroupBox4.Controls.Add(dtWarranty)
        GroupBox4.Controls.Add(dtPurchase)
        GroupBox4.Controls.Add(lblMaintenanceDateCaption)
        GroupBox4.Controls.Add(lblWarrantyDateCaption)
        GroupBox4.Controls.Add(lblPurchaseDateCaption)
        GroupBox4.Controls.Add(cbLifecycleStatus)
        GroupBox4.Controls.Add(lblLifecycleStatus)
        GroupBox4.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox4.ForeColor = Color.Black
        GroupBox4.Location = New Point(820, 337)
        GroupBox4.Margin = New Padding(2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(2)
        GroupBox4.Size = New Size(380, 436)
        GroupBox4.TabIndex = 55
        GroupBox4.TabStop = False
        GroupBox4.Text = "LIFECYCLE INFORMATION"
        '
        ' lblLifecycleStatus
        '
        lblLifecycleStatus.AutoSize = True
        lblLifecycleStatus.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        lblLifecycleStatus.Location = New Point(24, 30)
        lblLifecycleStatus.Name = "lblLifecycleStatus"
        lblLifecycleStatus.Size = New Size(70, 21)
        lblLifecycleStatus.TabIndex = 56
        lblLifecycleStatus.Text = "STATUS"
        '
        ' cbLifecycleStatus
        '
        cbLifecycleStatus.DropDownStyle = ComboBoxStyle.DropDownList
        cbLifecycleStatus.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbLifecycleStatus.FormattingEnabled = True
        cbLifecycleStatus.Items.AddRange(New Object() {"In Use", "Spare", "Under Repair", "Retired"})
        cbLifecycleStatus.Location = New Point(24, 52)
        cbLifecycleStatus.Name = "cbLifecycleStatus"
        cbLifecycleStatus.Size = New Size(320, 25)
        cbLifecycleStatus.TabIndex = 57
        cbLifecycleStatus.SelectedItem = "In Use"
        '
        ' lblPurchaseDateCaption
        '
        lblPurchaseDateCaption.AutoSize = True
        lblPurchaseDateCaption.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        lblPurchaseDateCaption.Location = New Point(24, 107)
        lblPurchaseDateCaption.Name = "lblPurchaseDateCaption"
        lblPurchaseDateCaption.Size = New Size(148, 21)
        lblPurchaseDateCaption.TabIndex = 58
        lblPurchaseDateCaption.Text = "PURCHASE DATE"
        '
        ' dtPurchase
        '
        dtPurchase.Checked = False
        dtPurchase.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        dtPurchase.Format = DateTimePickerFormat.Short
        dtPurchase.Location = New Point(24, 129)
        dtPurchase.Name = "dtPurchase"
        dtPurchase.ShowCheckBox = True
        dtPurchase.Size = New Size(320, 25)
        dtPurchase.TabIndex = 59
        '
        ' lblWarrantyDateCaption
        '
        lblWarrantyDateCaption.AutoSize = True
        lblWarrantyDateCaption.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        lblWarrantyDateCaption.Location = New Point(24, 196)
        lblWarrantyDateCaption.Name = "lblWarrantyDateCaption"
        lblWarrantyDateCaption.Size = New Size(205, 21)
        lblWarrantyDateCaption.TabIndex = 60
        lblWarrantyDateCaption.Text = "WARRANTY END DATE"
        '
        ' dtWarranty
        '
        dtWarranty.Checked = False
        dtWarranty.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        dtWarranty.Format = DateTimePickerFormat.Short
        dtWarranty.Location = New Point(24, 218)
        dtWarranty.Name = "dtWarranty"
        dtWarranty.ShowCheckBox = True
        dtWarranty.Size = New Size(320, 25)
        dtWarranty.TabIndex = 61
        '
        ' lblMaintenanceDateCaption
        '
        lblMaintenanceDateCaption.AutoSize = True
        lblMaintenanceDateCaption.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        lblMaintenanceDateCaption.Location = New Point(24, 285)
        lblMaintenanceDateCaption.Name = "lblMaintenanceDateCaption"
        lblMaintenanceDateCaption.Size = New Size(200, 21)
        lblMaintenanceDateCaption.TabIndex = 62
        lblMaintenanceDateCaption.Text = "LAST MAINTENANCE"
        '
        ' dtMaintenance
        '
        dtMaintenance.Checked = False
        dtMaintenance.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        dtMaintenance.Format = DateTimePickerFormat.Short
        dtMaintenance.Location = New Point(24, 307)
        dtMaintenance.Name = "dtMaintenance"
        dtMaintenance.ShowCheckBox = True
        dtMaintenance.Size = New Size(320, 25)
        dtMaintenance.TabIndex = 63
        '
        ' lblDateValidation
        '
        lblDateValidation.AutoSize = True
        lblDateValidation.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        lblDateValidation.ForeColor = Color.Firebrick
        lblDateValidation.Location = New Point(24, 352)
        lblDateValidation.Name = "lblDateValidation"
        lblDateValidation.Size = New Size(0, 15)
        lblDateValidation.TabIndex = 64
        '
        ' cbRamType1
        '
        cbRamType1.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType1.Font = New Font("Verdana", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType1.FormattingEnabled = True
        cbRamType1.Items.AddRange(New Object() {"DDR", "DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType1.Location = New Point(360, 246)
        cbRamType1.Margin = New Padding(2)
        cbRamType1.Name = "cbRamType1"
        cbRamType1.Size = New Size(120, 26)
        cbRamType1.TabIndex = 50
        '
        ' cbRamType2
        '
        cbRamType2.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType2.Font = New Font("Verdana", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType2.FormattingEnabled = True
        cbRamType2.Items.AddRange(New Object() {"DDR", "DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType2.Location = New Point(360, 292)
        cbRamType2.Margin = New Padding(2)
        cbRamType2.Name = "cbRamType2"
        cbRamType2.Size = New Size(120, 26)
        cbRamType2.TabIndex = 51
        '
        ' cbRamType3
        '
        cbRamType3.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType3.Font = New Font("Verdana", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType3.FormattingEnabled = True
        cbRamType3.Items.AddRange(New Object() {"DDR", "DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType3.Location = New Point(360, 338)
        cbRamType3.Margin = New Padding(2)
        cbRamType3.Name = "cbRamType3"
        cbRamType3.Size = New Size(120, 26)
        cbRamType3.TabIndex = 52
        '
        ' cbRamType4
        '
        cbRamType4.DropDownStyle = ComboBoxStyle.DropDownList
        cbRamType4.Font = New Font("Verdana", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        cbRamType4.FormattingEnabled = True
        cbRamType4.Items.AddRange(New Object() {"DDR", "DDR2", "DDR3", "DDR4", "DDR5"})
        cbRamType4.Location = New Point(360, 384)
        cbRamType4.Margin = New Padding(2)
        cbRamType4.Name = "cbRamType4"
        cbRamType4.Size = New Size(120, 26)
        cbRamType4.TabIndex = 53
        '
        ' txtRAM1
        ' 
        txtRAM1.Font = New Font("Verdana", 8.25F)
        txtRAM1.Location = New Point(130, 246)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(220, 36)
        txtRAM1.TabIndex = 7
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Verdana", 8.25F)
        txtRAM2.Location = New Point(130, 292)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(220, 36)
        txtRAM2.TabIndex = 8
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Verdana", 8.25F)
        txtRAM4.Location = New Point(130, 385)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(220, 36)
        txtRAM4.TabIndex = 13
        ' 
        ' txtRAM3
        ' 
        txtRAM3.Font = New Font("Verdana", 8.25F)
        txtRAM3.Location = New Point(130, 339)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(220, 38)
        txtRAM3.TabIndex = 9
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.DodgerBlue
        Label15.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label15.Location = New Point(61, 241)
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
        Label19.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label19.Location = New Point(61, 334)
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
        Label20.Location = New Point(61, 287)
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
        Label17.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        Label17.Location = New Point(595, 29)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(100, 24)
        Label17.TabIndex = 44
        Label17.Text = "QUANTITY"
        Label17.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        Label14.Location = New Point(490, 29)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(95, 24)
        Label14.TabIndex = 43
        Label14.Text = "CAPACITY"
        Label14.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        ComboBox1.Location = New Point(595, 384)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(100, 26)
        ComboBox1.TabIndex = 42
        ' 
        ' cbQuantityStorage4
        ' 
        cbQuantityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage4.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage4.FormattingEnabled = True
        cbQuantityStorage4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        cbQuantityStorage4.Location = New Point(595, 185)
        cbQuantityStorage4.Margin = New Padding(2)
        cbQuantityStorage4.Name = "cbQuantityStorage4"
        cbQuantityStorage4.Size = New Size(100, 26)
        cbQuantityStorage4.TabIndex = 42
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.DodgerBlue
        Label16.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label16.Location = New Point(61, 380)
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
        Label8.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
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
        cbCapacityStorage4.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage4.FormattingEnabled = True
        cbCapacityStorage4.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB", "200 GB", "500 GB", "1 TB"})
        cbCapacityStorage4.Location = New Point(490, 185)
        cbCapacityStorage4.Margin = New Padding(2)
        cbCapacityStorage4.Name = "cbCapacityStorage4"
        cbCapacityStorage4.Size = New Size(95, 26)
        cbCapacityStorage4.TabIndex = 41
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.DodgerBlue
        Label11.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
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
        ComboBox2.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB", "250 GB", "500 GB", "1 TB"})
        ComboBox2.Location = New Point(490, 384)
        ComboBox2.Margin = New Padding(2)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(95, 26)
        ComboBox2.TabIndex = 41
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold Or FontStyle.Italic)
        Label18.Location = New Point(360, 29)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(120, 24)
        Label18.TabIndex = 22
        Label18.Text = "TYPE"
        Label18.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox9
        ' 
        ComboBox9.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox9.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox9.FormattingEnabled = True
        ComboBox9.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        ComboBox9.Location = New Point(595, 246)
        ComboBox9.Margin = New Padding(2)
        ComboBox9.Name = "ComboBox9"
        ComboBox9.Size = New Size(100, 26)
        ComboBox9.TabIndex = 25
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 18.0F)
        txtStorage2.Location = New Point(130, 97)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(220, 36)
        txtStorage2.TabIndex = 8
        ' 
        ' ComboBox5
        ' 
        ComboBox5.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox5.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox5.FormattingEnabled = True
        ComboBox5.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        ComboBox5.Location = New Point(595, 292)
        ComboBox5.Margin = New Padding(2)
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(100, 26)
        ComboBox5.TabIndex = 36
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 18.0F)
        txtStorage4.Location = New Point(130, 183)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(220, 35)
        txtStorage4.TabIndex = 13
        ' 
        ' ComboBox3
        ' 
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox3.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox3.FormattingEnabled = True
        ComboBox3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        ComboBox3.Location = New Point(595, 338)
        ComboBox3.Margin = New Padding(2)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(100, 26)
        ComboBox3.TabIndex = 39
        ' 
        ' cbQuantityStorage3
        ' 
        cbQuantityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage3.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage3.FormattingEnabled = True
        cbQuantityStorage3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        cbQuantityStorage3.Location = New Point(595, 143)
        cbQuantityStorage3.Margin = New Padding(2)
        cbQuantityStorage3.Name = "cbQuantityStorage3"
        cbQuantityStorage3.Size = New Size(100, 26)
        cbQuantityStorage3.TabIndex = 39
        ' 
        ' cbDriveType4
        ' 
        cbDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType4.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType4.FormattingEnabled = True
        cbDriveType4.Items.AddRange(New Object() {"SSD", "HDD", "SDD", "HDD", "SSD", "HDD"})
        cbDriveType4.Location = New Point(360, 185)
        cbDriveType4.Margin = New Padding(2)
        cbDriveType4.Name = "cbDriveType4"
        cbDriveType4.Size = New Size(120, 26)
        cbDriveType4.TabIndex = 40
        ' 
        ' ComboBox10
        ' 
        ComboBox10.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox10.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox10.FormattingEnabled = True
        ComboBox10.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB", "250 GB", "500 GB", "1 TB"})
        ComboBox10.Location = New Point(490, 246)
        ComboBox10.Margin = New Padding(2)
        ComboBox10.Name = "ComboBox10"
        ComboBox10.Size = New Size(95, 26)
        ComboBox10.TabIndex = 23
        ' 
        ' txtStorage3
        ' 
        txtStorage3.Font = New Font("Segoe UI", 18.0F)
        txtStorage3.Location = New Point(130, 141)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(220, 36)
        txtStorage3.TabIndex = 9
        ' 
        ' ComboBox7
        ' 
        ComboBox7.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox7.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox7.FormattingEnabled = True
        ComboBox7.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB", "250 GB", "500 GB", "1 TB"})
        ComboBox7.Location = New Point(490, 292)
        ComboBox7.Margin = New Padding(2)
        ComboBox7.Name = "ComboBox7"
        ComboBox7.Size = New Size(95, 26)
        ComboBox7.TabIndex = 35
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.DodgerBlue
        Label12.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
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
        Label13.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label13.Location = New Point(61, 93)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(131, 36)
        Label13.TabIndex = 11
        Label13.Text = "STORAGE 2"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ComboBox6
        ' 
        ComboBox6.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox6.Font = New Font("Verdana", 14.25F, FontStyle.Bold)
        ComboBox6.FormattingEnabled = True
        ComboBox6.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB", "250 GB", "500 GB", "1 TB"})
        ComboBox6.Location = New Point(490, 338)
        ComboBox6.Margin = New Padding(2)
        ComboBox6.Name = "ComboBox6"
        ComboBox6.Size = New Size(95, 26)
        ComboBox6.TabIndex = 38
        ' 
        ' cbCapacityStorage1
        ' 
        cbCapacityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage1.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage1.FormattingEnabled = True
        cbCapacityStorage1.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB", "200 GB", "500 GB", "1 TB"})
        cbCapacityStorage1.Location = New Point(490, 59)
        cbCapacityStorage1.Margin = New Padding(2)
        cbCapacityStorage1.Name = "cbCapacityStorage1"
        cbCapacityStorage1.Size = New Size(95, 26)
        cbCapacityStorage1.TabIndex = 23
        ' 
        ' cbQuantityStorage2
        ' 
        cbQuantityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage2.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage2.FormattingEnabled = True
        cbQuantityStorage2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        cbQuantityStorage2.Location = New Point(595, 100)
        cbQuantityStorage2.Margin = New Padding(2)
        cbQuantityStorage2.Name = "cbQuantityStorage2"
        cbQuantityStorage2.Size = New Size(100, 26)
        cbQuantityStorage2.TabIndex = 36
        ' 
        ' cbCapacityStorage2
        ' 
        cbCapacityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage2.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage2.FormattingEnabled = True
        cbCapacityStorage2.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB", "200 GB", "500 GB", "1 TB"})
        cbCapacityStorage2.Location = New Point(490, 100)
        cbCapacityStorage2.Margin = New Padding(2)
        cbCapacityStorage2.Name = "cbCapacityStorage2"
        cbCapacityStorage2.Size = New Size(95, 26)
        cbCapacityStorage2.TabIndex = 35
        ' 
        ' cbDriveType1
        ' 
        cbDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType1.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType1.FormattingEnabled = True
        cbDriveType1.Items.AddRange(New Object() {"SSD", "HDD", "SDD", "HDD", "SSD", "HDD"})
        cbDriveType1.Location = New Point(360, 59)
        cbDriveType1.Margin = New Padding(2)
        cbDriveType1.Name = "cbDriveType1"
        cbDriveType1.Size = New Size(120, 26)
        cbDriveType1.TabIndex = 21
        ' 
        ' cbDriveType3
        ' 
        cbDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType3.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType3.FormattingEnabled = True
        cbDriveType3.Items.AddRange(New Object() {"SSD", "HDD", "SDD", "HDD", "SSD", "HDD"})
        cbDriveType3.Location = New Point(360, 143)
        cbDriveType3.Margin = New Padding(2)
        cbDriveType3.Name = "cbDriveType3"
        cbDriveType3.Size = New Size(120, 26)
        cbDriveType3.TabIndex = 37
        ' 
        ' cbCapacityStorage3
        ' 
        cbCapacityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage3.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage3.FormattingEnabled = True
        cbCapacityStorage3.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB", "200 GB", "500 GB", "1 TB"})
        cbCapacityStorage3.Location = New Point(490, 143)
        cbCapacityStorage3.Margin = New Padding(2)
        cbCapacityStorage3.Name = "cbCapacityStorage3"
        cbCapacityStorage3.Size = New Size(95, 26)
        cbCapacityStorage3.TabIndex = 38
        ' 
        ' cbDriveType2
        ' 
        cbDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType2.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType2.FormattingEnabled = True
        cbDriveType2.Items.AddRange(New Object() {"SSD", "HDD", "SDD", "HDD", "SSD", "HDD"})
        cbDriveType2.Location = New Point(360, 100)
        cbDriveType2.Margin = New Padding(2)
        cbDriveType2.Name = "cbDriveType2"
        cbDriveType2.Size = New Size(120, 26)
        cbDriveType2.TabIndex = 34
        ' 
        ' cbQuantityStorage1
        ' 
        cbQuantityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage1.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage1.FormattingEnabled = True
        cbQuantityStorage1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x", "1x", "2x", "3x", "4x"})
        cbQuantityStorage1.Location = New Point(595, 59)
        cbQuantityStorage1.Margin = New Padding(2)
        cbQuantityStorage1.Name = "cbQuantityStorage1"
        cbQuantityStorage1.Size = New Size(100, 26)
        cbQuantityStorage1.TabIndex = 25
        ' 
        ' txtStorage1
        ' 
        txtStorage1.Font = New Font("Segoe UI", 18.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStorage1.Location = New Point(130, 53)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(220, 36)
        txtStorage1.TabIndex = 7
        ' 
        ' btnCreate
        ' 
        btnCreate.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnCreate.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold Or FontStyle.Italic)
        btnCreate.Location = New Point(1231, 459)
        btnCreate.Margin = New Padding(2)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(174, 37)
        btnCreate.TabIndex = 3
        btnCreate.Text = "CREATE"
        btnCreate.UseVisualStyleBackColor = False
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
        GroupBox2.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox2.Location = New Point(760, 50)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(662, 273)
        GroupBox2.TabIndex = 17
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' txtMonitor
        ' 
        txtMonitor.Font = New Font("Segoe UI", 18.0F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMonitor.Location = New Point(300, 76)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(268, 42)
        txtMonitor.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.DodgerBlue
        Label7.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(89, 76)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(190, 41)
        Label7.TabIndex = 4
        Label7.Text = "MONITOR"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.Font = New Font("Segoe UI", 18.0F)
        txtKeyboard.Location = New Point(300, 121)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(268, 42)
        txtKeyboard.TabIndex = 8
        ' 
        ' txtMouse
        ' 
        txtMouse.Font = New Font("Segoe UI", 18.0F)
        txtMouse.Location = New Point(300, 165)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(268, 42)
        txtMouse.TabIndex = 9
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.DodgerBlue
        Label9.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label9.Location = New Point(89, 165)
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
        Label10.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label10.Location = New Point(89, 121)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(190, 41)
        Label10.TabIndex = 11
        Label10.Text = "KEYBOARD"
        Label10.TextAlign = ContentAlignment.MiddleLeft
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
        GroupBox1.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(55, 50)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(686, 273)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        GroupBox1.Text = "SYSTEM UNIT"
        ' 
        ' txtChassis
        ' 
        txtChassis.Font = New Font("Segoe UI", 18.0F)
        txtChassis.Location = New Point(221, 214)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(364, 33)
        txtChassis.TabIndex = 15
        ' 
        ' txtPSU
        ' 
        txtPSU.Font = New Font("Segoe UI", 18.0F)
        txtPSU.Location = New Point(221, 168)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(364, 33)
        txtPSU.TabIndex = 13
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.DodgerBlue
        Label5.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(27, 215)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(190, 32)
        Label5.TabIndex = 16
        Label5.Text = "CHASSIS"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.Font = New Font("Segoe UI", 18.0F)
        txtMotherboard.Location = New Point(221, 36)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(364, 33)
        txtMotherboard.TabIndex = 7
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.DodgerBlue
        Label1.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(27, 36)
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
        Label4.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(27, 169)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(190, 32)
        Label4.TabIndex = 14
        Label4.Text = "PSU"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCPU
        ' 
        txtCPU.Font = New Font("Segoe UI", 18.0F)
        txtCPU.Location = New Point(221, 81)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(364, 33)
        txtCPU.TabIndex = 8
        ' 
        ' txtGPU
        ' 
        txtGPU.Font = New Font("Segoe UI", 18.0F)
        txtGPU.Location = New Point(221, 125)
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
        Label3.Location = New Point(27, 125)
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
        Label2.Location = New Point(27, 81)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(190, 32)
        Label2.TabIndex = 11
        Label2.Text = "CPU"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ZAdding
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1513, 784)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        Name = "ZAdding"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZAdding"
        Panel2.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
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
End Class
