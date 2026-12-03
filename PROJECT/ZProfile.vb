Partial Public Class ZProfile
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub ZProfile_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        LoadProfile()
    End Sub

    Private Sub ZProfile_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        If Visible Then LoadProfile()
    End Sub

    Private Sub LoadProfile()
        If Not AdminSession.CurrentAdminId.HasValue Then
            lblNameValue.Text = "N/A"
            lblUsernameValue.Text = "N/A"
            lblAdminIdValue.Text = "N/A"
            MessageBox.Show("No signed-in admin account is available. Please sign in again.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim profile = AdminProfileDatabase.LoadAdmin(AdminSession.CurrentAdminId.Value)
            If profile Is Nothing Then
                AdminSession.Clear()
                lblNameValue.Text = "N/A"
                lblUsernameValue.Text = "N/A"
                lblAdminIdValue.Text = "N/A"
                MessageBox.Show("The signed-in admin account could not be found. Please sign in again.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            lblNameValue.Text = profile.DisplayName
            lblUsernameValue.Text = profile.Username
            lblAdminIdValue.Text = profile.AdminId.ToString("D2")
        Catch ex As Exception
            MessageBox.Show("Profile could not be loaded. Check the database connection and try again.", "Profile", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click
        Using form As New ZUpdateProfile()
            If form.ShowDialog(Me) = DialogResult.OK Then LoadProfile()
        End Using
    End Sub

    Private Sub btnCreateAdmin_Click(sender As Object, e As EventArgs) Handles btnCreateAdmin.Click
        Using form As New ZCreateAdmin()
            If form.ShowDialog(Me) = DialogResult.OK Then
                MessageBox.Show("Admin account created successfully.", "Create Admin", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End Using
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ZDashboard.Show()
        Hide()
    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        ZInventory.Show()
        Hide()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        AdminSession.Clear()
        ZLogIn.Show()
        Hide()
    End Sub
End Class
