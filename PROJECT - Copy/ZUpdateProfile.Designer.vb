<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZUpdateProfile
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
        lblTitle = New Label()
        gbProfile = New GroupBox()
        lblFirstName = New Label()
        txtFirstName = New TextBox()
        lblMiddleName = New Label()
        txtMiddleName = New TextBox()
        lblLastName = New Label()
        txtLastName = New TextBox()
        lblUsername = New Label()
        txtUsername = New TextBox()
        gbAccount = New GroupBox()
        lblCurrentPassword = New Label()
        txtCurrentPassword = New TextBox()
        cbShowCurrentPassword = New CheckBox()
        lblNewPassword = New Label()
        txtNewPassword = New TextBox()
        cbShowNewPassword = New CheckBox()
        lblRequiredNote = New Label()
        btnSave = New Button()
        btnCancel = New Button()
        gbProfile.SuspendLayout()
        gbAccount.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 22F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblTitle.Location = New Point(30, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(224, 41)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Update Profile"
        ' 
        ' gbProfile
        ' 
        gbProfile.BackColor = Color.Silver
        gbProfile.Controls.Add(lblFirstName)
        gbProfile.Controls.Add(txtFirstName)
        gbProfile.Controls.Add(lblMiddleName)
        gbProfile.Controls.Add(txtMiddleName)
        gbProfile.Controls.Add(lblLastName)
        gbProfile.Controls.Add(txtLastName)
        gbProfile.Controls.Add(lblUsername)
        gbProfile.Controls.Add(txtUsername)
        gbProfile.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        gbProfile.Location = New Point(30, 78)
        gbProfile.Name = "gbProfile"
        gbProfile.Size = New Size(580, 250)
        gbProfile.TabIndex = 1
        gbProfile.TabStop = False
        gbProfile.Text = "Profile Information"
        ' 
        ' lblFirstName
        ' 
        lblFirstName.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblFirstName.Location = New Point(35, 42)
        lblFirstName.Name = "lblFirstName"
        lblFirstName.Size = New Size(205, 28)
        lblFirstName.TabIndex = 0
        lblFirstName.Text = "First name"
        lblFirstName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtFirstName
        ' 
        txtFirstName.Font = New Font("Segoe UI", 10F)
        txtFirstName.Location = New Point(238, 42)
        txtFirstName.MaxLength = 100
        txtFirstName.Name = "txtFirstName"
        txtFirstName.Size = New Size(305, 25)
        txtFirstName.TabIndex = 1
        ' 
        ' lblMiddleName
        ' 
        lblMiddleName.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblMiddleName.Location = New Point(35, 96)
        lblMiddleName.Name = "lblMiddleName"
        lblMiddleName.Size = New Size(205, 28)
        lblMiddleName.TabIndex = 2
        lblMiddleName.Text = "Middle name"
        lblMiddleName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Font = New Font("Segoe UI", 10F)
        txtMiddleName.Location = New Point(238, 96)
        txtMiddleName.MaxLength = 100
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(305, 25)
        txtMiddleName.TabIndex = 3
        ' 
        ' lblLastName
        ' 
        lblLastName.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblLastName.Location = New Point(35, 150)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(205, 28)
        lblLastName.TabIndex = 4
        lblLastName.Text = "Last name"
        lblLastName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Segoe UI", 10F)
        txtLastName.Location = New Point(238, 150)
        txtLastName.MaxLength = 100
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(305, 25)
        txtLastName.TabIndex = 5
        ' 
        ' lblUsername
        ' 
        lblUsername.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblUsername.Location = New Point(35, 204)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(205, 28)
        lblUsername.TabIndex = 6
        lblUsername.Text = "Username"
        lblUsername.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 10F)
        txtUsername.Location = New Point(238, 204)
        txtUsername.MaxLength = 100
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(305, 25)
        txtUsername.TabIndex = 7
        ' 
        ' gbAccount
        ' 
        gbAccount.BackColor = Color.Silver
        gbAccount.Controls.Add(lblCurrentPassword)
        gbAccount.Controls.Add(txtCurrentPassword)
        gbAccount.Controls.Add(cbShowCurrentPassword)
        gbAccount.Controls.Add(lblNewPassword)
        gbAccount.Controls.Add(txtNewPassword)
        gbAccount.Controls.Add(cbShowNewPassword)
        gbAccount.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        gbAccount.Location = New Point(30, 342)
        gbAccount.Name = "gbAccount"
        gbAccount.Size = New Size(580, 150)
        gbAccount.TabIndex = 2
        gbAccount.TabStop = False
        gbAccount.Text = "Account Settings"
        ' 
        ' lblCurrentPassword
        ' 
        lblCurrentPassword.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblCurrentPassword.Location = New Point(35, 42)
        lblCurrentPassword.Name = "lblCurrentPassword"
        lblCurrentPassword.Size = New Size(205, 28)
        lblCurrentPassword.TabIndex = 0
        lblCurrentPassword.Text = "Current password"
        lblCurrentPassword.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtCurrentPassword
        ' 
        txtCurrentPassword.Font = New Font("Segoe UI", 10F)
        txtCurrentPassword.Location = New Point(238, 42)
        txtCurrentPassword.MaxLength = 50
        txtCurrentPassword.Name = "txtCurrentPassword"
        txtCurrentPassword.PasswordChar = "*"c
        txtCurrentPassword.Size = New Size(180, 25)
        txtCurrentPassword.TabIndex = 1
        ' 
        ' cbShowCurrentPassword
        ' 
        cbShowCurrentPassword.AutoSize = True
        cbShowCurrentPassword.Font = New Font("Segoe UI", 9F)
        cbShowCurrentPassword.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        cbShowCurrentPassword.Location = New Point(425, 43)
        cbShowCurrentPassword.Name = "cbShowCurrentPassword"
        cbShowCurrentPassword.Size = New Size(101, 19)
        cbShowCurrentPassword.TabIndex = 2
        cbShowCurrentPassword.Text = "Show password"
        cbShowCurrentPassword.UseVisualStyleBackColor = True
        ' 
        ' lblNewPassword
        ' 
        lblNewPassword.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblNewPassword.Location = New Point(35, 96)
        lblNewPassword.Name = "lblNewPassword"
        lblNewPassword.Size = New Size(205, 28)
        lblNewPassword.TabIndex = 2
        lblNewPassword.Text = "New password (optional)"
        lblNewPassword.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtNewPassword
        ' 
        txtNewPassword.Font = New Font("Segoe UI", 10F)
        txtNewPassword.Location = New Point(238, 96)
        txtNewPassword.MaxLength = 50
        txtNewPassword.Name = "txtNewPassword"
        txtNewPassword.PasswordChar = "*"c
        txtNewPassword.Size = New Size(180, 25)
        txtNewPassword.TabIndex = 3
        ' 
        ' cbShowNewPassword
        ' 
        cbShowNewPassword.AutoSize = True
        cbShowNewPassword.Font = New Font("Segoe UI", 9F)
        cbShowNewPassword.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        cbShowNewPassword.Location = New Point(425, 97)
        cbShowNewPassword.Name = "cbShowNewPassword"
        cbShowNewPassword.Size = New Size(101, 19)
        cbShowNewPassword.TabIndex = 4
        cbShowNewPassword.Text = "Show password"
        cbShowNewPassword.UseVisualStyleBackColor = True
        ' 
        ' lblRequiredNote
        ' 
        lblRequiredNote.Font = New Font("Segoe UI", 9F)
        lblRequiredNote.ForeColor = Color.FromArgb(CByte(71), CByte(85), CByte(105))
        lblRequiredNote.Location = New Point(34, 503)
        lblRequiredNote.Name = "lblRequiredNote"
        lblRequiredNote.Size = New Size(575, 34)
        lblRequiredNote.TabIndex = 3
        lblRequiredNote.Text = "First, middle, and last name are required. Leave new password blank to keep it unchanged."
        ' 
        ' btnSave
        ' 
        btnSave.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnSave.FlatStyle = FlatStyle.Flat
        btnSave.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnSave.Location = New Point(376, 540)
        btnSave.Name = "btnSave"
        btnSave.Size = New Size(142, 38)
        btnSave.TabIndex = 4
        btnSave.Text = "SAVE PROFILE"
        btnSave.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCancel.Location = New Point(526, 540)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(84, 38)
        btnCancel.TabIndex = 5
        btnCancel.Text = "CANCEL"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' ZUpdateProfile
        ' 
        AcceptButton = btnSave
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Silver
        CancelButton = btnCancel
        ClientSize = New Size(640, 590)
        Controls.Add(btnCancel)
        Controls.Add(btnSave)
        Controls.Add(lblRequiredNote)
        Controls.Add(gbAccount)
        Controls.Add(gbProfile)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "ZUpdateProfile"
        StartPosition = FormStartPosition.CenterParent
        Text = "Update Profile"
        gbProfile.ResumeLayout(False)
        gbProfile.PerformLayout()
        gbAccount.ResumeLayout(False)
        gbAccount.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents gbProfile As GroupBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblMiddleName As Label
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents gbAccount As GroupBox
    Friend WithEvents lblCurrentPassword As Label
    Friend WithEvents txtCurrentPassword As TextBox
    Friend WithEvents cbShowCurrentPassword As CheckBox
    Friend WithEvents lblNewPassword As Label
    Friend WithEvents txtNewPassword As TextBox
    Friend WithEvents cbShowNewPassword As CheckBox
    Friend WithEvents lblRequiredNote As Label
    Friend WithEvents btnSave As Button
    Friend WithEvents btnCancel As Button
End Class
