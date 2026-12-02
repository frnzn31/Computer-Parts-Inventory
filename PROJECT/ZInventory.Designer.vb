<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZInventory
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then components.Dispose()
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        btnProfile = New Button()
        btnDashboard = New Button()
        btnInventory = New Button()
        PictureBox22 = New PictureBox()
        PictureBox21 = New PictureBox()
        btnLogout = New Button()
        PanelMain = New Panel()
        Panel2 = New Panel()
        gbAdd = New Panel()
        lblLabTitle = New Label()
        Label18 = New Label()
        cbLaboratory = New ComboBox()
        btnAddlaboratory = New Button()
        btnDeleteLaboratory = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
        PanelMain.SuspendLayout()
        gbAdd.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(5, 10, 28)
        Panel1.Controls.Add(btnProfile)
        Panel1.Controls.Add(btnDashboard)
        Panel1.Controls.Add(btnInventory)
        Panel1.Controls.Add(PictureBox22)
        Panel1.Controls.Add(PictureBox21)
        Panel1.Controls.Add(btnLogout)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1448, 56)
        Panel1.TabIndex = 2
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.White
        btnProfile.FlatStyle = FlatStyle.Flat
        btnProfile.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(786, 12)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(108, 32)
        btnProfile.TabIndex = 0
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.White
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(554, 12)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(108, 32)
        btnDashboard.TabIndex = 1
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.FromArgb(179, 221, 255)
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(670, 12)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(108, 32)
        btnInventory.TabIndex = 2
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(58, 11)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(112, 34)
        PictureBox22.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox22.TabIndex = 3
        PictureBox22.TabStop = False
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(12, 9)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(38, 38)
        PictureBox21.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox21.TabIndex = 4
        PictureBox21.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(249, 200, 200)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1336, 12)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(98, 32)
        btnLogout.TabIndex = 5
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' PanelMain
        ' 
        PanelMain.BackColor = Color.FromArgb(8, 13, 36)
        PanelMain.Controls.Add(Panel2)
        PanelMain.Controls.Add(gbAdd)
        PanelMain.Dock = DockStyle.Fill
        PanelMain.Location = New Point(0, 56)
        PanelMain.Name = "PanelMain"
        PanelMain.Size = New Size(1448, 677)
        PanelMain.TabIndex = 3
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(190, 195, 200)
        Panel2.Location = New Point(468, 42)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(746, 520)
        Panel2.TabIndex = 0
        ' 
        ' gbAdd
        ' 
        gbAdd.BackColor = Color.FromArgb(236, 241, 246)
        gbAdd.Controls.Add(lblLabTitle)
        gbAdd.Controls.Add(Label18)
        gbAdd.Controls.Add(cbLaboratory)
        gbAdd.Controls.Add(btnAddlaboratory)
        gbAdd.Controls.Add(btnDeleteLaboratory)
        gbAdd.Location = New Point(234, 42)
        gbAdd.Name = "gbAdd"
        gbAdd.Size = New Size(220, 520)
        gbAdd.TabIndex = 1
        ' 
        ' lblLabTitle
        ' 
        lblLabTitle.Font = New Font("Segoe UI", 13F, FontStyle.Bold Or FontStyle.Italic)
        lblLabTitle.Location = New Point(16, 18)
        lblLabTitle.Name = "lblLabTitle"
        lblLabTitle.Size = New Size(188, 28)
        lblLabTitle.TabIndex = 4
        lblLabTitle.Text = "LABORATORY"
        ' 
        ' Label18
        ' 
        Label18.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold)
        Label18.Location = New Point(16, 58)
        Label18.Name = "Label18"
        Label18.Size = New Size(188, 20)
        Label18.TabIndex = 0
        Label18.Text = "Select laboratory"
        ' 
        ' cbLaboratory
        ' 
        cbLaboratory.BackColor = Color.White
        cbLaboratory.DropDownStyle = ComboBoxStyle.DropDownList
        cbLaboratory.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        cbLaboratory.Location = New Point(16, 80)
        cbLaboratory.Name = "cbLaboratory"
        cbLaboratory.Size = New Size(188, 25)
        cbLaboratory.TabIndex = 1
        ' 
        ' btnAddlaboratory
        ' 
        btnAddlaboratory.BackColor = Color.FromArgb(182, 246, 184)
        btnAddlaboratory.FlatStyle = FlatStyle.Flat
        btnAddlaboratory.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        btnAddlaboratory.Location = New Point(16, 120)
        btnAddlaboratory.Name = "btnAddlaboratory"
        btnAddlaboratory.Size = New Size(90, 32)
        btnAddlaboratory.TabIndex = 2
        btnAddlaboratory.Text = "ADD LAB"
        btnAddlaboratory.UseVisualStyleBackColor = False
        ' 
        ' btnDeleteLaboratory
        ' 
        btnDeleteLaboratory.BackColor = Color.FromArgb(249, 200, 200)
        btnDeleteLaboratory.FlatStyle = FlatStyle.Flat
        btnDeleteLaboratory.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
        btnDeleteLaboratory.Location = New Point(114, 120)
        btnDeleteLaboratory.Name = "btnDeleteLaboratory"
        btnDeleteLaboratory.Size = New Size(90, 32)
        btnDeleteLaboratory.TabIndex = 3
        btnDeleteLaboratory.Text = "DELETE LAB"
        btnDeleteLaboratory.UseVisualStyleBackColor = False
        ' 
        ' ZInventory
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        BackColor = Color.FromArgb(8, 13, 36)
        ClientSize = New Size(1448, 733)
        Controls.Add(PanelMain)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
        MaximumSize = New Size(1454, 903)
        MinimumSize = New Size(1279, 687)
        Name = "ZInventory"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Computer Parts Inventory"
        Panel1.ResumeLayout(False)
        CType(PictureBox22, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).EndInit()
        PanelMain.ResumeLayout(False)
        gbAdd.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnInventory As Button
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents btnLogout As Button
    Friend WithEvents PanelMain As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents gbAdd As Panel
    Friend WithEvents lblLabTitle As Label
    Friend WithEvents btnDeleteLaboratory As Button
    Friend WithEvents btnAddlaboratory As Button
    Friend WithEvents Label18 As Label
    Friend WithEvents cbLaboratory As ComboBox
End Class
