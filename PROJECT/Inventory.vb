Imports System.Data
Imports MySql.Data.MySqlClient

Public Class Inventory
    Private storageCapacityLabels As Label()
    Private ramCapacityLabels As Label()
    Private storageDriveTypeLabels As Label()
    Private storageCapacityValues As String() = {"", "", "", ""}
    Private ramCapacityValues As String() = {"", "", "", ""}
    Private storageDriveTypeValues As String() = {"", "", "", ""}
    Private selectedInventoryId As Long
    Private selectedPcNumber As Long
    Private loadingPcNumbers As Boolean

    Private Sub Inventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        InitializeCapacityDisplayForDesigner()
        RefreshPcNumbers()
    End Sub

    Public Sub SetCapacityValues(storageValues As String(), ramValues As String())
        EnsureCapacityDisplayLabels()
        storageCapacityValues = storageValues
        ramCapacityValues = ramValues
        SetLabelValues(storageCapacityLabels, storageValues)
        SetLabelValues(ramCapacityLabels, ramValues)
    End Sub

    Public Function GetStorageCapacityValues() As String()
        Return storageCapacityValues
    End Function

    Public Function GetRamCapacityValues() As String()
        Return ramCapacityValues
    End Function

    Public Sub SetDriveTypeValues(values As String())
        EnsureCapacityDisplayLabels()
        storageDriveTypeValues = values
        SetLabelValues(storageDriveTypeLabels, values)
    End Sub

    Public Function GetStorageDriveTypeValues() As String()
        Return storageDriveTypeValues
    End Function

    Private Sub EnsureCapacityDisplayLabels()
        storageCapacityLabels = {
            lblStorageCapacity1, lblStorageCapacity2, lblStorageCapacity3, lblStorageCapacity4
        }
        ramCapacityLabels = {
            lblRamCapacity1, lblRamCapacity2, lblRamCapacity3, lblRamCapacity4
        }
        storageDriveTypeLabels = {
            lblStorageDriveType1, lblStorageDriveType2, lblStorageDriveType3, lblStorageDriveType4
        }
    End Sub

    Friend Sub InitializeCapacityDisplayForDesigner()
        EnsureCapacityDisplayLabels()
    End Sub

    Private Shared Sub SetLabelValues(labels As Label(), values As String())
        For index = 0 To labels.Length - 1
            labels(index).Text = values(index)
        Next
    End Sub

    Public Sub RefreshPcNumbers(Optional inventoryIdToSelect As Long = 0)
        Dim pcList As New DataTable()
        Dim inventoryId As Long = 0

        Try
            openCon()
            If con.State <> ConnectionState.Open Then Return

            Dim query As String =
                "SELECT inventory_id, lab_number, pc_number, " &
                "CONCAT('Lab ', lab_number, ' - PC', pc_number) AS pc_label " &
                "FROM inventory_tbl ORDER BY inventory_id"
            Using selectCommand As New MySqlCommand(query, con)
                Using adapter As New MySqlDataAdapter(selectCommand)
                    adapter.Fill(pcList)
                End Using
            End Using

            loadingPcNumbers = True
            cbcomputernumber.DataSource = Nothing
            cbcomputernumber.Items.Clear()

            If pcList.Rows.Count = 0 Then
                cbcomputernumber.SelectedIndex = -1
                selectedInventoryId = 0
                ClearInventoryDisplay()
                Return
            End If

            cbcomputernumber.DisplayMember = "pc_label"
            cbcomputernumber.ValueMember = "inventory_id"
            cbcomputernumber.DataSource = pcList

            Dim selectedIndex As Integer = -1
            If inventoryIdToSelect > 0 Then
                For index = 0 To pcList.Rows.Count - 1
                    If Convert.ToInt64(pcList.Rows(index)("inventory_id")) = inventoryIdToSelect Then
                        selectedIndex = index
                        Exit For
                    End If
                Next
            End If

            If selectedIndex >= 0 Then
                cbcomputernumber.SelectedIndex = selectedIndex
            Else
                cbcomputernumber.SelectedIndex = 0
            End If

            Long.TryParse(Convert.ToString(cbcomputernumber.SelectedValue), inventoryId)
            selectedInventoryId = inventoryId
        Catch ex As Exception
            MessageBox.Show("Error loading PC list: " & ex.Message)
        Finally
            loadingPcNumbers = False
            closeCon()
        End Try

        If inventoryId > 0 Then
            LoadInventoryRecord(inventoryId)
        End If
    End Sub

    Private Sub cbcomputernumber_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbcomputernumber.SelectedIndexChanged
        If loadingPcNumbers OrElse cbcomputernumber.SelectedIndex < 0 OrElse cbcomputernumber.SelectedValue Is Nothing Then
            Return
        End If

        Dim inventoryId As Long
        If Long.TryParse(Convert.ToString(cbcomputernumber.SelectedValue), inventoryId) Then
            selectedInventoryId = inventoryId
            LoadInventoryRecord(inventoryId)
        End If
    End Sub

    Private Sub LoadInventoryRecord(inventoryId As Long)
        ClearInventoryDisplay()

        Try
            openCon()
            If con.State <> ConnectionState.Open Then Return

            Dim parentQuery As String =
                "SELECT lab_number, pc_number, motherboard, cpu, gpu, psu, chassis, monitor, keyboard, mouse " &
                "FROM inventory_tbl WHERE inventory_id = @inventory_id"
            Using selectCommand As New MySqlCommand(parentQuery, con)
                selectCommand.Parameters.AddWithValue("@inventory_id", inventoryId)
                Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                    If Not reader.Read() Then
                        MessageBox.Show("The selected PC could not be found.")
                        Return
                    End If

                    SelectLabNumber(ReadDatabaseText(reader, "lab_number"))
                    selectedPcNumber = Convert.ToInt64(reader("pc_number"))
                    lblMotherboard.Text = ReadDatabaseText(reader, "motherboard")
                    lblCPU.Text = ReadDatabaseText(reader, "cpu")
                    lblGPU.Text = ReadDatabaseText(reader, "gpu")
                    lblPSU.Text = ReadDatabaseText(reader, "psu")
                    lblChassis.Text = ReadDatabaseText(reader, "chassis")
                    lblMonitor.Text = ReadDatabaseText(reader, "monitor")
                    lblKeyboard.Text = ReadDatabaseText(reader, "keyboard")
                    lblMouse.Text = ReadDatabaseText(reader, "mouse")
                End Using
            End Using

            Dim storageDescriptions As String() = {"", "", "", ""}
            Dim storageTypes As String() = {"", "", "", ""}
            Dim storageCapacities As String() = {"", "", "", ""}
            Dim storageQuantities As String() = {"", "", "", ""}

            Dim storageQuery As String =
                "SELECT storage_row_no, drive_type, description, capacity_gb, quantity " &
                "FROM inventory_storage WHERE inventory_id = @inventory_id ORDER BY storage_row_no"
            Using selectCommand As New MySqlCommand(storageQuery, con)
                selectCommand.Parameters.AddWithValue("@inventory_id", inventoryId)
                Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                    While reader.Read()
                        Dim rowNo As Integer = Convert.ToInt32(reader("storage_row_no"))
                        If rowNo >= 1 AndAlso rowNo <= 4 Then
                            Dim index As Integer = rowNo - 1
                            storageDescriptions(index) = ReadDatabaseText(reader, "description")
                            storageTypes(index) = ReadDatabaseText(reader, "drive_type")
                            storageCapacities(index) = FormatCapacityGb(Convert.ToInt32(reader("capacity_gb")))
                            storageQuantities(index) = Convert.ToInt32(reader("quantity")).ToString() & "x"
                        End If
                    End While
                End Using
            End Using

            lblStorage1.Text = storageDescriptions(0)
            lblStorage2.Text = storageDescriptions(1)
            lblStorage3.Text = storageDescriptions(2)
            lblStorage4.Text = storageDescriptions(3)
            lblStorageQty1.Text = storageQuantities(0)
            lblStorageQty2.Text = storageQuantities(1)
            lblStorageQty3.Text = storageQuantities(2)
            lblStorageQty4.Text = storageQuantities(3)
            SetCapacityValues(storageCapacities, GetRamCapacityValues())
            SetDriveTypeValues(storageTypes)

            Dim ramDescriptions As String() = {"", "", "", ""}
            Dim ramCapacities As String() = {"", "", "", ""}
            Dim ramQuantities As String() = {"", "", "", ""}

            Dim ramQuery As String =
                "SELECT ram_row_no, description, capacity_gb, quantity " &
                "FROM inventory_ram WHERE inventory_id = @inventory_id ORDER BY ram_row_no"
            Using selectCommand As New MySqlCommand(ramQuery, con)
                selectCommand.Parameters.AddWithValue("@inventory_id", inventoryId)
                Using reader As MySqlDataReader = selectCommand.ExecuteReader()
                    While reader.Read()
                        Dim rowNo As Integer = Convert.ToInt32(reader("ram_row_no"))
                        If rowNo >= 1 AndAlso rowNo <= 4 Then
                            Dim index As Integer = rowNo - 1
                            ramDescriptions(index) = ReadDatabaseText(reader, "description")
                            ramCapacities(index) = FormatCapacityGb(Convert.ToInt32(reader("capacity_gb")))
                            ramQuantities(index) = Convert.ToInt32(reader("quantity")).ToString() & "x"
                        End If
                    End While
                End Using
            End Using

            lblRAM1.Text = ramDescriptions(0)
            lblRAM2.Text = ramDescriptions(1)
            lblRAM3.Text = ramDescriptions(2)
            lblRAM4.Text = ramDescriptions(3)
            lblRamQty1.Text = ramQuantities(0)
            lblRamQty2.Text = ramQuantities(1)
            lblRamQty3.Text = ramQuantities(2)
            lblRamQty4.Text = ramQuantities(3)
            SetCapacityValues(storageCapacities, ramCapacities)
        Catch ex As Exception
            MessageBox.Show("Error loading PC: " & ex.Message)
        Finally
            closeCon()
        End Try
    End Sub

    Private Sub SelectLabNumber(labNumber As String)
        If String.IsNullOrWhiteSpace(labNumber) Then
            cblabnumber.SelectedIndex = -1
            Return
        End If

        If Not cblabnumber.Items.Contains(labNumber) Then
            cblabnumber.Items.Add(labNumber)
        End If
        cblabnumber.SelectedItem = labNumber
    End Sub

    Private Sub ClearInventoryDisplay()
        lblMotherboard.Text = ""
        lblCPU.Text = ""
        lblGPU.Text = ""
        lblPSU.Text = ""
        lblChassis.Text = ""
        lblMonitor.Text = ""
        lblKeyboard.Text = ""
        lblMouse.Text = ""
        lblStorage1.Text = ""
        lblStorage2.Text = ""
        lblStorage3.Text = ""
        lblStorage4.Text = ""
        lblStorageQty1.Text = ""
        lblStorageQty2.Text = ""
        lblStorageQty3.Text = ""
        lblStorageQty4.Text = ""
        lblRAM1.Text = ""
        lblRAM2.Text = ""
        lblRAM3.Text = ""
        lblRAM4.Text = ""
        lblRamQty1.Text = ""
        lblRamQty2.Text = ""
        lblRamQty3.Text = ""
        lblRamQty4.Text = ""
        SetCapacityValues({"", "", "", ""}, {"", "", "", ""})
        SetDriveTypeValues({"", "", "", ""})
        selectedPcNumber = 0
        cblabnumber.SelectedIndex = -1
    End Sub

    Private Function ReadDatabaseText(reader As MySqlDataReader, columnName As String) As String
        If reader.IsDBNull(reader.GetOrdinal(columnName)) Then
            Return ""
        End If

        Return reader.GetString(reader.GetOrdinal(columnName))
    End Function

    Private Function FormatCapacityGb(capacityGb As Integer) As String
        Select Case capacityGb
            Case 1000, 2000, 4000, 8000
                Return (capacityGb \ 1000).ToString() & " TB"
            Case Else
                Return capacityGb.ToString() & " GB"
        End Select
    End Function

    Private Sub btupdate_Click(sender As Object, e As EventArgs) Handles btupdate.Click
        If selectedInventoryId <= 0 Then
            MessageBox.Show("Select a PC to update.")
            Return
        End If

        Infoupdate.SetInventoryId(selectedInventoryId)
        Infoupdate.SetPcNumberSelection(selectedPcNumber)
        Infoupdate.SetLabSelection(cblabnumber.Text)

        Infoupdate.txtMotherboard.Text = lblMotherboard.Text
        Infoupdate.txtCPU.Text = lblCPU.Text
        Infoupdate.txtGPU.Text = lblGPU.Text
        Infoupdate.txtPSU.Text = lblPSU.Text
        Infoupdate.txtChassis.Text = lblChassis.Text

        Infoupdate.txtStorage1.Text = lblStorage1.Text
        Infoupdate.txtStorage2.Text = lblStorage2.Text
        Infoupdate.txtStorage3.Text = lblStorage3.Text
        Infoupdate.txtStorage4.Text = lblStorage4.Text

        Infoupdate.cmbStorageQty1.Text = lblStorageQty1.Text
        Infoupdate.cmbStorageQty2.Text = lblStorageQty2.Text
        Infoupdate.cmbStorageQty3.Text = lblStorageQty3.Text
        Infoupdate.cmbStorageQty4.Text = lblStorageQty4.Text

        Infoupdate.txtRAM1.Text = lblRAM1.Text
        Infoupdate.txtRAM2.Text = lblRAM2.Text
        Infoupdate.txtRAM3.Text = lblRAM3.Text
        Infoupdate.txtRAM4.Text = lblRAM4.Text

        Infoupdate.cmbRamQty1.Text = lblRamQty1.Text
        Infoupdate.cmbRamQty2.Text = lblRamQty2.Text
        Infoupdate.cmbRamQty3.Text = lblRamQty3.Text
        Infoupdate.cmbRamQty4.Text = lblRamQty4.Text

        Infoupdate.SetCapacitySelections(GetStorageCapacityValues(), GetRamCapacityValues())
        Infoupdate.SetDriveTypeSelections(GetStorageDriveTypeValues())

        Infoupdate.txtMonitor.Text = lblMonitor.Text
        Infoupdate.txtKeyboard.Text = lblKeyboard.Text
        Infoupdate.txtMouse.Text = lblMouse.Text

        Infoupdate.Show()
        Hide()
    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        Dasboard.Show()
        Me.Hide()

    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        btupdate_Click(sender, e)

    End Sub

    Private Sub btnCreate_Click(sender As Object, e As EventArgs) Handles btnCreate.Click
        Infocreate.Show()
        Me.Hide()

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        LogIn.Show()
        Me.Hide()

    End Sub
End Class