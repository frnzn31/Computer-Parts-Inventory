Public Class Infocreate
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        View.Show()
        Me.Hide()
    End Sub

    Private Sub Btnew_Click(sender As Object, e As EventArgs) Handles Btnew.Click
        View.lblMotherboard.Text = txtMotherboard.Text
        View.lblCPU.Text = txtCPU.Text
        View.lblGPU.Text = txtGPU.Text
        View.lblPSU.Text = txtPSU.Text
        View.lblChassis.Text = txtChassis.Text

        View.lblRamQty1.Text = cmbRamQty1.Text


        txtMotherboard.Clear()
        txtCPU.Clear()
        txtGPU.Clear()
        txtGPU.Clear()
        txtChassis.Clear()


        View.Show()
        Me.Hide()
    End Sub


End Class