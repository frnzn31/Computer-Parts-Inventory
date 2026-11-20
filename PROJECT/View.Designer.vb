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
        ListBox1 = New ListBox()
        ComboBox1 = New ComboBox()
        Label7 = New Label()
        Label6 = New Label()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label16 = New Label()
        groupbox1 = New GroupBox()
        Label9 = New Label()
        Label10 = New Label()
        Label22 = New Label()
        Label23 = New Label()
        Label24 = New Label()
        Label25 = New Label()
        Label26 = New Label()
        Label27 = New Label()
        Label28 = New Label()
        Label29 = New Label()
        Label30 = New Label()
        Label31 = New Label()
        Label1 = New Label()
        Label8 = New Label()
        Label15 = New Label()
        Label17 = New Label()
        Label21 = New Label()
        Label18 = New Label()
        Label20 = New Label()
        Label19 = New Label()
        Button3 = New Button()
        GroupBox2 = New GroupBox()
        Label11 = New Label()
        Label35 = New Label()
        Label36 = New Label()
        Label32 = New Label()
        Label34 = New Label()
        Label33 = New Label()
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
        ' ListBox1
        ' 
        ListBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ListBox1.FormattingEnabled = True
        ListBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ListBox1.Location = New Point(65, 288)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(259, 110)
        ListBox1.TabIndex = 37
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ComboBox1.Location = New Point(65, 419)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(259, 114)
        ComboBox1.TabIndex = 36
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.WhiteSmoke
        Label7.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(16, 494)
        Label7.Name = "Label7"
        Label7.Size = New Size(744, 54)
        Label7.TabIndex = 31
        Label7.Text = "PSU"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.WhiteSmoke
        Label6.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(16, 371)
        Label6.Name = "Label6"
        Label6.Size = New Size(744, 54)
        Label6.TabIndex = 30
        Label6.Text = "GPU"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.WhiteSmoke
        Label5.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(930, 443)
        Label5.Name = "Label5"
        Label5.Size = New Size(569, 54)
        Label5.TabIndex = 29
        Label5.Text = "RAM"
        Label5.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.WhiteSmoke
        Label4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(16, 248)
        Label4.Name = "Label4"
        Label4.Size = New Size(744, 54)
        Label4.TabIndex = 28
        Label4.Text = "CPU"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.WhiteSmoke
        Label3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(16, 125)
        Label3.Name = "Label3"
        Label3.Size = New Size(744, 54)
        Label3.TabIndex = 27
        Label3.Text = "MOTHER BOARD"
        Label3.TextAlign = ContentAlignment.MiddleLeft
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
        ' Label12
        ' 
        Label12.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label12.ForeColor = Color.WhiteSmoke
        Label12.Location = New Point(930, 374)
        Label12.Name = "Label12"
        Label12.Size = New Size(569, 69)
        Label12.TabIndex = 41
        Label12.Text = "RAM"
        Label12.TextAlign = ContentAlignment.BottomLeft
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
        groupbox1.Controls.Add(Label9)
        groupbox1.Controls.Add(Label10)
        groupbox1.Controls.Add(Label22)
        groupbox1.Controls.Add(Label3)
        groupbox1.Controls.Add(Label23)
        groupbox1.Controls.Add(Label16)
        groupbox1.Controls.Add(Label24)
        groupbox1.Controls.Add(Label4)
        groupbox1.Controls.Add(Label25)
        groupbox1.Controls.Add(Label14)
        groupbox1.Controls.Add(Label26)
        groupbox1.Controls.Add(Label2)
        groupbox1.Controls.Add(Label27)
        groupbox1.Controls.Add(Label13)
        groupbox1.Controls.Add(Label28)
        groupbox1.Controls.Add(Label6)
        groupbox1.Controls.Add(Label29)
        groupbox1.Controls.Add(Label7)
        groupbox1.Controls.Add(Label30)
        groupbox1.Controls.Add(Label31)
        groupbox1.Controls.Add(Label12)
        groupbox1.Controls.Add(Label1)
        groupbox1.Controls.Add(Label5)
        groupbox1.Controls.Add(Label8)
        groupbox1.Controls.Add(Label15)
        groupbox1.Controls.Add(Label17)
        groupbox1.Controls.Add(Label21)
        groupbox1.Controls.Add(Label18)
        groupbox1.Controls.Add(Label20)
        groupbox1.Controls.Add(Label19)
        groupbox1.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        groupbox1.ForeColor = Color.WhiteSmoke
        groupbox1.Location = New Point(486, 24)
        groupbox1.Name = "groupbox1"
        groupbox1.Size = New Size(1833, 730)
        groupbox1.TabIndex = 46
        groupbox1.TabStop = False
        groupbox1.Text = "SYSTEM UNIT"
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
        ' Label10
        ' 
        Label10.BackColor = Color.WhiteSmoke
        Label10.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(16, 617)
        Label10.Name = "Label10"
        Label10.Size = New Size(744, 54)
        Label10.TabIndex = 67
        Label10.Text = "CHASSIS"
        Label10.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label22
        ' 
        Label22.BackColor = Color.WhiteSmoke
        Label22.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label22.ForeColor = Color.Black
        Label22.Location = New Point(1505, 320)
        Label22.Name = "Label22"
        Label22.Size = New Size(269, 54)
        Label22.TabIndex = 66
        Label22.Text = "STORAGE"
        Label22.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label23
        ' 
        Label23.BackColor = Color.WhiteSmoke
        Label23.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label23.ForeColor = Color.Black
        Label23.Location = New Point(1505, 255)
        Label23.Name = "Label23"
        Label23.Size = New Size(269, 54)
        Label23.TabIndex = 65
        Label23.Text = "STORAGE"
        Label23.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label24
        ' 
        Label24.BackColor = Color.WhiteSmoke
        Label24.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label24.ForeColor = Color.Black
        Label24.Location = New Point(1505, 190)
        Label24.Name = "Label24"
        Label24.Size = New Size(269, 54)
        Label24.TabIndex = 64
        Label24.Text = "STORAGE"
        Label24.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label25
        ' 
        Label25.BackColor = Color.WhiteSmoke
        Label25.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label25.ForeColor = Color.Black
        Label25.Location = New Point(1505, 125)
        Label25.Name = "Label25"
        Label25.Size = New Size(269, 54)
        Label25.TabIndex = 62
        Label25.Text = "STORAGE"
        Label25.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label26
        ' 
        Label26.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label26.ForeColor = Color.WhiteSmoke
        Label26.Location = New Point(1505, 56)
        Label26.Name = "Label26"
        Label26.Size = New Size(226, 69)
        Label26.TabIndex = 63
        Label26.Text = "QUANTITY"
        Label26.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label27
        ' 
        Label27.BackColor = Color.WhiteSmoke
        Label27.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label27.ForeColor = Color.Black
        Label27.Location = New Point(930, 320)
        Label27.Name = "Label27"
        Label27.Size = New Size(569, 54)
        Label27.TabIndex = 61
        Label27.Text = "STORAGE"
        Label27.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label28
        ' 
        Label28.BackColor = Color.WhiteSmoke
        Label28.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label28.ForeColor = Color.Black
        Label28.Location = New Point(930, 255)
        Label28.Name = "Label28"
        Label28.Size = New Size(569, 54)
        Label28.TabIndex = 60
        Label28.Text = "STORAGE"
        Label28.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label29
        ' 
        Label29.BackColor = Color.WhiteSmoke
        Label29.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label29.ForeColor = Color.Black
        Label29.Location = New Point(930, 190)
        Label29.Name = "Label29"
        Label29.Size = New Size(569, 54)
        Label29.TabIndex = 59
        Label29.Text = "STORAGE"
        Label29.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label30
        ' 
        Label30.BackColor = Color.WhiteSmoke
        Label30.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label30.ForeColor = Color.Black
        Label30.Location = New Point(930, 125)
        Label30.Name = "Label30"
        Label30.Size = New Size(569, 54)
        Label30.TabIndex = 57
        Label30.Text = "STORAGE"
        Label30.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label31
        ' 
        Label31.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label31.ForeColor = Color.WhiteSmoke
        Label31.Location = New Point(930, 56)
        Label31.Name = "Label31"
        Label31.Size = New Size(569, 69)
        Label31.TabIndex = 58
        Label31.Text = "STORAGE"
        Label31.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.WhiteSmoke
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(1505, 638)
        Label1.Name = "Label1"
        Label1.Size = New Size(269, 54)
        Label1.TabIndex = 56
        Label1.Text = "RAM"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.WhiteSmoke
        Label8.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(1505, 573)
        Label8.Name = "Label8"
        Label8.Size = New Size(269, 54)
        Label8.TabIndex = 55
        Label8.Text = "RAM"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label15
        ' 
        Label15.BackColor = Color.WhiteSmoke
        Label15.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label15.ForeColor = Color.Black
        Label15.Location = New Point(930, 508)
        Label15.Name = "Label15"
        Label15.Size = New Size(569, 54)
        Label15.TabIndex = 47
        Label15.Text = "RAM"
        Label15.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label17
        ' 
        Label17.BackColor = Color.WhiteSmoke
        Label17.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label17.ForeColor = Color.Black
        Label17.Location = New Point(1505, 508)
        Label17.Name = "Label17"
        Label17.Size = New Size(269, 54)
        Label17.TabIndex = 54
        Label17.Text = "RAM"
        Label17.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label21
        ' 
        Label21.BackColor = Color.WhiteSmoke
        Label21.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label21.ForeColor = Color.Black
        Label21.Location = New Point(930, 573)
        Label21.Name = "Label21"
        Label21.Size = New Size(569, 54)
        Label21.TabIndex = 50
        Label21.Text = "RAM"
        Label21.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label18
        ' 
        Label18.BackColor = Color.WhiteSmoke
        Label18.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label18.ForeColor = Color.Black
        Label18.Location = New Point(1505, 443)
        Label18.Name = "Label18"
        Label18.Size = New Size(269, 54)
        Label18.TabIndex = 52
        Label18.Text = "RAM"
        Label18.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label20
        ' 
        Label20.BackColor = Color.WhiteSmoke
        Label20.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label20.ForeColor = Color.Black
        Label20.Location = New Point(930, 638)
        Label20.Name = "Label20"
        Label20.Size = New Size(569, 54)
        Label20.TabIndex = 51
        Label20.Text = "RAM"
        Label20.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label19
        ' 
        Label19.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label19.ForeColor = Color.WhiteSmoke
        Label19.Location = New Point(1505, 374)
        Label19.Name = "Label19"
        Label19.Size = New Size(226, 69)
        Label19.TabIndex = 53
        Label19.Text = "QUANTITY"
        Label19.TextAlign = ContentAlignment.BottomLeft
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
        GroupBox2.Controls.Add(Label11)
        GroupBox2.Controls.Add(Label35)
        GroupBox2.Controls.Add(Label36)
        GroupBox2.Controls.Add(Label32)
        GroupBox2.Controls.Add(Label34)
        GroupBox2.Controls.Add(Label33)
        GroupBox2.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        GroupBox2.ForeColor = Color.WhiteSmoke
        GroupBox2.Location = New Point(486, 782)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(1018, 449)
        GroupBox2.TabIndex = 48
        GroupBox2.TabStop = False
        GroupBox2.Text = "PHERIPHERIALS"
        ' 
        ' Label11
        ' 
        Label11.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label11.ForeColor = Color.WhiteSmoke
        Label11.Location = New Point(33, 303)
        Label11.Name = "Label11"
        Label11.Size = New Size(744, 69)
        Label11.TabIndex = 74
        Label11.Text = "PSU"
        Label11.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label35
        ' 
        Label35.BackColor = Color.WhiteSmoke
        Label35.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label35.ForeColor = Color.Black
        Label35.Location = New Point(33, 126)
        Label35.Name = "Label35"
        Label35.Size = New Size(744, 54)
        Label35.TabIndex = 69
        Label35.Text = "GPU"
        Label35.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label36
        ' 
        Label36.BackColor = Color.WhiteSmoke
        Label36.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label36.ForeColor = Color.Black
        Label36.Location = New Point(33, 249)
        Label36.Name = "Label36"
        Label36.Size = New Size(744, 54)
        Label36.TabIndex = 70
        Label36.Text = "PSU"
        Label36.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label32
        ' 
        Label32.BackColor = Color.WhiteSmoke
        Label32.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label32.ForeColor = Color.Black
        Label32.Location = New Point(33, 372)
        Label32.Name = "Label32"
        Label32.Size = New Size(744, 54)
        Label32.TabIndex = 73
        Label32.Text = "PSU"
        Label32.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label34
        ' 
        Label34.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label34.ForeColor = Color.WhiteSmoke
        Label34.Location = New Point(33, 180)
        Label34.Name = "Label34"
        Label34.Size = New Size(744, 69)
        Label34.TabIndex = 71
        Label34.Text = "PSU"
        Label34.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label33
        ' 
        Label33.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        Label33.ForeColor = Color.WhiteSmoke
        Label33.Location = New Point(33, 57)
        Label33.Name = "Label33"
        Label33.Size = New Size(744, 69)
        Label33.TabIndex = 72
        Label33.Text = "GPU"
        Label33.TextAlign = ContentAlignment.BottomLeft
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
        Controls.Add(ListBox1)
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

    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label7 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents groupbox1 As GroupBox
    Friend WithEvents Label15 As Label
    Friend WithEvents Label20 As Label
    Friend WithEvents Label21 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label17 As Label
    Friend WithEvents Label18 As Label
    Friend WithEvents Label19 As Label
    Friend WithEvents Label22 As Label
    Friend WithEvents Label23 As Label
    Friend WithEvents Label24 As Label
    Friend WithEvents Label25 As Label
    Friend WithEvents Label26 As Label
    Friend WithEvents Label27 As Label
    Friend WithEvents Label28 As Label
    Friend WithEvents Label29 As Label
    Friend WithEvents Label30 As Label
    Friend WithEvents Label31 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents Label11 As Label
    Friend WithEvents Label35 As Label
    Friend WithEvents Label36 As Label
    Friend WithEvents Label32 As Label
    Friend WithEvents Label34 As Label
    Friend WithEvents Label33 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btcreate As Button
    Friend WithEvents btupdate As Button
End Class
