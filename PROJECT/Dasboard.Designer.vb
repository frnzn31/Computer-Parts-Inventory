<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Dasboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Label25 = New Label()
        pnlMenu = New Panel()
        btnCreate = New Button()
        btnLogout = New Button()
        PictureBox1 = New PictureBox()
        btnInventory = New Button()
        btnDashboard = New Button()
        btnProfile = New Button()
        PictureBox2 = New PictureBox()
        btnUpdate = New Button()
        pnlMenu.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label25
        ' 
        Label25.BackColor = SystemColors.GrayText
        Label25.Font = New Font("Segoe UI", 48F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label25.ForeColor = Color.WhiteSmoke
        Label25.Location = New Point(937, 902)
        Label25.Margin = New Padding(2, 0, 2, 0)
        Label25.Name = "Label25"
        Label25.Size = New Size(254, 88)
        Label25.TabIndex = 110
        Label25.Text = "50"
        Label25.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' pnlMenu
        ' 
        pnlMenu.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        pnlMenu.Controls.Add(btnCreate)
        pnlMenu.Controls.Add(btnLogout)
        pnlMenu.Controls.Add(PictureBox1)
        pnlMenu.Controls.Add(btnInventory)
        pnlMenu.Controls.Add(btnDashboard)
        pnlMenu.Controls.Add(btnProfile)
        pnlMenu.Controls.Add(PictureBox2)
        pnlMenu.Controls.Add(btnUpdate)
        pnlMenu.Dock = DockStyle.Top
        pnlMenu.Location = New Point(0, 0)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(1622, 90)
        pnlMenu.TabIndex = 146
        ' 
        ' btnCreate
        ' 
        btnCreate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnCreate.Location = New Point(958, 17)
        btnCreate.Margin = New Padding(2)
        btnCreate.Name = "btnCreate"
        btnCreate.Size = New Size(158, 48)
        btnCreate.TabIndex = 119
        btnCreate.Text = "ADDING"
        btnCreate.UseVisualStyleBackColor = True
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnLogout.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnLogout.Location = New Point(1438, 17)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(132, 48)
        btnLogout.TabIndex = 116
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(58, 2)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(92, 83)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 117
        PictureBox1.TabStop = False
        ' 
        ' btnInventory
        ' 
        btnInventory.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnInventory.Location = New Point(634, 17)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(158, 48)
        btnInventory.TabIndex = 124
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = True
        ' 
        ' btnDashboard
        ' 
        btnDashboard.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnDashboard.Location = New Point(472, 17)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(158, 48)
        btnDashboard.TabIndex = 120
        btnDashboard.Text = "DASBOARD"
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' btnProfile
        ' 
        btnProfile.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnProfile.Location = New Point(1302, 17)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(132, 48)
        btnProfile.TabIndex = 122
        btnProfile.Text = "PROFILE" & vbCrLf
        btnProfile.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(173, 14)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(199, 61)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 118
        PictureBox2.TabStop = False
        ' 
        ' btnUpdate
        ' 
        btnUpdate.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        btnUpdate.Location = New Point(796, 17)
        btnUpdate.Margin = New Padding(2)
        btnUpdate.Name = "btnUpdate"
        btnUpdate.Size = New Size(158, 48)
        btnUpdate.TabIndex = 123
        btnUpdate.Text = "UPDATE "
        btnUpdate.UseVisualStyleBackColor = True
        ' 
        ' Dasboard
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(1622, 1050)
        Controls.Add(pnlMenu)
        Controls.Add(Label25)
        Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "Dasboard"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Universal University Computers Management - DASBOARD"
        pnlMenu.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents Label25 As Label
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents btnCreate As Button
    Friend WithEvents btnLogout As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents btnUpdate As Button
End Class
