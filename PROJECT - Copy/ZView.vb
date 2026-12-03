' Shows all saved details for one computer without letting the user change them here.
Imports System.Text

Public Class ZView
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property InventoryId As Integer

    ''' Purpose: Runs when MyBase.Load happens. Windows Forms calls this event handler automatically in ZView.
    Private Sub ZView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadRecord()
    End Sub

    ''' Purpose: Loads the selected computer and fills the View screen. The View screen calls it when opened and after editing.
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
            lblComputerIdentifier.Text = $"Laboratory #{record.LabNumber}  ·  Computer #{record.PcNumber}"
            txtReviewSystem.Text = BuildSystemSummary(record)
            txtReviewPeripherals.Text = BuildPeripheralSummary(record)
            txtReviewRamStorage.Text = BuildRamStorageSummary(record)
            txtReviewLifecycle.Text = BuildLifecycleSummary(record)
        Catch ex As Exception
            MessageBox.Show("Could not load this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Helps ZView build system summary. Other code in ZView calls this helper while doing that screen's work.
    Private Shared Function BuildSystemSummary(record As InventoryComputer) As String
        Return String.Join(Environment.NewLine, {
            $"Motherboard: {DisplayValue(record.Motherboard)}",
            $"CPU: {DisplayValue(record.Cpu)}",
            $"GPU: {DisplayValue(record.Gpu)}",
            $"PSU: {DisplayValue(record.Psu)}",
            $"Chassis: {DisplayValue(record.Chassis)}"})
    End Function

    ''' Purpose: Helps ZView build peripheral summary. Other code in ZView calls this helper while doing that screen's work.
    Private Shared Function BuildPeripheralSummary(record As InventoryComputer) As String
        Return String.Join(Environment.NewLine, {
            $"Monitor: {DisplayValue(record.Monitor)}",
            $"Keyboard: {DisplayValue(record.Keyboard)}",
            $"Mouse: {DisplayValue(record.Mouse)}"})
    End Function

    ''' Purpose: Helps ZView build ram storage summary. Other code in ZView calls this helper while doing that screen's work.
    Private Shared Function BuildRamStorageSummary(record As InventoryComputer) As String
        Dim summary As New StringBuilder()
        summary.AppendLine("RAM")
        If record.RamRows.Count = 0 Then
            summary.AppendLine("  Not recorded")
        Else
            For Each row In record.RamRows.OrderBy(Function(item) item.RowNo)
                summary.AppendLine($"  RAM {row.RowNo}: {DisplayValue(row.Description)}  ·  {DisplayValue(row.RamType)}  ·  {row.CapacityGb} GB  ·  {row.Quantity}x")
            Next
        End If

        summary.AppendLine("Storage")
        If record.StorageRows.Count = 0 Then
            summary.Append("  Not recorded")
        Else
            For index = 0 To record.StorageRows.Count - 1
                Dim row = record.StorageRows.OrderBy(Function(item) item.RowNo).ElementAt(index)
                summary.Append($"  Drive {row.RowNo}: {If(String.IsNullOrWhiteSpace(row.Description), "Storage", row.Description.Trim())}  ·  {row.DriveType}  ·  {row.CapacityGb} GB  ·  {row.Quantity}x")
                If index < record.StorageRows.Count - 1 Then summary.AppendLine()
            Next
        End If
        Return summary.ToString()
    End Function

    ''' Purpose: Helps ZView build lifecycle summary. Other code in ZView calls this helper while doing that screen's work.
    Private Shared Function BuildLifecycleSummary(record As InventoryComputer) As String
        Return String.Join(Environment.NewLine, {
            $"Status: {DisplayValue(record.Status)}",
            $"Purchase date: {FormatDate(record.PurchaseDate)}",
            $"Warranty end date: {FormatDate(record.WarrantyEndDate)}",
            $"Last maintenance: {FormatDate(record.LastMaintenanceDate)}"})
    End Function

    ''' Purpose: Helps ZView display value. Other code in ZView calls this helper while doing that screen's work.
    Private Shared Function DisplayValue(value As String) As String
        Return If(String.IsNullOrWhiteSpace(value), "Not recorded", value.Trim())
    End Function

    ''' Purpose: Helps ZView format date. Other code in ZView calls this helper while doing that screen's work.
    Private Shared Function FormatDate(value As DateTime?) As String
        Return If(value.HasValue, value.Value.ToString("yyyy-MM-dd"), "Not recorded")
    End Function

    ''' Purpose: Runs when btnEdit.Click happens. Windows Forms calls this event handler automatically in ZView.
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using form As New ZEdit With {.InventoryId = InventoryId}
            If form.ShowDialog(Me) = DialogResult.OK Then
                LoadRecord()
                DialogResult = DialogResult.OK
            End If
        End Using
    End Sub

    ''' Purpose: Runs when btnBack.Click happens. Windows Forms calls this event handler automatically in ZView.
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If DialogResult <> DialogResult.OK Then DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
