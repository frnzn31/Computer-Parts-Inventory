Public Class Infocreate
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        View.Show()
        Hide()
    End Sub

    Private Sub btnew_Click(sender As Object, e As EventArgs) Handles btnew.Click
        View.lblMotherboard.Text = txtMotherboard.Text
        View.lblCPU.Text = txtCPU.Text
        View.lblGPU.Text = txtGPU.Text
        View.lblPSU.Text = txtPSU.Text
        View.lblChassis.Text = txtChassis.Text



        View.Show()
        Me.Close()
    End Sub
End Class