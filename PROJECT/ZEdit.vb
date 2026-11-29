Public Class ZEdit


    Private Sub ZEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        txtMotherboard.Text = ZInventory.Motherboard(ZInventory.CurrentComputer)
        txtCPU.Text = ZInventory.CPU(ZInventory.CurrentComputer)
        txtGPU.Text = ZInventory.GPU(ZInventory.CurrentComputer)

    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click

        ZInventory.Motherboard(ZInventory.CurrentComputer) = txtMotherboard.Text
        ZInventory.CPU(ZInventory.CurrentComputer) = txtCPU.Text
        ZInventory.GPU(ZInventory.CurrentComputer) = txtGPU.Text

        Me.Close()

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ZInventory.Show()
        Me.Hide()

    End Sub
End Class