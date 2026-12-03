' Older shared database connection helper used by login and profile screens.
Imports MySql.Data.MySqlClient

Module DB
    ' Address of the MariaDB database. InventoryDatabase and the older login/profile screens use it to connect.
    Public Const ConnectionString As String = "server=localhost;user=root;password=;database=computer_parts_management;"
    ' One shared door to the database for the older screens in this project.
    Public con As New MySqlConnection
    ' Reused SQL command for the older screens that use this shared connection.
    Public cmd As New MySqlCommand

    ''' Purpose: Opens the shared database connection for older database screens that use DB.vb.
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

    ''' Purpose: Closes the shared database connection after older database work is finished.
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
