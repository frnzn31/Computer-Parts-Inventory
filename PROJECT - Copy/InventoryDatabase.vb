Imports MySql.Data.MySqlClient

Public Class InventoryLaboratory
    Public Property LaboratoryId As Integer
    Public Property LabNumber As Integer
    Public ReadOnly Property DisplayName As String
        Get
            Return "Laboratory " & LabNumber.ToString()
        End Get
    End Property
End Class

Public Class InventoryComputer
    Public Property InventoryId As Integer
    Public Property LaboratoryId As Integer
    Public Property LabNumber As Integer
    Public Property PcNumber As Integer
    Public Property Status As String = "In Use"
    Public Property PurchaseDate As DateTime?
    Public Property WarrantyEndDate As DateTime?
    Public Property LastMaintenanceDate As DateTime?
    Public Property Motherboard As String
    Public Property Cpu As String
    Public Property Gpu As String
    Public Property Psu As String
    Public Property Chassis As String
    Public Property Monitor As String
    Public Property Keyboard As String
    Public Property Mouse As String
    Public Property RamRows As New List(Of InventoryRamRow)
    Public Property StorageRows As New List(Of InventoryStorageRow)
End Class

Public Class InventoryRamRow
    Public Property RowNo As Integer
    Public Property RamType As String
    Public Property Description As String
    Public Property CapacityGb As UInteger
    Public Property Quantity As Integer
End Class

Public Class InventoryStorageRow
    Public Property RowNo As Integer
    Public Property DriveType As String
    Public Property Description As String
    Public Property CapacityGb As UInteger
    Public Property Quantity As Integer
End Class

Public Class InventoryDashboardSummary
    Public Property TotalComputers As Integer
    Public Property InUseComputers As Integer
    Public Property SpareComputers As Integer
    Public Property UnderRepairComputers As Integer
    Public Property RetiredComputers As Integer
    Public Property TotalSlots As Integer
    Public Property AvailableSlots As Integer
End Class

