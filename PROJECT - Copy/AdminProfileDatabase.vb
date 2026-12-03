' Reads and changes admin account details in MariaDB. The profile screens call these helpers.
Imports MySql.Data.MySqlClient

Public NotInheritable Class AdminProfileDatabase
    ''' Purpose: Sets up this object when it is created. The app calls this automatically before using AdminProfileDatabase.
    Private Sub New()
    End Sub

    ''' Purpose: Reads one admin account from MariaDB. ZProfile and ZUpdateProfile use it to show account details.
    Public Shared Function LoadAdmin(adminId As Integer) As AdminProfileRecord
        Using connection As New MySqlConnection(DB.ConnectionString),
              command As New MySqlCommand(
                  "SELECT admin_id, username, first_name, middle_name, last_name FROM admin_tbl WHERE admin_id = @adminId LIMIT 1",
                  connection)
            command.Parameters.Add("@adminId", MySqlDbType.Int32).Value = adminId
            connection.Open()

            Using reader = command.ExecuteReader()
                If Not reader.Read() Then Return Nothing

                Return New AdminProfileRecord With {
                    .AdminId = reader.GetInt32("admin_id"),
                    .Username = reader.GetString("username"),
                    .FirstName = If(reader.IsDBNull(reader.GetOrdinal("first_name")), "", reader.GetString("first_name")),
                    .MiddleName = If(reader.IsDBNull(reader.GetOrdinal("middle_name")), "", reader.GetString("middle_name")),
                    .LastName = If(reader.IsDBNull(reader.GetOrdinal("last_name")), "", reader.GetString("last_name"))
                }
            End Using
        End Using
    End Function

    ''' Purpose: Checks the old password and saves changed admin details. ZUpdateProfile calls it when Save is clicked.
    Public Shared Function UpdateAdmin(adminId As Integer, currentPassword As String, username As String, newPassword As String, firstName As String, middleName As String, lastName As String) As String
        Using connection As New MySqlConnection(DB.ConnectionString)
            connection.Open()

            Using transaction = connection.BeginTransaction()
                Using verifyCommand As New MySqlCommand(
                    "SELECT password FROM admin_tbl WHERE admin_id = @adminId LIMIT 1", connection, transaction)
                    verifyCommand.Parameters.Add("@adminId", MySqlDbType.Int32).Value = adminId
                    Dim storedPassword = TryCast(verifyCommand.ExecuteScalar(), String)
                    If storedPassword Is Nothing Then Return "The current admin account could not be found."
                    If storedPassword <> currentPassword Then Return "The current password is incorrect."
                End Using

                Using duplicateCommand As New MySqlCommand(
                    "SELECT COUNT(*) FROM admin_tbl WHERE username = @username AND admin_id <> @adminId", connection, transaction)
                    duplicateCommand.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username
                    duplicateCommand.Parameters.Add("@adminId", MySqlDbType.Int32).Value = adminId
                    If Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0 Then
                        Return "That username is already in use."
                    End If
                End Using

                Using updateCommand As New MySqlCommand(
                    "UPDATE admin_tbl SET username = @username, password = @password, first_name = @firstName, middle_name = @middleName, last_name = @lastName WHERE admin_id = @adminId",
                    connection, transaction)
                    updateCommand.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username
                    updateCommand.Parameters.Add("@password", MySqlDbType.VarChar, 50).Value = If(newPassword = "", currentPassword, newPassword)
                    updateCommand.Parameters.Add("@firstName", MySqlDbType.VarChar, 100).Value = firstName
                    updateCommand.Parameters.Add("@middleName", MySqlDbType.VarChar, 100).Value = middleName
                    updateCommand.Parameters.Add("@lastName", MySqlDbType.VarChar, 100).Value = lastName
                    updateCommand.Parameters.Add("@adminId", MySqlDbType.Int32).Value = adminId
                    If updateCommand.ExecuteNonQuery() <> 1 Then Return "The admin profile was not updated."
                End Using

                transaction.Commit()
            End Using
        End Using

        Return Nothing
    End Function

    ''' Purpose: Helps AdminProfileDatabase create admin. Other code in AdminProfileDatabase calls this helper while doing that screen's work.
    Public Shared Function CreateAdmin(username As String, password As String, firstName As String, middleName As String, lastName As String) As String
        Using connection As New MySqlConnection(DB.ConnectionString)
            connection.Open()

            Using transaction = connection.BeginTransaction()
                Using duplicateCommand As New MySqlCommand(
                    "SELECT COUNT(*) FROM admin_tbl WHERE username = @username", connection, transaction)
                    duplicateCommand.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username
                    If Convert.ToInt32(duplicateCommand.ExecuteScalar()) > 0 Then
                        Return "That username is already in use."
                    End If
                End Using

                Using command As New MySqlCommand(
                    "INSERT INTO admin_tbl (username, first_name, middle_name, last_name, password) VALUES (@username, @firstName, @middleName, @lastName, @password)",
                    connection, transaction)
                    command.Parameters.Add("@username", MySqlDbType.VarChar, 100).Value = username
                    command.Parameters.Add("@firstName", MySqlDbType.VarChar, 100).Value = firstName
                    command.Parameters.Add("@middleName", MySqlDbType.VarChar, 100).Value = middleName
                    command.Parameters.Add("@lastName", MySqlDbType.VarChar, 100).Value = lastName
                    command.Parameters.Add("@password", MySqlDbType.VarChar, 50).Value = password
                    If command.ExecuteNonQuery() <> 1 Then Return "The admin account was not created."
                End Using

                transaction.Commit()
            End Using
        End Using

        Return Nothing
    End Function
End Class

Public NotInheritable Class AdminProfileRecord
    Public Property AdminId As Integer
    Public Property Username As String = ""
    Public Property FirstName As String = ""
    Public Property MiddleName As String = ""
    Public Property LastName As String = ""

    Public ReadOnly Property DisplayName As String
        Get
            If String.IsNullOrWhiteSpace(FirstName) OrElse
               String.IsNullOrWhiteSpace(MiddleName) OrElse
               String.IsNullOrWhiteSpace(LastName) Then Return "N/A"

            Return $"{FirstName.Trim()} {MiddleName.Trim()} {LastName.Trim()}"
        End Get
    End Property
End Class
