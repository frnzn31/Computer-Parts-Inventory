<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZInventory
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
        pnlAddPcTile = New Panel()
        pnlAddPcPage = New Panel()
        pnlPlusTop = New Panel()
        pnlPlusLeft = New Panel()
        pnlPlusRight = New Panel()
        pnlPlusBottom = New Panel()
        lblAddPcCaption = New Label()
        txtComputerSearch = New TextBox()
        gbAdd = New GroupBox()
        Label18 = New Label()
        cbLaboratory = New ComboBox()
        btnAddlaboratory = New Button()
        btnDeleteLaboratory = New Button()
        lblStatusFilter = New Label()
        cbStatusFilter = New ComboBox()
        Panel1.SuspendLayout()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        pnlAddPcTile.SuspendLayout()
        pnlAddPcPage.SuspendLayout()
        gbAdd.SuspendLayout()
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
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1438, 57)
        Panel1.TabIndex = 2
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.White
        btnProfile.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(797, 11)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(148, 37)
        btnProfile.TabIndex = 0
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(493, 11)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(148, 37)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.LightSkyBlue
        btnInventory.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(645, 11)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(148, 37)
        btnInventory.TabIndex = 2
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(64, 8)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(121, 40)
        PictureBox22.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox22.TabIndex = 3
        PictureBox22.TabStop = False
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(8, 3)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(52, 50)
        PictureBox21.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox21.TabIndex = 4
        PictureBox21.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnLogout.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1276, 8)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(148, 37)
        btnLogout.TabIndex = 5
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = SystemColors.ScrollBar
        Panel2.Controls.Add(pnlAddPcTile)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(245, 57)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1193, 676)
        Panel2.TabIndex = 0
        ' 
        ' pnlAddPcTile
        ' 
        pnlAddPcTile.BackColor = Color.Transparent
        pnlAddPcTile.Controls.Add(pnlAddPcPage)
        pnlAddPcTile.Controls.Add(lblAddPcCaption)
        pnlAddPcTile.Cursor = Cursors.Hand
        pnlAddPcTile.Location = New Point(32, 66)
        pnlAddPcTile.Margin = New Padding(18)
        pnlAddPcTile.Name = "pnlAddPcTile"
        pnlAddPcTile.Size = New Size(240, 350)
        pnlAddPcTile.TabIndex = 6
        ' 
        ' pnlAddPcPage
        ' 
        pnlAddPcPage.BackColor = Color.White
        pnlAddPcPage.BorderStyle = BorderStyle.FixedSingle
        pnlAddPcPage.Controls.Add(pnlPlusTop)
        pnlAddPcPage.Controls.Add(pnlPlusLeft)
        pnlAddPcPage.Controls.Add(pnlPlusRight)
        pnlAddPcPage.Controls.Add(pnlPlusBottom)
        pnlAddPcPage.Cursor = Cursors.Hand
        pnlAddPcPage.Location = New Point(15, 0)
        pnlAddPcPage.Name = "pnlAddPcPage"
        pnlAddPcPage.Size = New Size(210, 270)
        pnlAddPcPage.TabIndex = 0
        ' 
        ' pnlPlusTop
        ' 
        pnlPlusTop.BackColor = Color.FromArgb(CByte(234), CByte(67), CByte(53))
        pnlPlusTop.Cursor = Cursors.Hand
        pnlPlusTop.Location = New Point(101, 111)
        pnlPlusTop.Name = "pnlPlusTop"
        pnlPlusTop.Size = New Size(8, 20)
        pnlPlusTop.TabIndex = 0
        ' 
        ' pnlPlusLeft
        ' 
        pnlPlusLeft.BackColor = Color.FromArgb(CByte(251), CByte(188), CByte(5))
        pnlPlusLeft.Cursor = Cursors.Hand
        pnlPlusLeft.Location = New Point(81, 131)
        pnlPlusLeft.Name = "pnlPlusLeft"
        pnlPlusLeft.Size = New Size(20, 8)
        pnlPlusLeft.TabIndex = 1
        ' 
        ' pnlPlusRight
        ' 
        pnlPlusRight.BackColor = Color.FromArgb(CByte(66), CByte(133), CByte(244))
        pnlPlusRight.Cursor = Cursors.Hand
        pnlPlusRight.Location = New Point(109, 131)
        pnlPlusRight.Name = "pnlPlusRight"
        pnlPlusRight.Size = New Size(20, 8)
        pnlPlusRight.TabIndex = 2
        ' 
        ' pnlPlusBottom
        ' 
        pnlPlusBottom.BackColor = Color.FromArgb(CByte(52), CByte(168), CByte(83))
        pnlPlusBottom.Cursor = Cursors.Hand
        pnlPlusBottom.Location = New Point(101, 139)
        pnlPlusBottom.Name = "pnlPlusBottom"
        pnlPlusBottom.Size = New Size(8, 20)
        pnlPlusBottom.TabIndex = 3
        ' 
        ' lblAddPcCaption
        ' 
        lblAddPcCaption.Font = New Font("Segoe UI", 11F)
        lblAddPcCaption.ForeColor = Color.FromArgb(CByte(32), CByte(33), CByte(36))
        lblAddPcCaption.Location = New Point(15, 276)
        lblAddPcCaption.Name = "lblAddPcCaption"
        lblAddPcCaption.Size = New Size(210, 30)
        lblAddPcCaption.TabIndex = 1
        lblAddPcCaption.Text = "Add PC"
        lblAddPcCaption.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtComputerSearch
        ' 
        txtComputerSearch.BackColor = SystemColors.MenuBar
        txtComputerSearch.Font = New Font("Segoe UI", 11F)
        txtComputerSearch.Location = New Point(8, 36)
        txtComputerSearch.Name = "txtComputerSearch"
        txtComputerSearch.PlaceholderText = "Search components..."
        txtComputerSearch.Size = New Size(225, 27)
        txtComputerSearch.TabIndex = 4
        ' 
        ' gbAdd
        ' 
        gbAdd.BackColor = Color.FromArgb(CByte(235), CByte(240), CByte(248))
        gbAdd.Controls.Add(Label18)
        gbAdd.Controls.Add(txtComputerSearch)
        gbAdd.Controls.Add(cbLaboratory)
        gbAdd.Controls.Add(btnAddlaboratory)
        gbAdd.Controls.Add(btnDeleteLaboratory)
        gbAdd.Controls.Add(lblStatusFilter)
        gbAdd.Controls.Add(cbStatusFilter)
        gbAdd.Dock = DockStyle.Left
        gbAdd.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        gbAdd.Location = New Point(0, 57)
        gbAdd.Name = "gbAdd"
        gbAdd.Size = New Size(245, 676)
        gbAdd.TabIndex = 1
        gbAdd.TabStop = False
        gbAdd.Text = "LABORATORY"
        ' 
        ' Label18
        ' 
        Label18.Font = New Font("Segoe UI", 11F, FontStyle.Bold)
        Label18.Location = New Point(8, 88)
        Label18.Name = "Label18"
        Label18.Size = New Size(210, 30)
        Label18.TabIndex = 0
        Label18.Text = "Select laboratory"
        ' 
        ' cbLaboratory
        ' 
        cbLaboratory.DropDownStyle = ComboBoxStyle.DropDownList
        cbLaboratory.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        cbLaboratory.Location = New Point(8, 114)
        cbLaboratory.Name = "cbLaboratory"
        cbLaboratory.Size = New Size(215, 33)
        cbLaboratory.TabIndex = 1
        ' 
        ' btnAddlaboratory
        ' 
        btnAddlaboratory.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnAddlaboratory.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnAddlaboratory.Location = New Point(10, 156)
        btnAddlaboratory.Name = "btnAddlaboratory"
        btnAddlaboratory.Size = New Size(103, 42)
        btnAddlaboratory.TabIndex = 2
        btnAddlaboratory.Text = "ADD LAB"
        btnAddlaboratory.UseVisualStyleBackColor = False
        ' 
        ' btnDeleteLaboratory
        ' 
        btnDeleteLaboratory.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnDeleteLaboratory.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnDeleteLaboratory.Location = New Point(122, 156)
        btnDeleteLaboratory.Name = "btnDeleteLaboratory"
        btnDeleteLaboratory.Size = New Size(103, 42)
        btnDeleteLaboratory.TabIndex = 3
        btnDeleteLaboratory.Text = "DELETE LAB"
        btnDeleteLaboratory.UseVisualStyleBackColor = False
        ' 
        ' lblStatusFilter
        ' 
        lblStatusFilter.Font = New Font("Segoe UI", 10F, FontStyle.Bold)
        lblStatusFilter.Location = New Point(8, 219)
        lblStatusFilter.Name = "lblStatusFilter"
        lblStatusFilter.Size = New Size(215, 22)
        lblStatusFilter.TabIndex = 5
        lblStatusFilter.Text = "STATUS"
        lblStatusFilter.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' cbStatusFilter
        ' 
        cbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList
        cbStatusFilter.Font = New Font("Segoe UI", 11F)
        cbStatusFilter.FormattingEnabled = True
        cbStatusFilter.Items.AddRange(New Object() {"All", "In Use", "Spare", "Under Repair", "Retired"})
        cbStatusFilter.Location = New Point(8, 250)
        cbStatusFilter.Name = "cbStatusFilter"
        cbStatusFilter.Size = New Size(225, 28)
        cbStatusFilter.TabIndex = 6
        ' 
        ' ZInventory
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1438, 733)
        MaximizeBox = False
