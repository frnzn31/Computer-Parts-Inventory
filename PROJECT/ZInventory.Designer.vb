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
        Panel2 = New Panel()
        gbAdd = New GroupBox()
        Label18 = New Label()
        cbLaboratory = New ComboBox()
        btnAddlaboratory = New Button()
        btnDeleteLaboratory = New Button()
        Panel1.SuspendLayout()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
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
        Panel1.Size = New Size(1448, 57)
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
        Panel2.BackColor = Color.Silver
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(245, 57)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1203, 676)
        Panel2.TabIndex = 0
        ' 
        ' gbAdd
        ' 
        gbAdd.BackColor = Color.FromArgb(CByte(235), CByte(240), CByte(248))
        gbAdd.Controls.Add(Label18)
        gbAdd.Controls.Add(cbLaboratory)
        gbAdd.Controls.Add(btnAddlaboratory)
        gbAdd.Controls.Add(btnDeleteLaboratory)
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
        Label18.Location = New Point(12, 36)
        Label18.Name = "Label18"
        Label18.Size = New Size(210, 30)
        Label18.TabIndex = 0
        Label18.Text = "Select laboratory"
        ' 
        ' cbLaboratory
        ' 
        cbLaboratory.DropDownStyle = ComboBoxStyle.DropDownList
        cbLaboratory.Font = New Font("Segoe UI", 14F, FontStyle.Bold)
        cbLaboratory.Location = New Point(12, 70)
        cbLaboratory.Name = "cbLaboratory"
        cbLaboratory.Size = New Size(215, 33)
        cbLaboratory.TabIndex = 1
        ' 
        ' btnAddlaboratory
        ' 
        btnAddlaboratory.BackColor = Color.FromArgb(CByte(192), CByte(255), CByte(192))
        btnAddlaboratory.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnAddlaboratory.Location = New Point(14, 117)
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
        btnDeleteLaboratory.Location = New Point(126, 117)
        btnDeleteLaboratory.Name = "btnDeleteLaboratory"
        btnDeleteLaboratory.Size = New Size(103, 42)
        btnDeleteLaboratory.TabIndex = 3
        btnDeleteLaboratory.Text = "DELETE LAB"
        btnDeleteLaboratory.UseVisualStyleBackColor = False
        ' 
        ' ZInventory
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1448, 733)
        Controls.Add(Panel2)
        Controls.Add(gbAdd)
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
    Friend WithEvents Panel2 As Panel
    Friend WithEvents gbAdd As GroupBox
    Friend WithEvents btnDeleteLaboratory As Button
    Friend WithEvents btnAddlaboratory As Button
    Friend WithEvents Label18 As Label
    Friend WithEvents cbLaboratory As ComboBox
End Class
