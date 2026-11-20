Public Class View
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LogIn.Show()
        Hide()
    End Sub

    Private Sub View_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btupdate_Click(sender As Object, e As EventArgs) Handles btupdate.Click
        Infoupdate.Show()
        Hide()
    End Sub

    Private Sub btcreate_Click(sender As Object, e As EventArgs) Handles btcreate.Click
        Infocreate.Show()
        Hide()
    End Sub
End Class