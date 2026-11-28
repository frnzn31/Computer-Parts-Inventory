Imports System.Data
Imports System.Collections.Generic
Imports MySql.Data.MySqlClient

Public Class Infocreate
    Private storageCapacityComboBoxes As ComboBox()
    Private ramCapacityComboBoxes As ComboBox()
    Private storageDriveTypeComboBoxes As ComboBox()

    Private Sub Infocreate_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeCapacityControlsForDesigner()
    End Sub

    Friend Sub InitializeCapacityControlsForDesigner()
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

    Private Sub Btnew_Click(sender As Object, e As EventArgs) Handles Btnew.Click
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

        Dim inventoryId As Long = 0
        Dim pcNumber As Long = 0
        Dim insertSucceeded As Boolean = False

        Try
            openCon()
            If con.State <> ConnectionState.Open Then Return

            Using transaction As MySqlTransaction = con.BeginTransaction()
                Try
                    RenumberLab(cblabnumber.Text.Trim(), transaction)
                    pcNumber = GetNextPcNumber(cblabnumber.Text.Trim(), transaction)
                    Dim insertInventory As String =
                        "INSERT INTO inventory_tbl (lab_number, pc_number, motherboard, cpu, gpu, psu, chassis, monitor, keyboard, mouse) " &
                        "VALUES (@lab_number, @pc_number, @motherboard, @cpu, @gpu, @psu, @chassis, @monitor, @keyboard, @mouse)"

                    Using insertCommand As New MySqlCommand(insertInventory, con, transaction)
                        insertCommand.Parameters.Add("@lab_number", MySqlDbType.VarChar).Value = cblabnumber.Text.Trim()
                        insertCommand.Parameters.AddWithValue("@pc_number", pcNumber)
                        insertCommand.Parameters.Add("@motherboard", MySqlDbType.VarChar).Value = txtMotherboard.Text.Trim()
                        insertCommand.Parameters.Add("@cpu", MySqlDbType.VarChar).Value = txtCPU.Text.Trim()
                        insertCommand.Parameters.Add("@gpu", MySqlDbType.VarChar).Value = txtGPU.Text.Trim()
                        insertCommand.Parameters.Add("@psu", MySqlDbType.VarChar).Value = txtPSU.Text.Trim()
                        insertCommand.Parameters.Add("@chassis", MySqlDbType.VarChar).Value = txtChassis.Text.Trim()
                        insertCommand.Parameters.Add("@monitor", MySqlDbType.VarChar).Value = DatabaseText(txtMonitor.Text)
                        insertCommand.Parameters.Add("@keyboard", MySqlDbType.VarChar).Value = DatabaseText(txtKeyboard.Text)
                        insertCommand.Parameters.Add("@mouse", MySqlDbType.VarChar).Value = DatabaseText(txtMouse.Text)
                        insertCommand.ExecuteNonQuery()
                        inventoryId = insertCommand.LastInsertedId
                    End Using

                    Dim storageDescriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
                    Dim storageTypes As ComboBox() = storageDriveTypeComboBoxes
                    For index = 0 To storageRows.Length - 1
                        If storageRows(index) Then
                            Dim insertStorage As String =
                                "INSERT INTO inventory_storage (inventory_id, storage_row_no, drive_type, description, capacity_gb, quantity) " &
                                "VALUES (@inventory_id, @row_no, @drive_type, @description, @capacity_gb, @quantity)"
                            Using insertCommand As New MySqlCommand(insertStorage, con, transaction)
                                insertCommand.Parameters.AddWithValue("@inventory_id", inventoryId)
                                insertCommand.Parameters.AddWithValue("@row_no", index + 1)
                                insertCommand.Parameters.AddWithValue("@drive_type", storageTypes(index).Text)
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
                                insertCommand.Parameters.AddWithValue("@inventory_id", inventoryId)
                                insertCommand.Parameters.AddWithValue("@row_no", index + 1)
                                insertCommand.Parameters.Add("@description", MySqlDbType.VarChar).Value = DatabaseText(ramDescriptions(index).Text)
                                insertCommand.Parameters.AddWithValue("@capacity_gb", ramCapacityGb(index))
                                insertCommand.Parameters.AddWithValue("@quantity", ramQuantities(index))
                                insertCommand.ExecuteNonQuery()
                            End Using
                        End If
                    Next

                    transaction.Commit()
                    insertSucceeded = True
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

        If insertSucceeded Then
            lblpcnumber.Text = "PC" & pcNumber.ToString()
            Inventory.RefreshPcNumbers(inventoryId)
            ClearFormInputs()
            lblmessage.Text = "COMPLETE ADD"
            Timer1.Stop()
            Timer1.Start()
        End If
    End Sub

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



    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dasboard.Show()
        Me.Hide()

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Infoupdate.Show()
        Me.Hide()

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        Inventory.Show()
        Me.Hide()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LogIn.Show()
        Me.Hide()

    End Sub

    Private Sub Btclear_Click(sender As Object, e As EventArgs) Handles Btclear.Click
        ClearFormInputs()
    End Sub

    Private Sub ClearFormInputs()
        txtMotherboard.Clear()
        txtCPU.Clear()
        txtGPU.Clear()
        txtPSU.Clear()
        txtChassis.Clear()

        txtStorage1.Clear()
        txtStorage2.Clear()
        txtStorage3.Clear()
        txtStorage4.Clear()

        cmbStorageQty1.SelectedIndex = -1
        cmbStorageQty2.SelectedIndex = -1
        cmbStorageQty3.SelectedIndex = -1
        cmbStorageQty4.SelectedIndex = -1

        txtRAM1.Clear()
        txtRAM2.Clear()
        txtRAM3.Clear()
        txtRAM4.Clear()

        cmbRamQty1.SelectedIndex = -1
        cmbRamQty2.SelectedIndex = -1
        cmbRamQty3.SelectedIndex = -1
        cmbRamQty4.SelectedIndex = -1
        ClearCapacitySelections()

        txtMonitor.Clear()
        txtKeyboard.Clear()
        txtMouse.Clear()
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
        Dim driveTypes As ComboBox() = storageDriveTypeComboBoxes
        Dim capacitySelections As ComboBox() = storageCapacityComboBoxes
        Dim quantitySelections As ComboBox() = {cmbStorageQty1, cmbStorageQty2, cmbStorageQty3, cmbStorageQty4}
        Dim totalQuantity As Integer = 0

        ReDim capacities(3)
        ReDim quantities(3)
        ReDim rowIsUsed(3)

        For index = 0 To descriptions.Length - 1
            Dim hasDescription As Boolean = Not String.IsNullOrWhiteSpace(descriptions(index).Text)
            Dim hasDriveType As Boolean = Not String.IsNullOrWhiteSpace(driveTypes(index).Text)
            Dim hasCapacity As Boolean = Not String.IsNullOrWhiteSpace(capacitySelections(index).Text)
            Dim quantityText As String = quantitySelections(index).Text.Trim()
            Dim hasQuantity As Boolean = quantityText <> "" AndAlso quantityText <> "N/A"
            Dim rowHasData As Boolean = hasDescription OrElse hasDriveType OrElse hasCapacity OrElse hasQuantity

            If Not rowHasData Then Continue For

            If Not hasDriveType Then
                validationMessage = "Select SSD or HDD for Storage row " & (index + 1) & "."
                controlToFocus = driveTypes(index)
                Return False
            End If

            If Not hasCapacity OrElse Not TryParseCapacityGb(capacitySelections(index).Text, capacities(index)) Then
                validationMessage = "Select a valid capacity for Storage row " & (index + 1) & "."
                controlToFocus = capacitySelections(index)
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
        Dim capacitySelections As ComboBox() = ramCapacityComboBoxes
        Dim quantitySelections As ComboBox() = {cmbRamQty1, cmbRamQty2, cmbRamQty3, cmbRamQty4}
        Dim totalQuantity As Integer = 0

        ReDim capacities(3)
        ReDim quantities(3)
        ReDim rowIsUsed(3)

        For index = 0 To descriptions.Length - 1
            Dim hasDescription As Boolean = Not String.IsNullOrWhiteSpace(descriptions(index).Text)
            Dim hasCapacity As Boolean = Not String.IsNullOrWhiteSpace(capacitySelections(index).Text)
            Dim quantityText As String = quantitySelections(index).Text.Trim()
            Dim hasQuantity As Boolean = quantityText <> "" AndAlso quantityText <> "N/A"
            Dim rowHasData As Boolean = hasDescription OrElse hasCapacity OrElse hasQuantity

            If Not rowHasData Then Continue For

            If Not hasCapacity OrElse Not TryParseCapacityGb(capacitySelections(index).Text, capacities(index)) Then
                validationMessage = "Select a valid capacity for RAM row " & (index + 1) & "."
                controlToFocus = capacitySelections(index)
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

    Private Function DatabaseText(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then
            Return DBNull.Value
        End If

        Return value.Trim()
    End Function

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblmessage.Text = ""

        Timer1.Stop()
    End Sub

    Private Sub ClearCapacitySelections()
        If storageCapacityComboBoxes IsNot Nothing Then
            For Each comboBox In storageCapacityComboBoxes
                comboBox.SelectedIndex = -1
            Next
        End If

        If ramCapacityComboBoxes IsNot Nothing Then
            For Each comboBox In ramCapacityComboBoxes
                comboBox.SelectedIndex = -1
            Next
        End If

        If storageDriveTypeComboBoxes IsNot Nothing Then
            For Each comboBox In storageDriveTypeComboBoxes
                comboBox.SelectedIndex = -1
            Next
        End If
    End Sub

End Class