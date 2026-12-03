Partial Public Class ZCreateAdmin
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub cbShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles cbShowPassword.CheckedChanged
        txtPassword.PasswordChar = If(cbShowPassword.Checked, ControlChars.NullChar, "*"c)
    End Sub

    Private Sub ZCreateAdmin_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        cbShowPassword.Checked = False
        txtPassword.PasswordChar = "*"c
    End Sub

    Private Sub CreateAdmin(sender As Object, e As EventArgs) Handles btnCreate.Click
        Dim firstName = txtFirstName.Text.Trim()
        Dim middleName = txtMiddleName.Text.Trim()
        Dim lastName = txtLastName.Text.Trim()
        Dim username = txtUsername.Text.Trim()
        Dim password = txtPassword.Text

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
        If password = "" Then
            ShowRequired("Password is required.", txtPassword)
            Return
        End If

        Try
            Dim errorMessage = AdminProfileDatabase.CreateAdmin(username, password, firstName, middleName, lastName)
            If errorMessage IsNot Nothing Then
                MessageBox.Show(errorMessage, "Create Admin", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            DialogResult = DialogResult.OK
            Close()
        Catch ex As Exception
            MessageBox.Show("Admin account could not be created. Check the database connection and try again.", "Create Admin", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ShowRequired(message As String, input As Control)
        MessageBox.Show(message, "Required Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        input.Focus()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
