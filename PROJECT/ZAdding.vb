Public Class ZAdding
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ZInventory.Show()
        Me.Hide()
    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click

        ZInventory.Motherboard(ZInventory.CurrentComputer) = txtMotherboard.Text
        ZInventory.CPU(ZInventory.CurrentComputer) = txtCPU.Text
        ZInventory.GPU(ZInventory.CurrentComputer) = txtGPU.Text

        Select Case ZInventory.CurrentComputer

            Case 1
                ZInventory.PictureBox1.Visible = True
                ZInventory.btnView1.Visible = True
                ZInventory.btnEdit1.Visible = True
                ZInventory.btnDelete1.Visible = True

            Case 2
                ZInventory.PictureBox2.Visible = True
                ZInventory.btnView2.Visible = True
                ZInventory.btnEdit2.Visible = True
                ZInventory.btnDelete2.Visible = True

            Case 3
                ZInventory.PictureBox3.Visible = True
                ZInventory.btnView3.Visible = True
                ZInventory.btnEdit3.Visible = True
                ZInventory.btnDelete3.Visible = True

            Case 4
                ZInventory.PictureBox4.Visible = True
                ZInventory.btnView4.Visible = True
                ZInventory.btnEdit4.Visible = True
                ZInventory.btnDelete4.Visible = True

            Case 5
                ZInventory.PictureBox5.Visible = True
                ZInventory.btnView5.Visible = True
                ZInventory.btnEdit5.Visible = True
                ZInventory.btnDelete5.Visible = True

        End Select

        Close

        txtMotherboard.Clear
        txtCPU.Clear
        txtGPU.Clear


    End Sub


End Class