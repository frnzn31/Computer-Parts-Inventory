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
        lblRamQty4 = New Label()
        lblRAM4 = New Label()
        lblRamQty2 = New Label()
        lblRamQty3 = New Label()
        lblRAM2 = New Label()
        lblRAM1 = New Label()
        Label25 = New Label()
        lblRAM3 = New Label()
        Label27 = New Label()
        lblRamQty1 = New Label()
        lblStorageQty4 = New Label()
        lblMotherboard = New Label()
        lblCPU = New Label()
        lblGPU = New Label()
        lblPSU = New Label()
        lblStorage4 = New Label()
        lblChassis = New Label()
        Label9 = New Label()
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
        lblKeyboard = New Label()
        lblMonitor = New Label()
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
        groupbox1.Controls.Add(lblRamQty4)
        groupbox1.Controls.Add(lblRAM4)
        groupbox1.Controls.Add(lblRamQty2)
        groupbox1.Controls.Add(lblRamQty3)
        groupbox1.Controls.Add(lblRAM2)
        groupbox1.Controls.Add(lblRAM1)
        groupbox1.Controls.Add(Label25)
        groupbox1.Controls.Add(lblRAM3)
        groupbox1.Controls.Add(Label27)
        groupbox1.Controls.Add(lblRamQty1)
        groupbox1.Controls.Add(lblStorageQty4)
        groupbox1.Controls.Add(lblMotherboard)
        groupbox1.Controls.Add(lblCPU)
        groupbox1.Controls.Add(lblGPU)
        groupbox1.Controls.Add(lblPSU)
        groupbox1.Controls.Add(lblStorage4)
        groupbox1.Controls.Add(lblChassis)
        groupbox1.Controls.Add(Label9)
        groupbox1.Controls.Add(lblStorageQty2)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(lblStorageQty3)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(lblStorage2)
        groupbox1.Controls.Add(Label13)
        groupbox1.Controls.Add(lblStorage1)
        groupbox1.Controls.Add(Label3)
        groupbox1.Controls.Add(lblStorage3)
        groupbox1.Controls.Add(Label1)
        groupbox1.Controls.Add(lblStorageQty1)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(486, 24)
        groupbox1.Name = "groupbox1"
        groupbox1.Size = New Size(1668, 730)
        groupbox1.TabIndex = 46
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
        ' 
        ' lblRamQty4
        ' 
        lblRamQty4.BackColor = Color.WhiteSmoke
        lblRamQty4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty4.ForeColor = Color.Black
        lblRamQty4.Location = New Point(1369, 631)
        lblRamQty4.Name = "lblRamQty4"
        lblRamQty4.Size = New Size(269, 54)
        lblRamQty4.TabIndex = 119
        lblRamQty4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM4
        ' 
        lblRAM4.BackColor = Color.WhiteSmoke
        lblRAM4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM4.ForeColor = Color.Black
        lblRAM4.Location = New Point(794, 631)
        lblRAM4.Name = "lblRAM4"
        lblRAM4.Size = New Size(569, 54)
        lblRAM4.TabIndex = 118
        lblRAM4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRamQty2
        ' 
        lblRamQty2.BackColor = Color.WhiteSmoke
        lblRamQty2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty2.ForeColor = Color.Black
        lblRamQty2.Location = New Point(1369, 504)
        lblRamQty2.Name = "lblRamQty2"
        lblRamQty2.Size = New Size(269, 54)
        lblRamQty2.TabIndex = 115
        lblRamQty2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRamQty3
        ' 
        lblRamQty3.BackColor = Color.WhiteSmoke
        lblRamQty3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty3.ForeColor = Color.Black
        lblRamQty3.Location = New Point(1369, 568)
        lblRamQty3.Name = "lblRamQty3"
        lblRamQty3.Size = New Size(269, 54)
        lblRamQty3.TabIndex = 117
        lblRamQty3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM2
        ' 
        lblRAM2.BackColor = Color.WhiteSmoke
        lblRAM2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM2.ForeColor = Color.Black
        lblRAM2.Location = New Point(794, 504)
        lblRAM2.Name = "lblRAM2"
        lblRAM2.Size = New Size(569, 54)
        lblRAM2.TabIndex = 114
        lblRAM2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRAM1
        ' 
        lblRAM1.BackColor = Color.WhiteSmoke
        lblRAM1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM1.ForeColor = Color.Black
        lblRAM1.Location = New Point(794, 440)
        lblRAM1.Name = "lblRAM1"
        lblRAM1.Size = New Size(569, 54)
        lblRAM1.TabIndex = 112
        lblRAM1.TextAlign = ContentAlignment.MiddleLeft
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
        ' lblRAM3
        ' 
        lblRAM3.BackColor = Color.WhiteSmoke
        lblRAM3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRAM3.ForeColor = Color.Black
        lblRAM3.Location = New Point(794, 568)
        lblRAM3.Name = "lblRAM3"
        lblRAM3.Size = New Size(569, 54)
        lblRAM3.TabIndex = 116
        lblRAM3.TextAlign = ContentAlignment.MiddleLeft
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
        ' lblRamQty1
        ' 
        lblRamQty1.BackColor = Color.WhiteSmoke
        lblRamQty1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblRamQty1.ForeColor = Color.Black
        lblRamQty1.Location = New Point(1369, 440)
        lblRamQty1.Name = "lblRamQty1"
        lblRamQty1.Size = New Size(269, 54)
        lblRamQty1.TabIndex = 113
        lblRamQty1.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageQty4
        ' 
        lblStorageQty4.BackColor = Color.WhiteSmoke
        lblStorageQty4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty4.ForeColor = Color.Black
        lblStorageQty4.Location = New Point(1369, 316)
        lblStorageQty4.Name = "lblStorageQty4"
        lblStorageQty4.Size = New Size(269, 54)
        lblStorageQty4.TabIndex = 109
        lblStorageQty4.TextAlign = ContentAlignment.MiddleLeft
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
        ' lblStorage4
        ' 
        lblStorage4.BackColor = Color.WhiteSmoke
        lblStorage4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage4.ForeColor = Color.Black
        lblStorage4.Location = New Point(794, 316)
        lblStorage4.Name = "lblStorage4"
        lblStorage4.Size = New Size(569, 54)
        lblStorage4.TabIndex = 108
        lblStorage4.TextAlign = ContentAlignment.MiddleLeft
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
        ' lblStorageQty2
        ' 
        lblStorageQty2.BackColor = Color.WhiteSmoke
        lblStorageQty2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty2.ForeColor = Color.Black
        lblStorageQty2.Location = New Point(1369, 189)
        lblStorageQty2.Name = "lblStorageQty2"
        lblStorageQty2.Size = New Size(269, 54)
        lblStorageQty2.TabIndex = 105
        lblStorageQty2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorageQty3
        ' 
        lblStorageQty3.BackColor = Color.WhiteSmoke
        lblStorageQty3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty3.ForeColor = Color.Black
        lblStorageQty3.Location = New Point(1369, 253)
        lblStorageQty3.Name = "lblStorageQty3"
        lblStorageQty3.Size = New Size(269, 54)
        lblStorageQty3.TabIndex = 107
        lblStorageQty3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage2
        ' 
        lblStorage2.BackColor = Color.WhiteSmoke
        lblStorage2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage2.ForeColor = Color.Black
        lblStorage2.Location = New Point(794, 189)
        lblStorage2.Name = "lblStorage2"
        lblStorage2.Size = New Size(569, 54)
        lblStorage2.TabIndex = 104
        lblStorage2.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblStorage1
        ' 
        lblStorage1.BackColor = Color.WhiteSmoke
        lblStorage1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage1.ForeColor = Color.Black
        lblStorage1.Location = New Point(794, 125)
        lblStorage1.Name = "lblStorage1"
        lblStorage1.Size = New Size(569, 54)
        lblStorage1.TabIndex = 102
        lblStorage1.TextAlign = ContentAlignment.MiddleLeft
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
        ' lblStorage3
        ' 
        lblStorage3.BackColor = Color.WhiteSmoke
        lblStorage3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorage3.ForeColor = Color.Black
        lblStorage3.Location = New Point(794, 253)
        lblStorage3.Name = "lblStorage3"
        lblStorage3.Size = New Size(569, 54)
        lblStorage3.TabIndex = 106
        lblStorage3.TextAlign = ContentAlignment.MiddleLeft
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
        ' lblStorageQty1
        ' 
        lblStorageQty1.BackColor = Color.WhiteSmoke
        lblStorageQty1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblStorageQty1.ForeColor = Color.Black
        lblStorageQty1.Location = New Point(1369, 125)
        lblStorageQty1.Name = "lblStorageQty1"
        lblStorageQty1.Size = New Size(269, 54)
        lblStorageQty1.TabIndex = 103
        lblStorageQty1.TextAlign = ContentAlignment.MiddleLeft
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
        GroupBox2.Controls.Add(lblMouse)
        GroupBox2.Controls.Add(lblKeyboard)
        GroupBox2.Controls.Add(lblMonitor)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(486, 772)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(793, 449)
        GroupBox2.TabIndex = 48
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' lblMouse
        ' 
        lblMouse.BackColor = Color.WhiteSmoke
        lblMouse.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblMouse.ForeColor = Color.Black
        lblMouse.Location = New Point(16, 365)
        lblMouse.Name = "lblMouse"
        lblMouse.Size = New Size(744, 54)
        lblMouse.TabIndex = 122
        lblMouse.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblKeyboard
        ' 
        lblKeyboard.BackColor = Color.WhiteSmoke
        lblKeyboard.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblKeyboard.ForeColor = Color.Black
        lblKeyboard.Location = New Point(16, 242)
        lblKeyboard.Name = "lblKeyboard"
        lblKeyboard.Size = New Size(744, 54)
        lblKeyboard.TabIndex = 121
        lblKeyboard.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblMonitor
        ' 
        lblMonitor.BackColor = Color.WhiteSmoke
        lblMonitor.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblMonitor.ForeColor = Color.Black
        lblMonitor.Location = New Point(16, 119)
        lblMonitor.Name = "lblMonitor"
        lblMonitor.Size = New Size(744, 54)
        lblMonitor.TabIndex = 120
        lblMonitor.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label6.ForeColor = Color.WhiteSmoke
        Label6.Location = New Point(16, 173)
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
        Label4.Location = New Point(16, 296)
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
        Label5.Location = New Point(16, 50)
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
    Friend WithEvents lblRamQty4 As Label
    Friend WithEvents lblRAM4 As Label
    Friend WithEvents lblRamQty2 As Label
    Friend WithEvents lblRamQty3 As Label
    Friend WithEvents lblRAM2 As Label
    Friend WithEvents lblRAM1 As Label
    Friend WithEvents Label25 As Label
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
End Class
