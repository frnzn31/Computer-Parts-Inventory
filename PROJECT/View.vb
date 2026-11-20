Public Class View
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        LogIn.Show()
        Me.Hide()
    End Sub

    Private Sub View_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btupdate_Click(sender As Object, e As EventArgs) Handles btupdate.Click

        Infoupdate.txtMotherboard.Text = lblMotherboard.Text
        Infoupdate.txtCPU.Text = lblCPU.Text
        Infoupdate.txtGPU.Text = lblGPU.Text
        Infoupdate.txtPSU.Text = lblPSU.Text
        Infoupdate.txtChassis.Text = lblChassis.Text







        Infoupdate.cmbRamQty1.Text = lblRamQty1.Text



        Infoupdate.Show()
        Me.Hide()
    End Sub

    Private Sub btcreate_Click(sender As Object, e As EventArgs) Handles btcreate.Click
        Infocreate.Show()
        Me.Hide()
    End Sub


End Class