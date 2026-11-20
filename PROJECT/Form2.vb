Public Class Form2
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        openCon()

        Try

        Catch ex As Exception

        End Try

        cmd.Connection = con

        cmd.CommandText = "INSERT INTO computer (
            `pc_number`, 
            `motherboard`) 
            VALUES (
            '" & txtmotherboard.Text & "',
            '" & txtmotherboard.Text & "')"

        cmd.ExecuteNonQuery()
        MessageBox.Show("COMPUTER ADDED")
        con.Close()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Form1.Show()
        Hide()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        View.Show()
        Hide()
    End Sub
End Class