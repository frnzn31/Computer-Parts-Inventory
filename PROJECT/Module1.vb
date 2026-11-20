Imports MySql.Data.MySqlClient

Module Module1
    Public con As New MySqlConnection
    Public cmd As New MySqlCommand

    Sub openCon()

        If con.State = ConnectionState.Closed Then
            con.ConnectionString = "server=localhost;username=root;password=;database=computer_management"
            con.Open()
        End If

    End Sub



End Module
