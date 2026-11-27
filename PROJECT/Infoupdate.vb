Imports System.Data
Imports System.Collections.Generic
Imports MySql.Data.MySqlClient

Public Class Infoupdate
    Private storageCapacityComboBoxes As ComboBox()
    Private ramCapacityComboBoxes As ComboBox()
    Private storageDriveTypeComboBoxes As ComboBox()
    Private selectedInventoryId As Long
    Private selectedPcNumber As Long

    Private Sub Infoupdate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeCapacityControlsForDesigner()
    End Sub

    Friend Sub InitializeCapacityControlsForDesigner()
        EnsureCapacityControls()
    End Sub

    Public Sub SetCapacitySelections(storageValues As String(), ramValues As String())
        EnsureCapacityControls()
        SetSelections(storageCapacityComboBoxes, storageValues)
        SetSelections(ramCapacityComboBoxes, ramValues)
    End Sub

    Public Sub SetDriveTypeSelections(values As String())
        EnsureCapacityControls()
        SetSelections(storageDriveTypeComboBoxes, values)
    End Sub

    Public Sub SetInventoryId(inventoryId As Long)
        selectedInventoryId = inventoryId
    End Sub

    Public Sub SetPcNumberSelection(pcNumber As Long)
        selectedPcNumber = pcNumber
        Dim pcLabel As String = "PC" & pcNumber.ToString()
        cbcomputernumber.Items.Clear()
        cbcomputernumber.Items.Add(pcLabel)
        cbcomputernumber.SelectedIndex = 0
    End Sub

    Public Sub SetLabSelection(labNumber As String)
        If Not cblabnumber.Items.Contains(labNumber) Then
            cblabnumber.Items.Add(labNumber)
        End If
        cblabnumber.SelectedItem = labNumber
    End Sub

    Private Sub EnsureCapacityControls()
        storageCapacityComboBoxes = {
            cmbStorageCapacity1, cmbStorageCapacity2, cmbStorageCapacity3, cmbStorageCapacity4
        }
        ramCapacityComboBoxes = {
            cmbRamCapacity1, cmbRamCapacity2, cmbRamCapacity3, cmbRamCapacity4
        }
        storageDriveTypeComboBoxes = {
            cmbStorageDriveType1, cmbStorageDriveType2, cmbStorageDriveType3, cmbStorageDriveType4
        }
    End Sub

    Private Shared Sub SetSelections(comboBoxes As ComboBox(), values As String())
        For index = 0 To comboBoxes.Length - 1
            If String.IsNullOrWhiteSpace(values(index)) Then
                comboBoxes(index).SelectedIndex = -1
            Else
                comboBoxes(index).SelectedItem = values(index)
            End If
        Next
    End Sub

    Private Sub btsave_Click(sender As Object, e As EventArgs) Handles btsave.Click
        If Not ValidateRequiredFields() Then
            Return
        End If

        Dim storageCapacityGb As Integer()
        Dim storageQuantities As Integer()
        Dim storageRows As Boolean()
        Dim ramCapacityGb As Integer()
        Dim ramQuantities As Integer()
        Dim ramRows As Boolean()
        Dim validationMessage As String = ""
        Dim controlToFocus As Control = Nothing

        If Not ValidateStorageRows(storageCapacityGb, storageQuantities, storageRows, validationMessage, controlToFocus) Then
            MessageBox.Show(validationMessage)
            If controlToFocus IsNot Nothing Then controlToFocus.Focus()
            Return
        End If

        If Not ValidateRamRows(ramCapacityGb, ramQuantities, ramRows, validationMessage, controlToFocus) Then
            MessageBox.Show(validationMessage)
            If controlToFocus IsNot Nothing Then controlToFocus.Focus()
            Return
        End If

        Dim updateSucceeded As Boolean = False
        Dim newPcNumber As Long = 0

        Try
            openCon()
            If con.State <> ConnectionState.Open Then Return

            Using transaction As MySqlTransaction = con.BeginTransaction()
                Dim recordFound As Boolean
                Dim currentLabNumber As String = ""
                Dim currentPcNumber As Long = 0
                Dim unchanged As Boolean = RecordIsUnchanged(
                    transaction,
                    storageCapacityGb,
                    storageQuantities,
                    storageRows,
                    ramCapacityGb,
                    ramQuantities,
                    ramRows,
                    recordFound,
                    currentLabNumber,
                    currentPcNumber)

                If Not recordFound Then
                    transaction.Rollback()
                    MessageBox.Show("The selected PC could not be found.")
                    Return
                End If

                If unchanged Then
                    transaction.Rollback()
                    MessageBox.Show("No changes detected. Please input new data for at least one field.")
                    Return
                End If

                Dim destinationLab As String = cblabnumber.Text.Trim()
                newPcNumber = currentPcNumber
                If Not String.Equals(destinationLab, currentLabNumber, StringComparison.Ordinal) Then
                    RenumberLab(destinationLab, transaction)
                    newPcNumber = GetNextPcNumber(destinationLab, transaction)
                End If

                Try
                    Dim updateInventory As String =
                        "UPDATE inventory_tbl SET lab_number = @lab_number, pc_number = @pc_number, " &
                        "motherboard = @motherboard, cpu = @cpu, " &
                        "gpu = @gpu, psu = @psu, chassis = @chassis, monitor = @monitor, keyboard = @keyboard, " &
                        "mouse = @mouse WHERE inventory_id = @inventory_id"

                    Using updateCommand As New MySqlCommand(updateInventory, con, transaction)
                        updateCommand.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
                        updateCommand.Parameters.Add("@lab_number", MySqlDbType.VarChar).Value = destinationLab
                        updateCommand.Parameters.AddWithValue("@pc_number", newPcNumber)
                        updateCommand.Parameters.Add("@motherboard", MySqlDbType.VarChar).Value = txtMotherboard.Text.Trim()
                        updateCommand.Parameters.Add("@cpu", MySqlDbType.VarChar).Value = txtCPU.Text.Trim()
                        updateCommand.Parameters.Add("@gpu", MySqlDbType.VarChar).Value = txtGPU.Text.Trim()
                        updateCommand.Parameters.Add("@psu", MySqlDbType.VarChar).Value = txtPSU.Text.Trim()
                        updateCommand.Parameters.Add("@chassis", MySqlDbType.VarChar).Value = txtChassis.Text.Trim()
                        updateCommand.Parameters.Add("@monitor", MySqlDbType.VarChar).Value = DatabaseText(txtMonitor.Text)
                        updateCommand.Parameters.Add("@keyboard", MySqlDbType.VarChar).Value = DatabaseText(txtKeyboard.Text)
                        updateCommand.Parameters.Add("@mouse", MySqlDbType.VarChar).Value = DatabaseText(txtMouse.Text)
                        updateCommand.ExecuteNonQuery()
                    End Using

                    If Not String.Equals(destinationLab, currentLabNumber, StringComparison.Ordinal) Then
                        RenumberLab(currentLabNumber, transaction)
                    End If

                    Using deleteStorage As New MySqlCommand(
                        "DELETE FROM inventory_storage WHERE inventory_id = @inventory_id", con, transaction)
                        deleteStorage.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
                        deleteStorage.ExecuteNonQuery()
                    End Using

                    Using deleteRam As New MySqlCommand(
                        "DELETE FROM inventory_ram WHERE inventory_id = @inventory_id", con, transaction)
                        deleteRam.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
                        deleteRam.ExecuteNonQuery()
                    End Using

                    Dim storageDescriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
                    For index = 0 To storageRows.Length - 1
                        If storageRows(index) Then
                            Dim insertStorage As String =
                                "INSERT INTO inventory_storage (inventory_id, storage_row_no, drive_type, description, capacity_gb, quantity) " &
                                "VALUES (@inventory_id, @row_no, @drive_type, @description, @capacity_gb, @quantity)"
                            Using insertCommand As New MySqlCommand(insertStorage, con, transaction)
                                insertCommand.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
                                insertCommand.Parameters.AddWithValue("@row_no", index + 1)
                                insertCommand.Parameters.AddWithValue("@drive_type", storageDriveTypeComboBoxes(index).Text)
                                insertCommand.Parameters.Add("@description", MySqlDbType.VarChar).Value = DatabaseText(storageDescriptions(index).Text)
                                insertCommand.Parameters.AddWithValue("@capacity_gb", storageCapacityGb(index))
                                insertCommand.Parameters.AddWithValue("@quantity", storageQuantities(index))
                                insertCommand.ExecuteNonQuery()
                            End Using
                        End If
                    Next

                    Dim ramDescriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
                    For index = 0 To ramRows.Length - 1
                        If ramRows(index) Then
                            Dim insertRam As String =
                                "INSERT INTO inventory_ram (inventory_id, ram_row_no, description, capacity_gb, quantity) " &
                                "VALUES (@inventory_id, @row_no, @description, @capacity_gb, @quantity)"
                            Using insertCommand As New MySqlCommand(insertRam, con, transaction)
                                insertCommand.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
                                insertCommand.Parameters.AddWithValue("@row_no", index + 1)
                                insertCommand.Parameters.Add("@description", MySqlDbType.VarChar).Value = DatabaseText(ramDescriptions(index).Text)
                                insertCommand.Parameters.AddWithValue("@capacity_gb", ramCapacityGb(index))
                                insertCommand.Parameters.AddWithValue("@quantity", ramQuantities(index))
                                insertCommand.ExecuteNonQuery()
                            End Using
                        End If
                    Next

                    transaction.Commit()
                    selectedPcNumber = newPcNumber
                    updateSucceeded = True
                Catch
                    transaction.Rollback()
                    Throw
                End Try
            End Using
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            closeCon()
        End Try

        If updateSucceeded Then
            SetPcNumberSelection(selectedPcNumber)
            Inventory.RefreshPcNumbers(selectedInventoryId)
            lblmessage.Text = "COMPLETE UPDATE"
            Timer1.Stop()
            Timer1.Start()
        End If
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dasboard.Show()
        Me.Hide()

    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        Inventory.Show()
        Me.Hide()

    End Sub


    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Infocreate.Show()
        Me.Hide()

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LogIn.Show()
        Me.Hide()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblmessage.Text = ""

        Timer1.Stop()
    End Sub

    Private Function ValidateRequiredFields() As Boolean
        If String.IsNullOrWhiteSpace(cblabnumber.Text) Then
            MessageBox.Show("Select a laboratory.")
            cblabnumber.Focus()
            Return False
        End If

        Dim requiredFields As TextBox() = {txtMotherboard, txtCPU, txtGPU, txtPSU, txtChassis}
        Dim fieldNames As String() = {"Motherboard", "CPU", "GPU", "PSU", "Chassis"}

        For index = 0 To requiredFields.Length - 1
            If String.IsNullOrWhiteSpace(requiredFields(index).Text) Then
                MessageBox.Show("Input " & fieldNames(index))
                requiredFields(index).Focus()
                Return False
            End If
        Next

        Return True
    End Function

    Private Function ValidateStorageRows(ByRef capacities As Integer(),
                                         ByRef quantities As Integer(),
                                         ByRef rowIsUsed As Boolean(),
                                         ByRef validationMessage As String,
                                         ByRef controlToFocus As Control) As Boolean
        Dim descriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        Dim quantitySelections As ComboBox() = {cmbStorageQty1, cmbStorageQty2, cmbStorageQty3, cmbStorageQty4}
        Dim totalQuantity As Integer = 0

        ReDim capacities(3)
        ReDim quantities(3)
        ReDim rowIsUsed(3)

        For index = 0 To descriptions.Length - 1
            Dim hasDescription As Boolean = Not String.IsNullOrWhiteSpace(descriptions(index).Text)
            Dim hasDriveType As Boolean = Not String.IsNullOrWhiteSpace(storageDriveTypeComboBoxes(index).Text)
            Dim hasCapacity As Boolean = Not String.IsNullOrWhiteSpace(storageCapacityComboBoxes(index).Text)
            Dim quantityText As String = quantitySelections(index).Text.Trim()
            Dim hasQuantity As Boolean = quantityText <> "" AndAlso quantityText <> "N/A"
            Dim rowHasData As Boolean = hasDescription OrElse hasDriveType OrElse hasCapacity OrElse hasQuantity

            If Not rowHasData Then Continue For

            If Not hasDriveType Then
                validationMessage = "Select SSD or HDD for Storage row " & (index + 1) & "."
                controlToFocus = storageDriveTypeComboBoxes(index)
                Return False
            End If

            If Not hasCapacity OrElse Not TryParseCapacityGb(storageCapacityComboBoxes(index).Text, capacities(index)) Then
                validationMessage = "Select a valid capacity for Storage row " & (index + 1) & "."
                controlToFocus = storageCapacityComboBoxes(index)
                Return False
            End If

            If Not hasQuantity OrElse Not TryParseQuantity(quantityText, quantities(index)) Then
                validationMessage = "Select a valid quantity for Storage row " & (index + 1) & "."
                controlToFocus = quantitySelections(index)
                Return False
            End If

            totalQuantity += quantities(index)
            If totalQuantity > 4 Then
                validationMessage = "The total STORAGE quantity cannot be more than 4."
                controlToFocus = quantitySelections(index)
                Return False
            End If

            rowIsUsed(index) = True
        Next

        Return True
    End Function

    Private Function ValidateRamRows(ByRef capacities As Integer(),
                                     ByRef quantities As Integer(),
                                     ByRef rowIsUsed As Boolean(),
                                     ByRef validationMessage As String,
                                     ByRef controlToFocus As Control) As Boolean
        Dim descriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        Dim quantitySelections As ComboBox() = {cmbRamQty1, cmbRamQty2, cmbRamQty3, cmbRamQty4}
        Dim totalQuantity As Integer = 0

        ReDim capacities(3)
        ReDim quantities(3)
        ReDim rowIsUsed(3)

        For index = 0 To descriptions.Length - 1
            Dim hasDescription As Boolean = Not String.IsNullOrWhiteSpace(descriptions(index).Text)
            Dim hasCapacity As Boolean = Not String.IsNullOrWhiteSpace(ramCapacityComboBoxes(index).Text)
            Dim quantityText As String = quantitySelections(index).Text.Trim()
            Dim hasQuantity As Boolean = quantityText <> "" AndAlso quantityText <> "N/A"
            Dim rowHasData As Boolean = hasDescription OrElse hasCapacity OrElse hasQuantity

            If Not rowHasData Then Continue For

            If Not hasCapacity OrElse Not TryParseCapacityGb(ramCapacityComboBoxes(index).Text, capacities(index)) Then
                validationMessage = "Select a valid capacity for RAM row " & (index + 1) & "."
                controlToFocus = ramCapacityComboBoxes(index)
                Return False
            End If

            If Not hasQuantity OrElse Not TryParseQuantity(quantityText, quantities(index)) Then
                validationMessage = "Select a valid quantity for RAM row " & (index + 1) & "."
                controlToFocus = quantitySelections(index)
                Return False
            End If

            totalQuantity += quantities(index)
            If totalQuantity > 4 Then
                validationMessage = "The total RAM quantity cannot be more than 4."
                controlToFocus = quantitySelections(index)
                Return False
            End If

            rowIsUsed(index) = True
        Next

        Return True
    End Function

    Private Function RecordIsUnchanged(transaction As MySqlTransaction,
                                       storageCapacityGb As Integer(),
                                       storageQuantities As Integer(),
                                       storageRows As Boolean(),
                                       ramCapacityGb As Integer(),
                                       ramQuantities As Integer(),
                                       ramRows As Boolean(),
                                       ByRef recordFound As Boolean,
                                       ByRef currentLabNumber As String,
                                       ByRef currentPcNumber As Long) As Boolean
        recordFound = False
        currentLabNumber = ""
        currentPcNumber = 0

        Dim selectInventory As String =
            "SELECT lab_number, pc_number, motherboard, cpu, gpu, psu, chassis, monitor, keyboard, mouse " &
            "FROM inventory_tbl WHERE inventory_id = @inventory_id"

        Using selectCommand As New MySqlCommand(selectInventory, con, transaction)
            selectCommand.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
            Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                If Not reader.Read() Then Return False

                recordFound = True
                currentLabNumber = ReadDatabaseText(reader, "lab_number")
                currentPcNumber = Convert.ToInt64(reader("pc_number"))
                If currentLabNumber <> cblabnumber.Text.Trim() OrElse
                   ReadDatabaseText(reader, "motherboard") <> txtMotherboard.Text.Trim() OrElse
                   ReadDatabaseText(reader, "cpu") <> txtCPU.Text.Trim() OrElse
                   ReadDatabaseText(reader, "gpu") <> txtGPU.Text.Trim() OrElse
                   ReadDatabaseText(reader, "psu") <> txtPSU.Text.Trim() OrElse
                   ReadDatabaseText(reader, "chassis") <> txtChassis.Text.Trim() OrElse
                   ReadDatabaseText(reader, "monitor") <> txtMonitor.Text.Trim() OrElse
                   ReadDatabaseText(reader, "keyboard") <> txtKeyboard.Text.Trim() OrElse
                   ReadDatabaseText(reader, "mouse") <> txtMouse.Text.Trim() Then
                    Return False
                End If
            End Using
        End Using

        Dim currentStorageRows(3) As Boolean
        Dim currentStorageDescriptions(3) As String
        Dim currentStorageTypes(3) As String
        Dim currentStorageCapacities(3) As Integer
        Dim currentStorageQuantities(3) As Integer

        Using selectCommand As New MySqlCommand(
            "SELECT storage_row_no, drive_type, description, capacity_gb, quantity " &
            "FROM inventory_storage WHERE inventory_id = @inventory_id", con, transaction)
            selectCommand.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
            Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                While reader.Read()
                    Dim rowNo As Integer = Convert.ToInt32(reader("storage_row_no"))
                    If rowNo >= 1 AndAlso rowNo <= 4 Then
                        Dim index As Integer = rowNo - 1
                        currentStorageRows(index) = True
                        currentStorageTypes(index) = ReadDatabaseText(reader, "drive_type")
                        currentStorageDescriptions(index) = ReadDatabaseText(reader, "description")
                        currentStorageCapacities(index) = Convert.ToInt32(reader("capacity_gb"))
                        currentStorageQuantities(index) = Convert.ToInt32(reader("quantity"))
                    End If
                End While
            End Using
        End Using

        Dim storageDescriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        For index = 0 To 3
            If currentStorageRows(index) <> storageRows(index) Then Return False
            If storageRows(index) AndAlso
               (currentStorageTypes(index) <> storageDriveTypeComboBoxes(index).Text OrElse
                currentStorageDescriptions(index) <> storageDescriptions(index).Text.Trim() OrElse
                currentStorageCapacities(index) <> storageCapacityGb(index) OrElse
                currentStorageQuantities(index) <> storageQuantities(index)) Then
                Return False
            End If
        Next

        Dim currentRamRows(3) As Boolean
        Dim currentRamDescriptions(3) As String
        Dim currentRamCapacities(3) As Integer
        Dim currentRamQuantities(3) As Integer

        Using selectCommand As New MySqlCommand(
            "SELECT ram_row_no, description, capacity_gb, quantity " &
            "FROM inventory_ram WHERE inventory_id = @inventory_id", con, transaction)
            selectCommand.Parameters.AddWithValue("@inventory_id", selectedInventoryId)
            Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                While reader.Read()
                    Dim rowNo As Integer = Convert.ToInt32(reader("ram_row_no"))
                    If rowNo >= 1 AndAlso rowNo <= 4 Then
                        Dim index As Integer = rowNo - 1
                        currentRamRows(index) = True
                        currentRamDescriptions(index) = ReadDatabaseText(reader, "description")
                        currentRamCapacities(index) = Convert.ToInt32(reader("capacity_gb"))
                        currentRamQuantities(index) = Convert.ToInt32(reader("quantity"))
                    End If
                End While
            End Using
        End Using

        Dim ramDescriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        For index = 0 To 3
            If currentRamRows(index) <> ramRows(index) Then Return False
            If ramRows(index) AndAlso
               (currentRamDescriptions(index) <> ramDescriptions(index).Text.Trim() OrElse
                currentRamCapacities(index) <> ramCapacityGb(index) OrElse
                currentRamQuantities(index) <> ramQuantities(index)) Then
                Return False
            End If
        Next

        Return True
    End Function

    Private Function ReadDatabaseText(reader As MySqlDataReader, columnName As String) As String
        If reader.IsDBNull(reader.GetOrdinal(columnName)) Then
            Return ""
        End If

        Return reader.GetString(reader.GetOrdinal(columnName))
    End Function

    Private Function DatabaseText(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If

        Return value.Trim()
    End Function

    Private Function TryParseCapacityGb(value As String, ByRef capacityGb As Integer) As Boolean
        Dim normalizedValue As String = value.Trim().ToUpperInvariant()
        Dim numberText As String
        Dim multiplier As Integer

        If normalizedValue.EndsWith(" GB") Then
            numberText = normalizedValue.Substring(0, normalizedValue.Length - 2).Trim()
            multiplier = 1
        ElseIf normalizedValue.EndsWith(" TB") Then
            numberText = normalizedValue.Substring(0, normalizedValue.Length - 2).Trim()
            multiplier = 1000
        Else
            Return False
        End If

        Dim capacityValue As Integer
        If Not Integer.TryParse(numberText, capacityValue) OrElse capacityValue <= 0 Then
            Return False
        End If

        capacityGb = capacityValue * multiplier
        Return True
    End Function

    Private Function TryParseQuantity(value As String, ByRef quantity As Integer) As Boolean
        Dim numberText As String = value.Trim().ToLowerInvariant().TrimEnd("x"c)
        Return Integer.TryParse(numberText, quantity) AndAlso quantity >= 1 AndAlso quantity <= 4
    End Function

    Private Function GetNextPcNumber(labNumber As String, transaction As MySqlTransaction) As Long
        Dim query As String =
            "SELECT pc_number FROM inventory_tbl WHERE lab_number = @lab_number " &
            "ORDER BY pc_number DESC LIMIT 1 FOR UPDATE"

        Using selectCommand As New MySqlCommand(query, con, transaction)
            selectCommand.Parameters.Add("@lab_number", MySqlDbType.VarChar).Value = labNumber
            Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                If reader.Read() Then
                    Return Convert.ToInt64(reader("pc_number")) + 1
                End If
            End Using
        End Using

        Return 1
    End Function

    Private Sub RenumberLab(labNumber As String, transaction As MySqlTransaction)
        Dim inventoryIds As New List(Of Long)()
        Dim maximumPcNumber As Long = 0

        Using selectCommand As New MySqlCommand(
            "SELECT inventory_id, pc_number FROM inventory_tbl " &
            "WHERE lab_number = @lab_number ORDER BY pc_number FOR UPDATE", con, transaction)
            selectCommand.Parameters.Add("@lab_number", MySqlDbType.VarChar).Value = labNumber
            Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                While reader.Read()
                    inventoryIds.Add(Convert.ToInt64(reader("inventory_id")))
                    maximumPcNumber = Math.Max(maximumPcNumber, Convert.ToInt64(reader("pc_number")))
                End While
            End Using
        End Using

        If inventoryIds.Count = 0 Then Return

        Dim offset As Long = maximumPcNumber + inventoryIds.Count + 1
        If maximumPcNumber + offset > 4294967295L Then
            Throw New InvalidOperationException("The PC number range for this laboratory is full.")
        End If

        Using temporaryUpdate As New MySqlCommand(
            "UPDATE inventory_tbl SET pc_number = pc_number + @offset WHERE lab_number = @lab_number",
            con,
            transaction)
            temporaryUpdate.Parameters.AddWithValue("@offset", offset)
            temporaryUpdate.Parameters.Add("@lab_number", MySqlDbType.VarChar).Value = labNumber
            temporaryUpdate.ExecuteNonQuery()
        End Using

        For index = 0 To inventoryIds.Count - 1
            Using updateCommand As New MySqlCommand(
                "UPDATE inventory_tbl SET pc_number = @pc_number " &
                "WHERE inventory_id = @inventory_id AND lab_number = @lab_number",
                con,
                transaction)
                updateCommand.Parameters.AddWithValue("@pc_number", index + 1)
                updateCommand.Parameters.AddWithValue("@inventory_id", inventoryIds(index))
                updateCommand.Parameters.Add("@lab_number", MySqlDbType.VarChar).Value = labNumber
                updateCommand.ExecuteNonQuery()
            End Using
        Next
    End Sub
End Class