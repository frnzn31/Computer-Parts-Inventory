' Shows labs and computer cards, and handles add, view, edit, retire, and delete actions.
Imports MySql.Data.MySqlClient

Public Class ZInventory
    Private Const PcCardWidth As Integer = 240
    Private Const PcCardHeight As Integer = 350
    Private Const PcCardSpacing As Integer = 18
    Private ReadOnly cardsPanel As New FlowLayoutPanel()
    Private ReadOnly emptyState As New Label()
    Private currentRecords As New List(Of InventoryComputer)
    Private selectedLaboratoryId As Integer?
    Private lastLoadedLaboratoryId As Integer?
    Private loadingLaboratories As Boolean

    ''' Purpose: Runs when MyBase.Load happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub ZInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        cardsPanel.Dock = DockStyle.Fill
        cardsPanel.AutoScroll = True
        cardsPanel.FlowDirection = FlowDirection.LeftToRight
        cardsPanel.WrapContents = True
        cardsPanel.AutoScrollMargin = New Size(PcCardSpacing, PcCardSpacing)
        cardsPanel.Padding = New Padding(14)
        cardsPanel.BackColor = Color.Silver
        If cbStatusFilter.Items.Count > 0 Then cbStatusFilter.SelectedIndex = 0
        AddHandler cbStatusFilter.SelectedIndexChanged, AddressOf StatusFilterChanged
        AddHandler txtComputerSearch.TextChanged, AddressOf ComputerSearchChanged
        AddHandler pnlAddPcTile.Click, AddressOf AddPcTile_Click
        AddHandler pnlAddPcPage.Click, AddressOf AddPcTile_Click
        AddHandler lblAddPcCaption.Click, AddressOf AddPcTile_Click
        For Each iconPart As Control In pnlAddPcPage.Controls
            AddHandler iconPart.Click, AddressOf AddPcTile_Click
        Next
        AddHandler pnlAddPcPage.Paint, Sub(tileSender, paintArgs) paintArgs.Graphics.DrawRectangle(New Pen(Color.FromArgb(66, 133, 244), 1.5F), 0, 0, pnlAddPcPage.Width - 2, pnlAddPcPage.Height - 2)
        Panel2.Controls.Remove(pnlAddPcTile)
        Panel2.Controls.Clear()
        Panel2.Controls.Add(cardsPanel)

        emptyState.Text = "No computers in this laboratory."
        emptyState.AutoSize = True
        emptyState.Margin = New Padding(20, 80, 20, 0)
        emptyState.TextAlign = ContentAlignment.MiddleLeft
        emptyState.Font = New Font("Segoe UI", 16.0F, FontStyle.Italic)
        emptyState.ForeColor = Color.DimGray
        LoadLaboratories()
    End Sub

    ''' Purpose: Reads all labs from MariaDB. ZInventory and ZDashboard use it to fill their lab lists.
    Private Sub LoadLaboratories(Optional preferredLabId As Integer? = Nothing)
        loadingLaboratories = True
        Try
            Dim labs = InventoryDatabase.LoadLaboratories()
            cbLaboratory.DataSource = Nothing
            cbLaboratory.DisplayMember = NameOf(InventoryLaboratory.DisplayName)
            cbLaboratory.ValueMember = NameOf(InventoryLaboratory.LaboratoryId)
            cbLaboratory.DataSource = labs
            If labs.Count = 0 Then
                selectedLaboratoryId = Nothing
                ShowEmptyState("No laboratories are registered. Add a laboratory to begin.")
            Else
                Dim desired = If(preferredLabId.HasValue, preferredLabId.Value, labs.Min(Function(l) l.LabNumber))
                Dim selected = labs.FindIndex(Function(l) l.LaboratoryId = desired)
                If selected < 0 Then selected = 0
                cbLaboratory.SelectedIndex = selected
                selectedLaboratoryId = labs(selected).LaboratoryId
            End If
        Catch ex As Exception
            selectedLaboratoryId = Nothing
            cbLaboratory.DataSource = Nothing
            ShowEmptyState("Could not load laboratories.")
            MessageBox.Show("Could not load laboratories: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            loadingLaboratories = False
        End Try
        If selectedLaboratoryId.HasValue OrElse Not String.IsNullOrWhiteSpace(txtComputerSearch.Text) Then
            LoadComputersForSelectedLaboratory()
        End If
    End Sub

    ''' Purpose: Runs when cbLaboratory.SelectedIndexChanged happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub cbLaboratory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbLaboratory.SelectedIndexChanged
        If loadingLaboratories Then Return
        Dim lab = TryCast(cbLaboratory.SelectedItem, InventoryLaboratory)
        If lab Is Nothing Then
            selectedLaboratoryId = Nothing
            If String.IsNullOrWhiteSpace(txtComputerSearch.Text) Then
                ShowEmptyState("Select a laboratory or search for a computer component.")
            Else
                LoadComputersForSelectedLaboratory()
            End If
            Return
        End If
        selectedLaboratoryId = lab.LaboratoryId
        If Not LoadComputersForSelectedLaboratory() AndAlso lastLoadedLaboratoryId.HasValue Then
            loadingLaboratories = True
            Dim priorIndex = -1
            For index As Integer = 0 To cbLaboratory.Items.Count - 1
                Dim priorLab = TryCast(cbLaboratory.Items(index), InventoryLaboratory)
                If priorLab IsNot Nothing AndAlso priorLab.LaboratoryId = lastLoadedLaboratoryId.Value Then priorIndex = index
            Next
            If priorIndex >= 0 Then cbLaboratory.SelectedIndex = priorIndex
            selectedLaboratoryId = lastLoadedLaboratoryId
            loadingLaboratories = False
        End If
    End Sub

    ''' Purpose: Loads computer cards for the chosen lab. Lab changes and successful add, edit, retire, or delete actions call it.
    Private Function LoadComputersForSelectedLaboratory() As Boolean
        Try
            Dim records As List(Of InventoryComputer)
            If Not String.IsNullOrWhiteSpace(txtComputerSearch.Text) Then
                records = InventoryDatabase.SearchComputers(txtComputerSearch.Text)
            ElseIf selectedLaboratoryId.HasValue Then
                records = InventoryDatabase.LoadComputers(selectedLaboratoryId.Value)
            Else
                records = New List(Of InventoryComputer)
            End If
            currentRecords = records
            RenderComputerCards()
            If selectedLaboratoryId.HasValue Then lastLoadedLaboratoryId = selectedLaboratoryId
            Return True
        Catch ex As Exception
            MessageBox.Show("Could not search or load computers: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    ''' Purpose: Helps ZInventory status filter changed. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub StatusFilterChanged(sender As Object, e As EventArgs)
        RenderComputerCards()
    End Sub

    ''' Purpose: Helps ZInventory computer search changed. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub ComputerSearchChanged(sender As Object, e As EventArgs)
        LoadComputersForSelectedLaboratory()
    End Sub

    ''' Purpose: Helps ZInventory render computer cards. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub RenderComputerCards()
        cardsPanel.SuspendLayout()
        cardsPanel.Controls.Clear()
        pnlAddPcTile.Margin = New Padding(PcCardSpacing)
        cardsPanel.Controls.Add(pnlAddPcTile)
        Dim selectedStatus = TryCast(cbStatusFilter.SelectedItem, String)
        Dim visibleRecords = If(String.IsNullOrWhiteSpace(selectedStatus) OrElse selectedStatus = "All",
                                currentRecords,
                                currentRecords.Where(Function(record) record.Status = selectedStatus).ToList())
        If visibleRecords.Count = 0 Then
            If currentRecords.Count = 0 Then
                emptyState.Text = If(String.IsNullOrWhiteSpace(txtComputerSearch.Text), "No computers in this laboratory.", "No computers match this component search.")
            ElseIf Not String.IsNullOrWhiteSpace(txtComputerSearch.Text) Then
                emptyState.Text = "No computers match this component search and status filter."
            Else
                emptyState.Text = "No computers match this status filter."
            End If
            cardsPanel.Controls.Add(emptyState)
        Else
            For Each record In visibleRecords
                cardsPanel.Controls.Add(CreateComputerCard(record))
            Next
        End If
        cardsPanel.ResumeLayout()
    End Sub

    ''' Purpose: Helps ZInventory create computer card. Other code in ZInventory calls this helper while doing that screen's work.
    Private Function CreateComputerCard(record As InventoryComputer) As Control
        Dim card As New Panel With {
            .Width = PcCardWidth,
            .Height = PcCardHeight,
            .Margin = New Padding(PcCardSpacing),
            .BackColor = If(record.Status = "Retired", Color.FromArgb(210, 200, 190), Color.FromArgb(190, 190, 190)),
            .Tag = record.InventoryId
        }
        AddHandler card.Paint, Sub(sender, e) e.Graphics.DrawRectangle(New Pen(Color.FromArgb(225, 225, 225), 1.0F), 0, 0, card.Width - 2, card.Height - 2)
        Dim title As New Label With {
            .Text = $"LAB {record.LabNumber} / COMPUTER {record.PcNumber}",
            .Location = New Point(8, 4), .Size = New Size(224, 25),
            .BackColor = card.BackColor, .ForeColor = If(record.Status = "Retired", Color.Maroon, Color.Black),
            .Font = New Font("Segoe UI", 10.0F, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleLeft
        }
        Dim status As New Label With {.Text = record.Status.ToUpperInvariant(), .Location = New Point(10, 29), .Size = New Size(220, 20),
                                      .BackColor = card.BackColor, .ForeColor = If(record.Status = "Retired", Color.DarkRed, Color.DarkSlateGray),
                                      .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold), .TextAlign = ContentAlignment.MiddleLeft}
        Dim pcImage As New PictureBox With {
            .Image = My.Resources.Resources.RGB_Gaming_PC_Tower_Showcase,
            .Location = New Point(10, 51), .Size = New Size(220, 164),
            .BackColor = Color.White, .SizeMode = PictureBoxSizeMode.Zoom
        }
        Dim viewButton = MakeCardButton("VIEW", New Point(8, 225), New Size(105, 36), Color.White)
        Dim editButton = MakeCardButton("EDIT", New Point(127, 225), New Size(105, 36), Color.White)
        Dim retireButton = MakeCardButton("RETIRE", New Point(8, 274), New Size(105, 36), Color.FromArgb(255, 239, 204))
        retireButton.Enabled = record.Status <> "Retired"
        Dim deleteButton = MakeCardButton("DELETE", New Point(127, 274), New Size(105, 36), Color.FromArgb(255, 192, 192))
        AddHandler viewButton.Click, Sub() OpenView(record.InventoryId)
        AddHandler editButton.Click, Sub() OpenEdit(record.InventoryId)
        AddHandler retireButton.Click, Sub() RetireComputer(record)
        AddHandler deleteButton.Click, Sub() DeleteComputer(record)
        card.Controls.AddRange(New Control() {title, status, pcImage, viewButton, editButton, retireButton, deleteButton})
        Return card
    End Function

    ''' Purpose: Changes one computer status to Retired. ZInventory calls it from the Retire card action.
    Private Sub RetireComputer(record As InventoryComputer)
        If MessageBox.Show($"Retire Laboratory {record.LabNumber} / Computer {record.PcNumber}? The record will remain available to view.",
                           "Retire computer", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            InventoryDatabase.RetireComputer(record.InventoryId)
            LoadComputersForSelectedLaboratory()
        Catch ex As Exception
            MessageBox.Show("Could not retire this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Helps ZInventory make card button. Other code in ZInventory calls this helper while doing that screen's work.
    Private Shared Function MakeCardButton(caption As String, location As Point, size As Size, color As Color) As Button
        Return New Button With {.Text = caption, .Location = location, .Size = size, .BackColor = color,
                                .Font = New Font("Segoe UI", 13.0F, FontStyle.Bold Or FontStyle.Italic), .UseVisualStyleBackColor = False}
    End Function

    ''' Purpose: Helps ZInventory show empty state. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub ShowEmptyState(message As String)
        cardsPanel.Controls.Clear()
        pnlAddPcTile.Margin = New Padding(PcCardSpacing)
        cardsPanel.Controls.Add(pnlAddPcTile)
        emptyState.Text = message
        cardsPanel.Controls.Add(emptyState)
    End Sub

    ''' Purpose: Helps ZInventory add pc tile_click. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub AddPcTile_Click(sender As Object, e As EventArgs)
        If Not selectedLaboratoryId.HasValue Then
            MessageBox.Show("Add a laboratory or select one before adding a computer.", "No laboratory selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using form As New ZAdding With {.LaboratoryId = selectedLaboratoryId.Value}
            If form.ShowDialog(Me) = DialogResult.OK Then LoadComputersForSelectedLaboratory()
        End Using
    End Sub

    ''' Purpose: Helps ZInventory open view. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub OpenView(inventoryId As Integer)
        Using form As New ZView With {.InventoryId = inventoryId}
            If form.ShowDialog(Me) = DialogResult.OK Then LoadComputersForSelectedLaboratory()
        End Using
    End Sub

    ''' Purpose: Helps ZInventory open edit. Other code in ZInventory calls this helper while doing that screen's work.
    Private Sub OpenEdit(inventoryId As Integer)
        Using form As New ZEdit With {.InventoryId = inventoryId}
            If form.ShowDialog(Me) = DialogResult.OK Then LoadComputersForSelectedLaboratory()
        End Using
    End Sub

    ''' Purpose: Deletes one computer and its RAM and storage rows. ZInventory calls it after delete confirmation.
    Private Sub DeleteComputer(record As InventoryComputer)
        Dim labName = "Laboratory " & record.LabNumber.ToString()
        If MessageBox.Show($"Are you sure you want to delete Computer {record.PcNumber} from {labName}?",
                           "Delete confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            InventoryDatabase.DeleteComputer(record.InventoryId)
            MessageBox.Show($"Computer {record.PcNumber} was deleted successfully!", "Computer deleted", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadComputersForSelectedLaboratory()
        Catch ex As InvalidOperationException
            MessageBox.Show(ex.Message, "Computer not found", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Could not delete this computer: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Runs when btnAddlaboratory.Click happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub btnAddlaboratory_Click(sender As Object, e As EventArgs) Handles btnAddlaboratory.Click
        Dim text = Microsoft.VisualBasic.Interaction.InputBox("Enter a positive laboratory number.", "Add laboratory")
        If text = "" Then Return
        Dim number As Integer
        If Not Integer.TryParse(text, number) OrElse number < 1 OrElse number > UShort.MaxValue Then
            MessageBox.Show("Enter a whole number from 1 to 65535.", "Invalid laboratory number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Try
            InventoryDatabase.AddLaboratory(number)
            Dim lab = InventoryDatabase.LoadLaboratories().Find(Function(item) item.LabNumber = number)
            If lab Is Nothing Then
                LoadLaboratories()
            Else
                LoadLaboratories(lab.LaboratoryId)
            End If
        Catch ex As MySqlException When ex.Number = 1062
            MessageBox.Show("That laboratory number already exists.", "Duplicate laboratory", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Could not add laboratory: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Runs when btnDeleteLaboratory.Click happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub btnDeleteLaboratory_Click(sender As Object, e As EventArgs) Handles btnDeleteLaboratory.Click
        Dim lab = TryCast(cbLaboratory.SelectedItem, InventoryLaboratory)
        If lab Is Nothing Then
            MessageBox.Show("Select a laboratory first.", "No laboratory selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If MessageBox.Show($"Delete {lab.DisplayName}?", "Delete confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then Return
        Try
            InventoryDatabase.DeleteLaboratory(lab.LaboratoryId)
            LoadLaboratories()
        Catch ex As InvalidOperationException
            MessageBox.Show(ex.Message, "Laboratory in use", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As Exception
            MessageBox.Show("Could not delete laboratory: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ''' Purpose: Runs when btnLogout.Click happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        AdminSession.Clear()
        ZLogIn.Show()
        Me.Hide()
    End Sub
    ''' Purpose: Runs when btnDashboard.Click happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ZDashboard.Show()
        Me.Hide()
    End Sub
    ''' Purpose: Runs when btnProfile.Click happens. Windows Forms calls this event handler automatically in ZInventory.
    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        ZProfile.Show()
        Me.Hide()
    End Sub
End Class
