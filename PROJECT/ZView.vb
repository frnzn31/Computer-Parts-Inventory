Public Class ZView
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property InventoryId As Integer
    <ComponentModel.DesignerSerializationVisibility(ComponentModel.DesignerSerializationVisibility.Hidden)>
    Public Property NavigationTarget As String = ""

    Private Sub ZView_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ApplyTheme()
        SetReadOnlyControls(Me)
        LoadRecord()
    End Sub

    Private Sub ApplyTheme()
        UiTheme.AttachModalHeader(Me, AddressOf RequestNavigation, Sub()
                                                                        If DialogResult <> DialogResult.OK Then DialogResult = DialogResult.Cancel
                                                                        Close()
                                                                    End Sub)
        Panel2.BackColor = UiTheme.NavyBackground
        UiTheme.StyleSectionCard(GroupBox1)
        UiTheme.StyleSectionCard(GroupBox2)
        UiTheme.StyleSectionCard(GroupBox3)
        UiTheme.StyleFlatButton(btnEdit, UiTheme.NavActiveBlue, UiTheme.NeutralButtonBorder, 9.5F)
        UiTheme.StyleFlatButton(btnBack, UiTheme.PinkButtonBg, UiTheme.PinkButtonBorder, 9.5F)

        For Each lbl As Label In {Label4, Label8, Label7, Label6, Label5, Label3, Label10, Label9,
                                  Label1, Label13, Label12, Label11, Label15, Label20, Label19, Label16}
            UiTheme.StyleAccentLabel(lbl)
        Next
        UiTheme.CenterPanelInContainer(Panel2, contentPanel)
    End Sub

    Private Sub Panel2_Resize(sender As Object, e As EventArgs) Handles Panel2.Resize
        UiTheme.CenterPanelInContainer(Panel2, contentPanel)
    End Sub

    Private Sub RequestNavigation(target As String)
        NavigationTarget = target
        DialogResult = DialogResult.Abort
        Close()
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
            Text = $"Computer {record.PcNumber} — Laboratory {record.LabNumber}"
            lblMotherboard.Text = record.Motherboard
            lblCPU.Text = record.Cpu
            lblGPU.Text = record.Gpu
            lblPSU.Text = record.Psu
            lblChassis.Text = record.Chassis
            lblMonitor.Text = record.Monitor
            lblKeyboard.Text = record.Keyboard
            lblMouse.Text = record.Mouse
            Dim ramDescriptions As Label() = {lblRAM1, lblRAM2, lblRAM3, lblRAM4}
            Dim ramCapacities As Label() = {lblCapacityRAM1, lblCapacityRAM2, lblCapacityRAM3, lblCapacityRAM4}
            Dim ramQuantities As Label() = {lblQuantityRAM1, lblQuantityRAM2, lblQuantityRAM3, lblQuantityRAM4}
            For Each item As Label In ramDescriptions.Concat(ramCapacities).Concat(ramQuantities)
                item.Text = "—"
            Next
            For Each row In record.RamRows
                Dim index = row.RowNo - 1
                ramDescriptions(index).Text = If(String.IsNullOrWhiteSpace(row.Description), "RAM", row.Description)
                ramCapacities(index).Text = UiTheme.FormatCapacityText(row.CapacityGb)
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
                storageCapacities(index).Text = UiTheme.FormatCapacityText(row.CapacityGb)
                storageQuantities(index).Text = row.Quantity.ToString() & "x"
            Next
        Catch ex As Exception
            MessageBox.Show("Could not load this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        Using form As New ZEdit With {.InventoryId = InventoryId}
            Dim result = form.ShowDialog(Me)
            If result = DialogResult.OK Then
                LoadRecord()
                DialogResult = DialogResult.OK
            ElseIf result = DialogResult.Abort Then
                NavigationTarget = form.NavigationTarget
                DialogResult = DialogResult.Abort
                Close()
            End If
        End Using
    End Sub

    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click
        If DialogResult <> DialogResult.OK Then DialogResult = DialogResult.Cancel
        Close()
    End Sub
End Class
