' The Add Computer wizard: checks the entered details and saves a new computer with its parts.
Imports MySql.Data.MySqlClient
Imports System.Text

Public Class ZAdding
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property LaboratoryId As Integer
    Private highestUnlockedTabIndex As Integer

    ''' Purpose: Runs when MyBase.Load happens. Windows Forms calls this event handler automatically in ZAdding.
    Private Sub ZAdding_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ConfigureLifecycleControls()
        ConfigureRowInteractions()
        ConfigureWizard()
    End Sub

    ''' Purpose: Helps ZAdding configure wizard. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub ConfigureWizard()
        AddHandler btnPrevious.Click, AddressOf PreviousStep
        AddHandler btnNext.Click, AddressOf NextStep
        AddHandler tabMain.SelectedIndexChanged, AddressOf WizardTabChanged
        AddHandler tabMain.Selecting, AddressOf WizardTabSelecting
        highestUnlockedTabIndex = 0
        tabComputer.Enabled = True
        tabRamStorage.Enabled = False
        tabLifecycle.Enabled = False
        tabReview.Enabled = False
        tabMain.SelectedIndex = 0
        UpdateWizardNavigation()
    End Sub

    ''' Purpose: Helps ZAdding wizard tab selecting. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub WizardTabSelecting(sender As Object, e As TabControlCancelEventArgs)
        If tabMain.TabPages.IndexOf(e.TabPage) > highestUnlockedTabIndex Then e.Cancel = True
    End Sub

    ''' Purpose: Runs when tabMain.DrawItem happens. Windows Forms calls this event handler automatically in ZAdding.
    Private Sub WizardTabDrawItem(sender As Object, e As DrawItemEventArgs) Handles tabMain.DrawItem
        Dim page = tabMain.TabPages(e.Index)
        Dim isEnabled = page.Enabled
        Dim isSelected = e.Index = tabMain.SelectedIndex
        Dim backgroundColor = If(Not isEnabled, Color.Gainsboro, If(isSelected, Color.White, SystemColors.Control))
        Dim foregroundColor = If(isEnabled, SystemColors.ControlText, SystemColors.GrayText)
        Dim bounds = e.Bounds

        Using background As New SolidBrush(backgroundColor)
            e.Graphics.FillRectangle(background, bounds)
        End Using
        Using border As New Pen(If(isEnabled, SystemColors.ControlDark, Color.DarkGray))
            e.Graphics.DrawRectangle(border, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1)
        End Using

        TextRenderer.DrawText(e.Graphics, page.Text, tabMain.Font, bounds, foregroundColor,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.SingleLine)
        If isEnabled AndAlso isSelected AndAlso tabMain.Focused Then e.DrawFocusRectangle()
    End Sub

    ''' Purpose: Helps ZAdding wizard tab changed. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub WizardTabChanged(sender As Object, e As EventArgs)
        UpdateWizardNavigation()
        If tabMain.SelectedIndex = 3 Then
            If Not LifecycleStatusValid() Then Return
            RefreshReviewSummary()
        End If
    End Sub

    ''' Purpose: Helps ZAdding update wizard navigation. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub UpdateWizardNavigation()
        btnPrevious.Enabled = tabMain.SelectedIndex > 0
        btnNext.Visible = tabMain.SelectedIndex < 3
        btnCreate.Visible = tabMain.SelectedIndex = 3
    End Sub

    ''' Purpose: Helps ZAdding previous step. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub PreviousStep(sender As Object, e As EventArgs)
        If tabMain.SelectedIndex > 0 Then tabMain.SelectedIndex -= 1
    End Sub

    ''' Purpose: Helps ZAdding next step. Other code in ZAdding calls this helper while doing that screen's work.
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
        If tabMain.SelectedIndex < 3 Then
            Dim nextIndex = tabMain.SelectedIndex + 1
            If nextIndex > highestUnlockedTabIndex Then
                highestUnlockedTabIndex = nextIndex
                tabMain.TabPages(nextIndex).Enabled = True
                tabMain.Invalidate()
            End If
            tabMain.SelectedIndex = nextIndex
        End If
    End Sub

    ''' Purpose: Helps ZAdding refresh review summary. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub RefreshReviewSummary()
        Dim labCaption = "Selected laboratory"
        Try
            Dim selectedLab = InventoryDatabase.LoadLaboratories().FirstOrDefault(Function(lab) lab.LaboratoryId = LaboratoryId)
            If selectedLab IsNot Nothing Then labCaption = $"Laboratory #{selectedLab.LabNumber}"
        Catch
        End Try
        lblReviewIdentifier.Text = $"{labCaption}  ·  Computer # will be assigned automatically when saved"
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

    ''' Purpose: Helps ZAdding review value. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function ReviewValue(value As String) As String
        Return If(String.IsNullOrWhiteSpace(value), "Not recorded", value.Trim())
    End Function

    ''' Purpose: Helps ZAdding review date. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function ReviewDate(picker As DateTimePicker) As String
        Return If(picker.Checked, picker.Value.ToString("yyyy-MM-dd"), "Not recorded")
    End Function

    ''' Purpose: Helps ZAdding configure lifecycle controls. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub ConfigureLifecycleControls()
        AddHandler dtPurchase.ValueChanged, AddressOf ValidateLifecycleDates
        AddHandler dtWarranty.ValueChanged, AddressOf ValidateLifecycleDates
        cbLifecycleStatus.SelectedItem = "In Use"
    End Sub

    ''' Purpose: Helps ZAdding lifecycle status valid. Other code in ZAdding calls this helper while doing that screen's work.
    Private Function LifecycleStatusValid() As Boolean
        If cbLifecycleStatus.SelectedIndex >= 0 AndAlso
           cbLifecycleStatus.SelectedItem IsNot Nothing AndAlso
           Not String.IsNullOrWhiteSpace(cbLifecycleStatus.SelectedItem.ToString()) Then Return True

        If tabMain.SelectedIndex <> 2 Then tabMain.SelectedIndex = 2
        MessageBox.Show("Select a Status before continuing.", "Status required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        cbLifecycleStatus.Focus()
        Return False
    End Function

    ''' Purpose: Helps ZAdding validate lifecycle dates. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub ValidateLifecycleDates(sender As Object, e As EventArgs)
        Dim invalid = dtPurchase.Checked AndAlso dtWarranty.Checked AndAlso dtWarranty.Value.Date < dtPurchase.Value.Date
        lblDateValidation.Text = If(invalid, "Warranty end date must be on or after purchase date.", "")
    End Sub

    ''' Purpose: Helps ZAdding nullable date. Other code in ZAdding calls this helper while doing that screen's work.
    Private Function NullableDate(picker As DateTimePicker) As Object
        If Not picker.Checked Then Return DBNull.Value
        Return picker.Value.Date
    End Function

    ''' Purpose: Helps ZAdding lifecycle dates valid. Other code in ZAdding calls this helper while doing that screen's work.
    Private Function LifecycleDatesValid() As Boolean
        ValidateLifecycleDates(Nothing, EventArgs.Empty)
        If lblDateValidation.Text = "" Then Return True
        dtWarranty.Focus()
        Return False
    End Function

    ''' Purpose: Helps ZAdding configure row interactions. Other code in ZAdding calls this helper while doing that screen's work.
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
            AddHandler ramDescriptions(i).TextChanged, Sub() RamDescriptionChanged(row, ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler ramTypes(i).SelectedIndexChanged, Sub() RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler ramCapacities(i).SelectedIndexChanged, Sub() RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler ramQuantities(i).SelectedIndexChanged, Sub() RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageDescriptions(i).TextChanged, Sub() StorageDescriptionChanged(row, ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageTypes(i).SelectedIndexChanged, Sub() RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageCapacities(i).SelectedIndexChanged, Sub() RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
            AddHandler storageQuantities(i).SelectedIndexChanged, Sub() RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
        Next
        RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
    End Sub

    ''' Purpose: Helps ZAdding ram description changed. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub RamDescriptionChanged(row As Integer, ramDescriptions As TextBox(), ramTypes As ComboBox(), ramCapacities As ComboBox(), ramQuantities As ComboBox(),
                                     storageDescriptions As TextBox(), storageTypes As ComboBox(), storageCapacities As ComboBox(), storageQuantities As ComboBox())
        If String.IsNullOrWhiteSpace(ramDescriptions(row).Text) Then
            ramTypes(row).SelectedIndex = -1
            ramCapacities(row).SelectedIndex = -1
            ramQuantities(row).SelectedIndex = -1
        End If
        RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
    End Sub

    ''' Purpose: Helps ZAdding storage description changed. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub StorageDescriptionChanged(row As Integer, ramDescriptions As TextBox(), ramTypes As ComboBox(), ramCapacities As ComboBox(), ramQuantities As ComboBox(),
                                         storageDescriptions As TextBox(), storageTypes As ComboBox(), storageCapacities As ComboBox(), storageQuantities As ComboBox())
        If String.IsNullOrWhiteSpace(storageDescriptions(row).Text) Then
            storageTypes(row).SelectedIndex = -1
            storageCapacities(row).SelectedIndex = -1
            storageQuantities(row).SelectedIndex = -1
        End If
        RowInputsChanged(ramDescriptions, ramTypes, ramCapacities, ramQuantities, storageDescriptions, storageTypes, storageCapacities, storageQuantities)
    End Sub

    ''' Purpose: Helps ZAdding row inputs changed. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub RowInputsChanged(ramDescriptions As TextBox(), ramTypes As ComboBox(), ramCapacities As ComboBox(), ramQuantities As ComboBox(),
                                 storageDescriptions As TextBox(), storageTypes As ComboBox(), storageCapacities As ComboBox(), storageQuantities As ComboBox())
        For i As Integer = 0 To 3
            Dim ramEnabled = i <= 1 OrElse (i = 2 AndAlso RamRowComplete(0, ramDescriptions, ramCapacities, ramQuantities)) OrElse (i = 3 AndAlso RamRowComplete(1, ramDescriptions, ramCapacities, ramQuantities))
            SetRowState(ramEnabled, ramDescriptions(i), ramTypes(i), ramCapacities(i), ramQuantities(i))
            Dim storageEnabled = i = 0 OrElse (i > 0 AndAlso StorageRowComplete(i - 1, storageDescriptions, storageTypes, storageCapacities, storageQuantities))
            SetRowState(storageEnabled, storageDescriptions(i), storageTypes(i), storageCapacities(i), storageQuantities(i))
        Next
    End Sub

    ''' Purpose: Helps ZAdding ram row complete. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function RamRowComplete(i As Integer, descriptions As TextBox(), capacities As ComboBox(), quantities As ComboBox()) As Boolean
        Dim capacityValue As UInteger, quantityValue As Integer
        Return Not String.IsNullOrWhiteSpace(descriptions(i).Text) AndAlso TryCapacity(capacities(i).Text, capacityValue) AndAlso TryQuantity(quantities(i).Text, quantityValue)
    End Function

    ''' Purpose: Helps ZAdding storage row complete. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function StorageRowComplete(i As Integer, descriptions As TextBox(), types As ComboBox(), capacities As ComboBox(), quantities As ComboBox()) As Boolean
        Dim capacityValue As UInteger, quantityValue As Integer
        Dim drive = types(i).Text.Trim().ToUpperInvariant()
        Return Not String.IsNullOrWhiteSpace(descriptions(i).Text) AndAlso (drive = "SSD" OrElse drive = "HDD") AndAlso TryCapacity(capacities(i).Text, capacityValue) AndAlso TryQuantity(quantities(i).Text, quantityValue)
    End Function

    ''' Purpose: Helps ZAdding set row state. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Sub SetRowState(enabled As Boolean, ParamArray controls As Control())
        For Each control In controls
            control.Enabled = enabled
            control.BackColor = If(enabled, Color.White, Color.Gainsboro)
            control.ForeColor = If(enabled, Color.Black, Color.DimGray)
        Next
    End Sub

    ''' Purpose: Runs when btnLogout.Click happens. Windows Forms calls this event handler automatically in ZAdding.
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        DialogResult = DialogResult.Cancel
        Close()
    End Sub

    ''' Purpose: Runs when btnClear.Click happens. Windows Forms calls this event handler automatically in ZAdding.
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        ClearForm()
    End Sub

    ''' Purpose: Checks the Add form, saves the computer and its parts, then tells Inventory to refresh. The Create button calls it.
    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        If Not LifecycleStatusValid() OrElse Not LifecycleDatesValid() Then Return
        For Each field As TextBox In {txtMotherboard, txtCPU, txtGPU, txtPSU, txtChassis, txtMonitor, txtKeyboard, txtMouse}
            If String.IsNullOrWhiteSpace(field.Text) Then
                MessageBox.Show("Complete every System Unit and Peripheral field before saving.", "Missing required information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                field.Focus()
                Return
            End If
        Next

        Dim ramRows As List(Of InventoryRamRow) = ReadRamRows()
        If ramRows Is Nothing Then Return
        If ramRows.Count = 0 Then
            MessageBox.Show("Enter at least one RAM row, including its capacity and quantity.", "RAM required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtRAM1.Focus()
            Return
        End If
        Dim storageRows As List(Of InventoryStorageRow) = ReadStorageRows()
        If storageRows Is Nothing Then Return
        If storageRows.Count = 0 Then
            MessageBox.Show("Enter at least one storage row, including its drive type, capacity, and quantity.", "Storage required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStorage1.Focus()
            Return
        End If

        Dim pcNumber As Integer = 0
        Dim labNumber As Integer = 0
        Try
            Using connection As New MySqlConnection(InventoryDatabase.ConnectionString)
                connection.Open()
                Using transaction = connection.BeginTransaction()
                    Using labCommand As New MySqlCommand("SELECT lab_number FROM laboratory_tbl WHERE laboratory_id = @laboratory_id", connection, transaction)
                        labCommand.Parameters.Add("@laboratory_id", MySqlDbType.UInt32).Value = LaboratoryId
                        Dim labResult = labCommand.ExecuteScalar()
                        If labResult Is Nothing OrElse labResult Is DBNull.Value Then Throw New InvalidOperationException("The selected laboratory no longer exists.")
                        labNumber = Convert.ToInt32(labResult)
                    End Using
                    Dim usedNumbers As New HashSet(Of Integer)
                    Using command As New MySqlCommand("SELECT pc_number FROM inventory_tbl WHERE laboratory_id = @laboratory_id FOR UPDATE", connection, transaction)
                        command.Parameters.Add("@laboratory_id", MySqlDbType.UInt32).Value = LaboratoryId
                        Using reader = command.ExecuteReader()
                            While reader.Read()
                                usedNumbers.Add(Convert.ToInt32(reader("pc_number")))
                            End While
                        End Using
                    End Using
                    If usedNumbers.Count >= 25 Then
                        transaction.Rollback()
                        MessageBox.Show("This laboratory already has the maximum of 25 PCs.", "Laboratory PC limit reached", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        Return
                    End If
                    pcNumber = Enumerable.Range(1, 255).FirstOrDefault(Function(value) Not usedNumbers.Contains(value))
                    If pcNumber = 0 Then Throw New InvalidOperationException("This laboratory already uses all available PC numbers (1–255).")

                    Dim inventoryId As Integer
                    Dim sql = "INSERT INTO inventory_tbl (laboratory_id, pc_number, status, purchase_date, warranty_end_date, last_maintenance_date, motherboard, cpu, gpu, psu, chassis, monitor, keyboard, mouse) VALUES (@lab, @pc, @status, @purchase_date, @warranty_end_date, @last_maintenance_date, @motherboard, @cpu, @gpu, @psu, @chassis, @monitor, @keyboard, @mouse)"
                    Using command As New MySqlCommand(sql, connection, transaction)
                        command.Parameters.Add("@lab", MySqlDbType.UInt32).Value = LaboratoryId
                        command.Parameters.Add("@pc", MySqlDbType.UByte).Value = pcNumber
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
                        command.ExecuteNonQuery()
                        inventoryId = CInt(command.LastInsertedId)
                    End Using
                    For Each row In ramRows
                        Using command As New MySqlCommand("INSERT INTO inventory_ram (inventory_id, ram_row_no, ram_type, description, capacity_gb, quantity) VALUES (@inventory, @row, @ram_type, @description, @capacity, @quantity)", connection, transaction)
                            command.Parameters.Add("@inventory", MySqlDbType.UInt32).Value = inventoryId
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
                            command.Parameters.Add("@inventory", MySqlDbType.UInt32).Value = inventoryId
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
            MessageBox.Show($"Computer saved as Laboratory {labNumber} / Computer {pcNumber}.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
            DialogResult = DialogResult.OK
        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show("A computer with that number already exists in this laboratory. Try again.", "Duplicate computer", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Could not save this computer: " & ex.Message, "Save error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Helps ZAdding read ram rows. Other code in ZAdding calls this helper while doing that screen's work.
    Private Function ReadRamRows() As List(Of InventoryRamRow)
        Dim rows As New List(Of InventoryRamRow)
        Dim descriptions As TextBox() = {txtRAM1, txtRAM2, txtRAM3, txtRAM4}
        Dim types As ComboBox() = {cbRamType1, cbRamType2, cbRamType3, cbRamType4}
        ' Map the controls by their designer row positions (RAM 1 is at the top).
        Dim capacities As ComboBox() = {ComboBox10, ComboBox7, ComboBox6, ComboBox2}
        Dim quantities As ComboBox() = {ComboBox9, ComboBox5, ComboBox3, ComboBox1}
        For i = 0 To 3
            Dim description = descriptions(i).Text.Trim()
            Dim ramType = types(i).Text.Trim()
            If description = "" AndAlso ramType = "" AndAlso capacities(i).Text.Trim() = "" AndAlso quantities(i).Text.Trim() = "" Then Continue For
            Dim capacity As UInteger, quantity As Integer
            If ramType.Length > 20 OrElse
               (ramType <> "" AndAlso Not IsListedChoice(types(i), ramType)) OrElse
               Not IsListedChoice(capacities(i), capacities(i).Text) OrElse
               Not IsListedChoice(quantities(i), quantities(i).Text) OrElse
               Not TryCapacity(capacities(i).Text, capacity) OrElse Not TryQuantity(quantities(i).Text, quantity) Then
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

    ''' Purpose: Helps ZAdding read storage rows. Other code in ZAdding calls this helper while doing that screen's work.
    Private Function ReadStorageRows() As List(Of InventoryStorageRow)
        Dim rows As New List(Of InventoryStorageRow)
        Dim descriptions As TextBox() = {txtStorage1, txtStorage2, txtStorage3, txtStorage4}
        Dim types As ComboBox() = {cbDriveType1, cbDriveType2, cbDriveType3, cbDriveType4}
        Dim capacities As ComboBox() = {cbCapacityStorage1, cbCapacityStorage2, cbCapacityStorage3, cbCapacityStorage4}
        Dim quantities As ComboBox() = {cbQuantityStorage1, cbQuantityStorage2, cbQuantityStorage3, cbQuantityStorage4}
        For i = 0 To 3
            Dim description = descriptions(i).Text.Trim()
            If description = "" AndAlso types(i).Text.Trim() = "" AndAlso capacities(i).Text.Trim() = "" AndAlso quantities(i).Text.Trim() = "" Then Continue For
            Dim capacity As UInteger, quantity As Integer
            Dim driveType = types(i).Text.Trim().ToUpperInvariant()
            If (driveType <> "SSD" AndAlso driveType <> "HDD") OrElse
               Not IsListedChoice(types(i), driveType) OrElse
               Not IsListedChoice(capacities(i), capacities(i).Text) OrElse
               Not IsListedChoice(quantities(i), quantities(i).Text) OrElse
               Not TryCapacity(capacities(i).Text, capacity) OrElse Not TryQuantity(quantities(i).Text, quantity) Then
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

    ''' Purpose: Helps ZAdding try capacity. Other code in ZAdding calls this helper while doing that screen's work.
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

    ''' Purpose: Helps ZAdding try quantity. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function TryQuantity(text As String, ByRef quantity As Integer) As Boolean
        Dim value = text.Trim().ToLowerInvariant().Replace("x", "").Trim()
        Return Integer.TryParse(value, quantity) AndAlso quantity >= 1 AndAlso quantity <= 4
    End Function

    ''' Purpose: Helps ZAdding is listed choice. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function IsListedChoice(combo As ComboBox, value As String) As Boolean
        For Each item As Object In combo.Items
            If String.Equals(Convert.ToString(item), value.Trim(), StringComparison.OrdinalIgnoreCase) Then Return True
        Next
        Return False
    End Function

    ''' Purpose: Helps ZAdding db value. Other code in ZAdding calls this helper while doing that screen's work.
    Private Shared Function DbValue(value As String) As Object
        If String.IsNullOrWhiteSpace(value) Then Return DBNull.Value
        Return value.Trim()
    End Function

    ''' Purpose: Helps ZAdding clear form. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub ClearForm()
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
        ResetWizardProgress()
    End Sub

    ''' Purpose: Helps ZAdding reset wizard progress. Other code in ZAdding calls this helper while doing that screen's work.
    Private Sub ResetWizardProgress()
        tabMain.SelectedIndex = 0
        highestUnlockedTabIndex = 0
        tabRamStorage.Enabled = False
        tabLifecycle.Enabled = False
        tabReview.Enabled = False
        tabMain.Invalidate()
        UpdateWizardNavigation()
    End Sub

    ''' Purpose: Runs when txtRAM1.TextChanged happens. Windows Forms calls this event handler automatically in ZAdding.
    Private Sub txtRAM1_TextChanged(sender As Object, e As EventArgs) Handles txtRAM1.TextChanged

    End Sub
End Class
