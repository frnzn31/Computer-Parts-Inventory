Public Class ZView


    Private Sub ZView_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        lblMotherboard.Text = ZInventory.Motherboard(ZInventory.CurrentComputer)
        lblCPU.Text = ZInventory.CPU(ZInventory.CurrentComputer)
        lblGPU.Text = ZInventory.GPU(ZInventory.CurrentComputer)

    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click

        ZEdit.ShowDialog()

        lblMotherboard.Text = ZInventory.Motherboard(ZInventory.CurrentComputer)
        lblCPU.Text = ZInventory.CPU(ZInventory.CurrentComputer)
        lblGPU.Text = ZInventory.GPU(ZInventory.CurrentComputer)

    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        ZInventory.Show()
        Me.Hide()

    End Sub
End Class