<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InfoAdding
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
        Btclear = New Button()
        MySqlCommand1 = New MySql.Data.MySqlClient.MySqlCommand()
        pnlDetails = New Panel()
        cbcomputernumber = New ComboBox()
        Label7 = New Label()
        Label26 = New Label()
        cblabnumber = New ComboBox()
        GroupBox2 = New GroupBox()
        Label9 = New Label()
        Label2 = New Label()
        Label17 = New Label()
        txtRAM1 = New TextBox()
        Label15 = New Label()
        cmbRamCapacity4 = New ComboBox()
        Label13 = New Label()
        cmbRamCapacity3 = New ComboBox()
        cmbRamCapacity2 = New ComboBox()
        Label27 = New Label()
        cmbRamCapacity1 = New ComboBox()
        cmbRamQty4 = New ComboBox()
        cmbRamQty2 = New ComboBox()
        cmbRamQty1 = New ComboBox()
        txtRAM2 = New TextBox()
        cmbRamQty3 = New ComboBox()
        txtRAM4 = New TextBox()
        txtRAM3 = New TextBox()
        GroupBox3 = New GroupBox()
        Label3 = New Label()
        Label6 = New Label()
        Label12 = New Label()
        txtMouse = New TextBox()
        txtKeyboard = New TextBox()
        txtMonitor = New TextBox()
        GroupBox1 = New GroupBox()
        Label30 = New Label()
        Label29 = New Label()
        Label28 = New Label()
        Label14 = New Label()
        Label16 = New Label()
        Label19 = New Label()
        Label25 = New Label()
        cmbStorageQty1 = New ComboBox()
        txtStorage3 = New TextBox()
        cmbStorageQty4 = New ComboBox()
        cmbStorageQty2 = New ComboBox()
        txtStorage1 = New TextBox()
        txtStorage2 = New TextBox()
        txtStorage4 = New TextBox()
        cmbStorageQty3 = New ComboBox()
        cmbStorageCapacity1 = New ComboBox()
        cmbStorageCapacity2 = New ComboBox()
        cmbStorageCapacity3 = New ComboBox()
        cmbStorageCapacity4 = New ComboBox()
        cmbStorageDriveType1 = New ComboBox()
        cmbStorageDriveType2 = New ComboBox()
        cmbStorageDriveType3 = New ComboBox()
        cmbStorageDriveType4 = New ComboBox()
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
        Label1 = New Label()
        pnlMenu = New Panel()
        btnLogout = New Button()
        PictureBox1 = New PictureBox()
        btnInventory = New Button()
        btnDashboard = New Button()
        btnProfile = New Button()
        PictureBox2 = New PictureBox()
        lblmessage = New Label()
        Timer1 = New Timer(components)
        pnlDetails.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox4.SuspendLayout()
        pnlMenu.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Btnew
        ' 
        Btnew.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        Btnew.Font = New Font("Verdana", 12F)
        Btnew.Location = New Point(959, 191)
        Btnew.Margin = New Padding(2)
        Btnew.Name = "Btnew"
        Btnew.Size = New Size(136, 42)
        Btnew.TabIndex = 67
        Btnew.Text = "CREATE"
        Btnew.UseVisualStyleBackColor = False
        ' 
        ' Btclear
        ' 
        Btclear.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Btclear.Font = New Font("Verdana", 12F)
        Btclear.Location = New Point(1120, 191)
        Btclear.Margin = New Padding(2)
        Btclear.Name = "Btclear"
        Btclear.Size = New Size(149, 42)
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
        ' pnlDetails
        ' 
        pnlDetails.BackColor = Color.Gray
        pnlDetails.Controls.Add(btnLogout)
        pnlDetails.Controls.Add(cbcomputernumber)
        pnlDetails.Controls.Add(Label7)
        pnlDetails.Controls.Add(Label26)
        pnlDetails.Controls.Add(cblabnumber)
        pnlDetails.Controls.Add(GroupBox2)
        pnlDetails.Controls.Add(GroupBox3)
        pnlDetails.Controls.Add(GroupBox1)
        pnlDetails.Controls.Add(GroupBox4)
        pnlDetails.Controls.Add(Label1)
        pnlDetails.Controls.Add(pnlMenu)
        pnlDetails.Controls.Add(lblmessage)
        pnlDetails.Controls.Add(Btclear)
        pnlDetails.Controls.Add(Btnew)
        pnlDetails.Dock = DockStyle.Fill
        pnlDetails.Location = New Point(0, 0)
        pnlDetails.Name = "pnlDetails"
        pnlDetails.Size = New Size(1423, 1061)
        pnlDetails.TabIndex = 144
        ' 
        ' cbcomputernumber
        ' 
        cbcomputernumber.DropDownStyle = ComboBoxStyle.DropDownList
        cbcomputernumber.FlatStyle = FlatStyle.Popup
        cbcomputernumber.Font = New Font("Segoe UI", 25F, FontStyle.Bold Or FontStyle.Italic)
        cbcomputernumber.FormattingEnabled = True
        cbcomputernumber.IntegralHeight = False
        cbcomputernumber.ItemHeight = 45
        cbcomputernumber.Items.AddRange(New Object() {"1", "2", "3"})
        cbcomputernumber.Location = New Point(1131, 837)
        cbcomputernumber.Margin = New Padding(2)
        cbcomputernumber.MaxDropDownItems = 4
        cbcomputernumber.Name = "cbcomputernumber"
        cbcomputernumber.Size = New Size(138, 53)
        cbcomputernumber.TabIndex = 158
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.PowderBlue
        Label7.Font = New Font("Verdana", 12F, FontStyle.Bold)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(983, 838)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(144, 52)
        Label7.TabIndex = 156
        Label7.Text = "PC NUMBER"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label26
        ' 
        Label26.BackColor = Color.PowderBlue
        Label26.Font = New Font("Verdana", 12F, FontStyle.Bold)
        Label26.ForeColor = Color.Black
        Label26.Location = New Point(983, 751)
        Label26.Margin = New Padding(2, 0, 2, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(144, 53)
        Label26.TabIndex = 157
        Label26.Text = "LABORATORY"
        Label26.TextAlign = ContentAlignment.MiddleLeft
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
        cblabnumber.Location = New Point(1131, 751)
        cblabnumber.Margin = New Padding(2)
        cblabnumber.MaxDropDownItems = 4
        cblabnumber.Name = "cblabnumber"
        cblabnumber.Size = New Size(138, 53)
        cblabnumber.TabIndex = 155
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(Label9)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(Label17)
        GroupBox2.Controls.Add(txtRAM1)
        GroupBox2.Controls.Add(Label15)
        GroupBox2.Controls.Add(cmbRamCapacity4)
        GroupBox2.Controls.Add(Label13)
        GroupBox2.Controls.Add(cmbRamCapacity3)
        GroupBox2.Controls.Add(cmbRamCapacity2)
        GroupBox2.Controls.Add(Label27)
        GroupBox2.Controls.Add(cmbRamCapacity1)
        GroupBox2.Controls.Add(cmbRamQty4)
        GroupBox2.Controls.Add(cmbRamQty2)
        GroupBox2.Controls.Add(cmbRamQty1)
        GroupBox2.Controls.Add(txtRAM2)
        GroupBox2.Controls.Add(cmbRamQty3)
        GroupBox2.Controls.Add(txtRAM4)
        GroupBox2.Controls.Add(txtRAM3)
        GroupBox2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(307, 701)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(624, 237)
        GroupBox2.TabIndex = 154
        GroupBox2.TabStop = False
        GroupBox2.Text = "RAM"
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.WhiteSmoke
        Label9.Location = New Point(497, 37)
        Label9.Name = "Label9"
        Label9.Size = New Size(96, 18)
        Label9.TabIndex = 233
        Label9.Text = "QUANTITY"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(380, 38)
        Label2.Name = "Label2"
        Label2.Size = New Size(94, 18)
        Label2.TabIndex = 232
        Label2.Text = "CAPACITY"
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.PowderBlue
        Label17.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(23, 191)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(145, 33)
        Label17.TabIndex = 231
        Label17.Text = "RAM"
        Label17.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtRAM1
        ' 
        txtRAM1.BackColor = SystemColors.ControlLight
        txtRAM1.Font = New Font("Verdana", 9.75F)
        txtRAM1.Location = New Point(172, 66)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(188, 33)
        txtRAM1.TabIndex = 106
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.PowderBlue
        Label15.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(23, 149)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(145, 33)
        Label15.TabIndex = 230
        Label15.Text = "RAM"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity4
        ' 
        cmbRamCapacity4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity4.FlatStyle = FlatStyle.Popup
        cmbRamCapacity4.Font = New Font("Verdana", 12F)
        cmbRamCapacity4.FormattingEnabled = True
        cmbRamCapacity4.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity4.Location = New Point(380, 198)
        cmbRamCapacity4.Margin = New Padding(2)
        cmbRamCapacity4.Name = "cmbRamCapacity4"
        cmbRamCapacity4.Size = New Size(100, 26)
        cmbRamCapacity4.TabIndex = 215
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.PowderBlue
        Label13.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label13.ForeColor = Color.Black
        Label13.Location = New Point(23, 107)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(145, 33)
        Label13.TabIndex = 229
        Label13.Text = "RAM"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity3
        ' 
        cmbRamCapacity3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity3.FlatStyle = FlatStyle.Popup
        cmbRamCapacity3.Font = New Font("Verdana", 12F)
        cmbRamCapacity3.FormattingEnabled = True
        cmbRamCapacity3.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity3.Location = New Point(380, 156)
        cmbRamCapacity3.Margin = New Padding(2)
        cmbRamCapacity3.Name = "cmbRamCapacity3"
        cmbRamCapacity3.Size = New Size(100, 26)
        cmbRamCapacity3.TabIndex = 213
        ' 
        ' cmbRamCapacity2
        ' 
        cmbRamCapacity2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity2.FlatStyle = FlatStyle.Popup
        cmbRamCapacity2.Font = New Font("Verdana", 12F)
        cmbRamCapacity2.FormattingEnabled = True
        cmbRamCapacity2.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity2.Location = New Point(380, 114)
        cmbRamCapacity2.Margin = New Padding(2)
        cmbRamCapacity2.Name = "cmbRamCapacity2"
        cmbRamCapacity2.Size = New Size(100, 26)
        cmbRamCapacity2.TabIndex = 211
        ' 
        ' Label27
        ' 
        Label27.BackColor = Color.PowderBlue
        Label27.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label27.ForeColor = Color.Black
        Label27.Location = New Point(23, 65)
        Label27.Margin = New Padding(2, 0, 2, 0)
        Label27.Name = "Label27"
        Label27.Size = New Size(145, 33)
        Label27.TabIndex = 228
        Label27.Text = "RAM"
        Label27.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbRamCapacity1
        ' 
        cmbRamCapacity1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamCapacity1.FlatStyle = FlatStyle.Popup
        cmbRamCapacity1.Font = New Font("Verdana", 12F)
        cmbRamCapacity1.FormattingEnabled = True
        cmbRamCapacity1.Items.AddRange(New Object() {"2 GB", "4 GB", "8 GB", "16 GB", "32 GB", "64 GB", "128 GB"})
        cmbRamCapacity1.Location = New Point(380, 73)
        cmbRamCapacity1.Margin = New Padding(2)
        cmbRamCapacity1.Name = "cmbRamCapacity1"
        cmbRamCapacity1.Size = New Size(100, 26)
        cmbRamCapacity1.TabIndex = 209
        ' 
        ' cmbRamQty4
        ' 
        cmbRamQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty4.Font = New Font("Verdana", 12F)
        cmbRamQty4.FormattingEnabled = True
        cmbRamQty4.IntegralHeight = False
        cmbRamQty4.ItemHeight = 18
        cmbRamQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty4.Location = New Point(497, 198)
        cmbRamQty4.Margin = New Padding(2)
        cmbRamQty4.MaxDropDownItems = 5
        cmbRamQty4.Name = "cmbRamQty4"
        cmbRamQty4.Size = New Size(100, 26)
        cmbRamQty4.TabIndex = 113
        ' 
        ' cmbRamQty2
        ' 
        cmbRamQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty2.Font = New Font("Verdana", 12F)
        cmbRamQty2.FormattingEnabled = True
        cmbRamQty2.IntegralHeight = False
        cmbRamQty2.ItemHeight = 18
        cmbRamQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty2.Location = New Point(497, 114)
        cmbRamQty2.Margin = New Padding(2)
        cmbRamQty2.MaxDropDownItems = 5
        cmbRamQty2.Name = "cmbRamQty2"
        cmbRamQty2.Size = New Size(100, 26)
        cmbRamQty2.TabIndex = 111
        ' 
        ' cmbRamQty1
        ' 
        cmbRamQty1.BackColor = SystemColors.AppWorkspace
        cmbRamQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty1.Font = New Font("Verdana", 12F)
        cmbRamQty1.FormattingEnabled = True
        cmbRamQty1.IntegralHeight = False
        cmbRamQty1.ItemHeight = 18
        cmbRamQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty1.Location = New Point(497, 72)
        cmbRamQty1.Margin = New Padding(2)
        cmbRamQty1.MaxDropDownItems = 5
        cmbRamQty1.Name = "cmbRamQty1"
        cmbRamQty1.Size = New Size(100, 26)
        cmbRamQty1.TabIndex = 110
        ' 
        ' txtRAM2
        ' 
        txtRAM2.BackColor = SystemColors.ControlLight
        txtRAM2.Font = New Font("Verdana", 9.75F)
        txtRAM2.Location = New Point(172, 107)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(188, 33)
        txtRAM2.TabIndex = 107
        ' 
        ' cmbRamQty3
        ' 
        cmbRamQty3.BackColor = SystemColors.AppWorkspace
        cmbRamQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty3.Font = New Font("Verdana", 12F)
        cmbRamQty3.FormattingEnabled = True
        cmbRamQty3.IntegralHeight = False
        cmbRamQty3.ItemHeight = 18
        cmbRamQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty3.Location = New Point(497, 156)
        cmbRamQty3.Margin = New Padding(2)
        cmbRamQty3.MaxDropDownItems = 5
        cmbRamQty3.Name = "cmbRamQty3"
        cmbRamQty3.Size = New Size(100, 26)
        cmbRamQty3.TabIndex = 112
        ' 
        ' txtRAM4
        ' 
        txtRAM4.BackColor = SystemColors.ControlLight
        txtRAM4.Font = New Font("Verdana", 9.75F)
        txtRAM4.Location = New Point(172, 191)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(188, 33)
        txtRAM4.TabIndex = 109
        ' 
        ' txtRAM3
        ' 
        txtRAM3.BackColor = SystemColors.ControlLight
        txtRAM3.Font = New Font("Verdana", 9.75F)
        txtRAM3.Location = New Point(172, 149)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(188, 33)
        txtRAM3.TabIndex = 108
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label3)
        GroupBox3.Controls.Add(Label6)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(txtMouse)
        GroupBox3.Controls.Add(txtKeyboard)
        GroupBox3.Controls.Add(txtMonitor)
        GroupBox3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox3.ForeColor = Color.WhiteSmoke
        GroupBox3.Location = New Point(858, 273)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(423, 174)
        GroupBox3.TabIndex = 153
        GroupBox3.TabStop = False
        GroupBox3.Text = "PHERIPHERIALS"
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.PowderBlue
        Label3.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(18, 40)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(145, 33)
        Label3.TabIndex = 138
        Label3.Text = "MONITOR"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.PowderBlue
        Label6.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(18, 84)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(145, 33)
        Label6.TabIndex = 137
        Label6.Text = "KEYBOARD"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.PowderBlue
        Label12.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label12.ForeColor = Color.Black
        Label12.Location = New Point(18, 126)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(145, 33)
        Label12.TabIndex = 139
        Label12.Text = "MOUSE"
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMouse
        ' 
        txtMouse.BackColor = SystemColors.ControlLight
        txtMouse.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtMouse.Location = New Point(173, 126)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(238, 33)
        txtMouse.TabIndex = 136
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.BackColor = SystemColors.ControlLight
        txtKeyboard.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtKeyboard.Location = New Point(173, 84)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(238, 33)
        txtKeyboard.TabIndex = 135
        ' 
        ' txtMonitor
        ' 
        txtMonitor.BackColor = SystemColors.ControlLight
        txtMonitor.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtMonitor.Location = New Point(173, 40)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(238, 33)
        txtMonitor.TabIndex = 134
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(Label30)
        GroupBox1.Controls.Add(Label29)
        GroupBox1.Controls.Add(Label28)
        GroupBox1.Controls.Add(Label14)
        GroupBox1.Controls.Add(Label16)
        GroupBox1.Controls.Add(Label19)
        GroupBox1.Controls.Add(Label25)
        GroupBox1.Controls.Add(cmbStorageQty1)
        GroupBox1.Controls.Add(txtStorage3)
        GroupBox1.Controls.Add(cmbStorageQty4)
        GroupBox1.Controls.Add(cmbStorageQty2)
        GroupBox1.Controls.Add(txtStorage1)
        GroupBox1.Controls.Add(txtStorage2)
        GroupBox1.Controls.Add(txtStorage4)
        GroupBox1.Controls.Add(cmbStorageQty3)
        GroupBox1.Controls.Add(cmbStorageCapacity1)
        GroupBox1.Controls.Add(cmbStorageCapacity2)
        GroupBox1.Controls.Add(cmbStorageCapacity3)
        GroupBox1.Controls.Add(cmbStorageCapacity4)
        GroupBox1.Controls.Add(cmbStorageDriveType1)
        GroupBox1.Controls.Add(cmbStorageDriveType2)
        GroupBox1.Controls.Add(cmbStorageDriveType3)
        GroupBox1.Controls.Add(cmbStorageDriveType4)
        GroupBox1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox1.ForeColor = Color.WhiteSmoke
        GroupBox1.Location = New Point(307, 461)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(715, 235)
        GroupBox1.TabIndex = 152
        GroupBox1.TabStop = False
        GroupBox1.Text = "STORAGE"
        ' 
        ' Label30
        ' 
        Label30.AutoSize = True
        Label30.BackColor = Color.Transparent
        Label30.Font = New Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label30.ForeColor = Color.WhiteSmoke
        Label30.Location = New Point(591, 29)
        Label30.Name = "Label30"
        Label30.Size = New Size(96, 18)
        Label30.TabIndex = 229
        Label30.Text = "QUANTITY"
        ' 
        ' Label29
        ' 
        Label29.AutoSize = True
        Label29.BackColor = Color.Transparent
        Label29.Font = New Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label29.ForeColor = Color.WhiteSmoke
        Label29.Location = New Point(465, 29)
        Label29.Name = "Label29"
        Label29.Size = New Size(94, 18)
        Label29.TabIndex = 228
        Label29.Text = "CAPACITY"
        ' 
        ' Label28
        ' 
        Label28.AutoSize = True
        Label28.BackColor = Color.Transparent
        Label28.Font = New Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.WhiteSmoke
        Label28.Location = New Point(337, 29)
        Label28.Name = "Label28"
        Label28.Size = New Size(108, 18)
        Label28.TabIndex = 159
        Label28.Text = "DRIVE TYPE"
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.PowderBlue
        Label14.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label14.ForeColor = Color.Black
        Label14.Location = New Point(20, 186)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(108, 33)
        Label14.TabIndex = 227
        Label14.Text = "STORAGE"
        Label14.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.PowderBlue
        Label16.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label16.ForeColor = Color.Black
        Label16.Location = New Point(20, 143)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(108, 33)
        Label16.TabIndex = 226
        Label16.Text = "STORAGE"
        Label16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label19
        ' 
        Label19.BackColor = Color.PowderBlue
        Label19.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label19.ForeColor = Color.Black
        Label19.Location = New Point(20, 101)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(108, 33)
        Label19.TabIndex = 225
        Label19.Text = "STORAGE"
        Label19.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label25
        ' 
        Label25.BackColor = Color.PowderBlue
        Label25.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label25.ForeColor = Color.Black
        Label25.Location = New Point(20, 57)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(108, 33)
        Label25.TabIndex = 224
        Label25.Text = "STORAGE"
        Label25.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbStorageQty1
        ' 
        cmbStorageQty1.BackColor = SystemColors.AppWorkspace
        cmbStorageQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty1.Font = New Font("Verdana", 12F)
        cmbStorageQty1.FormattingEnabled = True
        cmbStorageQty1.IntegralHeight = False
        cmbStorageQty1.ItemHeight = 18
        cmbStorageQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty1.Location = New Point(591, 60)
        cmbStorageQty1.Margin = New Padding(2)
        cmbStorageQty1.MaxDropDownItems = 5
        cmbStorageQty1.Name = "cmbStorageQty1"
        cmbStorageQty1.Size = New Size(100, 26)
        cmbStorageQty1.TabIndex = 130
        ' 
        ' txtStorage3
        ' 
        txtStorage3.BackColor = SystemColors.ControlLight
        txtStorage3.Font = New Font("Verdana", 9.75F)
        txtStorage3.Location = New Point(132, 143)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(188, 33)
        txtStorage3.TabIndex = 128
        ' 
        ' cmbStorageQty4
        ' 
        cmbStorageQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty4.Font = New Font("Verdana", 12F)
        cmbStorageQty4.FormattingEnabled = True
        cmbStorageQty4.IntegralHeight = False
        cmbStorageQty4.ItemHeight = 18
        cmbStorageQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty4.Location = New Point(591, 187)
        cmbStorageQty4.Margin = New Padding(2)
        cmbStorageQty4.MaxDropDownItems = 5
        cmbStorageQty4.Name = "cmbStorageQty4"
        cmbStorageQty4.Size = New Size(100, 26)
        cmbStorageQty4.TabIndex = 133
        ' 
        ' cmbStorageQty2
        ' 
        cmbStorageQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty2.Font = New Font("Verdana", 12F)
        cmbStorageQty2.FormattingEnabled = True
        cmbStorageQty2.IntegralHeight = False
        cmbStorageQty2.ItemHeight = 18
        cmbStorageQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty2.Location = New Point(591, 102)
        cmbStorageQty2.Margin = New Padding(2)
        cmbStorageQty2.MaxDropDownItems = 5
        cmbStorageQty2.Name = "cmbStorageQty2"
        cmbStorageQty2.Size = New Size(100, 26)
        cmbStorageQty2.TabIndex = 131
        ' 
        ' txtStorage1
        ' 
        txtStorage1.BackColor = SystemColors.ControlLight
        txtStorage1.Font = New Font("Verdana", 9.75F)
        txtStorage1.Location = New Point(132, 57)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(188, 33)
        txtStorage1.TabIndex = 126
        ' 
        ' txtStorage2
        ' 
        txtStorage2.BackColor = SystemColors.ControlLight
        txtStorage2.Font = New Font("Verdana", 9.75F)
        txtStorage2.Location = New Point(132, 101)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(188, 33)
        txtStorage2.TabIndex = 127
        ' 
        ' txtStorage4
        ' 
        txtStorage4.BackColor = SystemColors.ControlLight
        txtStorage4.Font = New Font("Verdana", 9.75F)
        txtStorage4.Location = New Point(132, 186)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(188, 33)
        txtStorage4.TabIndex = 129
        ' 
        ' cmbStorageQty3
        ' 
        cmbStorageQty3.BackColor = SystemColors.AppWorkspace
        cmbStorageQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty3.Font = New Font("Verdana", 12F)
        cmbStorageQty3.FormattingEnabled = True
        cmbStorageQty3.IntegralHeight = False
        cmbStorageQty3.ItemHeight = 18
        cmbStorageQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty3.Location = New Point(591, 144)
        cmbStorageQty3.Margin = New Padding(2)
        cmbStorageQty3.MaxDropDownItems = 5
        cmbStorageQty3.Name = "cmbStorageQty3"
        cmbStorageQty3.Size = New Size(100, 26)
        cmbStorageQty3.TabIndex = 132
        ' 
        ' cmbStorageCapacity1
        ' 
        cmbStorageCapacity1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity1.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity1.Font = New Font("Verdana", 12F)
        cmbStorageCapacity1.FormattingEnabled = True
        cmbStorageCapacity1.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity1.Location = New Point(465, 60)
        cmbStorageCapacity1.Margin = New Padding(2)
        cmbStorageCapacity1.Name = "cmbStorageCapacity1"
        cmbStorageCapacity1.Size = New Size(108, 26)
        cmbStorageCapacity1.TabIndex = 201
        ' 
        ' cmbStorageCapacity2
        ' 
        cmbStorageCapacity2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity2.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity2.Font = New Font("Verdana", 12F)
        cmbStorageCapacity2.FormattingEnabled = True
        cmbStorageCapacity2.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity2.Location = New Point(465, 104)
        cmbStorageCapacity2.Margin = New Padding(2)
        cmbStorageCapacity2.Name = "cmbStorageCapacity2"
        cmbStorageCapacity2.Size = New Size(108, 26)
        cmbStorageCapacity2.TabIndex = 203
        ' 
        ' cmbStorageCapacity3
        ' 
        cmbStorageCapacity3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity3.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity3.Font = New Font("Verdana", 12F)
        cmbStorageCapacity3.FormattingEnabled = True
        cmbStorageCapacity3.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity3.Location = New Point(465, 146)
        cmbStorageCapacity3.Margin = New Padding(2)
        cmbStorageCapacity3.Name = "cmbStorageCapacity3"
        cmbStorageCapacity3.Size = New Size(108, 26)
        cmbStorageCapacity3.TabIndex = 205
        ' 
        ' cmbStorageCapacity4
        ' 
        cmbStorageCapacity4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageCapacity4.FlatStyle = FlatStyle.Popup
        cmbStorageCapacity4.Font = New Font("Verdana", 12F)
        cmbStorageCapacity4.FormattingEnabled = True
        cmbStorageCapacity4.Items.AddRange(New Object() {"128 GB", "256 GB", "512 GB", "1 TB", "2 TB", "4 TB", "8 TB"})
        cmbStorageCapacity4.Location = New Point(465, 189)
        cmbStorageCapacity4.Margin = New Padding(2)
        cmbStorageCapacity4.Name = "cmbStorageCapacity4"
        cmbStorageCapacity4.Size = New Size(108, 26)
        cmbStorageCapacity4.TabIndex = 207
        ' 
        ' cmbStorageDriveType1
        ' 
        cmbStorageDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType1.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType1.Font = New Font("Verdana", 12F)
        cmbStorageDriveType1.FormattingEnabled = True
        cmbStorageDriveType1.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType1.Location = New Point(337, 62)
        cmbStorageDriveType1.Margin = New Padding(2)
        cmbStorageDriveType1.Name = "cmbStorageDriveType1"
        cmbStorageDriveType1.Size = New Size(108, 26)
        cmbStorageDriveType1.TabIndex = 217
        ' 
        ' cmbStorageDriveType2
        ' 
        cmbStorageDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType2.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType2.Font = New Font("Verdana", 12F)
        cmbStorageDriveType2.FormattingEnabled = True
        cmbStorageDriveType2.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType2.Location = New Point(337, 106)
        cmbStorageDriveType2.Margin = New Padding(2)
        cmbStorageDriveType2.Name = "cmbStorageDriveType2"
        cmbStorageDriveType2.Size = New Size(108, 26)
        cmbStorageDriveType2.TabIndex = 219
        ' 
        ' cmbStorageDriveType3
        ' 
        cmbStorageDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType3.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType3.Font = New Font("Verdana", 12F)
        cmbStorageDriveType3.FormattingEnabled = True
        cmbStorageDriveType3.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType3.Location = New Point(337, 146)
        cmbStorageDriveType3.Margin = New Padding(2)
        cmbStorageDriveType3.Name = "cmbStorageDriveType3"
        cmbStorageDriveType3.Size = New Size(108, 26)
        cmbStorageDriveType3.TabIndex = 221
        ' 
        ' cmbStorageDriveType4
        ' 
        cmbStorageDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageDriveType4.FlatStyle = FlatStyle.Popup
        cmbStorageDriveType4.Font = New Font("Verdana", 12F)
        cmbStorageDriveType4.FormattingEnabled = True
        cmbStorageDriveType4.Items.AddRange(New Object() {"SSD", "HDD"})
        cmbStorageDriveType4.Location = New Point(337, 191)
        cmbStorageDriveType4.Margin = New Padding(2)
        cmbStorageDriveType4.Name = "cmbStorageDriveType4"
        cmbStorageDriveType4.Size = New Size(108, 26)
        cmbStorageDriveType4.TabIndex = 223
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
        GroupBox4.ForeColor = Color.WhiteSmoke
        GroupBox4.Location = New Point(307, 191)
        GroupBox4.Margin = New Padding(2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(2)
        GroupBox4.Size = New Size(520, 265)
        GroupBox4.TabIndex = 151
        GroupBox4.TabStop = False
        GroupBox4.Text = "SYSTEM UNIT"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.PowderBlue
        Label4.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(19, 40)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(145, 33)
        Label4.TabIndex = 73
        Label4.Text = "MOTHER BOARD"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.PowderBlue
        Label5.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(19, 82)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(145, 33)
        Label5.TabIndex = 74
        Label5.Text = "CPU"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.PowderBlue
        Label8.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(19, 126)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(145, 33)
        Label8.TabIndex = 76
        Label8.Text = "GPU"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.PowderBlue
        Label10.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(19, 172)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(145, 33)
        Label10.TabIndex = 75
        Label10.Text = "PSU"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.PowderBlue
        Label11.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(19, 215)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(145, 33)
        Label11.TabIndex = 77
        Label11.Text = "CHASSIS"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.BackColor = SystemColors.ControlLight
        txtMotherboard.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtMotherboard.Location = New Point(174, 40)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(328, 33)
        txtMotherboard.TabIndex = 72
        ' 
        ' txtCPU
        ' 
        txtCPU.BackColor = SystemColors.ControlLight
        txtCPU.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtCPU.Location = New Point(173, 82)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(329, 33)
        txtCPU.TabIndex = 71
        ' 
        ' txtChassis
        ' 
        txtChassis.BackColor = SystemColors.ControlLight
        txtChassis.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtChassis.Location = New Point(172, 215)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(330, 33)
        txtChassis.TabIndex = 53
        ' 
        ' txtPSU
        ' 
        txtPSU.BackColor = SystemColors.ControlLight
        txtPSU.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtPSU.Location = New Point(172, 172)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(330, 33)
        txtPSU.TabIndex = 69
        ' 
        ' txtGPU
        ' 
        txtGPU.BackColor = SystemColors.ControlLight
        txtGPU.Font = New Font("Segoe UI", 16F, FontStyle.Italic)
        txtGPU.Location = New Point(172, 126)
        txtGPU.Margin = New Padding(2)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(329, 33)
        txtGPU.TabIndex = 70
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Verdana", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(307, 70)
        Label1.Name = "Label1"
        Label1.Size = New Size(154, 42)
        Label1.TabIndex = 150
        Label1.Text = "Adding"
        ' 
        ' pnlMenu
        ' 
        pnlMenu.BackColor = Color.MidnightBlue
        pnlMenu.Controls.Add(PictureBox1)
        pnlMenu.Controls.Add(btnInventory)
        pnlMenu.Controls.Add(btnDashboard)
        pnlMenu.Controls.Add(btnProfile)
        pnlMenu.Controls.Add(PictureBox2)
        pnlMenu.Dock = DockStyle.Left
        pnlMenu.Location = New Point(0, 0)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(250, 1061)
        pnlMenu.TabIndex = 147
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnLogout.Font = New Font("Verdana", 14.25F)
        btnLogout.Location = New Point(1190, 76)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(168, 42)
        btnLogout.TabIndex = 116
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.MidnightBlue
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(70, 70)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(105, 98)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 117
        PictureBox1.TabStop = False
        ' 
        ' btnInventory
        ' 
        btnInventory.Font = New Font("Verdana", 14.25F)
        btnInventory.Location = New Point(44, 434)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(168, 48)
        btnInventory.TabIndex = 124
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = True
        ' 
        ' btnDashboard
        ' 
        btnDashboard.Font = New Font("Verdana", 14.25F)
        btnDashboard.Location = New Point(44, 371)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(168, 48)
        btnDashboard.TabIndex = 120
        btnDashboard.Text = "DASBOARD"
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' btnProfile
        ' 
        btnProfile.Font = New Font("Verdana", 14.25F)
        btnProfile.Location = New Point(44, 501)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(168, 48)
        btnProfile.TabIndex = 122
        btnProfile.Text = "PROFILE" & vbCrLf
        btnProfile.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.MidnightBlue
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(44, 191)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(168, 61)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 118
        PictureBox2.TabStop = False
        ' 
        ' lblmessage
        ' 
        lblmessage.BackColor = SystemColors.Window
        lblmessage.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        lblmessage.ForeColor = Color.Black
        lblmessage.Location = New Point(307, 962)
        lblmessage.Margin = New Padding(2, 0, 2, 0)
        lblmessage.Name = "lblmessage"
        lblmessage.Size = New Size(1051, 66)
        lblmessage.TabIndex = 143
        lblmessage.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 3000
        ' 
        ' InfoAdding
        ' 
        AutoScaleMode = AutoScaleMode.None
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = SystemColors.ControlLight
        ClientSize = New Size(1423, 1061)
        Controls.Add(pnlDetails)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        MaximizeBox = False
        Name = "InfoAdding"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Universal University Computers Management - ADDING PAGE"
        pnlDetails.ResumeLayout(False)
        pnlDetails.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
        pnlMenu.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Btnew As Button
    Friend WithEvents Btclear As Button
    Friend WithEvents MySqlCommand1 As MySql.Data.MySqlClient.MySqlCommand
    Friend WithEvents pnlDetails As Panel
    Friend WithEvents lblmessage As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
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
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents cmbStorageQty1 As ComboBox
    Friend WithEvents txtStorage3 As TextBox
    Friend WithEvents cmbStorageQty4 As ComboBox
    Friend WithEvents cmbStorageQty2 As ComboBox
    Friend WithEvents txtStorage1 As TextBox
    Friend WithEvents txtStorage2 As TextBox
    Friend WithEvents txtStorage4 As TextBox
    Friend WithEvents cmbStorageQty3 As ComboBox
    Friend WithEvents cmbStorageCapacity1 As ComboBox
    Friend WithEvents cmbStorageCapacity2 As ComboBox
    Friend WithEvents cmbStorageCapacity3 As ComboBox
    Friend WithEvents cmbStorageCapacity4 As ComboBox
    Friend WithEvents cmbStorageDriveType1 As ComboBox
    Friend WithEvents cmbStorageDriveType2 As ComboBox
    Friend WithEvents cmbStorageDriveType3 As ComboBox
    Friend WithEvents cmbStorageDriveType4 As ComboBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents txtMouse As TextBox
    Friend WithEvents txtKeyboard As TextBox
    Friend WithEvents txtMonitor As TextBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label17 As Label
    Friend WithEvents txtRAM1 As TextBox
    Friend WithEvents Label15 As Label
    Friend WithEvents cmbRamCapacity4 As ComboBox
    Friend WithEvents Label13 As Label
    Friend WithEvents cmbRamCapacity3 As ComboBox
    Friend WithEvents cmbRamCapacity2 As ComboBox
    Friend WithEvents Label27 As Label
    Friend WithEvents cmbRamCapacity1 As ComboBox
    Friend WithEvents cmbRamQty4 As ComboBox
    Friend WithEvents cmbRamQty2 As ComboBox
    Friend WithEvents cmbRamQty1 As ComboBox
    Friend WithEvents txtRAM2 As TextBox
    Friend WithEvents cmbRamQty3 As ComboBox
    Friend WithEvents txtRAM4 As TextBox
    Friend WithEvents txtRAM3 As TextBox
    Friend WithEvents cbcomputernumber As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents cblabnumber As ComboBox
    Friend WithEvents Label28 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label2 As Label
End Class
