Public Class Infocreate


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

        View.lblRAM1.Text = txtRAM1.Text
        View.lblRAM2.Text = txtRAM2.Text
        View.lblRAM3.Text = txtRAM3.Text
        View.lblRAM4.Text = txtRAM4.Text

        View.lblRamQty1.Text = cmbRamQty1.Text
        View.lblRamQty2.Text = cmbRamQty2.Text
        View.lblRamQty3.Text = cmbRamQty3.Text
        View.lblRamQty4.Text = cmbRamQty4.Text


        View.lblMonitor.Text = txtMonitor.Text
        View.lblKeyboard.Text = txtKeyboard.Text
        View.lblMouse.Text = txtMouse.Text






        txtMotherboard.Clear()
        txtCPU.Clear()
        txtGPU.Clear()
        txtGPU.Clear()
        txtChassis.Clear()


        View.Show()
        Me.Hide()
    End Sub

    Private Sub txtChassis_TextChanged(sender As Object, e As EventArgs) Handles txtChassis.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dasboard.Show()
        Me.Hide()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Infoupdate.Show()
        Me.Hide()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        View.Show()
        Me.Hide()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        LogIn.Show()
        Me.Hide()

    End Sub

    Private Sub Infocreate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class