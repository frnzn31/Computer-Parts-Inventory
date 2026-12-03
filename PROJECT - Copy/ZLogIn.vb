' Checks the sign-in details and opens the dashboard when the admin is accepted.
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class ZLogIn
    ''' Purpose: Runs when Button1.Click happens. Windows Forms calls this event handler automatically in ZLogIn.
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

        Try
            Dim authenticatedAdminId As Integer? = Nothing
            Using connection As New MySqlConnection(DB.ConnectionString),
                  command As New MySqlCommand(
                      "SELECT admin_id, password FROM admin_tbl WHERE username = @username ORDER BY admin_id LIMIT 1",
                      connection)
                command.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = uname
                connection.Open()

                Using reader = command.ExecuteReader()
                    If reader.Read() AndAlso reader.GetString("password") = pword Then
                        authenticatedAdminId = reader.GetInt32("admin_id")
                    End If
                End Using
            End Using

            If Not authenticatedAdminId.HasValue Then
                MessageBox.Show("Invalid username or password.")
                txtpassword.Clear()
                txtpassword.Focus()
                Return
            End If

            AdminSession.CurrentAdminId = authenticatedAdminId.Value
            ZDashboard.Show()
            Me.Hide()
            txtusername.Clear()
            txtpassword.Clear()
            Cbshowpass.Checked = False
        Catch ex As Exception
            MessageBox.Show("Unable to sign in. Check the database connection and try again.", "Sign In Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Runs when Cbshowpass.CheckedChanged happens. Windows Forms calls this event handler automatically in ZLogIn.
    Private Sub Cbshowpass_CheckedChanged(sender As Object, e As EventArgs) Handles Cbshowpass.CheckedChanged
        If Cbshowpass.Checked Then
            txtpassword.PasswordChar = ControlChars.NullChar
        Else
            txtpassword.PasswordChar = "*"
        End If
    End Sub

    ''' Purpose: Runs when Panel1.Paint happens. Windows Forms calls this event handler automatically in ZLogIn.
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub
End Class
