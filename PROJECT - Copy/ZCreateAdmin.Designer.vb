<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZCreateAdmin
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
        lblTitle = New Label()
        gbAdmin = New GroupBox()
        lblFirstName = New Label()
        txtFirstName = New TextBox()
        lblMiddleName = New Label()
        txtMiddleName = New TextBox()
        lblLastName = New Label()
        txtLastName = New TextBox()
        lblUsername = New Label()
        txtUsername = New TextBox()
        lblPassword = New Label()
        txtPassword = New TextBox()
        cbShowPassword = New CheckBox()
        btnCreate = New Button()
        btnCancel = New Button()
        gbAdmin.SuspendLayout()
        SuspendLayout()
        ' 
        ' lblTitle
        ' 
        lblTitle.AutoSize = True
        lblTitle.Font = New Font("Segoe UI", 22F, FontStyle.Bold Or FontStyle.Italic)
        lblTitle.ForeColor = Color.FromArgb(CByte(30), CByte(41), CByte(59))
        lblTitle.Location = New Point(30, 20)
        lblTitle.Name = "lblTitle"
        lblTitle.Size = New Size(287, 41)
        lblTitle.TabIndex = 0
        lblTitle.Text = "Create Admin Profile"
        ' 
        ' gbAdmin
        ' 
        gbAdmin.BackColor = Color.Silver
        gbAdmin.Controls.Add(lblFirstName)
        gbAdmin.Controls.Add(txtFirstName)
        gbAdmin.Controls.Add(lblMiddleName)
        gbAdmin.Controls.Add(txtMiddleName)
        gbAdmin.Controls.Add(lblLastName)
        gbAdmin.Controls.Add(txtLastName)
        gbAdmin.Controls.Add(lblUsername)
        gbAdmin.Controls.Add(txtUsername)
        gbAdmin.Controls.Add(lblPassword)
        gbAdmin.Controls.Add(txtPassword)
        gbAdmin.Controls.Add(cbShowPassword)
        gbAdmin.Font = New Font("Segoe UI", 11F, FontStyle.Bold Or FontStyle.Italic)
        gbAdmin.Location = New Point(30, 78)
        gbAdmin.Name = "gbAdmin"
        gbAdmin.Size = New Size(580, 292)
        gbAdmin.TabIndex = 1
        gbAdmin.TabStop = False
        gbAdmin.Text = "Admin Information"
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
        txtFirstName.Size = New Size(305, 26)
        txtFirstName.TabIndex = 1
        ' 
        ' lblMiddleName
        ' 
        lblMiddleName.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblMiddleName.Location = New Point(35, 92)
        lblMiddleName.Name = "lblMiddleName"
        lblMiddleName.Size = New Size(205, 28)
        lblMiddleName.TabIndex = 2
        lblMiddleName.Text = "Middle name"
        lblMiddleName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtMiddleName
        ' 
        txtMiddleName.Font = New Font("Segoe UI", 10F)
        txtMiddleName.Location = New Point(238, 92)
        txtMiddleName.MaxLength = 100
        txtMiddleName.Name = "txtMiddleName"
        txtMiddleName.Size = New Size(305, 26)
        txtMiddleName.TabIndex = 3
        ' 
        ' lblLastName
        ' 
        lblLastName.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblLastName.Location = New Point(35, 142)
        lblLastName.Name = "lblLastName"
        lblLastName.Size = New Size(205, 28)
        lblLastName.TabIndex = 4
        lblLastName.Text = "Last name"
        lblLastName.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtLastName
        ' 
        txtLastName.Font = New Font("Segoe UI", 10F)
        txtLastName.Location = New Point(238, 142)
        txtLastName.MaxLength = 100
        txtLastName.Name = "txtLastName"
        txtLastName.Size = New Size(305, 26)
        txtLastName.TabIndex = 5
        ' 
        ' lblUsername
        ' 
        lblUsername.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblUsername.Location = New Point(35, 192)
        lblUsername.Name = "lblUsername"
        lblUsername.Size = New Size(205, 28)
        lblUsername.TabIndex = 6
        lblUsername.Text = "Username"
        lblUsername.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("Segoe UI", 10F)
        txtUsername.Location = New Point(238, 192)
        txtUsername.MaxLength = 100
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(305, 26)
        txtUsername.TabIndex = 7
        ' 
        ' lblPassword
        ' 
        lblPassword.Font = New Font("Segoe UI", 10F, FontStyle.Bold Or FontStyle.Italic)
        lblPassword.Location = New Point(35, 242)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(205, 28)
        lblPassword.TabIndex = 8
        lblPassword.Text = "Password"
        lblPassword.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("Segoe UI", 10F)
        txtPassword.Location = New Point(238, 242)
        txtPassword.MaxLength = 50
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(180, 26)
        txtPassword.TabIndex = 9
        ' 
        ' cbShowPassword
        ' 
        cbShowPassword.AutoSize = True
        cbShowPassword.Font = New Font("Segoe UI", 9F)
        cbShowPassword.ForeColor = Color.FromArgb(CByte(51), CByte(51), CByte(51))
        cbShowPassword.Location = New Point(425, 243)
        cbShowPassword.Name = "cbShowPassword"
        cbShowPassword.Size = New Size(101, 19)
        cbShowPassword.TabIndex = 10
        cbShowPassword.Text = "Show password"
        cbShowPassword.UseVisualStyleBackColor = True
        ' 
        ' btnCreate
        ' 
        btnCreate.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnCreate.FlatStyle = FlatStyle.Flat
        btnCreate.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCreate.Location = New Point(376, 392)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(142, 38)
        btnCreate.TabIndex = 10
        btnCreate.Text = "CREATE ADMIN"
        btnCreate.UseVisualStyleBackColor = False
        ' 
        ' btnCancel
        ' 
        btnCancel.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnCancel.FlatStyle = FlatStyle.Flat
        btnCancel.Font = New Font("Segoe UI", 9F, FontStyle.Bold Or FontStyle.Italic)
        btnCancel.Location = New Point(526, 392)
        btnCancel.Name = "btnCancel"
        btnCancel.Size = New Size(84, 38)
        btnCancel.TabIndex = 11
        btnCancel.Text = "CANCEL"
        btnCancel.UseVisualStyleBackColor = False
        ' 
        ' ZCreateAdmin
        ' 
        AcceptButton = btnCreate
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Silver
        CancelButton = btnCancel
        ClientSize = New Size(640, 455)
        Controls.Add(btnCancel)
        Controls.Add(btnCreate)
        Controls.Add(gbAdmin)
        Controls.Add(lblTitle)
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        Name = "ZCreateAdmin"
        StartPosition = FormStartPosition.CenterParent
        Text = "Create Admin"
        gbAdmin.ResumeLayout(False)
        gbAdmin.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblTitle As Label
    Friend WithEvents gbAdmin As GroupBox
    Friend WithEvents lblFirstName As Label
    Friend WithEvents txtFirstName As TextBox
    Friend WithEvents lblMiddleName As Label
    Friend WithEvents txtMiddleName As TextBox
    Friend WithEvents lblLastName As Label
    Friend WithEvents txtLastName As TextBox
    Friend WithEvents lblUsername As Label
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents lblPassword As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents cbShowPassword As CheckBox
    Friend WithEvents btnCreate As Button
    Friend WithEvents btnCancel As Button
End Class
