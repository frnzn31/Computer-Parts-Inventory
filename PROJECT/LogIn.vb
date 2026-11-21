Public Class LogIn
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim uname As String = "1"
        Dim pword As String = "2"

        If txtusername.Text = uname And txtpassword.Text = pword Then
            Dasboard.Show()
            Me.Hide()

            txtusername.Clear()
            txtpassword.Clear()

        Else

            If txtusername.Text = "" And txtpassword.Text = "" Then
                MessageBox.Show("INPUT Username and Password")

            ElseIf txtusername.Text = "" Then
                MessageBox.Show("INPUT Username")

            ElseIf txtpassword.Text = "" Then
                MessageBox.Show("INPUT Password")

            ElseIf txtusername.Text <> uname Then
                MessageBox.Show("WRONG Username or Password")

            ElseIf txtpassword.Text <> pword Then
                MessageBox.Show("WRONG Password")

            End If

        End If

    End Sub

    Private Sub Cbshowpass_CheckedChanged(sender As Object, e As EventArgs) Handles Cbshowpass.CheckedChanged
        If (Cbshowpass.Checked) Then
            txtpassword.PasswordChar = ""

        Else
            txtpassword.PasswordChar = "*"

        End If
    End Sub
End Class
