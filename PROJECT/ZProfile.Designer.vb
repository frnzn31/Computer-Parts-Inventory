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
        cardProfile = New Panel()
        btnSave = New Button()
        GroupBox3 = New Panel()
        lblUserTitle = New Label()
        Label8 = New Label()
        txtNewusername = New TextBox()
        Label9 = New Label()
        txtOldusername = New TextBox()
        GroupBox2 = New Panel()
        lblPassTitle = New Label()
        cbShowpassword2 = New CheckBox()
        cbShowpassword1 = New CheckBox()
        Label7 = New Label()
        txtNewpassword = New TextBox()
        Label6 = New Label()
        txtOldpassword = New TextBox()
        GroupBox1 = New Panel()
        lblInfoTitle = New Label()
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
        cardProfile.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(5, 10, 28)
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
        Panel1.Size = New Size(1448, 56)
        Panel1.TabIndex = 3
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.FromArgb(179, 221, 255)
        btnProfile.FlatStyle = FlatStyle.Flat
        btnProfile.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(786, 12)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(108, 32)
        btnProfile.TabIndex = 17
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(554, 12)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(108, 32)
        btnDashboard.TabIndex = 16
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.White
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(670, 12)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(108, 32)
        btnInventory.TabIndex = 15
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(58, 11)
        PictureBox22.Margin = New Padding(2)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(112, 34)
        PictureBox22.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox22.TabIndex = 14
        PictureBox22.TabStop = False
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(12, 9)
        PictureBox21.Margin = New Padding(2)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(38, 38)
        PictureBox21.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox21.TabIndex = 13
        PictureBox21.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(249, 200, 200)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1336, 12)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(98, 32)
        btnLogout.TabIndex = 2
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(8, 13, 36)
        Panel2.Controls.Add(cardProfile)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 56)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1448, 677)
        Panel2.TabIndex = 4
        ' 
        ' cardProfile
        ' 
        cardProfile.BackColor = Color.FromArgb(190, 195, 200)
        cardProfile.Controls.Add(btnSave)
        cardProfile.Controls.Add(GroupBox3)
        cardProfile.Controls.Add(GroupBox2)
        cardProfile.Controls.Add(GroupBox1)
        cardProfile.Location = New Point(264, 34)
        cardProfile.Name = "cardProfile"
        cardProfile.Size = New Size(920, 608)
        cardProfile.TabIndex = 0
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(182, 246, 184)
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnSave.Location = New Point(410, 542)
        btnSave.Margin = New Padding(2)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(100, 36)
        btnSave.TabIndex = 18
        btnSave.Text = "SAVE"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' GroupBox3
        ' 
        GroupBox3.BackColor = Color.Transparent
        GroupBox3.Controls.Add(lblUserTitle)
        GroupBox3.Controls.Add(Label8)
        GroupBox3.Controls.Add(txtNewusername)
        GroupBox3.Controls.Add(Label9)
        GroupBox3.Controls.Add(txtOldusername)
        GroupBox3.Location = New Point(20, 252)
        GroupBox3.Margin = New Padding(2)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(880, 126)
        GroupBox3.TabIndex = 33
        ' 
        ' lblUserTitle
        ' 
        lblUserTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblUserTitle.Location = New Point(14, 10)
        lblUserTitle.Name = "lblUserTitle"
        lblUserTitle.Size = New Size(160, 22)
        lblUserTitle.TabIndex = 31
        lblUserTitle.Text = "USERNAME"
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.FromArgb(24, 134, 240)
        Label8.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label8.ForeColor = Color.White
        Label8.Location = New Point(230, 78)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(130, 26)
        Label8.TabIndex = 30
        Label8.Text = "NEW USERNAME"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtNewusername
        ' 
        txtNewusername.BorderStyle = BorderStyle.FixedSingle
        txtNewusername.Font = New Font("Segoe UI", 10F)
        txtNewusername.Location = New Point(362, 78)
        txtNewusername.Margin = New Padding(2)
        txtNewusername.Name = "txtNewusername"
        txtNewusername.PlaceholderText = "Enter new username"
        txtNewusername.Size = New Size(270, 25)
        txtNewusername.TabIndex = 29
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.FromArgb(24, 134, 240)
        Label9.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label9.ForeColor = Color.White
        Label9.Location = New Point(230, 44)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(130, 26)
        Label9.TabIndex = 28
        Label9.Text = "CURRENT USERNAME"
        Label9.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtOldusername
        ' 
        txtOldusername.BorderStyle = BorderStyle.FixedSingle
        txtOldusername.Font = New Font("Segoe UI", 10F)
        txtOldusername.Location = New Point(362, 44)
        txtOldusername.Margin = New Padding(2)
        txtOldusername.Name = "txtOldusername"
        txtOldusername.Size = New Size(270, 25)
        txtOldusername.TabIndex = 27
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.Transparent
        GroupBox2.Controls.Add(lblPassTitle)
        GroupBox2.Controls.Add(cbShowpassword2)
        GroupBox2.Controls.Add(cbShowpassword1)
        GroupBox2.Controls.Add(Label7)
        GroupBox2.Controls.Add(txtNewpassword)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(txtOldpassword)
        GroupBox2.Location = New Point(20, 390)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(880, 126)
        GroupBox2.TabIndex = 1
        ' 
        ' lblPassTitle
        ' 
        lblPassTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblPassTitle.Location = New Point(14, 10)
        lblPassTitle.Name = "lblPassTitle"
        lblPassTitle.Size = New Size(160, 22)
        lblPassTitle.TabIndex = 33
        lblPassTitle.Text = "PASSWORD"
        ' 
        ' cbShowpassword2
        ' 
        cbShowpassword2.BackColor = Color.Transparent
        cbShowpassword2.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        cbShowpassword2.ForeColor = Color.Black
        cbShowpassword2.Location = New Point(644, 80)
        cbShowpassword2.Margin = New Padding(1)
        cbShowpassword2.Name = "cbShowpassword2"
        cbShowpassword2.Size = New Size(135, 22)
        cbShowpassword2.TabIndex = 32
        cbShowpassword2.Text = "Show password"
        cbShowpassword2.UseVisualStyleBackColor = False
        ' 
        ' cbShowpassword1
        ' 
        cbShowpassword1.BackColor = Color.Transparent
        cbShowpassword1.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        cbShowpassword1.ForeColor = Color.Black
        cbShowpassword1.Location = New Point(644, 46)
        cbShowpassword1.Margin = New Padding(1)
        cbShowpassword1.Name = "cbShowpassword1"
        cbShowpassword1.Size = New Size(135, 22)
        cbShowpassword1.TabIndex = 31
        cbShowpassword1.Text = "Show password"
        cbShowpassword1.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.FromArgb(24, 134, 240)
        Label7.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(230, 78)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(130, 26)
        Label7.TabIndex = 30
        Label7.Text = "NEW PASSWORD"
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtNewpassword
        ' 
        txtNewpassword.BorderStyle = BorderStyle.FixedSingle
        txtNewpassword.Font = New Font("Segoe UI", 10F)
        txtNewpassword.Location = New Point(362, 78)
        txtNewpassword.Margin = New Padding(2)
        txtNewpassword.Name = "txtNewpassword"
        txtNewpassword.PlaceholderText = "Enter new password"
        txtNewpassword.Size = New Size(270, 25)
        txtNewpassword.TabIndex = 29
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.FromArgb(24, 134, 240)
        Label6.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(230, 44)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(130, 26)
        Label6.TabIndex = 28
        Label6.Text = "CURRENT PASSWORD"
        Label6.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtOldpassword
        ' 
        txtOldpassword.BorderStyle = BorderStyle.FixedSingle
        txtOldpassword.Font = New Font("Segoe UI", 10F)
        txtOldpassword.Location = New Point(362, 44)
        txtOldpassword.Margin = New Padding(2)
        txtOldpassword.Name = "txtOldpassword"
        txtOldpassword.Size = New Size(270, 25)
        txtOldpassword.TabIndex = 27
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.Transparent
        GroupBox1.Controls.Add(lblInfoTitle)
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
        GroupBox1.Location = New Point(20, 18)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(880, 222)
        GroupBox1.TabIndex = 0
        ' 
        ' lblInfoTitle
        ' 
        lblInfoTitle.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblInfoTitle.Location = New Point(14, 10)
        lblInfoTitle.Name = "lblInfoTitle"
        lblInfoTitle.Size = New Size(160, 22)
        lblInfoTitle.TabIndex = 29
        lblInfoTitle.Text = "INFORMATION"
        ' 
        ' lblIDNumber
        ' 
        lblIDNumber.BackColor = Color.White
        lblIDNumber.BorderStyle = BorderStyle.FixedSingle
        lblIDNumber.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblIDNumber.Location = New Point(362, 78)
        lblIDNumber.Margin = New Padding(2, 0, 2, 0)
        lblIDNumber.Name = "lblIDNumber"
        lblIDNumber.Padding = New Padding(6, 0, 0, 0)
        lblIDNumber.Size = New Size(270, 26)
        lblIDNumber.TabIndex = 28
        lblIDNumber.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRole
        ' 
        lblRole.BackColor = Color.White
        lblRole.BorderStyle = BorderStyle.FixedSingle
        lblRole.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        lblRole.Location = New Point(362, 44)
        lblRole.Margin = New Padding(2, 0, 2, 0)
        lblRole.Name = "lblRole"
        lblRole.Padding = New Padding(6, 0, 0, 0)
        lblRole.Size = New Size(270, 26)
        lblRole.TabIndex = 27
        lblRole.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.FromArgb(24, 134, 240)
        Label5.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(230, 180)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(130, 26)
        Label5.TabIndex = 26
        Label5.Text = "LAST NAME"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtLastname
        ' 
        txtLastname.BorderStyle = BorderStyle.FixedSingle
        txtLastname.Font = New Font("Segoe UI", 10F)
        txtLastname.Location = New Point(362, 180)
        txtLastname.Margin = New Padding(2)
        txtLastname.Name = "txtLastname"
        txtLastname.Size = New Size(270, 25)
        txtLastname.TabIndex = 25
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.FromArgb(24, 134, 240)
        Label1.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(230, 44)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(130, 26)
        Label1.TabIndex = 17
        Label1.Text = "ROLE"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.FromArgb(24, 134, 240)
        Label4.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(230, 146)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(130, 26)
        Label4.TabIndex = 24
        Label4.Text = "MIDDLE NAME"
        Label4.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtMiddlename
        ' 
        txtMiddlename.BorderStyle = BorderStyle.FixedSingle
        txtMiddlename.Font = New Font("Segoe UI", 10F)
        txtMiddlename.Location = New Point(362, 146)
        txtMiddlename.Margin = New Padding(2)
        txtMiddlename.Name = "txtMiddlename"
        txtMiddlename.Size = New Size(270, 25)
        txtMiddlename.TabIndex = 23
        ' 
        ' txtFirstname
        ' 
        txtFirstname.BorderStyle = BorderStyle.FixedSingle
        txtFirstname.Font = New Font("Segoe UI", 10F)
        txtFirstname.Location = New Point(362, 112)
        txtFirstname.Margin = New Padding(2)
        txtFirstname.Name = "txtFirstname"
        txtFirstname.Size = New Size(270, 25)
        txtFirstname.TabIndex = 20
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.FromArgb(24, 134, 240)
        Label3.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(230, 112)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(130, 26)
        Label3.TabIndex = 22
        Label3.Text = "FIRST NAME"
        Label3.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.FromArgb(24, 134, 240)
        Label2.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold Or FontStyle.Italic)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(230, 78)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(130, 26)
        Label2.TabIndex = 21
        Label2.Text = "ID NUMBER"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ZProfile
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1448, 733)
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
        cardProfile.ResumeLayout(False)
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
    Friend WithEvents cardProfile As Panel
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents GroupBox2 As Panel
    Friend WithEvents GroupBox1 As Panel
    Friend WithEvents lblInfoTitle As Label
    Friend WithEvents lblUserTitle As Label
    Friend WithEvents lblPassTitle As Label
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
    Friend WithEvents GroupBox3 As Panel
    Friend WithEvents Label8 As Label
    Friend WithEvents txtNewusername As TextBox
    Friend WithEvents Label9 As Label
    Friend WithEvents txtOldusername As TextBox
    Friend WithEvents btnSave As Button
End Class
