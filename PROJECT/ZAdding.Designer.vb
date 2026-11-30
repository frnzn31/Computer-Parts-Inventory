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
        btnCreate = New Button()
        GroupBox4 = New GroupBox()
        Label35 = New Label()
        Label36 = New Label()
        Label33 = New Label()
        Label34 = New Label()
        Label31 = New Label()
        Label32 = New Label()
        Label6 = New Label()
        Label21 = New Label()
        ComboBox1 = New ComboBox()
        txtRAM1 = New TextBox()
        Label15 = New Label()
        Label16 = New Label()
        txtRAM2 = New TextBox()
        txtRAM4 = New TextBox()
        ComboBox2 = New ComboBox()
        ComboBox9 = New ComboBox()
        ComboBox5 = New ComboBox()
        ComboBox3 = New ComboBox()
        txtRAM3 = New TextBox()
        ComboBox10 = New ComboBox()
        ComboBox7 = New ComboBox()
        Label19 = New Label()
        ComboBox6 = New ComboBox()
        Label20 = New Label()
        GroupBox3 = New GroupBox()
        Label28 = New Label()
        Label29 = New Label()
        Label30 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        Label27 = New Label()
        Label22 = New Label()
        Label23 = New Label()
        Label24 = New Label()
        Label17 = New Label()
        Label14 = New Label()
        cbQuantityStorage4 = New ComboBox()
        txtStorage1 = New TextBox()
        Label8 = New Label()
        cbCapacityStorage4 = New ComboBox()
        Label11 = New Label()
        Label18 = New Label()
        txtStorage2 = New TextBox()
        txtStorage4 = New TextBox()
        cbQuantityStorage3 = New ComboBox()
        cbDriveType4 = New ComboBox()
        txtStorage3 = New TextBox()
        Label12 = New Label()
        Label13 = New Label()
        cbCapacityStorage1 = New ComboBox()
        cbQuantityStorage2 = New ComboBox()
        cbCapacityStorage2 = New ComboBox()
        cbDriveType1 = New ComboBox()
        cbDriveType3 = New ComboBox()
        cbCapacityStorage3 = New ComboBox()
        cbDriveType2 = New ComboBox()
        cbQuantityStorage1 = New ComboBox()
        GroupBox2 = New GroupBox()
        txtMonitor = New TextBox()
        Label7 = New Label()
        txtKeyboard = New TextBox()
        txtMouse = New TextBox()
        Label9 = New Label()
        Label10 = New Label()
        GroupBox1 = New GroupBox()
        Label5 = New Label()
        txtMotherboard = New TextBox()
        txtChassis = New TextBox()
        Label1 = New Label()
        Label4 = New Label()
        txtCPU = New TextBox()
        txtPSU = New TextBox()
        txtGPU = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Panel2.SuspendLayout()
        GroupBox4.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(597, 719)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(170, 37)
        btnLogout.TabIndex = 2
        btnLogout.Text = "BACK"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel2.Controls.Add(Label37)
        Panel2.Controls.Add(btnClear)
        Panel2.Controls.Add(btnCreate)
        Panel2.Controls.Add(GroupBox4)
        Panel2.Controls.Add(btnLogout)
        Panel2.Controls.Add(GroupBox3)
        Panel2.Controls.Add(GroupBox2)
        Panel2.Controls.Add(GroupBox1)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 0)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1035, 777)
        Panel2.TabIndex = 2
        ' 
        ' Label37
        ' 
        Label37.BackColor = Color.Transparent
        Label37.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        Label37.ForeColor = SystemColors.Window
        Label37.Location = New Point(8, 6)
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
        btnClear.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnClear.Location = New Point(806, 719)
        btnClear.Margin = New Padding(2)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(170, 37)
        btnClear.TabIndex = 44
        btnClear.Text = "CLEAR"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnCreate
        ' 
        btnCreate.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnCreate.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnCreate.Location = New Point(695, 668)
        btnCreate.Margin = New Padding(2)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(189, 37)
        btnCreate.TabIndex = 3
        btnCreate.Text = "CREATE"
        btnCreate.UseVisualStyleBackColor = False
        ' 
        ' GroupBox4
        ' 
        GroupBox4.BackColor = Color.Silver
        GroupBox4.Controls.Add(Label35)
        GroupBox4.Controls.Add(Label36)
        GroupBox4.Controls.Add(Label33)
        GroupBox4.Controls.Add(Label34)
        GroupBox4.Controls.Add(Label31)
        GroupBox4.Controls.Add(Label32)
        GroupBox4.Controls.Add(Label6)
        GroupBox4.Controls.Add(Label21)
        GroupBox4.Controls.Add(ComboBox1)
        GroupBox4.Controls.Add(txtRAM1)
        GroupBox4.Controls.Add(Label15)
        GroupBox4.Controls.Add(Label16)
        GroupBox4.Controls.Add(txtRAM2)
        GroupBox4.Controls.Add(txtRAM4)
        GroupBox4.Controls.Add(ComboBox2)
        GroupBox4.Controls.Add(ComboBox9)
        GroupBox4.Controls.Add(ComboBox5)
        GroupBox4.Controls.Add(ComboBox3)
        GroupBox4.Controls.Add(txtRAM3)
        GroupBox4.Controls.Add(ComboBox10)
        GroupBox4.Controls.Add(ComboBox7)
        GroupBox4.Controls.Add(Label19)
        GroupBox4.Controls.Add(ComboBox6)
        GroupBox4.Controls.Add(Label20)
        GroupBox4.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox4.Location = New Point(541, 47)
        GroupBox4.Margin = New Padding(2)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Padding = New Padding(2)
        GroupBox4.Size = New Size(480, 429)
        GroupBox4.TabIndex = 43
        GroupBox4.TabStop = False
        GroupBox4.Text = "RAM"
        ' 
        ' Label35
        ' 
        Label35.BackColor = Color.Transparent
        Label35.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label35.Location = New Point(231, 370)
        Label35.Margin = New Padding(2, 0, 2, 0)
        Label35.Name = "Label35"
        Label35.Size = New Size(139, 24)
        Label35.TabIndex = 61
        Label35.Text = "QUANTITY"
        Label35.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label36
        ' 
        Label36.BackColor = Color.Transparent
        Label36.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label36.Location = New Point(88, 370)
        Label36.Margin = New Padding(2, 0, 2, 0)
        Label36.Name = "Label36"
        Label36.Size = New Size(139, 24)
        Label36.TabIndex = 60
        Label36.Text = "CAPACITY"
        Label36.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label33
        ' 
        Label33.BackColor = Color.Transparent
        Label33.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label33.Location = New Point(231, 273)
        Label33.Margin = New Padding(2, 0, 2, 0)
        Label33.Name = "Label33"
        Label33.Size = New Size(139, 24)
        Label33.TabIndex = 59
        Label33.Text = "QUANTITY"
        Label33.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label34
        ' 
        Label34.BackColor = Color.Transparent
        Label34.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label34.Location = New Point(88, 273)
        Label34.Margin = New Padding(2, 0, 2, 0)
        Label34.Name = "Label34"
        Label34.Size = New Size(139, 24)
        Label34.TabIndex = 58
        Label34.Text = "CAPACITY"
        Label34.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label31
        ' 
        Label31.BackColor = Color.Transparent
        Label31.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label31.Location = New Point(231, 177)
        Label31.Margin = New Padding(2, 0, 2, 0)
        Label31.Name = "Label31"
        Label31.Size = New Size(139, 24)
        Label31.TabIndex = 57
        Label31.Text = "QUANTITY"
        Label31.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label32
        ' 
        Label32.BackColor = Color.Transparent
        Label32.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label32.Location = New Point(88, 177)
        Label32.Margin = New Padding(2, 0, 2, 0)
        Label32.Name = "Label32"
        Label32.Size = New Size(139, 24)
        Label32.TabIndex = 56
        Label32.Text = "CAPACITY"
        Label32.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label6.Location = New Point(231, 80)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(139, 24)
        Label6.TabIndex = 55
        Label6.Text = "QUANTITY"
        Label6.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label21
        ' 
        Label21.BackColor = Color.Transparent
        Label21.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label21.Location = New Point(88, 80)
        Label21.Margin = New Padding(2, 0, 2, 0)
        Label21.Name = "Label21"
        Label21.Size = New Size(139, 24)
        Label21.TabIndex = 54
        Label21.Text = "CAPACITY"
        Label21.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox1
        ' 
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox1.Location = New Point(231, 396)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(140, 25)
        ComboBox1.TabIndex = 42
        ' 
        ' txtRAM1
        ' 
        txtRAM1.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtRAM1.Location = New Point(139, 37)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(328, 42)
        txtRAM1.TabIndex = 7
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.DodgerBlue
        Label15.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label15.Location = New Point(5, 37)
        Label15.Margin = New Padding(2, 0, 2, 0)
        Label15.Name = "Label15"
        Label15.Size = New Size(131, 41)
        Label15.TabIndex = 4
        Label15.Text = "RAM 1"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label16
        ' 
        Label16.BackColor = Color.DodgerBlue
        Label16.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label16.Location = New Point(5, 327)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(131, 41)
        Label16.TabIndex = 14
        Label16.Text = "RAM 4"
        Label16.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Segoe UI", 18F)
        txtRAM2.Location = New Point(139, 134)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(328, 42)
        txtRAM2.TabIndex = 8
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Segoe UI", 18F)
        txtRAM4.Location = New Point(139, 327)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(328, 42)
        txtRAM4.TabIndex = 13
        ' 
        ' ComboBox2
        ' 
        ComboBox2.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox2.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox2.FormattingEnabled = True
        ComboBox2.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB"})
        ComboBox2.Location = New Point(88, 396)
        ComboBox2.Margin = New Padding(2)
        ComboBox2.Name = "ComboBox2"
        ComboBox2.Size = New Size(140, 25)
        ComboBox2.TabIndex = 41
        ' 
        ' ComboBox9
        ' 
        ComboBox9.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox9.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox9.FormattingEnabled = True
        ComboBox9.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox9.Location = New Point(231, 106)
        ComboBox9.Margin = New Padding(2)
        ComboBox9.Name = "ComboBox9"
        ComboBox9.Size = New Size(140, 25)
        ComboBox9.TabIndex = 25
        ' 
        ' ComboBox5
        ' 
        ComboBox5.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox5.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox5.FormattingEnabled = True
        ComboBox5.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox5.Location = New Point(231, 203)
        ComboBox5.Margin = New Padding(2)
        ComboBox5.Name = "ComboBox5"
        ComboBox5.Size = New Size(140, 25)
        ComboBox5.TabIndex = 36
        ' 
        ' ComboBox3
        ' 
        ComboBox3.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox3.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox3.FormattingEnabled = True
        ComboBox3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        ComboBox3.Location = New Point(231, 299)
        ComboBox3.Margin = New Padding(2)
        ComboBox3.Name = "ComboBox3"
        ComboBox3.Size = New Size(140, 25)
        ComboBox3.TabIndex = 39
        ' 
        ' txtRAM3
        ' 
        txtRAM3.Font = New Font("Segoe UI", 18F)
        txtRAM3.Location = New Point(139, 231)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(328, 42)
        txtRAM3.TabIndex = 9
        ' 
        ' ComboBox10
        ' 
        ComboBox10.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox10.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox10.FormattingEnabled = True
        ComboBox10.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB"})
        ComboBox10.Location = New Point(88, 106)
        ComboBox10.Margin = New Padding(2)
        ComboBox10.Name = "ComboBox10"
        ComboBox10.Size = New Size(140, 25)
        ComboBox10.TabIndex = 23
        ' 
        ' ComboBox7
        ' 
        ComboBox7.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox7.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox7.FormattingEnabled = True
        ComboBox7.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB"})
        ComboBox7.Location = New Point(88, 203)
        ComboBox7.Margin = New Padding(2)
        ComboBox7.Name = "ComboBox7"
        ComboBox7.Size = New Size(140, 25)
        ComboBox7.TabIndex = 35
        ' 
        ' Label19
        ' 
        Label19.BackColor = Color.DodgerBlue
        Label19.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label19.Location = New Point(5, 231)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(131, 41)
        Label19.TabIndex = 12
        Label19.Text = "RAM 3"
        Label19.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ComboBox6
        ' 
        ComboBox6.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox6.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        ComboBox6.FormattingEnabled = True
        ComboBox6.Items.AddRange(New Object() {"250 GB", "500 GB", "1 TB"})
        ComboBox6.Location = New Point(88, 299)
        ComboBox6.Margin = New Padding(2)
        ComboBox6.Name = "ComboBox6"
        ComboBox6.Size = New Size(140, 25)
        ComboBox6.TabIndex = 38
        ' 
        ' Label20
        ' 
        Label20.BackColor = Color.DodgerBlue
        Label20.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label20.Location = New Point(5, 134)
        Label20.Margin = New Padding(2, 0, 2, 0)
        Label20.Name = "Label20"
        Label20.Size = New Size(131, 41)
        Label20.TabIndex = 11
        Label20.Text = "RAM 2"
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.Silver
        GroupBox3.Controls.Add(Label28)
        GroupBox3.Controls.Add(Label29)
        GroupBox3.Controls.Add(Label30)
        GroupBox3.Controls.Add(Label25)
        GroupBox3.Controls.Add(Label26)
        GroupBox3.Controls.Add(Label27)
        GroupBox3.Controls.Add(Label22)
        GroupBox3.Controls.Add(Label23)
        GroupBox3.Controls.Add(Label24)
        GroupBox3.Controls.Add(Label17)
        GroupBox3.Controls.Add(Label14)
        GroupBox3.Controls.Add(cbQuantityStorage4)
        GroupBox3.Controls.Add(txtStorage1)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(cbCapacityStorage4)
        GroupBox3.Controls.Add(Label11)
        GroupBox3.Controls.Add(Label18)
        GroupBox3.Controls.Add(txtStorage2)
        GroupBox3.Controls.Add(txtStorage4)
        GroupBox3.Controls.Add(cbQuantityStorage3)
        GroupBox3.Controls.Add(cbDriveType4)
        GroupBox3.Controls.Add(txtStorage3)
        GroupBox3.Controls.Add(Label12)
        GroupBox3.Controls.Add(Label13)
        GroupBox3.Controls.Add(cbCapacityStorage1)
        GroupBox3.Controls.Add(cbQuantityStorage2)
        GroupBox3.Controls.Add(cbCapacityStorage2)
        GroupBox3.Controls.Add(cbDriveType1)
        GroupBox3.Controls.Add(cbDriveType3)
        GroupBox3.Controls.Add(cbCapacityStorage3)
        GroupBox3.Controls.Add(cbDriveType2)
        GroupBox3.Controls.Add(cbQuantityStorage1)
        GroupBox3.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox3.Location = New Point(8, 316)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(529, 446)
        GroupBox3.TabIndex = 17
        GroupBox3.TabStop = False
        GroupBox3.Text = "STORAGE"
        ' 
        ' Label28
        ' 
        Label28.BackColor = Color.Transparent
        Label28.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label28.Location = New Point(341, 377)
        Label28.Margin = New Padding(2, 0, 2, 0)
        Label28.Name = "Label28"
        Label28.Size = New Size(139, 24)
        Label28.TabIndex = 53
        Label28.Text = "QUANTITY"
        Label28.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label29
        ' 
        Label29.BackColor = Color.Transparent
        Label29.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label29.Location = New Point(198, 377)
        Label29.Margin = New Padding(2, 0, 2, 0)
        Label29.Name = "Label29"
        Label29.Size = New Size(139, 24)
        Label29.TabIndex = 52
        Label29.Text = "CAPACITY"
        Label29.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label30
        ' 
        Label30.BackColor = Color.Transparent
        Label30.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label30.Location = New Point(55, 377)
        Label30.Margin = New Padding(2, 0, 2, 0)
        Label30.Name = "Label30"
        Label30.Size = New Size(139, 24)
        Label30.TabIndex = 51
        Label30.Text = "DRIVE TYPE"
        Label30.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label25
        ' 
        Label25.BackColor = Color.Transparent
        Label25.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label25.Location = New Point(341, 280)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(139, 24)
        Label25.TabIndex = 50
        Label25.Text = "QUANTITY"
        Label25.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label26
        ' 
        Label26.BackColor = Color.Transparent
        Label26.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label26.Location = New Point(198, 280)
        Label26.Margin = New Padding(2, 0, 2, 0)
        Label26.Name = "Label26"
        Label26.Size = New Size(139, 24)
        Label26.TabIndex = 49
        Label26.Text = "CAPACITY"
        Label26.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label27
        ' 
        Label27.BackColor = Color.Transparent
        Label27.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label27.Location = New Point(55, 280)
        Label27.Margin = New Padding(2, 0, 2, 0)
        Label27.Name = "Label27"
        Label27.Size = New Size(139, 24)
        Label27.TabIndex = 48
        Label27.Text = "DRIVE TYPE"
        Label27.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label22
        ' 
        Label22.BackColor = Color.Transparent
        Label22.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label22.Location = New Point(341, 183)
        Label22.Margin = New Padding(2, 0, 2, 0)
        Label22.Name = "Label22"
        Label22.Size = New Size(139, 24)
        Label22.TabIndex = 47
        Label22.Text = "QUANTITY"
        Label22.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label23
        ' 
        Label23.BackColor = Color.Transparent
        Label23.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label23.Location = New Point(198, 183)
        Label23.Margin = New Padding(2, 0, 2, 0)
        Label23.Name = "Label23"
        Label23.Size = New Size(139, 24)
        Label23.TabIndex = 46
        Label23.Text = "CAPACITY"
        Label23.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label24
        ' 
        Label24.BackColor = Color.Transparent
        Label24.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label24.Location = New Point(55, 183)
        Label24.Margin = New Padding(2, 0, 2, 0)
        Label24.Name = "Label24"
        Label24.Size = New Size(139, 24)
        Label24.TabIndex = 45
        Label24.Text = "DRIVE TYPE"
        Label24.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.Transparent
        Label17.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label17.Location = New Point(341, 87)
        Label17.Margin = New Padding(2, 0, 2, 0)
        Label17.Name = "Label17"
        Label17.Size = New Size(139, 24)
        Label17.TabIndex = 44
        Label17.Text = "QUANTITY"
        Label17.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label14
        ' 
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label14.Location = New Point(198, 87)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(139, 24)
        Label14.TabIndex = 43
        Label14.Text = "CAPACITY"
        Label14.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' cbQuantityStorage4
        ' 
        cbQuantityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage4.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage4.FormattingEnabled = True
        cbQuantityStorage4.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage4.Location = New Point(341, 403)
        cbQuantityStorage4.Margin = New Padding(2)
        cbQuantityStorage4.Name = "cbQuantityStorage4"
        cbQuantityStorage4.Size = New Size(140, 25)
        cbQuantityStorage4.TabIndex = 42
        ' 
        ' txtStorage1
        ' 
        txtStorage1.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtStorage1.Location = New Point(142, 44)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(384, 42)
        txtStorage1.TabIndex = 7
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.DodgerBlue
        Label8.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label8.Location = New Point(7, 43)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(131, 41)
        Label8.TabIndex = 4
        Label8.Text = "STORAGE 1"
        Label8.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cbCapacityStorage4
        ' 
        cbCapacityStorage4.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage4.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage4.FormattingEnabled = True
        cbCapacityStorage4.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB"})
        cbCapacityStorage4.Location = New Point(198, 403)
        cbCapacityStorage4.Margin = New Padding(2)
        cbCapacityStorage4.Name = "cbCapacityStorage4"
        cbCapacityStorage4.Size = New Size(140, 25)
        cbCapacityStorage4.TabIndex = 41
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.DodgerBlue
        Label11.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label11.Location = New Point(7, 333)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(131, 41)
        Label11.TabIndex = 14
        Label11.Text = "STORAGE 4"
        Label11.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.Transparent
        Label18.Font = New Font("Segoe UI", 12F, FontStyle.Bold Or FontStyle.Italic)
        Label18.Location = New Point(55, 87)
        Label18.Margin = New Padding(2, 0, 2, 0)
        Label18.Name = "Label18"
        Label18.Size = New Size(139, 24)
        Label18.TabIndex = 22
        Label18.Text = "DRIVE TYPE"
        Label18.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 18F)
        txtStorage2.Location = New Point(142, 141)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(384, 42)
        txtStorage2.TabIndex = 8
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 18F)
        txtStorage4.Location = New Point(142, 334)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(384, 42)
        txtStorage4.TabIndex = 13
        ' 
        ' cbQuantityStorage3
        ' 
        cbQuantityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage3.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage3.FormattingEnabled = True
        cbQuantityStorage3.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage3.Location = New Point(341, 306)
        cbQuantityStorage3.Margin = New Padding(2)
        cbQuantityStorage3.Name = "cbQuantityStorage3"
        cbQuantityStorage3.Size = New Size(140, 25)
        cbQuantityStorage3.TabIndex = 39
        ' 
        ' cbDriveType4
        ' 
        cbDriveType4.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType4.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType4.FormattingEnabled = True
        cbDriveType4.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType4.Location = New Point(55, 403)
        cbDriveType4.Margin = New Padding(2)
        cbDriveType4.Name = "cbDriveType4"
        cbDriveType4.Size = New Size(140, 25)
        cbDriveType4.TabIndex = 40
        ' 
        ' txtStorage3
        ' 
        txtStorage3.Font = New Font("Segoe UI", 18F)
        txtStorage3.Location = New Point(142, 237)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(384, 42)
        txtStorage3.TabIndex = 9
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.DodgerBlue
        Label12.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label12.Location = New Point(7, 236)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(131, 41)
        Label12.TabIndex = 12
        Label12.Text = "STORAGE 3"
        Label12.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.DodgerBlue
        Label13.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label13.Location = New Point(7, 141)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(131, 41)
        Label13.TabIndex = 11
        Label13.Text = "STORAGE 2"
        Label13.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cbCapacityStorage1
        ' 
        cbCapacityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage1.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage1.FormattingEnabled = True
        cbCapacityStorage1.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB"})
        cbCapacityStorage1.Location = New Point(198, 113)
        cbCapacityStorage1.Margin = New Padding(2)
        cbCapacityStorage1.Name = "cbCapacityStorage1"
        cbCapacityStorage1.Size = New Size(140, 25)
        cbCapacityStorage1.TabIndex = 23
        ' 
        ' cbQuantityStorage2
        ' 
        cbQuantityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage2.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage2.FormattingEnabled = True
        cbQuantityStorage2.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage2.Location = New Point(341, 209)
        cbQuantityStorage2.Margin = New Padding(2)
        cbQuantityStorage2.Name = "cbQuantityStorage2"
        cbQuantityStorage2.Size = New Size(140, 25)
        cbQuantityStorage2.TabIndex = 36
        ' 
        ' cbCapacityStorage2
        ' 
        cbCapacityStorage2.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage2.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage2.FormattingEnabled = True
        cbCapacityStorage2.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB"})
        cbCapacityStorage2.Location = New Point(198, 209)
        cbCapacityStorage2.Margin = New Padding(2)
        cbCapacityStorage2.Name = "cbCapacityStorage2"
        cbCapacityStorage2.Size = New Size(140, 25)
        cbCapacityStorage2.TabIndex = 35
        ' 
        ' cbDriveType1
        ' 
        cbDriveType1.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType1.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType1.FormattingEnabled = True
        cbDriveType1.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType1.Location = New Point(55, 113)
        cbDriveType1.Margin = New Padding(2)
        cbDriveType1.Name = "cbDriveType1"
        cbDriveType1.Size = New Size(140, 25)
        cbDriveType1.TabIndex = 21
        ' 
        ' cbDriveType3
        ' 
        cbDriveType3.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType3.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType3.FormattingEnabled = True
        cbDriveType3.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType3.Location = New Point(55, 306)
        cbDriveType3.Margin = New Padding(2)
        cbDriveType3.Name = "cbDriveType3"
        cbDriveType3.Size = New Size(140, 25)
        cbDriveType3.TabIndex = 37
        ' 
        ' cbCapacityStorage3
        ' 
        cbCapacityStorage3.DropDownStyle = ComboBoxStyle.DropDownList
        cbCapacityStorage3.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbCapacityStorage3.FormattingEnabled = True
        cbCapacityStorage3.Items.AddRange(New Object() {"200 GB", "500 GB", "1 TB"})
        cbCapacityStorage3.Location = New Point(198, 306)
        cbCapacityStorage3.Margin = New Padding(2)
        cbCapacityStorage3.Name = "cbCapacityStorage3"
        cbCapacityStorage3.Size = New Size(140, 25)
        cbCapacityStorage3.TabIndex = 38
        ' 
        ' cbDriveType2
        ' 
        cbDriveType2.DropDownStyle = ComboBoxStyle.DropDownList
        cbDriveType2.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbDriveType2.FormattingEnabled = True
        cbDriveType2.Items.AddRange(New Object() {"SSD", "HDD"})
        cbDriveType2.Location = New Point(55, 209)
        cbDriveType2.Margin = New Padding(2)
        cbDriveType2.Name = "cbDriveType2"
        cbDriveType2.Size = New Size(140, 25)
        cbDriveType2.TabIndex = 34
        ' 
        ' cbQuantityStorage1
        ' 
        cbQuantityStorage1.DropDownStyle = ComboBoxStyle.DropDownList
        cbQuantityStorage1.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        cbQuantityStorage1.FormattingEnabled = True
        cbQuantityStorage1.Items.AddRange(New Object() {"1x", "2x", "3x", "4x"})
        cbQuantityStorage1.Location = New Point(341, 113)
        cbQuantityStorage1.Margin = New Padding(2)
        cbQuantityStorage1.Name = "cbQuantityStorage1"
        cbQuantityStorage1.Size = New Size(140, 25)
        cbQuantityStorage1.TabIndex = 25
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
        GroupBox2.Location = New Point(541, 481)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(481, 175)
        GroupBox2.TabIndex = 17
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' txtMonitor
        ' 
        txtMonitor.Font = New Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtMonitor.Location = New Point(198, 36)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(268, 42)
        txtMonitor.TabIndex = 7
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.DodgerBlue
        Label7.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(4, 36)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(190, 41)
        Label7.TabIndex = 4
        Label7.Text = "MONITOR"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.Font = New Font("Segoe UI", 18F)
        txtKeyboard.Location = New Point(198, 81)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(268, 42)
        txtKeyboard.TabIndex = 8
        ' 
        ' txtMouse
        ' 
        txtMouse.Font = New Font("Segoe UI", 18F)
        txtMouse.Location = New Point(198, 125)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(268, 42)
        txtMouse.TabIndex = 9
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.DodgerBlue
        Label9.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label9.Location = New Point(4, 125)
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
        Label10.Location = New Point(4, 81)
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
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(txtMotherboard)
        GroupBox1.Controls.Add(txtChassis)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtCPU)
        GroupBox1.Controls.Add(txtPSU)
        GroupBox1.Controls.Add(txtGPU)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox1.Location = New Point(8, 47)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(529, 265)
        GroupBox1.TabIndex = 10
        GroupBox1.TabStop = False
        GroupBox1.Text = "SYSTEM UNIT"
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.DodgerBlue
        Label5.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(4, 215)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(190, 41)
        Label5.TabIndex = 16
        Label5.Text = "CHASSIS"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.Font = New Font("Segoe UI", 18F)
        txtMotherboard.Location = New Point(198, 36)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(328, 42)
        txtMotherboard.TabIndex = 7
        ' 
        ' txtChassis
        ' 
        txtChassis.Font = New Font("Segoe UI", 18F)
        txtChassis.Location = New Point(198, 215)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(328, 42)
        txtChassis.TabIndex = 15
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.DodgerBlue
        Label1.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(4, 36)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(190, 41)
        Label1.TabIndex = 4
        Label1.Text = "MOTHER BOARD"
        Label1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.DodgerBlue
        Label4.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(4, 169)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(190, 41)
        Label4.TabIndex = 14
        Label4.Text = "PSU"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCPU
        ' 
        txtCPU.Font = New Font("Segoe UI", 18F)
        txtCPU.Location = New Point(198, 81)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(328, 42)
        txtCPU.TabIndex = 8
        ' 
        ' txtPSU
        ' 
        txtPSU.Font = New Font("Segoe UI", 18F)
        txtPSU.Location = New Point(198, 170)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(328, 42)
        txtPSU.TabIndex = 13
        ' 
        ' txtGPU
        ' 
        txtGPU.Font = New Font("Segoe UI", 18F)
        txtGPU.Location = New Point(198, 125)
        txtGPU.Margin = New Padding(2)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(328, 42)
        txtGPU.TabIndex = 9
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.DodgerBlue
        Label3.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(4, 125)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(190, 41)
        Label3.TabIndex = 12
        Label3.Text = "GPU"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.DodgerBlue
        Label2.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(4, 81)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(190, 41)
        Label2.TabIndex = 11
        Label2.Text = "CPU"
        Label2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ZAdding
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1035, 777)
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        Name = "ZAdding"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZAdding"
        Panel2.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        GroupBox4.PerformLayout()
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
    Friend WithEvents GroupBox4 As GroupBox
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
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents btnClear As Button
    Friend WithEvents Label37 As Label
End Class
