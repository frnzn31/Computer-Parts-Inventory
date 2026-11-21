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
        Btnew = New Button()
        groupbox1 = New GroupBox()
        cmbRamQty4 = New ComboBox()
        txtMotherboard = New TextBox()
        Label9 = New Label()
        cmbStorageQty4 = New ComboBox()
        Label19 = New Label()
        cmbRamQty3 = New ComboBox()
        Label14 = New Label()
        cmbRamQty2 = New ComboBox()
        Label2 = New Label()
        Label13 = New Label()
        txtCPU = New TextBox()
        cmbRamQty1 = New ComboBox()
        Label16 = New Label()
        txtRAM1 = New TextBox()
        txtRAM4 = New TextBox()
        cmbStorageQty3 = New ComboBox()
        txtRAM2 = New TextBox()
        txtGPU = New TextBox()
        txtRAM3 = New TextBox()
        txtPSU = New TextBox()
        txtChassis = New TextBox()
        Label12 = New Label()
        Label1 = New Label()
        txtStorage3 = New TextBox()
        cmbStorageQty2 = New ComboBox()
        txtStorage2 = New TextBox()
        txtStorage1 = New TextBox()
        txtStorage4 = New TextBox()
        Label3 = New Label()
        cmbStorageQty1 = New ComboBox()
        GroupBox2 = New GroupBox()
        txtMouse = New TextBox()
        txtKeyboard = New TextBox()
        txtMonitor = New TextBox()
        Label6 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Button6 = New Button()
        Button5 = New Button()
        Button4 = New Button()
        Button1 = New Button()
        btcreate = New Button()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        Button2 = New Button()
        Label7 = New Label()
        groupbox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Btnew
        ' 
        Btnew.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Btnew.Location = New Point(1630, 784)
        Btnew.Margin = New Padding(2)
        Btnew.Name = "Btnew"
        Btnew.Size = New Size(223, 42)
        Btnew.TabIndex = 67
        Btnew.Text = "CREATE"
        Btnew.UseVisualStyleBackColor = True
        ' 
        ' groupbox1
        ' 
        groupbox1.Controls.Add(cmbRamQty4)
        groupbox1.Controls.Add(txtMotherboard)
        groupbox1.Controls.Add(Label9)
        groupbox1.Controls.Add(cmbStorageQty4)
        groupbox1.Controls.Add(Label19)
        groupbox1.Controls.Add(cmbRamQty3)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(cmbRamQty2)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(Label13)
        groupbox1.Controls.Add(txtCPU)
        groupbox1.Controls.Add(cmbRamQty1)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(txtRAM1)
        groupbox1.Controls.Add(txtRAM4)
        groupbox1.Controls.Add(cmbStorageQty3)
        groupbox1.Controls.Add(txtRAM2)
        groupbox1.Controls.Add(txtGPU)
        groupbox1.Controls.Add(txtRAM3)
        groupbox1.Controls.Add(txtPSU)
        groupbox1.Controls.Add(txtChassis)
        groupbox1.Controls.Add(Label12)
        groupbox1.Controls.Add(Label1)
        groupbox1.Controls.Add(txtStorage3)
        groupbox1.Controls.Add(cmbStorageQty2)
        groupbox1.Controls.Add(txtStorage2)
        groupbox1.Controls.Add(txtStorage1)
        groupbox1.Controls.Add(txtStorage4)
        groupbox1.Controls.Add(Label3)
        groupbox1.Controls.Add(cmbStorageQty1)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(913, 164)
        groupbox1.Margin = New Padding(2)
        groupbox1.Name = "groupbox1"
        groupbox1.Padding = New Padding(2)
        groupbox1.Size = New Size(1297, 519)
        groupbox1.TabIndex = 68
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
        ' 
        ' cmbRamQty4
        ' 
        cmbRamQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty4.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty4.FormattingEnabled = True
        cmbRamQty4.IntegralHeight = False
        cmbRamQty4.ItemHeight = 31
        cmbRamQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty4.Location = New Point(1095, 465)
        cmbRamQty4.Margin = New Padding(2)
        cmbRamQty4.MaxDropDownItems = 4
        cmbRamQty4.Name = "cmbRamQty4"
        cmbRamQty4.Size = New Size(181, 39)
        cmbRamQty4.TabIndex = 113
        ' 
        ' txtMotherboard
        ' 
        txtMotherboard.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtMotherboard.Location = New Point(11, 85)
        txtMotherboard.Margin = New Padding(2)
        txtMotherboard.Multiline = True
        txtMotherboard.Name = "txtMotherboard"
        txtMotherboard.Size = New Size(607, 43)
        txtMotherboard.TabIndex = 72
        ' 
        ' Label9
        ' 
        Label9.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.WhiteSmoke
        Label9.Location = New Point(11, 405)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(605, 46)
        Label9.TabIndex = 68
        Label9.Text = "CHASSIS"
        Label9.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' cmbStorageQty4
        ' 
        cmbStorageQty4.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty4.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty4.FormattingEnabled = True
        cmbStorageQty4.IntegralHeight = False
        cmbStorageQty4.ItemHeight = 31
        cmbStorageQty4.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty4.Location = New Point(1095, 229)
        cmbStorageQty4.Margin = New Padding(2)
        cmbStorageQty4.MaxDropDownItems = 4
        cmbStorageQty4.Name = "cmbStorageQty4"
        cmbStorageQty4.Size = New Size(181, 39)
        cmbStorageQty4.TabIndex = 133
        ' 
        ' Label19
        ' 
        Label19.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.WhiteSmoke
        Label19.Location = New Point(1095, 273)
        Label19.Margin = New Padding(2, 0, 2, 0)
        Label19.Name = "Label19"
        Label19.Size = New Size(151, 46)
        Label19.TabIndex = 107
        Label19.Text = "QUANTITY"
        Label19.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' cmbRamQty3
        ' 
        cmbRamQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty3.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty3.FormattingEnabled = True
        cmbRamQty3.IntegralHeight = False
        cmbRamQty3.ItemHeight = 31
        cmbRamQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty3.Location = New Point(1095, 417)
        cmbRamQty3.Margin = New Padding(2)
        cmbRamQty3.MaxDropDownItems = 4
        cmbRamQty3.Name = "cmbRamQty3"
        cmbRamQty3.Size = New Size(181, 39)
        cmbRamQty3.TabIndex = 112
        ' 
        ' Label14
        ' 
        Label14.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label14.ForeColor = Color.WhiteSmoke
        Label14.Location = New Point(11, 313)
        Label14.Margin = New Padding(2, 0, 2, 0)
        Label14.Name = "Label14"
        Label14.Size = New Size(605, 46)
        Label14.TabIndex = 43
        Label14.Text = "PSU"
        Label14.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' cmbRamQty2
        ' 
        cmbRamQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty2.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty2.FormattingEnabled = True
        cmbRamQty2.IntegralHeight = False
        cmbRamQty2.ItemHeight = 31
        cmbRamQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty2.Location = New Point(1095, 369)
        cmbRamQty2.Margin = New Padding(2)
        cmbRamQty2.MaxDropDownItems = 4
        cmbRamQty2.Name = "cmbRamQty2"
        cmbRamQty2.Size = New Size(181, 39)
        cmbRamQty2.TabIndex = 111
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(11, 37)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(605, 46)
        Label2.TabIndex = 39
        Label2.Text = "MOTHER BOARD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label13
        ' 
        Label13.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label13.ForeColor = Color.WhiteSmoke
        Label13.Location = New Point(11, 129)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(605, 46)
        Label13.TabIndex = 42
        Label13.Text = "CPU"
        Label13.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtCPU
        ' 
        txtCPU.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtCPU.Location = New Point(11, 177)
        txtCPU.Margin = New Padding(2)
        txtCPU.Multiline = True
        txtCPU.Name = "txtCPU"
        txtCPU.Size = New Size(607, 43)
        txtCPU.TabIndex = 71
        ' 
        ' cmbRamQty1
        ' 
        cmbRamQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbRamQty1.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbRamQty1.FormattingEnabled = True
        cmbRamQty1.IntegralHeight = False
        cmbRamQty1.ItemHeight = 31
        cmbRamQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbRamQty1.Location = New Point(1095, 321)
        cmbRamQty1.Margin = New Padding(2)
        cmbRamQty1.MaxDropDownItems = 4
        cmbRamQty1.Name = "cmbRamQty1"
        cmbRamQty1.Size = New Size(181, 39)
        cmbRamQty1.TabIndex = 110
        ' 
        ' Label16
        ' 
        Label16.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label16.ForeColor = Color.WhiteSmoke
        Label16.Location = New Point(11, 221)
        Label16.Margin = New Padding(2, 0, 2, 0)
        Label16.Name = "Label16"
        Label16.Size = New Size(605, 46)
        Label16.TabIndex = 45
        Label16.Text = "GPU"
        Label16.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtRAM1
        ' 
        txtRAM1.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtRAM1.Location = New Point(633, 321)
        txtRAM1.Margin = New Padding(2)
        txtRAM1.Multiline = True
        txtRAM1.Name = "txtRAM1"
        txtRAM1.Size = New Size(459, 43)
        txtRAM1.TabIndex = 106
        ' 
        ' txtRAM4
        ' 
        txtRAM4.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtRAM4.Location = New Point(633, 465)
        txtRAM4.Margin = New Padding(2)
        txtRAM4.Multiline = True
        txtRAM4.Name = "txtRAM4"
        txtRAM4.Size = New Size(459, 43)
        txtRAM4.TabIndex = 109
        ' 
        ' cmbStorageQty3
        ' 
        cmbStorageQty3.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty3.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty3.FormattingEnabled = True
        cmbStorageQty3.IntegralHeight = False
        cmbStorageQty3.ItemHeight = 31
        cmbStorageQty3.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty3.Location = New Point(1095, 181)
        cmbStorageQty3.Margin = New Padding(2)
        cmbStorageQty3.MaxDropDownItems = 4
        cmbStorageQty3.Name = "cmbStorageQty3"
        cmbStorageQty3.Size = New Size(181, 39)
        cmbStorageQty3.TabIndex = 132
        ' 
        ' txtRAM2
        ' 
        txtRAM2.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtRAM2.Location = New Point(633, 369)
        txtRAM2.Margin = New Padding(2)
        txtRAM2.Multiline = True
        txtRAM2.Name = "txtRAM2"
        txtRAM2.Size = New Size(459, 43)
        txtRAM2.TabIndex = 107
        ' 
        ' txtGPU
        ' 
        txtGPU.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtGPU.Location = New Point(11, 269)
        txtGPU.Margin = New Padding(2)
        txtGPU.Multiline = True
        txtGPU.Name = "txtGPU"
        txtGPU.Size = New Size(607, 43)
        txtGPU.TabIndex = 70
        ' 
        ' txtRAM3
        ' 
        txtRAM3.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtRAM3.Location = New Point(633, 417)
        txtRAM3.Margin = New Padding(2)
        txtRAM3.Multiline = True
        txtRAM3.Name = "txtRAM3"
        txtRAM3.Size = New Size(459, 43)
        txtRAM3.TabIndex = 108
        ' 
        ' txtPSU
        ' 
        txtPSU.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtPSU.Location = New Point(11, 361)
        txtPSU.Margin = New Padding(2)
        txtPSU.Multiline = True
        txtPSU.Name = "txtPSU"
        txtPSU.Size = New Size(607, 43)
        txtPSU.TabIndex = 69
        ' 
        ' txtChassis
        ' 
        txtChassis.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtChassis.Location = New Point(11, 453)
        txtChassis.Margin = New Padding(2)
        txtChassis.Multiline = True
        txtChassis.Name = "txtChassis"
        txtChassis.Size = New Size(607, 43)
        txtChassis.TabIndex = 53
        ' 
        ' Label12
        ' 
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.WhiteSmoke
        Label12.Location = New Point(633, 273)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(458, 46)
        Label12.TabIndex = 106
        Label12.Text = "RAM"
        Label12.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(633, 37)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(458, 46)
        Label1.TabIndex = 108
        Label1.Text = "STORAGE"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtStorage3
        ' 
        txtStorage3.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtStorage3.Location = New Point(633, 181)
        txtStorage3.Margin = New Padding(2)
        txtStorage3.Multiline = True
        txtStorage3.Name = "txtStorage3"
        txtStorage3.Size = New Size(459, 43)
        txtStorage3.TabIndex = 128
        ' 
        ' cmbStorageQty2
        ' 
        cmbStorageQty2.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty2.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty2.FormattingEnabled = True
        cmbStorageQty2.IntegralHeight = False
        cmbStorageQty2.ItemHeight = 31
        cmbStorageQty2.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty2.Location = New Point(1095, 133)
        cmbStorageQty2.Margin = New Padding(2)
        cmbStorageQty2.MaxDropDownItems = 4
        cmbStorageQty2.Name = "cmbStorageQty2"
        cmbStorageQty2.Size = New Size(181, 39)
        cmbStorageQty2.TabIndex = 131
        ' 
        ' txtStorage2
        ' 
        txtStorage2.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtStorage2.Location = New Point(633, 133)
        txtStorage2.Margin = New Padding(2)
        txtStorage2.Multiline = True
        txtStorage2.Name = "txtStorage2"
        txtStorage2.Size = New Size(459, 43)
        txtStorage2.TabIndex = 127
        ' 
        ' txtStorage1
        ' 
        txtStorage1.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtStorage1.Location = New Point(633, 85)
        txtStorage1.Margin = New Padding(2)
        txtStorage1.Multiline = True
        txtStorage1.Name = "txtStorage1"
        txtStorage1.Size = New Size(459, 43)
        txtStorage1.TabIndex = 126
        ' 
        ' txtStorage4
        ' 
        txtStorage4.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtStorage4.Location = New Point(633, 229)
        txtStorage4.Margin = New Padding(2)
        txtStorage4.Multiline = True
        txtStorage4.Name = "txtStorage4"
        txtStorage4.Size = New Size(459, 43)
        txtStorage4.TabIndex = 129
        ' 
        ' Label3
        ' 
        Label3.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.WhiteSmoke
        Label3.Location = New Point(1095, 37)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(179, 46)
        Label3.TabIndex = 109
        Label3.Text = "QUANTITY"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' cmbStorageQty1
        ' 
        cmbStorageQty1.DropDownStyle = ComboBoxStyle.DropDownList
        cmbStorageQty1.Font = New Font("Segoe UI", 17F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        cmbStorageQty1.FormattingEnabled = True
        cmbStorageQty1.IntegralHeight = False
        cmbStorageQty1.ItemHeight = 31
        cmbStorageQty1.Items.AddRange(New Object() {"N/A", "1x", "2x", "3x", "4x"})
        cmbStorageQty1.Location = New Point(1095, 85)
        cmbStorageQty1.Margin = New Padding(2)
        cmbStorageQty1.MaxDropDownItems = 4
        cmbStorageQty1.Name = "cmbStorageQty1"
        cmbStorageQty1.Size = New Size(181, 39)
        cmbStorageQty1.TabIndex = 130
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(txtMouse)
        GroupBox2.Controls.Add(txtKeyboard)
        GroupBox2.Controls.Add(txtMonitor)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(913, 694)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(653, 339)
        GroupBox2.TabIndex = 69
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' txtMouse
        ' 
        txtMouse.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtMouse.Location = New Point(11, 272)
        txtMouse.Margin = New Padding(2)
        txtMouse.Multiline = True
        txtMouse.Name = "txtMouse"
        txtMouse.Size = New Size(607, 43)
        txtMouse.TabIndex = 136
        ' 
        ' txtKeyboard
        ' 
        txtKeyboard.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtKeyboard.Location = New Point(11, 180)
        txtKeyboard.Margin = New Padding(2)
        txtKeyboard.Multiline = True
        txtKeyboard.Name = "txtKeyboard"
        txtKeyboard.Size = New Size(607, 43)
        txtKeyboard.TabIndex = 135
        ' 
        ' txtMonitor
        ' 
        txtMonitor.Font = New Font("Segoe UI", 18F, FontStyle.Italic)
        txtMonitor.Location = New Point(11, 88)
        txtMonitor.Margin = New Padding(2)
        txtMonitor.Multiline = True
        txtMonitor.Name = "txtMonitor"
        txtMonitor.Size = New Size(607, 43)
        txtMonitor.TabIndex = 134
        ' 
        ' Label6
        ' 
        Label6.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label6.ForeColor = Color.WhiteSmoke
        Label6.Location = New Point(11, 132)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(605, 46)
        Label6.TabIndex = 91
        Label6.Text = "KEYBOARD"
        Label6.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label4
        ' 
        Label4.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.WhiteSmoke
        Label4.Location = New Point(11, 224)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(605, 46)
        Label4.TabIndex = 94
        Label4.Text = "MOUSE"
        Label4.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label5
        ' 
        Label5.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label5.ForeColor = Color.WhiteSmoke
        Label5.Location = New Point(11, 40)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(605, 46)
        Label5.TabIndex = 92
        Label5.Text = "MONITOR"
        Label5.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Button6
        ' 
        Button6.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button6.Location = New Point(11, 540)
        Button6.Margin = New Padding(2)
        Button6.Name = "Button6"
        Button6.Size = New Size(223, 65)
        Button6.TabIndex = 124
        Button6.Text = "INVENTORY PAGE"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button5.Location = New Point(11, 464)
        Button5.Margin = New Padding(2)
        Button5.Name = "Button5"
        Button5.Size = New Size(223, 65)
        Button5.TabIndex = 123
        Button5.Text = "UPDATE PAGE"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button4.Location = New Point(11, 1136)
        Button4.Margin = New Padding(2)
        Button4.Name = "Button4"
        Button4.Size = New Size(223, 65)
        Button4.TabIndex = 122
        Button4.Text = "ADMIN PROFILE"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(11, 309)
        Button1.Margin = New Padding(2)
        Button1.Name = "Button1"
        Button1.Size = New Size(223, 65)
        Button1.TabIndex = 120
        Button1.Text = "DASBOARD PAGE"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' btcreate
        ' 
        btcreate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btcreate.Location = New Point(11, 387)
        btcreate.Margin = New Padding(2)
        btcreate.Name = "btcreate"
        btcreate.Size = New Size(223, 65)
        btcreate.TabIndex = 119
        btcreate.Text = "CREATE PAGE"
        btcreate.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = SystemColors.GrayText
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(11, 169)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(233, 71)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 118
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = SystemColors.GrayText
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(38, 11)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(169, 158)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 117
        PictureBox1.TabStop = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        Button2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(11, 1201)
        Button2.Margin = New Padding(2)
        Button2.Name = "Button2"
        Button2.Size = New Size(223, 65)
        Button2.TabIndex = 116
        Button2.Text = "LOG OUT"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.BackColor = SystemColors.GrayText
        Label7.Font = New Font("Calibri", 30F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.LightGray
        Label7.Location = New Point(0, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(255, 1324)
        Label7.TabIndex = 121
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Infocreate
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(2459, 1322)
        Controls.Add(Button6)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button1)
        Controls.Add(btcreate)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Button2)
        Controls.Add(Label7)
        Controls.Add(GroupBox2)
        Controls.Add(groupbox1)
        Controls.Add(Btnew)
        Margin = New Padding(2)
        Name = "Infocreate"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Infocreate"
        groupbox1.ResumeLayout(False)
        groupbox1.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Btnew As Button
    Friend WithEvents groupbox1 As GroupBox
    Friend WithEvents cmbRamQty4 As ComboBox
    Friend WithEvents txtMotherboard As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents cmbStorageQty4 As ComboBox
    Friend WithEvents Label19 As Label
    Friend WithEvents cmbRamQty3 As ComboBox
    Friend WithEvents Label14 As Label
    Friend WithEvents cmbRamQty2 As ComboBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents txtCPU As TextBox
    Friend WithEvents cmbRamQty1 As ComboBox
    Friend WithEvents Label16 As Label
    Friend WithEvents txtRAM1 As TextBox
    Friend WithEvents txtRAM4 As TextBox
    Friend WithEvents cmbStorageQty3 As ComboBox
    Friend WithEvents txtRAM2 As TextBox
    Friend WithEvents txtGPU As TextBox
    Friend WithEvents txtRAM3 As TextBox
    Friend WithEvents txtPSU As TextBox
    Friend WithEvents txtChassis As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtStorage3 As TextBox
    Friend WithEvents cmbStorageQty2 As ComboBox
    Friend WithEvents txtStorage2 As TextBox
    Friend WithEvents txtStorage1 As TextBox
    Friend WithEvents txtStorage4 As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents cmbStorageQty1 As ComboBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtMouse As TextBox
    Friend WithEvents txtKeyboard As TextBox
    Friend WithEvents txtMonitor As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Button6 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents btcreate As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Button2 As Button
    Friend WithEvents Label7 As Label
End Class
