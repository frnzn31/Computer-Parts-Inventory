Imports MySql.Data.MySqlClient

Public Class ZProfile
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ZLogIn.Show()
        Me.Hide()

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ZDashboard.Show()
        Me.Hide()

    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        ZInventory.Show()
        Me.Hide()

    End Sub

    Private Sub ZProfile_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiTheme.StyleHeaderBar(Panel1, PictureBox21, PictureBox22, btnDashboard, btnInventory, btnProfile, btnLogout, "PROFILE")
        Panel2.BackColor = UiTheme.NavyBackground
        UiTheme.StyleSectionCard(cardProfile)
        UiTheme.ApplyBorder(GroupBox1, UiTheme.CardBorder)
        UiTheme.ApplyBorder(GroupBox2, UiTheme.CardBorder)
        UiTheme.ApplyBorder(GroupBox3, UiTheme.CardBorder)
        UiTheme.StyleFlatButton(btnSave, UiTheme.GreenButtonBg, UiTheme.GreenButtonBorder, 9.5F)

        For Each lbl As Label In {Label1, Label2, Label3, Label4, Label5, Label6, Label7, Label8, Label9}
            UiTheme.StyleAccentLabel(lbl)
        Next

        CenterCard()
        txtOldpassword.PasswordChar = "*"c
        txtNewpassword.PasswordChar = "*"c
    End Sub

    Private Sub Panel2_Resize(sender As Object, e As EventArgs) Handles Panel2.Resize
        CenterCard()
    End Sub

    Private Sub CenterCard()
        Dim x = Math.Max(20, (Panel2.ClientSize.Width - cardProfile.Width) \ 2)
        Dim y = Math.Max(16, (Panel2.ClientSize.Height - cardProfile.Height) \ 2)
        cardProfile.Location = New Point(x, y)
    End Sub

    Private Sub cbShowOld_CheckedChanged(sender As Object, e As EventArgs) Handles cbShowpassword1.CheckedChanged
        txtOldpassword.PasswordChar = If(cbShowpassword1.Checked, ControlChars.NullChar, "*"c)
    End Sub

    Private Sub cbShowNew_CheckedChanged(sender As Object, e As EventArgs) Handles cbShowpassword2.CheckedChanged
        txtNewpassword.PasswordChar = If(cbShowpassword2.Checked, ControlChars.NullChar, "*"c)
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim oldUser As String = txtOldusername.Text.Trim()
        Dim newUser As String = txtNewusername.Text.Trim()
        Dim oldPass As String = txtOldpassword.Text
        Dim newPass As String = txtNewpassword.Text

        If oldUser = "" OrElse oldPass = "" Then
            MessageBox.Show("Input current username and current password.")
            Return
        End If

        Try
            openCon()

            cmd = New MySqlCommand("SELECT password FROM admin_tbl WHERE username = @oldUser LIMIT 1", con)
            cmd.Parameters.AddWithValue("@oldUser", oldUser)
            Dim result = cmd.ExecuteScalar()

            If result Is Nothing Then
                MessageBox.Show("Invalid current username.")
                txtOldusername.Focus()
                Return
            End If

            If result.ToString() <> oldPass Then
                MessageBox.Show("Invalid current password.")
                txtOldpassword.Clear()
                txtOldpassword.Focus()
                Return
            End If

            If newUser = "" AndAlso newPass = "" Then
                MessageBox.Show("Input new username or new password.")
                Return
            End If

            If newUser = oldUser Then
                MessageBox.Show("New username must be different.")
                Return
            End If

            If newPass = oldPass Then
                MessageBox.Show("New password must be different.")
                Return
            End If

            If newUser <> "" Then
                cmd = New MySqlCommand("SELECT COUNT(*) FROM admin_tbl WHERE username = @newUser AND username <> @oldUser", con)
                cmd.Parameters.AddWithValue("@newUser", newUser)
                cmd.Parameters.AddWithValue("@oldUser", oldUser)

                If Convert.ToInt32(cmd.ExecuteScalar()) > 0 Then
                    MessageBox.Show("Username already taken.")
                    Return
                End If
            End If

            cmd = New MySqlCommand("UPDATE admin_tbl SET username = @newUser, password = @newPass WHERE username = @oldUser", con)
            cmd.Parameters.AddWithValue("@newUser", If(newUser = "", oldUser, newUser))
            cmd.Parameters.AddWithValue("@newPass", If(newPass = "", oldPass, newPass))
            cmd.Parameters.AddWithValue("@oldUser", oldUser)
            cmd.ExecuteNonQuery()

            MessageBox.Show("Account updated successfully.")
            txtOldusername.Clear()
            txtNewusername.Clear()
            txtOldpassword.Clear()
            txtNewpassword.Clear()
            cbShowpassword1.Checked = False
            cbShowpassword2.Checked = False

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            closeCon()
        End Try
    End Sub
End Class