' This file holds the computer/lab data shapes and the MariaDB commands used by the forms.
Public Module InventoryDatabase
    Public ReadOnly Property ConnectionString As String
        Get
            Return DB.ConnectionString
        End Get
    End Property

    ''' Purpose: Reads all labs from MariaDB. ZInventory and ZDashboard use it to fill their lab lists.
    Public Function LoadLaboratories() As List(Of InventoryLaboratory)
        Dim result As New List(Of InventoryLaboratory)
        Using connection As New MySqlConnection(ConnectionString),
              command As New MySqlCommand("SELECT laboratory_id, lab_number FROM laboratory_tbl ORDER BY lab_number", connection)
            connection.Open()
            Using reader = command.ExecuteReader()
                While reader.Read()
                    result.Add(New InventoryLaboratory With {.LaboratoryId = Convert.ToInt32(reader("laboratory_id")), .LabNumber = Convert.ToInt32(reader("lab_number"))})
                End While
            End Using
        End Using
        Return result
    End Function

    ''' Purpose: Counts computers by status and remaining PC slots. ZDashboard uses it for the summary boxes.
    Public Function LoadDashboardSummary(Optional laboratoryId As Integer? = Nothing) As InventoryDashboardSummary
        Const sql As String = "SELECT COUNT(DISTINCT l.laboratory_id) * 25 AS total_slots, COUNT(i.inventory_id) AS total_computers, COALESCE(SUM(CASE WHEN i.status = 'In Use' THEN 1 ELSE 0 END), 0) AS in_use_count, COALESCE(SUM(CASE WHEN i.status = 'Spare' THEN 1 ELSE 0 END), 0) AS spare_count, COALESCE(SUM(CASE WHEN i.status = 'Under Repair' THEN 1 ELSE 0 END), 0) AS repair_count, COALESCE(SUM(CASE WHEN i.status = 'Retired' THEN 1 ELSE 0 END), 0) AS retired_count FROM laboratory_tbl l LEFT JOIN inventory_tbl i ON i.laboratory_id = l.laboratory_id WHERE (@laboratory_id IS NULL OR l.laboratory_id = @laboratory_id)"
        Dim summary As New InventoryDashboardSummary()

        Using connection As New MySqlConnection(ConnectionString),
              command As New MySqlCommand(sql, connection)
            Dim laboratoryParameter = command.Parameters.Add("@laboratory_id", MySqlDbType.UInt32)
            If laboratoryId.HasValue Then
                laboratoryParameter.Value = Convert.ToUInt32(laboratoryId.Value)
            Else
                laboratoryParameter.Value = DBNull.Value
            End If

            connection.Open()
            Using reader = command.ExecuteReader()
                If reader.Read() Then
                    summary.TotalSlots = Convert.ToInt32(reader("total_slots"))
                    summary.TotalComputers = Convert.ToInt32(reader("total_computers"))
                    summary.InUseComputers = Convert.ToInt32(reader("in_use_count"))
                    summary.SpareComputers = Convert.ToInt32(reader("spare_count"))
                    summary.UnderRepairComputers = Convert.ToInt32(reader("repair_count"))
                    summary.RetiredComputers = Convert.ToInt32(reader("retired_count"))
                End If
            End Using
        End Using

        summary.AvailableSlots = Math.Max(0, summary.TotalSlots - summary.TotalComputers)
        Return summary
    End Function

    ''' Purpose: Reads the computers in one lab. ZInventory uses it to build the computer cards.
    Public Function LoadComputers(laboratoryId As Integer) As List(Of InventoryComputer)
        Dim result As New List(Of InventoryComputer)
        Using connection As New MySqlConnection(ConnectionString),
              command As New MySqlCommand("SELECT i.inventory_id, i.laboratory_id, l.lab_number, i.pc_number, i.status, i.purchase_date, i.warranty_end_date, i.last_maintenance_date, i.motherboard, i.cpu, i.gpu, i.psu, i.chassis, i.monitor, i.keyboard, i.mouse FROM inventory_tbl i INNER JOIN laboratory_tbl l ON l.laboratory_id = i.laboratory_id WHERE i.laboratory_id = @laboratory_id ORDER BY i.pc_number", connection)
            command.Parameters.Add("@laboratory_id", MySqlDbType.UInt32).Value = laboratoryId
            connection.Open()
            Using reader = command.ExecuteReader()
                While reader.Read()
                    result.Add(ReadComputer(reader))
                End While
            End Using
        End Using
        Return result
    End Function

    ''' Purpose: Finds computers whose part details match the search words. ZInventory uses it when the user searches.
    Public Function SearchComputers(componentTerm As String) As List(Of InventoryComputer)
        Dim result As New List(Of InventoryComputer)
        Const sql As String = "SELECT i.inventory_id, i.laboratory_id, l.lab_number, i.pc_number, i.status, i.purchase_date, i.warranty_end_date, i.last_maintenance_date, i.motherboard, i.cpu, i.gpu, i.psu, i.chassis, i.monitor, i.keyboard, i.mouse FROM inventory_tbl i INNER JOIN laboratory_tbl l ON l.laboratory_id = i.laboratory_id WHERE i.motherboard LIKE @term OR i.cpu LIKE @term OR i.gpu LIKE @term OR i.psu LIKE @term OR i.chassis LIKE @term OR i.monitor LIKE @term OR i.keyboard LIKE @term OR i.mouse LIKE @term OR EXISTS (SELECT 1 FROM inventory_ram r WHERE r.inventory_id = i.inventory_id AND (r.ram_type LIKE @term OR r.description LIKE @term)) OR EXISTS (SELECT 1 FROM inventory_storage s WHERE s.inventory_id = i.inventory_id AND (s.drive_type LIKE @term OR s.description LIKE @term)) ORDER BY l.lab_number, i.pc_number"
        Using connection As New MySqlConnection(ConnectionString),
              command As New MySqlCommand(sql, connection)
            command.Parameters.Add("@term", MySqlDbType.VarChar, 255).Value = "%" & componentTerm.Trim() & "%"
            connection.Open()
            Using reader = command.ExecuteReader()
                While reader.Read()
                    result.Add(ReadComputer(reader))
                End While
            End Using
        End Using
        Return result
    End Function

    ''' Purpose: Reads one computer and its RAM and storage rows. ZView and ZEdit use it when opening a selected computer.
    Public Function LoadComputer(inventoryId As Integer) As InventoryComputer
        Dim record As InventoryComputer = Nothing
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            Using command As New MySqlCommand("SELECT i.inventory_id, i.laboratory_id, l.lab_number, i.pc_number, i.status, i.purchase_date, i.warranty_end_date, i.last_maintenance_date, i.motherboard, i.cpu, i.gpu, i.psu, i.chassis, i.monitor, i.keyboard, i.mouse FROM inventory_tbl i INNER JOIN laboratory_tbl l ON l.laboratory_id = i.laboratory_id WHERE i.inventory_id = @inventory_id", connection)
                command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = inventoryId
                Using reader = command.ExecuteReader()
                    If reader.Read() Then record = ReadComputer(reader)
                End Using
            End Using
            If record Is Nothing Then Return Nothing
            Using command As New MySqlCommand("SELECT ram_row_no, ram_type, description, capacity_gb, quantity FROM inventory_ram WHERE inventory_id = @inventory_id ORDER BY ram_row_no", connection)
                command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = inventoryId
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        record.RamRows.Add(New InventoryRamRow With {.RowNo = Convert.ToInt32(reader("ram_row_no")), .RamType = DbString(reader("ram_type")), .Description = DbString(reader("description")), .CapacityGb = Convert.ToUInt32(reader("capacity_gb")), .Quantity = Convert.ToInt32(reader("quantity"))})
                    End While
                End Using
            End Using
            Using command As New MySqlCommand("SELECT storage_row_no, drive_type, description, capacity_gb, quantity FROM inventory_storage WHERE inventory_id = @inventory_id ORDER BY storage_row_no", connection)
                command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = inventoryId
                Using reader = command.ExecuteReader()
                    While reader.Read()
                        record.StorageRows.Add(New InventoryStorageRow With {.RowNo = Convert.ToInt32(reader("storage_row_no")), .DriveType = Convert.ToString(reader("drive_type")), .Description = DbString(reader("description")), .CapacityGb = Convert.ToUInt32(reader("capacity_gb")), .Quantity = Convert.ToInt32(reader("quantity"))})
                    End While
                End Using
            End Using
        End Using
        Return record
    End Function

    ''' Purpose: Turns one database row into an InventoryComputer object. The database loading functions use it.
    Private Function ReadComputer(reader As MySqlDataReader) As InventoryComputer
        Return New InventoryComputer With {
            .InventoryId = Convert.ToInt32(reader("inventory_id")), .LaboratoryId = Convert.ToInt32(reader("laboratory_id")),
            .LabNumber = Convert.ToInt32(reader("lab_number")), .PcNumber = Convert.ToInt32(reader("pc_number")),
            .Status = Convert.ToString(reader("status")), .PurchaseDate = DbDate(reader("purchase_date")),
            .WarrantyEndDate = DbDate(reader("warranty_end_date")), .LastMaintenanceDate = DbDate(reader("last_maintenance_date")),
            .Motherboard = Convert.ToString(reader("motherboard")), .Cpu = Convert.ToString(reader("cpu")), .Gpu = Convert.ToString(reader("gpu")),
            .Psu = Convert.ToString(reader("psu")), .Chassis = Convert.ToString(reader("chassis")), .Monitor = DbString(reader("monitor")),
            .Keyboard = DbString(reader("keyboard")), .Mouse = DbString(reader("mouse"))
        }
    End Function

    ''' Purpose: Turns a database value into safe text, using blank text when the database value is empty. Database readers use it.
    Private Function DbString(value As Object) As String
        If value Is Nothing OrElse value Is DBNull.Value Then Return ""
        Return Convert.ToString(value)
    End Function

    ''' Purpose: Turns a database value into a date, or Nothing when no date was saved. Database readers use it.
    Private Function DbDate(value As Object) As DateTime?
        If value Is Nothing OrElse value Is DBNull.Value Then Return Nothing
        Return Convert.ToDateTime(value).Date
    End Function

    ''' Purpose: Changes one computer status to Retired. ZInventory calls it from the Retire card action.
    Public Sub RetireComputer(inventoryId As Integer)
        Using connection As New MySqlConnection(ConnectionString),
              command As New MySqlCommand("UPDATE inventory_tbl SET status = 'Retired' WHERE inventory_id = @inventory_id", connection)
            command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = inventoryId
            connection.Open()
            If command.ExecuteNonQuery() = 0 Then Throw New InvalidOperationException("The computer no longer exists.")
        End Using
    End Sub

    ''' Purpose: Saves a new lab number. ZInventory calls it after the user adds a lab.
    Public Sub AddLaboratory(labNumber As Integer)
        Using connection As New MySqlConnection(ConnectionString),
              command As New MySqlCommand("INSERT INTO laboratory_tbl (lab_number) VALUES (@lab_number)", connection)
            command.Parameters.Add("@lab_number", MySqlDbType.UInt16).Value = labNumber
            connection.Open()
            command.ExecuteNonQuery()
        End Using
    End Sub

    ''' Purpose: Removes a lab only if no computers are inside it. ZInventory calls it from Delete Lab.
    Public Sub DeleteLaboratory(laboratoryId As Integer)
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            Using transaction = connection.BeginTransaction()
                Using countCommand As New MySqlCommand("SELECT COUNT(*) FROM inventory_tbl WHERE laboratory_id = @laboratory_id", connection, transaction)
                    countCommand.Parameters.Add("@laboratory_id", MySqlDbType.UInt32).Value = laboratoryId
                    If Convert.ToInt32(countCommand.ExecuteScalar()) > 0 Then Throw New InvalidOperationException("This laboratory still has computers. Delete or move those computers before deleting the laboratory.")
                End Using
                Using deleteCommand As New MySqlCommand("DELETE FROM laboratory_tbl WHERE laboratory_id = @laboratory_id", connection, transaction)
                    deleteCommand.Parameters.Add("@laboratory_id", MySqlDbType.UInt32).Value = laboratoryId
                    If deleteCommand.ExecuteNonQuery() = 0 Then Throw New InvalidOperationException("The laboratory no longer exists.")
                End Using
                transaction.Commit()
            End Using
        End Using
    End Sub

    ''' Purpose: Deletes one computer and its RAM and storage rows. ZInventory calls it after delete confirmation.
    Public Sub DeleteComputer(inventoryId As Integer)
        Using connection As New MySqlConnection(ConnectionString)
            connection.Open()
            Using transaction = connection.BeginTransaction()
                For Each tableName As String In {"inventory_ram", "inventory_storage"}
                    Using command As New MySqlCommand($"DELETE FROM {tableName} WHERE inventory_id = @inventory_id", connection, transaction)
                        command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = inventoryId
                        command.ExecuteNonQuery()
                    End Using
                Next
                Using command As New MySqlCommand("DELETE FROM inventory_tbl WHERE inventory_id = @inventory_id", connection, transaction)
                    command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = inventoryId
                    If command.ExecuteNonQuery() = 0 Then Throw New InvalidOperationException("The computer no longer exists.")
                End Using
                transaction.Commit()
            End Using
        End Using
    End Sub
End Module
