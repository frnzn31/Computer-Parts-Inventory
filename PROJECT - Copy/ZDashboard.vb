' Shows computer totals and lab choices after an administrator signs in.
Public Class ZDashboard
    Private isRefreshingLaboratories As Boolean

    ''' Purpose: Runs when MyBase.Activated happens. Windows Forms calls this event handler automatically in ZDashboard.
    Private Sub ZDashboard_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        RefreshLaboratories()
    End Sub

    ''' Purpose: Helps ZDashboard refresh laboratories. Other code in ZDashboard calls this helper while doing that screen's work.
    Private Sub RefreshLaboratories()
        Dim preferredLaboratoryId As Integer? = Nothing
        Dim currentOption = TryCast(cmbLaboratory.SelectedItem, LaboratoryFilterItem)
        If currentOption IsNot Nothing AndAlso currentOption.LaboratoryId.HasValue Then
            preferredLaboratoryId = currentOption.LaboratoryId.Value
        End If

        Try
            Dim laboratoryOptions As New List(Of LaboratoryFilterItem) From {
                New LaboratoryFilterItem With {.DisplayName = "All Laboratories", .LaboratoryId = Nothing}
            }

            For Each laboratory In InventoryDatabase.LoadLaboratories()
                laboratoryOptions.Add(New LaboratoryFilterItem With {
                    .DisplayName = laboratory.DisplayName,
                    .LaboratoryId = laboratory.LaboratoryId
                })
            Next

            isRefreshingLaboratories = True
            cmbLaboratory.DataSource = Nothing
            cmbLaboratory.DisplayMember = NameOf(LaboratoryFilterItem.DisplayName)
            cmbLaboratory.DataSource = laboratoryOptions
            cmbLaboratory.SelectedIndex = 0

            If preferredLaboratoryId.HasValue Then
                For index = 1 To laboratoryOptions.Count - 1
                    If laboratoryOptions(index).LaboratoryId = preferredLaboratoryId Then
                        cmbLaboratory.SelectedIndex = index
                        Exit For
                    End If
                Next
            End If
            isRefreshingLaboratories = False

            RefreshDashboardSummary()
        Catch
            isRefreshingLaboratories = False
            SetUnavailable("Unable to load dashboard data. Check that the database is running, then return to this screen to retry.")
        End Try
    End Sub

    ''' Purpose: Runs when cmbLaboratory.SelectedIndexChanged happens. Windows Forms calls this event handler automatically in ZDashboard.
    Private Sub cmbLaboratory_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbLaboratory.SelectedIndexChanged
        If isRefreshingLaboratories Then Return
        RefreshDashboardSummary()
    End Sub

    ''' Purpose: Helps ZDashboard refresh dashboard summary. Other code in ZDashboard calls this helper while doing that screen's work.
    Private Sub RefreshDashboardSummary()
        Try
            Dim selectedOption = TryCast(cmbLaboratory.SelectedItem, LaboratoryFilterItem)
            Dim laboratoryId As Integer? = Nothing
            If selectedOption IsNot Nothing AndAlso selectedOption.LaboratoryId.HasValue Then
                laboratoryId = selectedOption.LaboratoryId.Value
            End If

            Dim summary = InventoryDatabase.LoadDashboardSummary(laboratoryId)
            lblAllComputersCount.Text = summary.TotalComputers.ToString("N0")
            lblInUseCount.Text = summary.InUseComputers.ToString("N0")
            lblSpareCount.Text = summary.SpareComputers.ToString("N0")
            lblUnderRepairCount.Text = summary.UnderRepairComputers.ToString("N0")
            lblRetiredCount.Text = summary.RetiredComputers.ToString("N0")
            lblTotalSlotsValue.Text = summary.TotalSlots.ToString("N0")
            lblAvailableSlotsValue.Text = summary.AvailableSlots.ToString("N0")
            lblDashboardStatus.Text = String.Empty
            lblDashboardStatus.Visible = False
        Catch
            SetUnavailable("Unable to load dashboard totals. Check the database connection, then select a laboratory to retry.")
        End Try
    End Sub

    ''' Purpose: Helps ZDashboard set unavailable. Other code in ZDashboard calls this helper while doing that screen's work.
    Private Sub SetUnavailable(message As String)
        lblAllComputersCount.Text = "—"
        lblInUseCount.Text = "—"
        lblSpareCount.Text = "—"
        lblUnderRepairCount.Text = "—"
        lblRetiredCount.Text = "—"
        lblTotalSlotsValue.Text = "—"
        lblAvailableSlotsValue.Text = "—"
        lblDashboardStatus.Text = message
        lblDashboardStatus.Visible = True
    End Sub

    ''' Purpose: Runs when btnLogout.Click happens. Windows Forms calls this event handler automatically in ZDashboard.
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        AdminSession.Clear()
        ZLogIn.Show()
        Hide()
    End Sub

    ''' Purpose: Runs when btnInventory.Click happens. Windows Forms calls this event handler automatically in ZDashboard.
    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        ZInventory.Show()
        Hide()
    End Sub

    ''' Purpose: Runs when btnProfile.Click happens. Windows Forms calls this event handler automatically in ZDashboard.
    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        ZProfile.Show()
        Hide()
    End Sub

    Private NotInheritable Class LaboratoryFilterItem
        Public Property DisplayName As String
        Public Property LaboratoryId As Integer?
    End Class
End Class
