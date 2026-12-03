' Lets the signed-in admin change their profile details and password.
Partial Public Class ZUpdateProfile
    ''' Purpose: Sets up this object when it is created. The app calls this automatically before using ZUpdateProfile.
    Public Sub New()
        InitializeComponent()
        AddHandler Shown, AddressOf LoadProfile
    End Sub

    ''' Purpose: Runs when cbShowCurrentPassword.CheckedChanged happens. Windows Forms calls this event handler automatically in ZUpdateProfile.
    Private Sub cbShowCurrentPassword_CheckedChanged(sender As Object, e As EventArgs) Handles cbShowCurrentPassword.CheckedChanged
        txtCurrentPassword.PasswordChar = If(cbShowCurrentPassword.Checked, ControlChars.NullChar, "*"c)
    End Sub

    ''' Purpose: Runs when cbShowNewPassword.CheckedChanged happens. Windows Forms calls this event handler automatically in ZUpdateProfile.
    Private Sub cbShowNewPassword_CheckedChanged(sender As Object, e As EventArgs) Handles cbShowNewPassword.CheckedChanged
        txtNewPassword.PasswordChar = If(cbShowNewPassword.Checked, ControlChars.NullChar, "*"c)
    End Sub

    ''' Purpose: Runs when MyBase.FormClosing happens. Windows Forms calls this event handler automatically in ZUpdateProfile.
    Private Sub ZUpdateProfile_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        cbShowCurrentPassword.Checked = False
        cbShowNewPassword.Checked = False
        txtCurrentPassword.PasswordChar = "*"c
        txtNewPassword.PasswordChar = "*"c
    End Sub

    ''' Purpose: Reads the signed-in admin details and puts them on the profile screen.
    Private Sub LoadProfile(sender As Object, e As EventArgs)
        If Not AdminSession.CurrentAdminId.HasValue Then
            MessageBox.Show("Please sign in again before updating a profile.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Close()
            Return
        End If

        Try
            Dim profile = AdminProfileDatabase.LoadAdmin(AdminSession.CurrentAdminId.Value)
            If profile Is Nothing Then
                MessageBox.Show("The signed-in admin account could not be found.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Close()
                Return
            End If

            txtFirstName.Text = profile.FirstName
            txtMiddleName.Text = profile.MiddleName
            txtLastName.Text = profile.LastName
            txtUsername.Text = profile.Username
        Catch ex As Exception
            MessageBox.Show("Profile could not be loaded. Check the database connection and try again.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
        End Try
    End Sub

    ''' Purpose: Checks the profile form and asks the database helper to save changes. The Save button calls it.
    Private Sub SaveProfile(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim firstName = txtFirstName.Text.Trim()
        Dim middleName = txtMiddleName.Text.Trim()
        Dim lastName = txtLastName.Text.Trim()
        Dim username = txtUsername.Text.Trim()
        Dim currentPassword = txtCurrentPassword.Text
        Dim newPassword = txtNewPassword.Text

        If firstName = "" Then
            ShowRequired("First name is required.", txtFirstName)
            Return
        End If
        If middleName = "" Then
            ShowRequired("Middle name is required.", txtMiddleName)
            Return
        End If
        If lastName = "" Then
            ShowRequired("Last name is required.", txtLastName)
            Return
        End If
        If username = "" Then
            ShowRequired("Username is required.", txtUsername)
            Return
        End If
        If currentPassword = "" Then
            ShowRequired("Enter your current password to save profile changes.", txtCurrentPassword)
            Return
        End If
        If newPassword.Length > 50 Then
            ShowRequired("Password must be 50 characters or fewer.", txtNewPassword)
            Return
        End If
        If Not AdminSession.CurrentAdminId.HasValue Then
            MessageBox.Show("Please sign in again before updating a profile.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Close()
            Return
        End If

        Try
            Dim errorMessage = AdminProfileDatabase.UpdateAdmin(
                AdminSession.CurrentAdminId.Value,
                currentPassword,
                username,
                newPassword,
                firstName,
                middleName,
                lastName)

            If errorMessage IsNot Nothing Then
                MessageBox.Show(errorMessage, "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            MessageBox.Show("Profile updated successfully.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            MessageBox.Show("Profile could not be saved. Check the database connection and try again.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Helps ZUpdateProfile show required. Other code in ZUpdateProfile calls this helper while doing that screen's work.
    Private Sub ShowRequired(message As String, input As Control)
        MessageBox.Show(message, "Required Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        input.Focus()
    End Sub

    ''' Purpose: Runs when btnCancel.Click happens. Windows Forms calls this event handler automatically in ZUpdateProfile.
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
