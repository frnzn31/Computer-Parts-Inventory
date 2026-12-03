<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZDashboard
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    ''' Purpose: Cleans up form resources when the form closes. Windows Forms calls it automatically.
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    ''' Purpose: Builds the form's buttons, labels, boxes, and layout. Windows Forms calls it when the form is created.
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        btnProfile = New Button()
        btnDashboard = New Button()
        btnInventory = New Button()
        PictureBox22 = New PictureBox()
        PictureBox21 = New PictureBox()
        btnLogout = New Button()
        Panel2 = New Panel()
        pnlDashboardSummary = New Panel()
        lblDashboardStatus = New Label()
        pnlCapacity = New Panel()
        lblAvailableSlotsCaption = New Label()
        lblAvailableSlotsValue = New Label()
        lblTotalSlotsCaption = New Label()
        lblTotalSlotsValue = New Label()
        lblCapacityTitle = New Label()
        pnlRetired = New Panel()
        barRetired = New Panel()
        lblRetiredCount = New Label()
        lblRetiredUnit = New Label()
        lblRetiredTitle = New Label()
        pnlUnderRepair = New Panel()
        barUnderRepair = New Panel()
        lblUnderRepairCount = New Label()
        lblUnderRepairUnit = New Label()
        lblUnderRepairTitle = New Label()
        pnlSpare = New Panel()
        barSpare = New Panel()
        lblSpareCount = New Label()
        lblSpareUnit = New Label()
        lblSpareTitle = New Label()
        pnlInUse = New Panel()
        barInUse = New Panel()
        lblInUseCount = New Label()
        lblInUseUnit = New Label()
        lblInUseTitle = New Label()
        pnlAllComputers = New Panel()
        barAllComputers = New Panel()
        lblAllComputersCount = New Label()
        lblAllComputersUnit = New Label()
        lblAllComputersTitle = New Label()
        cmbLaboratory = New ComboBox()
        lblLaboratory = New Label()
        lblDashboardTitle = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        pnlDashboardSummary.SuspendLayout()
        pnlCapacity.SuspendLayout()
        pnlRetired.SuspendLayout()
        pnlUnderRepair.SuspendLayout()
        pnlSpare.SuspendLayout()
        pnlInUse.SuspendLayout()
        pnlAllComputers.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel1.Controls.Add(btnProfile)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(btnInventory)
        Panel1.Controls.Add(PictureBox22)
        Panel1.Controls.Add(PictureBox21)
        Panel1.Controls.Add(btnLogout)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1438, 57)
        Panel1.TabIndex = 3
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.White
        btnProfile.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(797, 11)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(148, 37)
        btnProfile.TabIndex = 9
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.LightSkyBlue
        btnDashboard.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(493, 11)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(148, 37)
        btnDashboard.TabIndex = 8
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.White
        btnInventory.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(645, 11)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(148, 37)
        btnInventory.TabIndex = 7
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(64, 8)
        PictureBox22.Margin = New Padding(2)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(121, 40)
        PictureBox22.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox22.TabIndex = 6
        PictureBox22.TabStop = False
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(8, 3)
        PictureBox21.Margin = New Padding(2)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(52, 50)
        PictureBox21.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox21.TabIndex = 5
        PictureBox21.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1276, 8)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(148, 37)
        btnLogout.TabIndex = 2
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.Silver
        Panel2.Controls.Add(pnlDashboardSummary)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 57)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1438, 676)
        Panel2.TabIndex = 4
        ' 
        ' pnlDashboardSummary
        ' 
        pnlDashboardSummary.BackColor = Color.Silver
        pnlDashboardSummary.BorderStyle = BorderStyle.FixedSingle
        pnlDashboardSummary.Controls.Add(lblDashboardStatus)
        pnlDashboardSummary.Controls.Add(pnlCapacity)
        pnlDashboardSummary.Controls.Add(pnlRetired)
        pnlDashboardSummary.Controls.Add(pnlUnderRepair)
        pnlDashboardSummary.Controls.Add(pnlSpare)
        pnlDashboardSummary.Controls.Add(pnlInUse)
        pnlDashboardSummary.Controls.Add(pnlAllComputers)
        pnlDashboardSummary.Controls.Add(cmbLaboratory)
        pnlDashboardSummary.Controls.Add(lblLaboratory)
        pnlDashboardSummary.Controls.Add(lblDashboardTitle)
        pnlDashboardSummary.Location = New Point(148, 28)
        pnlDashboardSummary.Name = "pnlDashboardSummary"
        pnlDashboardSummary.Size = New Size(1133, 535)
        pnlDashboardSummary.TabIndex = 0
        ' 
        ' lblDashboardStatus
        ' 
        lblDashboardStatus.Font = New Font("Segoe UI", 10F)
        lblDashboardStatus.ForeColor = Color.DarkRed
        lblDashboardStatus.Location = New Point(24, 487)
        lblDashboardStatus.Name = "lblDashboardStatus"
        lblDashboardStatus.Size = New Size(1086, 28)
        lblDashboardStatus.TabIndex = 9
        lblDashboardStatus.Visible = False
        ' 
        ' pnlCapacity
        ' 
        pnlCapacity.BackColor = Color.FromArgb(CByte(230), CByte(230), CByte(230))
        pnlCapacity.Controls.Add(lblAvailableSlotsCaption)
        pnlCapacity.Controls.Add(lblAvailableSlotsValue)
        pnlCapacity.Controls.Add(lblTotalSlotsCaption)
        pnlCapacity.Controls.Add(lblTotalSlotsValue)
        pnlCapacity.Controls.Add(lblCapacityTitle)
        pnlCapacity.Location = New Point(24, 420)
        pnlCapacity.Name = "pnlCapacity"
        pnlCapacity.Size = New Size(1086, 58)
        pnlCapacity.TabIndex = 8
        ' 
        ' lblAvailableSlotsCaption
        ' 
        lblAvailableSlotsCaption.Font = New Font("Segoe UI", 12F)
        lblAvailableSlotsCaption.Location = New Point(884, 7)
        lblAvailableSlotsCaption.Name = "lblAvailableSlotsCaption"
        lblAvailableSlotsCaption.Size = New Size(180, 44)
        lblAvailableSlotsCaption.TabIndex = 4
        lblAvailableSlotsCaption.Text = "available slots"
        lblAvailableSlotsCaption.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAvailableSlotsValue
        ' 
        lblAvailableSlotsValue.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblAvailableSlotsValue.Location = New Point(804, 7)
        lblAvailableSlotsValue.Name = "lblAvailableSlotsValue"
        lblAvailableSlotsValue.Size = New Size(72, 44)
        lblAvailableSlotsValue.TabIndex = 3
        lblAvailableSlotsValue.Text = "0"
        lblAvailableSlotsValue.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblTotalSlotsCaption
        ' 
        lblTotalSlotsCaption.Font = New Font("Segoe UI", 12F)
        lblTotalSlotsCaption.Location = New Point(635, 7)
        lblTotalSlotsCaption.Name = "lblTotalSlotsCaption"
        lblTotalSlotsCaption.Size = New Size(138, 44)
        lblTotalSlotsCaption.TabIndex = 2
        lblTotalSlotsCaption.Text = "total slots"
        lblTotalSlotsCaption.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblTotalSlotsValue
        ' 
        lblTotalSlotsValue.Font = New Font("Segoe UI", 16F, FontStyle.Bold)
        lblTotalSlotsValue.Location = New Point(555, 7)
        lblTotalSlotsValue.Name = "lblTotalSlotsValue"
        lblTotalSlotsValue.Size = New Size(72, 44)
        lblTotalSlotsValue.TabIndex = 1
        lblTotalSlotsValue.Text = "0"
        lblTotalSlotsValue.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' lblCapacityTitle
        ' 
        lblCapacityTitle.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        lblCapacityTitle.Location = New Point(16, 7)
        lblCapacityTitle.Name = "lblCapacityTitle"
        lblCapacityTitle.Size = New Size(400, 44)
        lblCapacityTitle.TabIndex = 0
        lblCapacityTitle.Text = "LABORATORY CAPACITY"
        lblCapacityTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlRetired
        ' 
        pnlRetired.BackColor = Color.FromArgb(CByte(239), CByte(235), CByte(235))
        pnlRetired.BorderStyle = BorderStyle.FixedSingle
        pnlRetired.Controls.Add(barRetired)
        pnlRetired.Controls.Add(lblRetiredCount)
        pnlRetired.Controls.Add(lblRetiredUnit)
        pnlRetired.Controls.Add(lblRetiredTitle)
        pnlRetired.Location = New Point(576, 251)
        pnlRetired.Name = "pnlRetired"
        pnlRetired.Size = New Size(350, 146)
        pnlRetired.TabIndex = 7
        ' 
        ' barRetired
        ' 
        barRetired.BackColor = Color.FromArgb(CByte(139), CByte(89), CByte(96))
        barRetired.Dock = DockStyle.Top
        barRetired.Location = New Point(0, 0)
        barRetired.Name = "barRetired"
        barRetired.Size = New Size(348, 5)
        barRetired.TabIndex = 0
        ' 
        ' lblRetiredCount
        ' 
        lblRetiredCount.Font = New Font("Segoe UI", 42F, FontStyle.Bold)
        lblRetiredCount.Location = New Point(17, 65)
        lblRetiredCount.Name = "lblRetiredCount"
        lblRetiredCount.Size = New Size(240, 67)
        lblRetiredCount.TabIndex = 2
        lblRetiredCount.Text = "0"
        lblRetiredCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRetiredUnit
        ' 
        lblRetiredUnit.Font = New Font("Segoe UI", 12F)
        lblRetiredUnit.Location = New Point(260, 99)
        lblRetiredUnit.Name = "lblRetiredUnit"
        lblRetiredUnit.Size = New Size(54, 27)
        lblRetiredUnit.TabIndex = 3
        lblRetiredUnit.Text = "PCs"
        lblRetiredUnit.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblRetiredTitle
        ' 
        lblRetiredTitle.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic)
        lblRetiredTitle.Location = New Point(17, 21)
        lblRetiredTitle.Name = "lblRetiredTitle"
        lblRetiredTitle.Size = New Size(315, 34)
        lblRetiredTitle.TabIndex = 1
        lblRetiredTitle.Text = "RETIRED"
        lblRetiredTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlUnderRepair
        ' 
        pnlUnderRepair.BackColor = Color.White
        pnlUnderRepair.BorderStyle = BorderStyle.FixedSingle
        pnlUnderRepair.Controls.Add(barUnderRepair)
        pnlUnderRepair.Controls.Add(lblUnderRepairCount)
        pnlUnderRepair.Controls.Add(lblUnderRepairUnit)
        pnlUnderRepair.Controls.Add(lblUnderRepairTitle)
        pnlUnderRepair.Location = New Point(208, 251)
        pnlUnderRepair.Name = "pnlUnderRepair"
        pnlUnderRepair.Size = New Size(350, 146)
        pnlUnderRepair.TabIndex = 6
        ' 
        ' barUnderRepair
        ' 
        barUnderRepair.BackColor = Color.DarkGoldenrod
        barUnderRepair.Dock = DockStyle.Top
        barUnderRepair.Location = New Point(0, 0)
        barUnderRepair.Name = "barUnderRepair"
        barUnderRepair.Size = New Size(348, 5)
        barUnderRepair.TabIndex = 0
        ' 
        ' lblUnderRepairCount
        ' 
        lblUnderRepairCount.Font = New Font("Segoe UI", 42F, FontStyle.Bold)
        lblUnderRepairCount.Location = New Point(17, 65)
        lblUnderRepairCount.Name = "lblUnderRepairCount"
        lblUnderRepairCount.Size = New Size(240, 67)
        lblUnderRepairCount.TabIndex = 2
        lblUnderRepairCount.Text = "0"
        lblUnderRepairCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblUnderRepairUnit
        ' 
        lblUnderRepairUnit.Font = New Font("Segoe UI", 12F)
        lblUnderRepairUnit.Location = New Point(260, 99)
        lblUnderRepairUnit.Name = "lblUnderRepairUnit"
        lblUnderRepairUnit.Size = New Size(54, 27)
        lblUnderRepairUnit.TabIndex = 3
        lblUnderRepairUnit.Text = "PCs"
        lblUnderRepairUnit.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblUnderRepairTitle
        ' 
        lblUnderRepairTitle.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic)
        lblUnderRepairTitle.Location = New Point(17, 21)
        lblUnderRepairTitle.Name = "lblUnderRepairTitle"
        lblUnderRepairTitle.Size = New Size(315, 34)
        lblUnderRepairTitle.TabIndex = 1
        lblUnderRepairTitle.Text = "UNDER REPAIR"
        lblUnderRepairTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlSpare
        ' 
        pnlSpare.BackColor = Color.White
        pnlSpare.BorderStyle = BorderStyle.FixedSingle
        pnlSpare.Controls.Add(barSpare)
        pnlSpare.Controls.Add(lblSpareCount)
        pnlSpare.Controls.Add(lblSpareUnit)
        pnlSpare.Controls.Add(lblSpareTitle)
        pnlSpare.Location = New Point(760, 88)
        pnlSpare.Name = "pnlSpare"
        pnlSpare.Size = New Size(350, 146)
        pnlSpare.TabIndex = 5
        ' 
        ' barSpare
        ' 
        barSpare.BackColor = Color.DodgerBlue
        barSpare.Dock = DockStyle.Top
        barSpare.Location = New Point(0, 0)
        barSpare.Name = "barSpare"
        barSpare.Size = New Size(348, 5)
        barSpare.TabIndex = 0
        ' 
        ' lblSpareCount
        ' 
        lblSpareCount.Font = New Font("Segoe UI", 42F, FontStyle.Bold)
        lblSpareCount.Location = New Point(17, 65)
        lblSpareCount.Name = "lblSpareCount"
        lblSpareCount.Size = New Size(240, 67)
        lblSpareCount.TabIndex = 2
        lblSpareCount.Text = "0"
        lblSpareCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSpareUnit
        ' 
        lblSpareUnit.Font = New Font("Segoe UI", 12F)
        lblSpareUnit.Location = New Point(260, 99)
        lblSpareUnit.Name = "lblSpareUnit"
        lblSpareUnit.Size = New Size(54, 27)
        lblSpareUnit.TabIndex = 3
        lblSpareUnit.Text = "PCs"
        lblSpareUnit.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblSpareTitle
        ' 
        lblSpareTitle.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic)
        lblSpareTitle.Location = New Point(17, 21)
        lblSpareTitle.Name = "lblSpareTitle"
        lblSpareTitle.Size = New Size(315, 34)
        lblSpareTitle.TabIndex = 1
        lblSpareTitle.Text = "SPARE"
        lblSpareTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlInUse
        ' 
        pnlInUse.BackColor = Color.White
        pnlInUse.BorderStyle = BorderStyle.FixedSingle
        pnlInUse.Controls.Add(barInUse)
        pnlInUse.Controls.Add(lblInUseCount)
        pnlInUse.Controls.Add(lblInUseUnit)
        pnlInUse.Controls.Add(lblInUseTitle)
        pnlInUse.Location = New Point(392, 88)
        pnlInUse.Name = "pnlInUse"
        pnlInUse.Size = New Size(350, 146)
        pnlInUse.TabIndex = 4
        ' 
        ' barInUse
        ' 
        barInUse.BackColor = Color.SeaGreen
        barInUse.Dock = DockStyle.Top
        barInUse.Location = New Point(0, 0)
        barInUse.Name = "barInUse"
        barInUse.Size = New Size(348, 5)
        barInUse.TabIndex = 0
        ' 
        ' lblInUseCount
        ' 
        lblInUseCount.Font = New Font("Segoe UI", 42F, FontStyle.Bold)
        lblInUseCount.Location = New Point(17, 65)
        lblInUseCount.Name = "lblInUseCount"
        lblInUseCount.Size = New Size(240, 67)
        lblInUseCount.TabIndex = 2
        lblInUseCount.Text = "0"
        lblInUseCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblInUseUnit
        ' 
        lblInUseUnit.Font = New Font("Segoe UI", 12F)
        lblInUseUnit.Location = New Point(260, 99)
        lblInUseUnit.Name = "lblInUseUnit"
        lblInUseUnit.Size = New Size(54, 27)
        lblInUseUnit.TabIndex = 3
        lblInUseUnit.Text = "PCs"
        lblInUseUnit.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblInUseTitle
        ' 
        lblInUseTitle.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic)
        lblInUseTitle.Location = New Point(17, 21)
        lblInUseTitle.Name = "lblInUseTitle"
        lblInUseTitle.Size = New Size(315, 34)
        lblInUseTitle.TabIndex = 1
        lblInUseTitle.Text = "IN USE"
        lblInUseTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlAllComputers
        ' 
        pnlAllComputers.BackColor = Color.White
        pnlAllComputers.BorderStyle = BorderStyle.FixedSingle
        pnlAllComputers.Controls.Add(barAllComputers)
        pnlAllComputers.Controls.Add(lblAllComputersCount)
        pnlAllComputers.Controls.Add(lblAllComputersUnit)
        pnlAllComputers.Controls.Add(lblAllComputersTitle)
        pnlAllComputers.Location = New Point(24, 88)
        pnlAllComputers.Name = "pnlAllComputers"
        pnlAllComputers.Size = New Size(350, 146)
        pnlAllComputers.TabIndex = 3
        ' 
        ' barAllComputers
        ' 
        barAllComputers.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        barAllComputers.Dock = DockStyle.Top
        barAllComputers.Location = New Point(0, 0)
        barAllComputers.Name = "barAllComputers"
        barAllComputers.Size = New Size(348, 5)
        barAllComputers.TabIndex = 0
        ' 
        ' lblAllComputersCount
        ' 
        lblAllComputersCount.Font = New Font("Segoe UI", 42F, FontStyle.Bold)
        lblAllComputersCount.Location = New Point(17, 65)
        lblAllComputersCount.Name = "lblAllComputersCount"
        lblAllComputersCount.Size = New Size(240, 67)
        lblAllComputersCount.TabIndex = 2
        lblAllComputersCount.Text = "0"
        lblAllComputersCount.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAllComputersUnit
        ' 
        lblAllComputersUnit.Font = New Font("Segoe UI", 12F)
        lblAllComputersUnit.Location = New Point(260, 99)
        lblAllComputersUnit.Name = "lblAllComputersUnit"
        lblAllComputersUnit.Size = New Size(54, 27)
        lblAllComputersUnit.TabIndex = 3
        lblAllComputersUnit.Text = "PCs"
        lblAllComputersUnit.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' lblAllComputersTitle
        ' 
        lblAllComputersTitle.Font = New Font("Segoe UI", 15F, FontStyle.Bold Or FontStyle.Italic)
        lblAllComputersTitle.Location = New Point(17, 21)
        lblAllComputersTitle.Name = "lblAllComputersTitle"
        lblAllComputersTitle.Size = New Size(315, 34)
        lblAllComputersTitle.TabIndex = 1
        lblAllComputersTitle.Text = "ALL COMPUTERS"
        lblAllComputersTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cmbLaboratory
        ' 
        cmbLaboratory.BackColor = Color.White
        cmbLaboratory.DropDownStyle = ComboBoxStyle.DropDownList
        cmbLaboratory.Font = New Font("Segoe UI", 14F)
        cmbLaboratory.FormattingEnabled = True
        cmbLaboratory.Location = New Point(802, 20)
        cmbLaboratory.Name = "cmbLaboratory"
        cmbLaboratory.Size = New Size(300, 33)
        cmbLaboratory.TabIndex = 2
        ' 
        ' lblLaboratory
        ' 
        lblLaboratory.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        lblLaboratory.Location = New Point(645, 19)
        lblLaboratory.Name = "lblLaboratory"
        lblLaboratory.Size = New Size(165, 38)
        lblLaboratory.TabIndex = 1
        lblLaboratory.Text = "LABORATORY"
        lblLaboratory.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' lblDashboardTitle
        ' 
        lblDashboardTitle.Font = New Font("Segoe UI", 20F, FontStyle.Bold Or FontStyle.Italic)
        lblDashboardTitle.Location = New Point(22, 14)
        lblDashboardTitle.Name = "lblDashboardTitle"
        lblDashboardTitle.Size = New Size(440, 54)
        lblDashboardTitle.TabIndex = 0
        lblDashboardTitle.Text = "COMPUTER INVENTORY SUMMARY"
        lblDashboardTitle.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ZDashboard
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1438, 733)
        MaximizeBox = False
