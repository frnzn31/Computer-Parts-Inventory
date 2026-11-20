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

        View.lblStorage1.Text = txtStorage1.Text
        View.lblStorage2.Text = txtStorage2.Text
        View.lblStorage3.Text = txtStorage3.Text
        View.lblStorage4.Text = txtStorage4.Text

        View.lblStorageQty1.Text = cmbStorageQty1.Text
        View.lblStorageQty2.Text = cmbStorageQty2.Text
        View.lblStorageQty3.Text = cmbStorageQty3.Text
        View.lblStorageQty4.Text = cmbStorageQty4.Text

        View.lblStorage1.Text = txtStorage1.Text
        View.lblStorage2.Text = txtStorage2.Text
        View.lblStorage3.Text = txtStorage3.Text
        View.lblStorage4.Text = txtStorage4.Text





        View.lblRamQty1.Text = txtRAM1.Text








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