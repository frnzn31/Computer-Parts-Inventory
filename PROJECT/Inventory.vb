Public Class Inventory

    Private Sub btupdate_Click(sender As Object, e As EventArgs) Handles btupdate.Click

        Infoupdate.txtMotherboard.Text = lblMotherboard.Text
        Infoupdate.txtCPU.Text = lblCPU.Text
        Infoupdate.txtGPU.Text = lblGPU.Text
        Infoupdate.txtPSU.Text = lblPSU.Text
        Infoupdate.txtChassis.Text = lblChassis.Text

        Infoupdate.txtStorage1.Text = lblStorage1.Text
        Infoupdate.txtStorage2.Text = lblStorage2.Text
        Infoupdate.txtStorage3.Text = lblStorage3.Text
        Infoupdate.txtStorage4.Text = lblStorage4.Text

        Infoupdate.cmbStorageQty1.Text = lblStorageQty1.Text
        Infoupdate.cmbStorageQty2.Text = lblStorageQty2.Text
        Infoupdate.cmbStorageQty3.Text = lblStorageQty3.Text
        Infoupdate.cmbStorageQty4.Text = lblStorageQty4.Text

        Infoupdate.txtRAM1.Text = lblRAM1.Text
        Infoupdate.txtRAM2.Text = lblRAM2.Text
        Infoupdate.txtRAM3.Text = lblRAM3.Text
        Infoupdate.txtRAM4.Text = lblRAM4.Text

        Infoupdate.cmbRamQty1.Text = lblRamQty1.Text
        Infoupdate.cmbRamQty2.Text = lblRamQty2.Text
        Infoupdate.cmbRamQty3.Text = lblRamQty3.Text
        Infoupdate.cmbRamQty4.Text = lblRamQty4.Text

        Infoupdate.txtMonitor.Text = lblMonitor.Text
        Infoupdate.txtKeyboard.Text = lblKeyboard.Text
        Infoupdate.txtMouse.Text = lblMouse.Text

        Infoupdate.Show()
        Hide()
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dasboard.Show()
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
End Class