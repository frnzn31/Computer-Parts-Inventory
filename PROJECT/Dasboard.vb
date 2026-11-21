Public Class Dasboard
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        View.Show()
        Me.Hide()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Infoupdate.Show()
        Me.Hide()

    End Sub

    Private Sub btcreate_Click(sender As Object, e As EventArgs) Handles btcreate.Click
        Infocreate.Show()
        Me.Hide()

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LogIn.Show()
        Me.Hide()

    End Sub

    Private Sub Dasboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class