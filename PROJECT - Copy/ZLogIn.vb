Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class ZLogIn
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim uname As String = txtusername.Text.Trim()
        Dim pword As String = txtpassword.Text.Trim()

        If uname = "" And pword = "" Then
            MessageBox.Show("Input Username and Password")
            txtusername.Focus()
            Return
        ElseIf uname = "" Then
            MessageBox.Show("Input Username")
            txtusername.Focus()
            Return
        ElseIf pword = "" Then
            MessageBox.Show("Input Password")
            txtpassword.Focus()
            Return
        End If

        Dim query As String = "SELECT password FROM admin_tbl WHERE username = @username LIMIT 1"

        Try
            openCon()

            cmd = New MySqlCommand(query, con)
            cmd.Parameters.Add("@username", MySqlDbType.VarChar).Value = txtusername.Text.Trim()

            Dim result = cmd.ExecuteScalar()

            If result Is Nothing Then
                MessageBox.Show("Invalid Username")
                txtpassword.Clear()
                txtusername.Focus()

            ElseIf result.ToString() = pword Then
                ZDashboard.Show()
                Me.Hide()
                txtusername.Clear()
                txtpassword.Clear()
                Cbshowpass.Checked = False

            Else
                MessageBox.Show("Invalid Password")
                txtpassword.Clear()
                txtpassword.Focus()
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            closeCon()
        End Try
    End Sub

    Private Sub Cbshowpass_CheckedChanged(sender As Object, e As EventArgs) Handles Cbshowpass.CheckedChanged
        If Cbshowpass.Checked Then
            txtpassword.PasswordChar = ControlChars.NullChar
        Else
            txtpassword.PasswordChar = "*"
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class