FormBorderStyle = FormBorderStyle.FixedSingle
        Controls.Add(Panel2)
        Controls.Add(gbAdd)
        Controls.Add(Panel1)
        MaximumSize = New Size(1454, 903)
        MinimumSize = New Size(1279, 687)
        Name = "ZInventory"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Computer Parts Inventory"
        Panel1.ResumeLayout(False)
        CType(PictureBox22, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).EndInit()
        Panel2.ResumeLayout(False)
        pnlAddPcTile.ResumeLayout(False)
        pnlAddPcPage.ResumeLayout(False)
        gbAdd.ResumeLayout(False)
        gbAdd.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlAddPcTile As Panel
    Friend WithEvents pnlAddPcPage As Panel
    Friend WithEvents pnlPlusTop As Panel
    Friend WithEvents pnlPlusLeft As Panel
    Friend WithEvents pnlPlusRight As Panel
    Friend WithEvents pnlPlusBottom As Panel
    Friend WithEvents lblAddPcCaption As Label
    Friend WithEvents txtComputerSearch As TextBox
    Friend WithEvents gbAdd As GroupBox
    Friend WithEvents btnDeleteLaboratory As Button
    Friend WithEvents btnAddlaboratory As Button
    Friend WithEvents Label18 As Label
    Friend WithEvents cbLaboratory As ComboBox
    Friend WithEvents lblStatusFilter As Label
    Friend WithEvents cbStatusFilter As ComboBox
End Class
