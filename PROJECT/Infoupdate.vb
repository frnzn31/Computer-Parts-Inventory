Public Class Infoupdate
    Private Sub btsave_Click(sender As Object, e As EventArgs) Handles btsave.Click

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

        View.Show()
        Me.Close()

    End Sub



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dasboard.Show()
        Me.Hide()

    End Sub

    Private Sub btcreate_Click(sender As Object, e As EventArgs) Handles btcreate.Click
        Infocreate.Show()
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

    Private Sub Infoupdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub



End Class