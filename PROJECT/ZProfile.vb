Public Class ZProfile
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ZLogIn.Show()
        Me.Hide()

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ZDashboard.Show()
        Me.Hide()

    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        ZInventory.Show()
        Me.Hide()

    End Sub


End Class