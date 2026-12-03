' The Edit Computer wizard: loads a computer, checks changes, and saves them safely.
Imports MySql.Data.MySqlClient
Imports System.Text

Public Class ZEdit
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property InventoryId As Integer
    Private currentRecord As InventoryComputer

    ''' Purpose: Runs when MyBase.Load happens. Windows Forms calls this event handler automatically in ZEdit.
    Private Sub ZEdit_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureLifecycleControls()
        Try
            Dim record = InventoryDatabase.LoadComputer(InventoryId)
            If record Is Nothing Then
                MessageBox.Show("This computer no longer exists.", "Computer not found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DialogResult = DialogResult.Cancel
                Close()
                Return
            End If
            PopulateForm(record)
            ConfigureRowInteractions()
            currentRecord = record
            Text = $"Edit — Laboratory {record.LabNumber} / Computer {record.PcNumber}"
            Label37.Text = $"LABORATORY {record.LabNumber} / COMPUTER {record.PcNumber}"
            Label37.Width = 500
            ConfigureWizard()
        Catch ex As Exception
            MessageBox.Show("Could not load this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            DialogResult = DialogResult.Cancel
            Close()
        End Try
    End Sub

    ''' Purpose: Helps ZEdit configure wizard. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub ConfigureWizard()
        AddHandler btnPrevious.Click, AddressOf PreviousStep
        AddHandler btnNext.Click, AddressOf NextStep
        AddHandler tabMain.SelectedIndexChanged, AddressOf WizardTabChanged
        tabMain.SelectedIndex = 0
        UpdateWizardNavigation()
    End Sub

    ''' Purpose: Helps ZEdit wizard tab changed. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub WizardTabChanged(sender As Object, e As EventArgs)
        UpdateWizardNavigation()
        If tabMain.SelectedIndex = 3 Then
            If Not LifecycleStatusValid() Then Return
            RefreshReviewSummary()
        End If
    End Sub

    ''' Purpose: Helps ZEdit update wizard navigation. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub UpdateWizardNavigation()
        btnPrevious.Enabled = tabMain.SelectedIndex > 0
        btnNext.Visible = tabMain.SelectedIndex < 3
        btnSave.Visible = tabMain.SelectedIndex = 3
    End Sub

    ''' Purpose: Helps ZEdit previous step. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub PreviousStep(sender As Object, e As EventArgs)
        If tabMain.SelectedIndex > 0 Then tabMain.SelectedIndex -= 1
    End Sub

    ''' Purpose: Helps ZEdit next step. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub NextStep(sender As Object, e As EventArgs)
        If tabMain.SelectedIndex = 0 Then
            For Each field As TextBox In {txtMotherboard, txtCPU, txtGPU, txtPSU, txtChassis, txtMonitor, txtKeyboard, txtMouse}
                If String.IsNullOrWhiteSpace(field.Text) Then
                    MessageBox.Show("Complete the System Unit and Peripheral information before continuing.", "Missing required information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    field.Focus()
                    Return
                End If
            Next
        ElseIf tabMain.SelectedIndex = 1 Then
            Dim ramRows = ReadRamRows()
            If ramRows Is Nothing Then Return
            If ramRows.Count = 0 Then
                MessageBox.Show("Enter at least one complete RAM row before continuing.", "RAM required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtRAM1.Focus()
                Return
            End If
            Dim storageRows = ReadStorageRows()
            If storageRows Is Nothing Then Return
            If storageRows.Count = 0 Then
                MessageBox.Show("Enter at least one complete Storage row before continuing.", "Storage required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtStorage1.Focus()
                Return
            End If
        ElseIf tabMain.SelectedIndex = 2 Then
            If Not LifecycleStatusValid() OrElse Not LifecycleDatesValid() Then Return
        End If
        If tabMain.SelectedIndex < 3 Then tabMain.SelectedIndex += 1
    End Sub

    ''' Purpose: Helps ZEdit refresh review summary. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub RefreshReviewSummary()
        lblReviewIdentifier.Text = If(currentRecord Is Nothing, Label37.Text, $"Laboratory #{currentRecord.LabNumber}  ·  Computer #{currentRecord.PcNumber}")
        txtReviewSystem.Text = $"Motherboard: {ReviewValue(txtMotherboard.Text)}{Environment.NewLine}CPU: {ReviewValue(txtCPU.Text)}{Environment.NewLine}GPU: {ReviewValue(txtGPU.Text)}{Environment.NewLine}PSU: {ReviewValue(txtPSU.Text)}{Environment.NewLine}Chassis: {ReviewValue(txtChassis.Text)}"
        txtReviewPeripherals.Text = $"Monitor: {ReviewValue(txtMonitor.Text)}{Environment.NewLine}Keyboard: {ReviewValue(txtKeyboard.Text)}{Environment.NewLine}Mouse: {ReviewValue(txtMouse.Text)}"
        Dim ramSummary As New StringBuilder()
        Dim ramDescriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        Dim ramTypes As ComboBox() = {cbRamType1, cbRamType2, cbRamType3, cbRamType4}
        Dim ramCapacities As ComboBox() = {ComboBox10, ComboBox7, ComboBox6, ComboBox2}
        Dim ramQuantities As ComboBox() = {ComboBox9, ComboBox5, ComboBox3, ComboBox1}
        For i = 0 To 3
            If ramDescriptions(i).Text <> "" OrElse ramCapacities(i).Text <> "" Then ramSummary.AppendLine($"RAM {i + 1}: {ReviewValue(ramDescriptions(i).Text)}  ·  {ReviewValue(ramTypes(i).Text)}  ·  {ReviewValue(ramCapacities(i).Text)}  ·  {ReviewValue(ramQuantities(i).Text)}")
        Next
        Dim storageSummary As New StringBuilder()
        Dim storageDescriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        Dim storageTypes As ComboBox() = {cbDriveType1, cbDriveType2, cbDriveType3, cbDriveType4}
        Dim storageCapacities As ComboBox() = {cbCapacityStorage1, cbCapacityStorage2, cbCapacityStorage3, cbCapacityStorage4}
        Dim storageQuantities As ComboBox() = {cbQuantityStorage1, cbQuantityStorage2, cbQuantityStorage3, cbQuantityStorage4}
        For i = 0 To 3
            If storageDescriptions(i).Text <> "" OrElse storageCapacities(i).Text <> "" Then storageSummary.AppendLine($"Drive {i + 1}: {ReviewValue(storageDescriptions(i).Text)}  ·  {ReviewValue(storageTypes(i).Text)}  ·  {ReviewValue(storageCapacities(i).Text)}  ·  {ReviewValue(storageQuantities(i).Text)}")
        Next
        txtReviewRamStorage.Text = $"RAM{Environment.NewLine}{ramSummary}Storage{Environment.NewLine}{storageSummary}"
        txtReviewLifecycle.Text = $"Status: {ReviewValue(cbLifecycleStatus.Text)}{Environment.NewLine}Purchase date: {ReviewDate(dtPurchase)}{Environment.NewLine}Warranty end date: {ReviewDate(dtWarranty)}{Environment.NewLine}Last maintenance: {ReviewDate(dtMaintenance)}"
    End Sub

    ''' Purpose: Helps ZEdit review value. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function ReviewValue(value As String) As String
        Return If(String.IsNullOrWhiteSpace(value), "Not recorded", value.Trim())
    End Function

    ''' Purpose: Helps ZEdit review date. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function ReviewDate(picker As DateTimePicker) As String
        Return If(picker.Checked, picker.Value.ToString("yyyy-MM-dd"), "Not recorded")
    End Function

    ''' Purpose: Helps ZEdit populate form. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub PopulateForm(record As InventoryComputer)
        txtMotherboard.Text = record.Motherboard
        txtCPU.Text = record.Cpu
        txtGPU.Text = record.Gpu
        txtPSU.Text = record.Psu
        txtChassis.Text = record.Chassis
        txtMonitor.Text = record.Monitor
        txtKeyboard.Text = record.Keyboard
        txtMouse.Text = record.Mouse
        cbLifecycleStatus.SelectedItem = record.Status
        SetPickerDate(dtPurchase, record.PurchaseDate)
        SetPickerDate(dtWarranty, record.WarrantyEndDate)
        SetPickerDate(dtMaintenance, record.LastMaintenanceDate)
        Dim ramDescriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        Dim ramTypes As ComboBox() = {cbRamType1, cbRamType2, cbRamType3, cbRamType4}
        Dim ramCapacities As ComboBox() = {ComboBox10, ComboBox7, ComboBox6, ComboBox2}
        Dim ramQuantities As ComboBox() = {ComboBox9, ComboBox5, ComboBox3, ComboBox1}
        For Each row In record.RamRows
            Dim index = row.RowNo - 1
            ramDescriptions(index).Text = row.Description
            ramTypes(index).Text = row.RamType
            ramCapacities(index).Text = CapacitySelectionText(row.CapacityGb)
            ramQuantities(index).Text = row.Quantity.ToString() & "x"
        Next
        Dim storageDescriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        Dim storageTypes As ComboBox() = {cbDriveType1, cbDriveType2, cbDriveType3, cbDriveType4}
        Dim storageCapacities As ComboBox() = {cbCapacityStorage1, cbCapacityStorage2, cbCapacityStorage3, cbCapacityStorage4}
        Dim storageQuantities As ComboBox() = {cbQuantityStorage1, cbQuantityStorage2, cbQuantityStorage3, cbQuantityStorage4}
        For Each row In record.StorageRows
            Dim index = row.RowNo - 1
            storageDescriptions(index).Text = row.Description
            storageTypes(index).Text = row.DriveType
            storageCapacities(index).Text = CapacitySelectionText(row.CapacityGb)
            storageQuantities(index).Text = row.Quantity.ToString() & "x"
        Next
    End Sub

    ''' Purpose: Helps ZEdit configure lifecycle controls. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub ConfigureLifecycleControls()
        AddHandler dtPurchase.ValueChanged, AddressOf ValidateLifecycleDates
        AddHandler dtWarranty.ValueChanged, AddressOf ValidateLifecycleDates
    End Sub

    ''' Purpose: Helps ZEdit set picker date. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Sub SetPickerDate(picker As DateTimePicker, value As DateTime?)
        picker.Checked = value.HasValue
        If value.HasValue Then picker.Value = value.Value
    End Sub

    ''' Purpose: Helps ZEdit validate lifecycle dates. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub ValidateLifecycleDates(sender As Object, e As EventArgs)
        Dim invalid = dtPurchase.Checked AndAlso dtWarranty.Checked AndAlso dtWarranty.Value.Date < dtPurchase.Value.Date
        lblDateValidation.Text = If(invalid, "Warranty end date must be on or after purchase date.", "")
    End Sub

    ''' Purpose: Helps ZEdit lifecycle status valid. Other code in ZEdit calls this helper while doing that screen's work.
    Private Function LifecycleStatusValid() As Boolean
        If cbLifecycleStatus.SelectedIndex >= 0 AndAlso
           cbLifecycleStatus.SelectedItem IsNot Nothing AndAlso
           Not String.IsNullOrWhiteSpace(cbLifecycleStatus.SelectedItem.ToString()) Then Return True

        If tabMain.SelectedIndex <> 2 Then tabMain.SelectedIndex = 2
        MessageBox.Show("Select a Status before continuing.", "Status required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        cbLifecycleStatus.Focus()
        Return False
    End Function

    ''' Purpose: Helps ZEdit nullable date. Other code in ZEdit calls this helper while doing that screen's work.
    Private Function NullableDate(picker As DateTimePicker) As Object
        If Not picker.Checked Then Return DBNull.Value
        Return picker.Value.Date
    End Function

    ''' Purpose: Helps ZEdit lifecycle dates valid. Other code in ZEdit calls this helper while doing that screen's work.
    Private Function LifecycleDatesValid() As Boolean
        ValidateLifecycleDates(Nothing, EventArgs.Empty)
        If lblDateValidation.Text = "" Then Return True
        dtWarranty.Focus()
        Return False
    End Function

    ''' Purpose: Helps ZEdit configure row interactions. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub ConfigureRowInteractions()
        Dim ramDescriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        Dim ramTypes As ComboBox() = {cbRamType1, cbRamType2, cbRamType3, cbRamType4}
        Dim ramCapacities As ComboBox() = {ComboBox10, ComboBox7, ComboBox6, ComboBox2}
        Dim ramQuantities As ComboBox() = {ComboBox9, ComboBox5, ComboBox3, ComboBox1}
        Dim storageDescriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        Dim storageTypes As ComboBox() = {cbDriveType1, cbDriveType2, cbDriveType3, cbDriveType4}
        Dim storageCapacities As ComboBox() = {cbCapacityStorage1, cbCapacityStorage2, cbCapacityStorage3, cbCapacityStorage4}
        Dim storageQuantities As ComboBox() = {cbQuantityStorage1, cbQuantityStorage2, cbQuantityStorage3, cbQuantityStorage4}

        For i As Integer = 0 To 3
            Dim row = i
            AddHandler ramDescriptions(row).TextChanged, Sub() RamDescriptionChanged(row, ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler ramTypes(row).SelectedIndexChanged, Sub() UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler ramCapacities(row).SelectedIndexChanged, Sub() UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler ramQuantities(row).SelectedIndexChanged, Sub() UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageDescriptions(row).TextChanged, Sub() StorageDescriptionChanged(row, ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageTypes(row).SelectedIndexChanged, Sub() UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageCapacities(row).SelectedIndexChanged, Sub() UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageQuantities(row).SelectedIndexChanged, Sub() UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
        Next
        UpdateRowStates(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
    End Sub

    ''' Purpose: Helps ZEdit ram description changed. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub RamDescriptionChanged(row As Integer, rd As TextBox(), rt As ComboBox(), rc As ComboBox(), rq As ComboBox(), sd As TextBox(), st As ComboBox(), sc As ComboBox(), sq As ComboBox())
        If String.IsNullOrWhiteSpace(rd(row).Text) Then
            rt(row).SelectedIndex = -1
            rc(row).SelectedIndex = -1
            rq(row).SelectedIndex = -1
        End If
        UpdateRowStates(rd, rt, rc, rq, sd, st, sc, sq)
    End Sub

    ''' Purpose: Helps ZEdit storage description changed. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub StorageDescriptionChanged(row As Integer, rd As TextBox(), rt As ComboBox(), rc As ComboBox(), rq As ComboBox(), sd As TextBox(), st As ComboBox(), sc As ComboBox(), sq As ComboBox())
        If String.IsNullOrWhiteSpace(sd(row).Text) Then
            st(row).SelectedIndex = -1
            sc(row).SelectedIndex = -1
            sq(row).SelectedIndex = -1
        End If
        UpdateRowStates(rd, rt, rc, rq, sd, st, sc, sq)
    End Sub

    ''' Purpose: Helps ZEdit update row states. Other code in ZEdit calls this helper while doing that screen's work.
    Private Sub UpdateRowStates(rd As TextBox(), rt As ComboBox(), rc As ComboBox(), rq As ComboBox(), sd As TextBox(), st As ComboBox(), sc As ComboBox(), sq As ComboBox())
        For row As Integer = 0 To 3
            Dim ramUnlocked = row <= 1 OrElse (row = 2 AndAlso RamRowComplete(0, rd, rc, rq)) OrElse (row = 3 AndAlso RamRowComplete(1, rd, rc, rq))
            SetInputRowState(ramUnlocked, rd(row), rt(row), rc(row), rq(row))
            Dim storageUnlocked = row = 0 OrElse StorageRowComplete(row - 1, sd, st, sc, sq)
            SetInputRowState(storageUnlocked, sd(row), st(row), sc(row), sq(row))
        Next
    End Sub

    ''' Purpose: Helps ZEdit ram row complete. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function RamRowComplete(row As Integer, descriptions As TextBox(), capacities As ComboBox(), quantities As ComboBox()) As Boolean
        Dim cap As UInteger, qty As Integer
        Return Not String.IsNullOrWhiteSpace(descriptions(row).Text) AndAlso TryCapacity(capacities(row).Text, cap) AndAlso TryQuantity(quantities(row).Text, qty)
    End Function

    ''' Purpose: Helps ZEdit storage row complete. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function StorageRowComplete(row As Integer, descriptions As TextBox(), types As ComboBox(), capacities As ComboBox(), quantities As ComboBox()) As Boolean
        Dim cap As UInteger, qty As Integer, driveType = types(row).Text.Trim().ToUpperInvariant()
        Return Not String.IsNullOrWhiteSpace(descriptions(row).Text) AndAlso (driveType = "SSD" OrElse driveType = "HDD") AndAlso TryCapacity(capacities(row).Text, cap) AndAlso TryQuantity(quantities(row).Text, qty)
    End Function

    ''' Purpose: Helps ZEdit set input row state. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Sub SetInputRowState(enabled As Boolean, ParamArray controls As Control())
        For Each control As Control In controls
            control.Enabled = enabled
            control.BackColor = If(enabled, Color.White, Color.Gainsboro)
            control.ForeColor = If(enabled, Color.Black, Color.DimGray)
        Next
    End Sub

    ''' Purpose: Checks the Edit form and saves changed computer and part details. The Save button calls it.
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        If Not LifecycleStatusValid() OrElse Not LifecycleDatesValid() Then Return
        For Each field As TextBox In {txtMotherboard, txtCPU, txtGPU, txtPSU, txtChassis, txtMonitor, txtKeyboard, txtMouse}
            If String.IsNullOrWhiteSpace(field.Text) Then
                MessageBox.Show("Complete every System Unit and Peripheral field before saving.", "Missing required information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                field.Focus()
                Return
            End If
        Next
        Dim ramRows = ReadRamRows()
        If ramRows Is Nothing Then Return
        If ramRows.Count = 0 Then
            MessageBox.Show("Enter at least one RAM row, including its capacity and quantity.", "RAM required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtRAM1.Focus()
            Return
        End If
        Dim storageRows = ReadStorageRows()
        If storageRows Is Nothing Then Return
        If storageRows.Count = 0 Then
            MessageBox.Show("Enter at least one storage row, including its drive type, capacity, and quantity.", "Storage required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStorage1.Focus()
            Return
        End If

        Dim original As InventoryComputer
        Try
            original = InventoryDatabase.LoadComputer(InventoryId)
        Catch ex As MySqlException
            MessageBox.Show("Could not check the current computer information: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        Catch ex As Exception
            MessageBox.Show("Could not check the current computer information: " & ex.Message, "Load error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try
        If original Is Nothing Then
            MessageBox.Show("This computer no longer exists. The changes were not saved.", "Computer not found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If FormMatchesRecord(original, ramRows, storageRows) Then
            MessageBox.Show("No changes have been made to this computer.", "No changes", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Return
        End If

        Try
            Using connection As New MySqlConnection(InventoryDatabase.ConnectionString)
                connection.Open()
                Using transaction = connection.BeginTransaction()
                    Dim sql = "UPDATE inventory_tbl SET status=@status, purchase_date=@purchase_date, warranty_end_date=@warranty_end_date, last_maintenance_date=@last_maintenance_date, motherboard=@motherboard, cpu=@cpu, gpu=@gpu, psu=@psu, chassis=@chassis, monitor=@monitor, keyboard=@keyboard, mouse=@mouse WHERE inventory_id=@inventory_id"
                    Using command As New MySqlCommand(sql, connection, transaction)
                        command.Parameters.Add("@status", MySqlDbType.Enum).Value = cbLifecycleStatus.Text
                        command.Parameters.Add("@purchase_date", MySqlDbType.Date).Value = NullableDate(dtPurchase)
                        command.Parameters.Add("@warranty_end_date", MySqlDbType.Date).Value = NullableDate(dtWarranty)
                        command.Parameters.Add("@last_maintenance_date", MySqlDbType.Date).Value = NullableDate(dtMaintenance)
                        command.Parameters.Add("@motherboard", MySqlDbType.VarChar, 255).Value = txtMotherboard.Text.Trim()
                        command.Parameters.Add("@cpu", MySqlDbType.VarChar, 255).Value = txtCPU.Text.Trim()
                        command.Parameters.Add("@gpu", MySqlDbType.VarChar, 255).Value = txtGPU.Text.Trim()
                        command.Parameters.Add("@psu", MySqlDbType.VarChar, 255).Value = txtPSU.Text.Trim()
                        command.Parameters.Add("@chassis", MySqlDbType.VarChar, 255).Value = txtChassis.Text.Trim()
                        command.Parameters.Add("@monitor", MySqlDbType.VarChar, 255).Value = DbValue(txtMonitor.Text)
                        command.Parameters.Add("@keyboard", MySqlDbType.VarChar, 255).Value = DbValue(txtKeyboard.Text)
                        command.Parameters.Add("@mouse", MySqlDbType.VarChar, 255).Value = DbValue(txtMouse.Text)
                        command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = InventoryId
                        If command.ExecuteNonQuery() = 0 Then Throw New InvalidOperationException("The computer no longer exists.")
                    End Using
                    Using command As New MySqlCommand("DELETE FROM inventory_ram WHERE inventory_id=@inventory_id", connection, transaction)
                        command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = InventoryId
                        command.ExecuteNonQuery()
                    End Using
                    Using command As New MySqlCommand("DELETE FROM inventory_storage WHERE inventory_id=@inventory_id", connection, transaction)
                        command.Parameters.Add("@inventory_id", MySqlDbType.UInt32).Value = InventoryId
                        command.ExecuteNonQuery()
                    End Using
                    For Each row In ramRows
                        Using command As New MySqlCommand("INSERT INTO inventory_ram (inventory_id, ram_row_no, ram_type, description, capacity_gb, quantity) VALUES (@inventory, @row, @ram_type, @description, @capacity, @quantity)", connection, transaction)
                            command.Parameters.Add("@inventory", MySqlDbType.UInt32).Value = InventoryId
                            command.Parameters.Add("@row", MySqlDbType.UByte).Value = row.RowNo
                            command.Parameters.Add("@ram_type", MySqlDbType.VarChar, 20).Value = DbValue(row.RamType)
                            command.Parameters.Add("@description", MySqlDbType.VarChar, 255).Value = DbValue(row.Description)
                            command.Parameters.Add("@capacity", MySqlDbType.UInt32).Value = row.CapacityGb
                            command.Parameters.Add("@quantity", MySqlDbType.UByte).Value = row.Quantity
                            command.ExecuteNonQuery()
                        End Using
                    Next
                    For Each row In storageRows
                        Using command As New MySqlCommand("INSERT INTO inventory_storage (inventory_id, storage_row_no, drive_type, description, capacity_gb, quantity) VALUES (@inventory, @row, @type, @description, @capacity, @quantity)", connection, transaction)
                            command.Parameters.Add("@inventory", MySqlDbType.UInt32).Value = InventoryId
                            command.Parameters.Add("@row", MySqlDbType.UByte).Value = row.RowNo
                            command.Parameters.Add("@type", MySqlDbType.VarChar, 3).Value = row.DriveType
                            command.Parameters.Add("@description", MySqlDbType.VarChar, 255).Value = DbValue(row.Description)
                            command.Parameters.Add("@capacity", MySqlDbType.UInt32).Value = row.CapacityGb
                            command.Parameters.Add("@quantity", MySqlDbType.UByte).Value = row.Quantity
                            command.ExecuteNonQuery()
                        End Using
                    Next
                    transaction.Commit()
                End Using
            End Using
            Close()
            MessageBox.Show("Computer information updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
        Catch ex As MySqlException
            MessageBox.Show("Could not update this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Could not save changes: " & ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Helps ZEdit form matches record. Other code in ZEdit calls this helper while doing that screen's work.
    Private Function FormMatchesRecord(record As InventoryComputer, ramRows As List(Of InventoryRamRow), storageRows As List(Of InventoryStorageRow)) As Boolean
        If Not SameText(record.Motherboard, txtMotherboard.Text) OrElse
           Not SameText(record.Cpu, txtCPU.Text) OrElse
           Not SameText(record.Gpu, txtGPU.Text) OrElse
           Not SameText(record.Psu, txtPSU.Text) OrElse
           Not SameText(record.Chassis, txtChassis.Text) OrElse
           Not SameText(record.Monitor, txtMonitor.Text) OrElse
           Not SameText(record.Keyboard, txtKeyboard.Text) OrElse
           Not SameText(record.Mouse, txtMouse.Text) OrElse
           Not SameText(record.Status, cbLifecycleStatus.Text) OrElse
           Not SameNullableDate(record.PurchaseDate, dtPurchase) OrElse
           Not SameNullableDate(record.WarrantyEndDate, dtWarranty) OrElse
           Not SameNullableDate(record.LastMaintenanceDate, dtMaintenance) Then Return False

        If record.RamRows.Count <> ramRows.Count OrElse record.StorageRows.Count <> storageRows.Count Then Return False
        For i As Integer = 0 To ramRows.Count - 1
            Dim oldRow = record.RamRows(i)
            Dim newRow = ramRows(i)
            If oldRow.RowNo <> newRow.RowNo OrElse oldRow.CapacityGb <> newRow.CapacityGb OrElse
               Not String.Equals(oldRow.RamType, newRow.RamType, StringComparison.OrdinalIgnoreCase) OrElse
               oldRow.Quantity <> newRow.Quantity OrElse Not SameText(oldRow.Description, newRow.Description) Then Return False
        Next
        For i As Integer = 0 To storageRows.Count - 1
            Dim oldRow = record.StorageRows(i)
            Dim newRow = storageRows(i)
            If oldRow.RowNo <> newRow.RowNo OrElse oldRow.CapacityGb <> newRow.CapacityGb OrElse
               oldRow.Quantity <> newRow.Quantity OrElse
               Not String.Equals(oldRow.DriveType, newRow.DriveType, StringComparison.OrdinalIgnoreCase) OrElse
               Not SameText(oldRow.Description, newRow.Description) Then Return False
        Next
        Return True
    End Function

    ''' Purpose: Helps ZEdit same text. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function SameText(first As String, second As String) As Boolean
        Return String.Equals(If(first, "").Trim(), If(second, "").Trim(), StringComparison.Ordinal)
    End Function

    ''' Purpose: Helps ZEdit same nullable date. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function SameNullableDate(value As DateTime?, picker As DateTimePicker) As Boolean
        Return value.HasValue = picker.Checked AndAlso (Not value.HasValue OrElse value.Value.Date = picker.Value.Date)
    End Function

    ''' Purpose: Helps ZEdit read ram rows. Other code in ZEdit calls this helper while doing that screen's work.
    Private Function ReadRamRows() As List(Of InventoryRamRow)
        Dim rows As New List(Of InventoryRamRow)
        Dim descriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        Dim types As ComboBox() = {cbRamType1, cbRamType2, cbRamType3, cbRamType4}
        Dim capacities As ComboBox() = {ComboBox10, ComboBox7, ComboBox6, ComboBox2}
        Dim quantities As ComboBox() = {ComboBox9, ComboBox5, ComboBox3, ComboBox1}
        For i = 0 To 3
            Dim rowNo = i + 1
            Dim description = descriptions(i).Text.Trim()
            Dim ramType = types(i).Text.Trim()
            If description = "" AndAlso ramType = "" AndAlso capacities(i).Text.Trim() = "" AndAlso quantities(i).Text.Trim() = "" Then Continue For
            Dim capacity As UInteger, quantity As Integer
            Dim hasCapacity = TryCapacity(capacities(i).Text, capacity)
            Dim originalRow = currentRecord.RamRows.FirstOrDefault(Function(row) row.RowNo = rowNo)
            Dim listedType = ramType = "" OrElse IsListedChoice(types(i), ramType)
            Dim preservedLegacyType = originalRow IsNot Nothing AndAlso String.Equals(originalRow.RamType, ramType, StringComparison.OrdinalIgnoreCase)
            Dim listedCapacity = IsListedChoice(capacities(i), capacities(i).Text)
            Dim preservedLegacyCapacity = originalRow IsNot Nothing AndAlso hasCapacity AndAlso capacity = originalRow.CapacityGb
            If ramType.Length > 20 OrElse (Not listedType AndAlso Not preservedLegacyType) OrElse
               (Not listedCapacity AndAlso Not preservedLegacyCapacity) OrElse Not hasCapacity OrElse
               Not IsListedChoice(quantities(i), quantities(i).Text) OrElse Not TryQuantity(quantities(i).Text, quantity) Then
                MessageBox.Show($"RAM row {i + 1} accepts a RAM type up to 20 characters, a positive capacity, and a quantity from 1 to 4.", "Invalid RAM information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return Nothing
            End If
            rows.Add(New InventoryRamRow With {.RowNo = i + 1, .RamType = ramType, .Description = description, .CapacityGb = capacity, .Quantity = quantity})
        Next
        If rows.Sum(Function(row) row.Quantity) > 4 Then
            MessageBox.Show("The total RAM quantity for one PC cannot exceed 4.", "RAM quantity limit", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        Return rows
    End Function

    ''' Purpose: Helps ZEdit read storage rows. Other code in ZEdit calls this helper while doing that screen's work.
    Private Function ReadStorageRows() As List(Of InventoryStorageRow)
        Dim rows As New List(Of InventoryStorageRow)
        Dim descriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        Dim types As ComboBox() = {cbDriveType1, cbDriveType2, cbDriveType3, cbDriveType4}
        Dim capacities As ComboBox() = {cbCapacityStorage1, cbCapacityStorage2, cbCapacityStorage3, cbCapacityStorage4}
        Dim quantities As ComboBox() = {cbQuantityStorage1, cbQuantityStorage2, cbQuantityStorage3, cbQuantityStorage4}
        For i = 0 To 3
            Dim rowNo = i + 1
            Dim description = descriptions(i).Text.Trim()
            If description = "" AndAlso types(i).Text.Trim() = "" AndAlso capacities(i).Text.Trim() = "" AndAlso quantities(i).Text.Trim() = "" Then Continue For
            Dim capacity As UInteger, quantity As Integer
            Dim driveType = types(i).Text.Trim().ToUpperInvariant()
            Dim hasCapacity = TryCapacity(capacities(i).Text, capacity)
            Dim originalRow = currentRecord.StorageRows.FirstOrDefault(Function(row) row.RowNo = rowNo)
            Dim listedCapacity = IsListedChoice(capacities(i), capacities(i).Text)
            Dim preservedLegacyCapacity = originalRow IsNot Nothing AndAlso hasCapacity AndAlso capacity = originalRow.CapacityGb
            If (driveType <> "SSD" AndAlso driveType <> "HDD") OrElse Not IsListedChoice(types(i), driveType) OrElse
               (Not listedCapacity AndAlso Not preservedLegacyCapacity) OrElse Not hasCapacity OrElse
               Not IsListedChoice(quantities(i), quantities(i).Text) OrElse Not TryQuantity(quantities(i).Text, quantity) Then
                MessageBox.Show($"Storage row {i + 1} needs SSD/HDD, a positive capacity, and a quantity from 1 to 4.", "Invalid storage information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return Nothing
            End If
            rows.Add(New InventoryStorageRow With {.RowNo = i + 1, .DriveType = driveType, .Description = description, .CapacityGb = capacity, .Quantity = quantity})
        Next
        If rows.Sum(Function(row) row.Quantity) > 4 Then
            MessageBox.Show("The total storage quantity for one PC cannot exceed 4.", "Storage quantity limit", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return Nothing
        End If
        Return rows
    End Function

    ''' Purpose: Helps ZEdit try capacity. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function TryCapacity(text As String, ByRef capacityGb As UInteger) As Boolean
        Dim value = text.Trim().ToUpperInvariant().Replace(" ", "")
        Dim multiplier As Decimal = 1D
        If value.EndsWith("TB") Then
            multiplier = 1024D
            value = value.Substring(0, value.Length - 2)
        ElseIf value.EndsWith("GB") Then
            value = value.Substring(0, value.Length - 2)
        End If
        Dim number As Decimal
        If Not Decimal.TryParse(value, number) OrElse number <= 0 OrElse number * multiplier > UInteger.MaxValue OrElse Decimal.Truncate(number * multiplier) <> number * multiplier Then Return False
        capacityGb = CUInt(number * multiplier)
        Return True
    End Function

    ''' Purpose: Helps ZEdit capacity selection text. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function CapacitySelectionText(capacityGb As UInteger) As String
        If capacityGb = 1024UI Then Return "1TB"
        If capacityGb = 2048UI Then Return "2TB"
        Return capacityGb.ToString() & "GB"
    End Function

    ''' Purpose: Helps ZEdit is listed choice. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function IsListedChoice(combo As ComboBox, value As String) As Boolean
        For Each item As Object In combo.Items
            If String.Equals(Convert.ToString(item), value.Trim(), StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function
    ''' Purpose: Helps ZEdit try quantity. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function TryQuantity(text As String, ByRef quantity As Integer) As Boolean
        Return Integer.TryParse(text.Trim().ToLowerInvariant().Replace("x", "").Trim(), quantity) AndAlso quantity >= 1 AndAlso quantity <= 4
    End Function
    ''' Purpose: Helps ZEdit db value. Other code in ZEdit calls this helper while doing that screen's work.
    Private Shared Function DbValue(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then Return DBNull.Value
        Return value.Trim()
    End Function

    ''' Purpose: Runs when btnBack.Click happens. Windows Forms calls this event handler automatically in ZEdit.
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub
    ''' Purpose: Runs when btnClear.Click happens. Windows Forms calls this event handler automatically in ZEdit.
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        For Each field As TextBox In {txtMotherboard, txtCPU, txtGPU, txtPSU, txtChassis, txtMonitor, txtKeyboard, txtMouse, txtRAM1, txtRAM2, txtRAM3, txtRAM4, txtStorage1, txtStorage2, txtStorage3, txtStorage4}
            field.Clear()
        Next
        For Each choice As ComboBox In {ComboBox1, ComboBox2, ComboBox3, ComboBox5, ComboBox6, ComboBox7, ComboBox9, ComboBox10, cbRamType1, cbRamType2, cbRamType3, cbRamType4, cbCapacityStorage1, cbCapacityStorage2, cbCapacityStorage3, cbCapacityStorage4, cbQuantityStorage1, cbQuantityStorage2, cbQuantityStorage3, cbQuantityStorage4, cbDriveType1, cbDriveType2, cbDriveType3, cbDriveType4}
            choice.SelectedIndex = -1
            choice.Text = ""
        Next
        cbLifecycleStatus.SelectedItem = "In Use"
        dtPurchase.Checked = False
        dtWarranty.Checked = False
        dtMaintenance.Checked = False
        lblDateValidation.Text = ""
    End Sub
End Class
