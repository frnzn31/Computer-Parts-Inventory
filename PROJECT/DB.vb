Imports MySql.Data.MySqlClient

Module DB
    Public Const ConnectionString As String = "server=localhost;user=root;password=;database=computer_parts_management;"
    Public con As New MySqlConnection
    Public cmd As New MySqlCommand

    Public Sub openCon()
        Try
            If con.State <> ConnectionState.Open Then
                con.ConnectionString = ConnectionString
                con.Open()
            End If
        Catch ex As Exception
            MessageBox.Show("Database connection error: " & ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Sub closeCon()
        Try
            If con.State = ConnectionState.Open Then
                con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error closing connection: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
End Module