FormBorderStyle = FormBorderStyle.FixedSingle
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Margin = New Padding(2)
        MaximumSize = New Size(1454, 903)
        MinimumSize = New Size(1279, 687)
        Name = "ZDashboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZDashboard"
        Panel1.ResumeLayout(False)
        CType(PictureBox22, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        pnlDashboardSummary.ResumeLayout(False)
        pnlCapacity.ResumeLayout(False)
        pnlRetired.ResumeLayout(False)
        pnlUnderRepair.ResumeLayout(False)
        pnlSpare.ResumeLayout(False)
        pnlInUse.ResumeLayout(False)
        pnlAllComputers.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlDashboardSummary As Panel
    Friend WithEvents lblDashboardTitle As Label
    Friend WithEvents lblLaboratory As Label
    Friend WithEvents cmbLaboratory As ComboBox
    Friend WithEvents pnlAllComputers As Panel
    Friend WithEvents barAllComputers As Panel
    Friend WithEvents lblAllComputersTitle As Label
    Friend WithEvents lblAllComputersCount As Label
    Friend WithEvents lblAllComputersUnit As Label
    Friend WithEvents pnlInUse As Panel
    Friend WithEvents barInUse As Panel
    Friend WithEvents lblInUseTitle As Label
    Friend WithEvents lblInUseCount As Label
    Friend WithEvents lblInUseUnit As Label
    Friend WithEvents pnlSpare As Panel
    Friend WithEvents barSpare As Panel
    Friend WithEvents lblSpareTitle As Label
    Friend WithEvents lblSpareCount As Label
    Friend WithEvents lblSpareUnit As Label
    Friend WithEvents pnlUnderRepair As Panel
    Friend WithEvents barUnderRepair As Panel
    Friend WithEvents lblUnderRepairTitle As Label
    Friend WithEvents lblUnderRepairCount As Label
    Friend WithEvents lblUnderRepairUnit As Label
    Friend WithEvents pnlRetired As Panel
    Friend WithEvents barRetired As Panel
    Friend WithEvents lblRetiredTitle As Label
    Friend WithEvents lblRetiredCount As Label
    Friend WithEvents lblRetiredUnit As Label
    Friend WithEvents pnlCapacity As Panel
    Friend WithEvents lblCapacityTitle As Label
    Friend WithEvents lblTotalSlotsValue As Label
    Friend WithEvents lblTotalSlotsCaption As Label
    Friend WithEvents lblAvailableSlotsValue As Label
    Friend WithEvents lblAvailableSlotsCaption As Label
    Friend WithEvents lblDashboardStatus As Label
End Class
