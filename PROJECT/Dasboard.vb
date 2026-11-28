Public Class Dasboard
    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        Inventory.Show()
        Me.Hide()

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Infoupdate.Show()
        Me.Hide()

    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Infocreate.Show()
        Me.Hide()

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LogIn.Show()
        Me.Hide()

    End Sub

    Private Sub Dasboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Inventory.Hide()
        Infoupdate.Hide()
        Infocreate.Hide()

    End Sub
End Class