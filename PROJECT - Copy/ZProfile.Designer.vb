<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZProfile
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
        Panel1 = New Panel()
        btnProfile = New Button()
        btnDashboard = New Button()
        btnInventory = New Button()
        PictureBox22 = New PictureBox()
        PictureBox21 = New PictureBox()
        btnLogout = New Button()
        Panel2 = New Panel()
        btnSave = New Button()
        GroupBox3 = New GroupBox()
        Label8 = New Label()
        txtNewusername = New TextBox()
        Label9 = New Label()
        txtOldusername = New TextBox()
        GroupBox2 = New GroupBox()
        cbShowpassword2 = New CheckBox()
        cbShowpassword1 = New CheckBox()
        Label7 = New Label()
        txtNewpassword = New TextBox()
        Label6 = New Label()
        txtOldpassword = New TextBox()
        GroupBox1 = New GroupBox()
        lblIDNumber = New Label()
        lblRole = New Label()
        Label5 = New Label()
        txtLastname = New TextBox()
        Label1 = New Label()
        Label4 = New Label()
        txtMiddlename = New TextBox()
        txtFirstname = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel1.Controls.Add(btnProfile)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(btnInventory)
        Panel1.Controls.Add(PictureBox22)
        Panel1.Controls.Add(PictureBox21)
        Panel1.Controls.Add(btnLogout)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1447, 57)
        Panel1.TabIndex = 3
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.LightSkyBlue
        btnProfile.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(799, 10)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(148, 37)
        btnProfile.TabIndex = 17
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(495, 10)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(148, 37)
        btnDashboard.TabIndex = 16
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.White
        btnInventory.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(647, 10)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(148, 37)
        btnInventory.TabIndex = 15
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(64, 8)
        PictureBox22.Margin = New Padding(2)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(121, 40)
        PictureBox22.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox22.TabIndex = 14
        PictureBox22.TabStop = False
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(8, 3)
        PictureBox21.Margin = New Padding(2)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(52, 50)
        PictureBox21.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox21.TabIndex = 13
        PictureBox21.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1276, 8)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(148, 37)
        btnLogout.TabIndex = 2
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Silver
        Panel2.Controls.Add(btnSave)
        Panel2.Controls.Add(GroupBox3)
        Panel2.Controls.Add(GroupBox2)
        Panel2.Controls.Add(GroupBox1)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 57)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1447, 726)
        Panel2.TabIndex = 4
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnSave.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnSave.Location = New Point(605, 675)
        btnSave.Margin = New Padding(2)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(170, 37)
        btnSave.TabIndex = 18
        btnSave.Text = "SAVE"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(txtNewusername)
        GroupBox3.Controls.Add(Label9)
        GroupBox3.Controls.Add(txtOldusername)
        GroupBox3.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox3.Location = New Point(186, 353)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Padding = New Padding(2)
        GroupBox3.Size = New Size(1065, 147)
        GroupBox3.TabIndex = 33
        GroupBox3.TabStop = False
        GroupBox3.Text = "USERNAME"
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.DodgerBlue
        Label8.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label8.Location = New Point(189, 89)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(283, 41)
        Label8.TabIndex = 30
        Label8.Text = "NEW USERNAME"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtNewusername
        ' 
        txtNewusername.Font = New Font("Segoe UI", 18F)
        txtNewusername.Location = New Point(537, 89)
        txtNewusername.Margin = New Padding(2)
        txtNewusername.Multiline = True
        txtNewusername.Name = "txtNewusername"
        txtNewusername.Size = New Size(329, 43)
        txtNewusername.TabIndex = 29
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.DodgerBlue
        Label9.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label9.Location = New Point(189, 43)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(283, 41)
        Label9.TabIndex = 28
        Label9.Text = "CURRENT USERNAME"
        Label9.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtOldusername
        ' 
        txtOldusername.Font = New Font("Segoe UI", 18F)
        txtOldusername.Location = New Point(537, 43)
        txtOldusername.Margin = New Padding(2)
        txtOldusername.Multiline = True
        txtOldusername.Name = "txtOldusername"
        txtOldusername.Size = New Size(329, 43)
        txtOldusername.TabIndex = 27
        ' 
        ' GroupBox2
        ' 
        GroupBox2.Controls.Add(cbShowpassword2)
        GroupBox2.Controls.Add(cbShowpassword1)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtNewpassword)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(txtOldpassword)
        GroupBox2.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox2.Location = New Point(186, 503)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Padding = New Padding(2)
        GroupBox2.Size = New Size(1065, 147)
        GroupBox2.TabIndex = 1
        GroupBox2.TabStop = False
        GroupBox2.Text = "PASSWORD"
        ' 
        ' cbShowpassword2
        ' 
        cbShowpassword2.Font = New Font("Verdana", 12F)
        cbShowpassword2.ForeColor = Color.WhiteSmoke
        cbShowpassword2.Location = New Point(879, 99)
        cbShowpassword2.Margin = New Padding(1)
        cbShowpassword2.Name = "cbShowpassword2"
        cbShowpassword2.Size = New Size(171, 22)
        cbShowpassword2.TabIndex = 32
        cbShowpassword2.Text = "Show password"
        cbShowpassword2.UseVisualStyleBackColor = True
        ' 
        ' cbShowpassword1
        ' 
        cbShowpassword1.Font = New Font("Verdana", 12F)
        cbShowpassword1.ForeColor = Color.WhiteSmoke
        cbShowpassword1.Location = New Point(879, 54)
        cbShowpassword1.Margin = New Padding(1)
        cbShowpassword1.Name = "cbShowpassword1"
        cbShowpassword1.Size = New Size(171, 22)
        cbShowpassword1.TabIndex = 31
        cbShowpassword1.Text = "Show password"
        cbShowpassword1.UseVisualStyleBackColor = True
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.DodgerBlue
        Label7.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(189, 89)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(283, 41)
        Label7.TabIndex = 30
        Label7.Text = "NEW PASSWORD"
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtNewpassword
        ' 
        txtNewpassword.Font = New Font("Segoe UI", 18F)
        txtNewpassword.Location = New Point(537, 89)
        txtNewpassword.Margin = New Padding(2)
        txtNewpassword.Multiline = True
        txtNewpassword.Name = "txtNewpassword"
        txtNewpassword.Size = New Size(329, 43)
        txtNewpassword.TabIndex = 29
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.DodgerBlue
        Label6.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label6.Location = New Point(189, 43)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(283, 41)
        Label6.TabIndex = 28
        Label6.Text = "CURRENT PASSWORD"
        Label6.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtOldpassword
        ' 
        txtOldpassword.Font = New Font("Segoe UI", 18F)
        txtOldpassword.Location = New Point(537, 43)
        txtOldpassword.Margin = New Padding(2)
        txtOldpassword.Multiline = True
        txtOldpassword.Name = "txtOldpassword"
        txtOldpassword.Size = New Size(329, 43)
        txtOldpassword.TabIndex = 27
        ' 
        ' GroupBox1
        ' 
        GroupBox1.Controls.Add(lblIDNumber)
        GroupBox1.Controls.Add(lblRole)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(txtLastname)
        GroupBox1.Controls.Add(Label1)
        GroupBox1.Controls.Add(Label4)
        GroupBox1.Controls.Add(txtMiddlename)
        GroupBox1.Controls.Add(txtFirstname)
        GroupBox1.Controls.Add(Label3)
        GroupBox1.Controls.Add(Label2)
        GroupBox1.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox1.Location = New Point(186, 11)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Padding = New Padding(2)
        GroupBox1.Size = New Size(1065, 337)
        GroupBox1.TabIndex = 0
        GroupBox1.TabStop = False
        GroupBox1.Text = "INFORMATION"
        ' 
        ' lblIDNumber
        ' 
        lblIDNumber.BackColor = SystemColors.Window
        lblIDNumber.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        lblIDNumber.Location = New Point(538, 110)
        lblIDNumber.Margin = New Padding(2, 0, 2, 0)
        lblIDNumber.Name = "lblIDNumber"
        lblIDNumber.Size = New Size(327, 41)
        lblIDNumber.TabIndex = 28
        lblIDNumber.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblRole
        ' 
        lblRole.BackColor = SystemColors.Window
        lblRole.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        lblRole.Location = New Point(538, 65)
        lblRole.Margin = New Padding(2, 0, 2, 0)
        lblRole.Name = "lblRole"
        lblRole.Size = New Size(327, 41)
        lblRole.TabIndex = 27
        lblRole.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.DodgerBlue
        Label5.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(196, 244)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(283, 41)
        Label5.TabIndex = 26
        Label5.Text = "LAST NAME"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtLastname
        ' 
        txtLastname.Font = New Font("Segoe UI", 18F)
        txtLastname.Location = New Point(538, 244)
        txtLastname.Margin = New Padding(2)
        txtLastname.Multiline = True
        txtLastname.Name = "txtLastname"
        txtLastname.Size = New Size(328, 42)
        txtLastname.TabIndex = 25
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.DodgerBlue
        Label1.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(196, 65)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(283, 41)
        Label1.TabIndex = 17
        Label1.Text = "ROLE"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.DodgerBlue
        Label4.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(196, 199)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(283, 41)
        Label4.TabIndex = 24
        Label4.Text = "MIDDLE NAME"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtMiddlename
        ' 
        txtMiddlename.Font = New Font("Segoe UI", 18F)
        txtMiddlename.Location = New Point(538, 199)
        txtMiddlename.Margin = New Padding(2)
        txtMiddlename.Multiline = True
        txtMiddlename.Name = "txtMiddlename"
        txtMiddlename.Size = New Size(328, 42)
        txtMiddlename.TabIndex = 23
        ' 
        ' txtFirstname
        ' 
        txtFirstname.Font = New Font("Segoe UI", 18F)
        txtFirstname.Location = New Point(538, 155)
        txtFirstname.Margin = New Padding(2)
        txtFirstname.Multiline = True
        txtFirstname.Name = "txtFirstname"
        txtFirstname.Size = New Size(328, 42)
        txtFirstname.TabIndex = 20
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.DodgerBlue
        Label3.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(196, 155)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(283, 41)
        Label3.TabIndex = 22
        Label3.Text = "FIRST NAME"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.DodgerBlue
        Label2.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(196, 110)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(283, 41)
        Label2.TabIndex = 21
        Label2.Text = "ID NUMBER"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ZProfile
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1447, 783)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        MaximumSize = New Size(1454, 903)
        MinimumSize = New Size(1279, 687)
        Name = "ZProfile"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZProfile"
        Panel1.ResumeLayout(False)
        CType(PictureBox22, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox3.PerformLayout()
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        GroupBox1.ResumeLayout(False)
        GroupBox1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtLastname As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtMiddlename As TextBox
    Friend WithEvents txtFirstname As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents txtOldpassword As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtNewpassword As TextBox
    Friend WithEvents cbShowpassword2 As CheckBox
    Friend WithEvents cbShowpassword1 As CheckBox
    Friend WithEvents lblIDNumber As Label
    Friend WithEvents lblRole As Label
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNewusername As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtOldusername As TextBox
    Friend WithEvents btnSave As Button
End Class
