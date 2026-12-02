Public Class ZDashboard
    Private Const SlotsPerLaboratory As Integer = 25
    Private loadingDashboard As Boolean

    Private Sub ZDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        UiTheme.StyleHeaderBar(Panel1, PictureBox21, PictureBox22, btnDashboard, btnInventory, btnProfile, btnLogout, "DASHBOARD")
        Panel2.BackColor = UiTheme.NavyBackground
        UiTheme.StyleSectionCard(GroupBox1)
        UiTheme.StyleSectionCard(GroupBox2)

        For Each statBox As Label In {Label5, Label9, Label10, Label8, Label11, Label1, Label12, Label2}
            UiTheme.ApplyBorder(statBox, UiTheme.CardBorder)
        Next

        CenterCards()
        LoadDashboardData()
    End Sub

    Private Sub ZDashboard_VisibleChanged(sender As Object, e As EventArgs) Handles Me.VisibleChanged
        If Visible AndAlso IsHandleCreated Then
            LoadDashboardData()
        End If
    End Sub

    Private Sub Panel2_Resize(sender As Object, e As EventArgs) Handles Panel2.Resize
        CenterCards()
    End Sub

    Private Sub CenterCards()
        Dim centerX = Math.Max(20, (Panel2.ClientSize.Width - GroupBox1.Width) \ 2)
        GroupBox1.Location = New Point(centerX, 52)
        GroupBox2.Location = New Point(centerX, 240)
    End Sub

    Private Sub LoadDashboardData()
        loadingDashboard = True
        Try
            Dim previousLabId As Integer? = Nothing
            Dim currentLab = TryCast(ComboBox1.SelectedItem, InventoryLaboratory)
            If currentLab IsNot Nothing Then previousLabId = currentLab.LaboratoryId

            Dim labs = InventoryDatabase.LoadLaboratories()
            Dim totalDeployed = 0
            For Each lab In labs
                totalDeployed += InventoryDatabase.LoadComputers(lab.LaboratoryId).Count
            Next

            Label9.Text = totalDeployed.ToString()
            Label8.Text = (labs.Count * SlotsPerLaboratory).ToString()

            ComboBox1.DataSource = Nothing
            ComboBox1.DisplayMember = NameOf(InventoryLaboratory.DisplayName)
            ComboBox1.ValueMember = NameOf(InventoryLaboratory.LaboratoryId)
            ComboBox1.DataSource = labs

            If labs.Count > 0 Then
                Dim idx = If(previousLabId.HasValue, labs.FindIndex(Function(l) l.LaboratoryId = previousLabId.Value), -1)
                ComboBox1.SelectedIndex = If(idx >= 0, idx, 0)
            End If
        Catch
            Label9.Text = "0"
            Label8.Text = "0"
            Label1.Text = "0"
            Label2.Text = "0"
        Finally
            loadingDashboard = False
        End Try
        UpdateSelectedLaboratoryCounts()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If loadingDashboard Then Return
        UpdateSelectedLaboratoryCounts()
    End Sub

    Private Sub UpdateSelectedLaboratoryCounts()
        Dim lab = TryCast(ComboBox1.SelectedItem, InventoryLaboratory)
        If lab Is Nothing Then
            Label1.Text = "0"
            Label2.Text = "0"
            Return
        End If
        Try
            Dim deployed = InventoryDatabase.LoadComputers(lab.LaboratoryId).Count
            Label1.Text = deployed.ToString()
            Label2.Text = Math.Max(0, SlotsPerLaboratory - deployed).ToString()
        Catch
            Label1.Text = "0"
            Label2.Text = "0"
        End Try
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ZLogIn.Show()
        Hide()
    End Sub

    Private Sub btnInventory_Click(sender As Object, e As EventArgs) Handles btnInventory.Click
        ZInventory.Show()
        Hide()
    End Sub

    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        ZProfile.Show()
        Me.Hide()
    End Sub
End Class