Imports MySql.Data.MySqlClient

Public Class ZInventory
    Private Const PcCardWidth As Integer = 160
    Private Const PcCardHeight As Integer = 265
    Private Const PcCardSpacing As Integer = 7
    Private ReadOnly cardsPanel As New FlowLayoutPanel()
    Private ReadOnly emptyState As New Label()
    Private selectedLaboratoryId As Integer?
    Private lastLoadedLaboratoryId As Integer?
    Private loadingLaboratories As Boolean

    Private Sub ZInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiTheme.StyleHeaderBar(Panel1, PictureBox21, PictureBox22, btnDashboard, btnInventory, btnProfile, btnLogout, "INVENTORY")
        PanelMain.BackColor = UiTheme.NavyBackground
        gbAdd.BackColor = UiTheme.SidebarBg
        UiTheme.ApplyBorder(gbAdd, UiTheme.CardBorder)
        UiTheme.StyleSectionCard(Panel2)
        UiTheme.StyleFlatButton(btnAddlaboratory, UiTheme.GreenButtonBg, UiTheme.GreenButtonBorder, 8.5F)
        UiTheme.StyleFlatButton(btnDeleteLaboratory, UiTheme.PinkButtonBg, UiTheme.PinkButtonBorder, 8.5F)

        cardsPanel.Dock = DockStyle.Fill
        cardsPanel.AutoScroll = True
        cardsPanel.FlowDirection = FlowDirection.LeftToRight
        cardsPanel.WrapContents = True
        cardsPanel.AutoScrollMargin = New Size(PcCardSpacing, PcCardSpacing)
        cardsPanel.Padding = New Padding(12)
        cardsPanel.BackColor = UiTheme.CardGray
        Panel2.Controls.Clear()
        Panel2.Controls.Add(cardsPanel)

        emptyState.Text = "No computers in this laboratory."
        emptyState.AutoSize = True
        emptyState.Margin = New Padding(16, 110, 16, 0)
        emptyState.TextAlign = ContentAlignment.MiddleLeft
        emptyState.Font = New Font("Segoe UI", 12.0F, FontStyle.Italic)
        emptyState.ForeColor = Color.DimGray

        CenterWorkspace()
        LoadLaboratories()
    End Sub

    Private Sub PanelMain_Resize(sender As Object, e As EventArgs) Handles PanelMain.Resize
        CenterWorkspace()
    End Sub

    Private Sub CenterWorkspace()
        Dim totalWidth = gbAdd.Width + 14 + Panel2.Width
        Dim startX = Math.Max(16, (PanelMain.ClientSize.Width - totalWidth) \ 2)
        Dim startY = 42
        Dim cardHeight = Math.Max(420, PanelMain.ClientSize.Height - 110)
        gbAdd.Location = New Point(startX, startY)
        gbAdd.Height = cardHeight
        Panel2.Location = New Point(startX + gbAdd.Width + 14, startY)
        Panel2.Height = cardHeight
    End Sub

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
        If selectedLaboratoryId.HasValue Then LoadComputersForSelectedLaboratory()
    End Sub

    Private Sub cbLaboratory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbLaboratory.SelectedIndexChanged
        If loadingLaboratories Then Return
        Dim lab = TryCast(cbLaboratory.SelectedItem, InventoryLaboratory)
        If lab Is Nothing Then
            selectedLaboratoryId = Nothing
            ShowEmptyState("Select a laboratory to see its computers.")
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

    Private Function LoadComputersForSelectedLaboratory() As Boolean
        If Not selectedLaboratoryId.HasValue Then Return False
        Try
            Dim records = InventoryDatabase.LoadComputers(selectedLaboratoryId.Value)
            cardsPanel.SuspendLayout()
            cardsPanel.Controls.Clear()
            cardsPanel.Controls.Add(CreateAddPcTile())
            If records.Count = 0 Then
                emptyState.Text = "No computers in this laboratory."
                cardsPanel.Controls.Add(emptyState)
            Else
                For Each record In records
                    cardsPanel.Controls.Add(CreateComputerCard(record))
                Next
            End If
            cardsPanel.ResumeLayout()
            lastLoadedLaboratoryId = selectedLaboratoryId
            Return True
        Catch ex As Exception
            MessageBox.Show("Could not load computers for this laboratory: " & ex.Message, "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Private Function CreateComputerCard(record As InventoryComputer) As Control
        Dim card As New Panel With {
            .Width = PcCardWidth,
            .Height = PcCardHeight,
            .Margin = New Padding(PcCardSpacing),
            .BackColor = UiTheme.PcCardBg,
            .Tag = record.InventoryId
        }
        UiTheme.ApplyBorder(card, UiTheme.PcCardBorder)

        Dim title As New Label With {
            .Text = "PC " & record.PcNumber.ToString("00"),
            .Location = New Point(8, 6),
            .Size = New Size(144, 22),
            .BackColor = Color.Transparent,
            .ForeColor = Color.Black,
            .Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic),
            .TextAlign = ContentAlignment.MiddleCenter
        }
        Dim pcImage As New PictureBox With {
            .Image = My.Resources.Resources.RGB_Gaming_PC_Tower_Showcase,
            .Location = New Point(8, 32),
            .Size = New Size(144, 152),
            .BackColor = Color.White,
            .SizeMode = PictureBoxSizeMode.Zoom
        }
        Dim viewButton = MakeCardButton("VIEW", New Point(8, 192), New Size(69, 26), Color.White, UiTheme.NeutralButtonBorder)
        Dim editButton = MakeCardButton("EDIT", New Point(83, 192), New Size(69, 26), Color.White, UiTheme.NeutralButtonBorder)
        Dim deleteButton = MakeCardButton("DELETE", New Point(8, 224), New Size(144, 26), UiTheme.PinkButtonBg, UiTheme.PinkButtonBorder)

        AddHandler viewButton.Click, Sub() OpenView(record.InventoryId)
        AddHandler editButton.Click, Sub() OpenEdit(record.InventoryId)
        AddHandler deleteButton.Click, Sub() DeleteComputer(record)
        card.Controls.AddRange(New Control() {title, pcImage, viewButton, editButton, deleteButton})
        Return card
    End Function

    Private Shared Function MakeCardButton(caption As String, location As Point, size As Size, backColor As Color, borderColor As Color) As Button
        Dim btn As New Button With {.Text = caption, .Location = location, .Size = size}
        UiTheme.StyleFlatButton(btn, backColor, borderColor, 8.5F)
        Return btn
    End Function

    Private Sub ShowEmptyState(message As String)
        Panel2.Controls.Clear()
        Panel2.Controls.Add(cardsPanel)
        cardsPanel.Controls.Clear()
        cardsPanel.Controls.Add(CreateAddPcTile())
        emptyState.Text = message
        cardsPanel.Controls.Add(emptyState)
    End Sub

    Private Function CreateAddPcTile() As Control
        Dim tile As New Panel With {.Width = PcCardWidth, .Height = PcCardHeight, .Margin = New Padding(PcCardSpacing), .BackColor = Color.Transparent, .Cursor = Cursors.Hand}
        Dim page As New Panel With {.Location = New Point(0, 0), .Size = New Size(PcCardWidth, 232), .BackColor = Color.White, .Cursor = Cursors.Hand}
        UiTheme.ApplyBorder(page, UiTheme.PcCardBorder)

        Dim plusTop As New Panel With {.BackColor = Color.FromArgb(234, 67, 53), .Bounds = New Rectangle(77, 94, 6, 16), .Cursor = Cursors.Hand}
        Dim plusLeft As New Panel With {.BackColor = Color.FromArgb(251, 188, 5), .Bounds = New Rectangle(61, 110, 16, 6), .Cursor = Cursors.Hand}
        Dim plusRight As New Panel With {.BackColor = Color.FromArgb(66, 133, 244), .Bounds = New Rectangle(83, 110, 16, 6), .Cursor = Cursors.Hand}
        Dim plusBottom As New Panel With {.BackColor = Color.FromArgb(52, 168, 83), .Bounds = New Rectangle(77, 116, 6, 16), .Cursor = Cursors.Hand}
        page.Controls.AddRange(New Control() {plusTop, plusLeft, plusRight, plusBottom})

        Dim caption As New Label With {
            .Text = "Add PC",
            .Location = New Point(0, 236),
            .Size = New Size(PcCardWidth, 24),
            .TextAlign = ContentAlignment.MiddleCenter,
            .Font = New Font("Segoe UI", 9.0F, FontStyle.Bold),
            .ForeColor = Color.Black,
            .Cursor = Cursors.Hand
        }
        tile.Controls.AddRange(New Control() {page, caption})
        AddHandler tile.Click, AddressOf AddPcTile_Click
        AddHandler page.Click, AddressOf AddPcTile_Click
        AddHandler caption.Click, AddressOf AddPcTile_Click
        For Each iconPart As Control In page.Controls
            AddHandler iconPart.Click, AddressOf AddPcTile_Click
        Next
        Return tile
    End Function

    Private Sub AddPcTile_Click(sender As Object, e As EventArgs)
        If Not selectedLaboratoryId.HasValue Then
            MessageBox.Show("Add a laboratory or select one before adding a computer.", "No laboratory selected", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        Using form As New ZAdding With {.LaboratoryId = selectedLaboratoryId.Value}
            Dim result = form.ShowDialog(Me)
            If result = DialogResult.OK Then
                LoadComputersForSelectedLaboratory()
            ElseIf result = DialogResult.Abort Then
                HandleSubformNavigation(form.NavigationTarget)
            End If
        End Using
    End Sub

    Private Sub OpenView(inventoryId As Integer)
        Using form As New ZView With {.InventoryId = inventoryId}
            Dim result = form.ShowDialog(Me)
            If result = DialogResult.OK Then
                LoadComputersForSelectedLaboratory()
            ElseIf result = DialogResult.Abort Then
                HandleSubformNavigation(form.NavigationTarget)
            End If
        End Using
    End Sub

    Private Sub OpenEdit(inventoryId As Integer)
        Using form As New ZEdit With {.InventoryId = inventoryId}
            Dim result = form.ShowDialog(Me)
            If result = DialogResult.OK Then
                LoadComputersForSelectedLaboratory()
            ElseIf result = DialogResult.Abort Then
                HandleSubformNavigation(form.NavigationTarget)
            End If
        End Using
    End Sub

    Private Sub HandleSubformNavigation(target As String)
        Select Case target
            Case "DASHBOARD"
                ZDashboard.Show()
                Me.Hide()
            Case "PROFILE"
                ZProfile.Show()
                Me.Hide()
            Case "LOGOUT"
                ZLogIn.Show()
                Me.Hide()
        End Select
    End Sub

    Private Sub DeleteComputer(record As InventoryComputer)
        Dim lab = TryCast(cbLaboratory.SelectedItem, InventoryLaboratory)
        Dim labName = If(lab Is Nothing, "the selected laboratory", lab.DisplayName)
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

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ZLogIn.Show()
        Me.Hide()
    End Sub
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ZDashboard.Show()
        Me.Hide()
    End Sub
    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        ZProfile.Show()
        Me.Hide()
    End Sub
End Class
