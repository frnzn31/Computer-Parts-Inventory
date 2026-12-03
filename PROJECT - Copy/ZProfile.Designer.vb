<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZProfile
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    ''' Purpose: Cleans up form resources when the form closes. Windows Forms calls it automatically.
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    ''' Purpose: Builds the form's buttons, labels, boxes, and layout. Windows Forms calls it when the form is created.
    Private Sub InitializeComponent()
        components = New System.ComponentModel.Container()
        Panel1 = New Panel()
        PictureBox21 = New PictureBox()
        PictureBox22 = New PictureBox()
        btnDashboard = New Button()
        btnInventory = New Button()
        btnProfile = New Button()
        btnLogout = New Button()
        Panel2 = New Panel()
        lblTitle = New Label()
        gbAdministrator = New GroupBox()
        PictureBoxUser = New PictureBox()
        lblNameCaption = New Label()
        lblNameValue = New Label()
        lblUsernameCaption = New Label()
        lblUsernameValue = New Label()
        lblAdminIdCaption = New Label()
        lblAdminIdValue = New Label()
        btnUpdateProfile = New Button()
        btnCreateAdmin = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        gbAdministrator.SuspendLayout()
        CType(PictureBoxUser, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel1.Controls.Add(btnProfile)
        Panel1.Controls.Add(btnInventory)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(PictureBox22)
        Panel1.Controls.Add(PictureBox21)
        Panel1.Controls.Add(btnLogout)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1448, 57)
        Panel1.TabIndex = 0
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(8, 3)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(52, 50)
        PictureBox21.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox21.TabIndex = 0
        PictureBox21.TabStop = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(64, 8)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(121, 40)
        PictureBox22.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox22.TabIndex = 1
        PictureBox22.TabStop = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(493, 10)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(148, 37)
        btnDashboard.TabIndex = 2
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.White
        btnInventory.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(645, 10)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(148, 37)
        btnInventory.TabIndex = 3
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.LightSkyBlue
        btnProfile.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(797, 10)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(148, 37)
        btnProfile.TabIndex = 4
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1276, 8)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(148, 37)
        btnLogout.TabIndex = 5
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Silver
        Panel2.Controls.Add(btnCreateAdmin)
        Panel2.Controls.Add(btnUpdateProfile)
        Panel2.Controls.Add(gbAdministrator)
        Panel2.Controls.Add(lblTitle)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 57)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1448, 676)
        Panel2.TabIndex = 1
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 24F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblTitle.Location = New Point(44, 28)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(175, 45)
        lblTitle.TabIndex = 0
        lblTitle.Text = "My Profile"
        ' 
        ' gbAdministrator
        ' 
        gbAdministrator.BackColor = Color.Silver
        gbAdministrator.Controls.Add(lblAdminIdValue)
        gbAdministrator.Controls.Add(lblAdminIdCaption)
        gbAdministrator.Controls.Add(lblUsernameValue)
        gbAdministrator.Controls.Add(lblUsernameCaption)
        gbAdministrator.Controls.Add(lblNameValue)
        gbAdministrator.Controls.Add(lblNameCaption)
        gbAdministrator.Controls.Add(PictureBoxUser)
        gbAdministrator.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        gbAdministrator.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        gbAdministrator.Location = New Point(44, 92)
        gbAdministrator.Name = "gbAdministrator"
        gbAdministrator.Padding = New Padding(20)
        gbAdministrator.Size = New Size(940, 310)
        gbAdministrator.TabIndex = 1
        gbAdministrator.TabStop = False
        gbAdministrator.Text = "Administrator"
        ' 
        ' PictureBoxUser
        ' 
        PictureBoxUser.BackColor = Color.White
        PictureBoxUser.Image = My.Resources.Resources.user
        PictureBoxUser.Location = New Point(40, 52)
        PictureBoxUser.Name = "PictureBoxUser"
        PictureBoxUser.Size = New Size(210, 210)
        PictureBoxUser.SizeMode = PictureBoxSizeMode.Zoom
        PictureBoxUser.TabIndex = 0
        PictureBoxUser.TabStop = False
        ' 
        ' lblNameCaption
        ' 
        lblNameCaption.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblNameCaption.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblNameCaption.Location = New Point(320, 92)
        lblNameCaption.Name = "lblNameCaption"
        lblNameCaption.Size = New Size(150, 36)
        lblNameCaption.TabIndex = 1
        lblNameCaption.Text = "Name"
        lblNameCaption.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblNameValue
        ' 
        lblNameValue.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        lblNameValue.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblNameValue.Location = New Point(475, 90)
        lblNameValue.Name = "lblNameValue"
        lblNameValue.Size = New Size(390, 40)
        lblNameValue.TabIndex = 2
        lblNameValue.Text = "N/A"
        lblNameValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblUsernameCaption
        ' 
        lblUsernameCaption.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblUsernameCaption.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblUsernameCaption.Location = New Point(320, 162)
        lblUsernameCaption.Name = "lblUsernameCaption"
        lblUsernameCaption.Size = New Size(150, 36)
        lblUsernameCaption.TabIndex = 3
        lblUsernameCaption.Text = "Username"
        lblUsernameCaption.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblUsernameValue
        ' 
        lblUsernameValue.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        lblUsernameValue.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblUsernameValue.Location = New Point(475, 160)
        lblUsernameValue.Name = "lblUsernameValue"
        lblUsernameValue.Size = New Size(390, 40)
        lblUsernameValue.TabIndex = 4
        lblUsernameValue.Text = "N/A"
        lblUsernameValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAdminIdCaption
        ' 
        lblAdminIdCaption.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic)
        lblAdminIdCaption.ForeColor = Color.FromArgb(CByte(51), CByte(65), CByte(85))
        lblAdminIdCaption.Location = New Point(320, 232)
        lblAdminIdCaption.Name = "lblAdminIdCaption"
        lblAdminIdCaption.Size = New Size(150, 36)
        lblAdminIdCaption.TabIndex = 5
        lblAdminIdCaption.Text = "Admin ID:"
        lblAdminIdCaption.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAdminIdValue
        ' 
        lblAdminIdValue.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        lblAdminIdValue.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblAdminIdValue.Location = New Point(475, 230)
        lblAdminIdValue.Name = "lblAdminIdValue"
        lblAdminIdValue.Size = New Size(390, 40)
        lblAdminIdValue.TabIndex = 6
        lblAdminIdValue.Text = "N/A"
        lblAdminIdValue.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' btnUpdateProfile
        ' 
        btnUpdateProfile.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnUpdateProfile.FlatStyle = FlatStyle.Flat
        btnUpdateProfile.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        btnUpdateProfile.Location = New Point(586, 430)
        btnUpdateProfile.Name = "btnUpdateProfile"
        btnUpdateProfile.Size = New Size(190, 46)
        btnUpdateProfile.TabIndex = 2
        btnUpdateProfile.Text = "UPDATE PROFILE"
        btnUpdateProfile.UseVisualStyleBackColor = False
        ' 
        ' btnCreateAdmin
        ' 
        btnCreateAdmin.BackColor = Color.FromArgb(CByte(190), CByte(218), CByte(255))
        btnCreateAdmin.FlatStyle = FlatStyle.Flat
        btnCreateAdmin.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        btnCreateAdmin.Location = New Point(786, 430)
        btnCreateAdmin.Name = "btnCreateAdmin"
        btnCreateAdmin.Size = New Size(190, 46)
        btnCreateAdmin.TabIndex = 3
        btnCreateAdmin.Text = "CREATE ADMIN"
        btnCreateAdmin.UseVisualStyleBackColor = False
        ' 
        ' ZProfile
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Silver
        ClientSize = New Size(1448, 733)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "ZProfile"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Profile"
        Panel1.ResumeLayout(False)
        CType(PictureBox21, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox22, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        gbAdministrator.ResumeLayout(False)
        CType(PictureBoxUser, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTitle As Label
    Friend WithEvents gbAdministrator As GroupBox
    Friend WithEvents PictureBoxUser As PictureBox
    Friend WithEvents lblNameCaption As Label
    Friend WithEvents lblNameValue As Label
    Friend WithEvents lblUsernameCaption As Label
    Friend WithEvents lblUsernameValue As Label
    Friend WithEvents lblAdminIdCaption As Label
    Friend WithEvents lblAdminIdValue As Label
    Friend WithEvents btnUpdateProfile As Button
    Friend WithEvents btnCreateAdmin As Button
End Class
