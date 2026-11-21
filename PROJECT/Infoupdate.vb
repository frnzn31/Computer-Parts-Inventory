Public Class Infoupdate
    Private Sub btsave_Click(sender As Object, e As EventArgs) Handles btsave.Click

        Inventory.lblMotherboard.Text = txtMotherboard.Text
        Inventory.lblCPU.Text = txtCPU.Text
        Inventory.lblGPU.Text = txtGPU.Text
        Inventory.lblPSU.Text = txtPSU.Text
        Inventory.lblChassis.Text = txtChassis.Text

        Inventory.lblStorage1.Text = txtStorage1.Text
        Inventory.lblStorage2.Text = txtStorage2.Text
        Inventory.lblStorage3.Text = txtStorage3.Text
        Inventory.lblStorage4.Text = txtStorage4.Text

        Inventory.lblStorageQty1.Text = cmbStorageQty1.Text
        Inventory.lblStorageQty2.Text = cmbStorageQty2.Text
        Inventory.lblStorageQty3.Text = cmbStorageQty3.Text
        Inventory.lblStorageQty4.Text = cmbStorageQty4.Text

        Inventory.lblRAM1.Text = txtRAM1.Text
        Inventory.lblRAM2.Text = txtRAM2.Text
        Inventory.lblRAM3.Text = txtRAM3.Text
        Inventory.lblRAM4.Text = txtRAM4.Text

        Inventory.lblRamQty1.Text = cmbRamQty1.Text
        Inventory.lblRamQty2.Text = cmbRamQty2.Text
        Inventory.lblRamQty3.Text = cmbRamQty3.Text
        Inventory.lblRamQty4.Text = cmbRamQty4.Text


        Inventory.lblMonitor.Text = txtMonitor.Text
        Inventory.lblKeyboard.Text = txtKeyboard.Text
        Inventory.lblMouse.Text = txtMouse.Text

        lblmessage.Text = "COMPLETE UPDATE"
        Timer1.Stop()
        Timer1.Start()

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dasboard.Show()
        Me.Hide()

    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        Inventory.Show()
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

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblmessage.Text = ""

        Timer1.Stop()
    End Sub
End Class