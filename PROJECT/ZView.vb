Public Class ZView
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property InventoryId As Integer

    Private Sub ZView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetReadOnlyControls(Me)
        LoadRecord()
    End Sub

    Private Sub SetReadOnlyControls(parent As Control)
        For Each control As Control In parent.Controls
            If TypeOf control Is TextBox OrElse TypeOf control Is ComboBox Then control.Enabled = False
            If control.HasChildren Then SetReadOnlyControls(control)
        Next
    End Sub

    Private Sub LoadRecord()
        Try
            Dim record = InventoryDatabase.LoadComputer(InventoryId)
            If record Is Nothing Then
                MessageBox.Show("This computer no longer exists.", "Computer not found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                DialogResult = DialogResult.Cancel
                Close()
                Return
            End If
            Text = $"Laboratory {record.LabNumber} / Computer {record.PcNumber}"
            Label37.Text = $"LABORATORY {record.LabNumber} / COMPUTER {record.PcNumber}"
            Label37.Width = 500
            lblLifecycleStatus.Text = record.Status
            lblPurchaseDate.Text = FormatDate(record.PurchaseDate)
            lblWarrantyDate.Text = FormatDate(record.WarrantyEndDate)
            lblMaintenanceDate.Text = FormatDate(record.LastMaintenanceDate)
            lblMotherboard.Text = record.Motherboard
            lblCPU.Text = record.Cpu
            lblGPU.Text = record.Gpu
            lblPSU.Text = record.Psu
            lblChassis.Text = record.Chassis
            lblMonitor.Text = record.Monitor
            lblKeyboard.Text = record.Keyboard
            lblMouse.Text = record.Mouse
            Dim ramDescriptions As Label() = {lblRAM1, lblRAM2, lblRAM3, lblRAM4}
            Dim ramTypes As Label() = {lblRamType1, lblRamType2, lblRamType3, lblRamType4}
            Dim ramCapacities As Label() = {lblCapacityRAM1, lblCapacityRAM2, lblCapacityRAM3, lblCapacityRAM4}
            Dim ramQuantities As Label() = {lblQuantityRAM1, lblQuantityRAM2, lblQuantityRAM3, lblQuantityRAM4}
            For Each item As Label In ramDescriptions.Concat(ramTypes).Concat(ramCapacities).Concat(ramQuantities)
                item.Text = "—"
            Next
            For Each row In record.RamRows
                Dim index = row.RowNo - 1
                ramDescriptions(index).Text = If(String.IsNullOrWhiteSpace(row.Description), "—", row.Description.Trim())
                ramTypes(index).Text = If(String.IsNullOrWhiteSpace(row.RamType), "—", row.RamType.Trim())
                ramCapacities(index).Text = row.CapacityGb.ToString() & " GB"
                ramQuantities(index).Text = row.Quantity.ToString() & "x"
            Next
            Dim storageDescriptions As Label() = {lblStorage1, lblStorage2, lblStorage3, lblStorage4}
            Dim storageTypes As Label() = {lblDriveType1, lblDriveType2, lblDriveType3, lblDriveType4}
            Dim storageCapacities As Label() = {lblCapacityStorage1, lblCapacityStorage2, lblCapacityStorage3, lblCapacityStorage4}
            Dim storageQuantities As Label() = {lblQuantityStorage1, lblQuantityStorage2, lblQuantityStorage3, lblQuantityStorage4}
            For Each item As Label In storageDescriptions.Concat(storageTypes).Concat(storageCapacities).Concat(storageQuantities)
                item.Text = "—"
            Next
            For Each row In record.StorageRows
                Dim index = row.RowNo - 1
                storageDescriptions(index).Text = If(String.IsNullOrWhiteSpace(row.Description), "Storage", row.Description)
                storageTypes(index).Text = row.DriveType
                storageCapacities(index).Text = row.CapacityGb.ToString() & " GB"
                storageQuantities(index).Text = row.Quantity.ToString() & "x"
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Shared Function FormatDate(value As DateTime?) As String
        Return If(value.HasValue, value.Value.ToString("yyyy-MM-dd"), "Not recorded")
    End Function

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using form As New ZEdit With {.InventoryId = InventoryId}
            If form.ShowDialog(Me) = DialogResult.OK Then
                LoadRecord()
                DialogResult = DialogResult.OK
            End If
        End Using
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If DialogResult <> DialogResult.OK Then DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
