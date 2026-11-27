<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Inventory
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
        Panel1 = New Panel()
        Panel2 = New Panel()
        Button3 = New Button()
        Button2 = New Button()
        Label2 = New Label()
        PictureBox3 = New PictureBox()
        Button1 = New Button()
        Label1 = New Label()
        pnlMenu = New Panel()
        btnLogout = New Button()
        PictureBox1 = New PictureBox()
        btnInventory = New Button()
        btnDashboard = New Button()
        btnProfile = New Button()
        PictureBox2 = New PictureBox()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        pnlMenu.SuspendLayout()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.AutoScroll = True
        Panel1.BackColor = Color.DimGray
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(Panel2)
        Panel1.Controls.Add(Button1)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(pnlMenu)
        Panel1.Dock = DockStyle.Fill
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1338, 1061)
        Panel1.TabIndex = 146
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FloralWhite
        Panel2.BorderStyle = BorderStyle.FixedSingle
        Panel2.Controls.Add(Button3)
        Panel2.Controls.Add(Button2)
        Panel2.Controls.Add(Label2)
        Panel2.Controls.Add(PictureBox3)
        Panel2.Location = New Point(553, 191)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(187, 255)
        Panel2.TabIndex = 151
        ' 
        ' Button3
        ' 
        Button3.BackColor = Color.Gainsboro
        Button3.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Button3.Location = New Point(99, 207)
        Button3.Name = "Button3"
        Button3.Size = New Size(72, 29)
        Button3.TabIndex = 3
        Button3.Text = "Edit"
        Button3.UseVisualStyleBackColor = False
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.Gainsboro
        Button2.Font = New Font("Verdana", 9F, FontStyle.Bold)
        Button2.Location = New Point(13, 207)
        Button2.Name = "Button2"
        Button2.Size = New Size(70, 29)
        Button2.TabIndex = 2
        Button2.Text = "View"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label2.Location = New Point(35, 180)
        Label2.Name = "Label2"
        Label2.Size = New Size(112, 18)
        Label2.TabIndex = 1
        Label2.Text = "System Unit"
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackColor = Color.FloralWhite
        PictureBox3.BorderStyle = BorderStyle.FixedSingle
        PictureBox3.Image = My.Resources.Resources.RGB_Gaming_PC_Tower_Showcase
        PictureBox3.Location = New Point(-1, 0)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(188, 166)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 0
        PictureBox3.TabStop = False
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.FloralWhite
        Button1.Font = New Font("Verdana", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(329, 191)
        Button1.Name = "Button1"
        Button1.Size = New Size(187, 255)
        Button1.TabIndex = 150
        Button1.Text = "+"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Verdana", 26.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlLightLight
        Label1.Location = New Point(329, 70)
        Label1.Name = "Label1"
        Label1.Size = New Size(213, 42)
        Label1.TabIndex = 149
        Label1.Text = "Inventory"
        ' 
        ' pnlMenu
        ' 
        pnlMenu.BackColor = Color.MidnightBlue
        pnlMenu.Controls.Add(PictureBox1)
        pnlMenu.Controls.Add(btnInventory)
        pnlMenu.Controls.Add(btnDashboard)
        pnlMenu.Controls.Add(btnProfile)
        pnlMenu.Controls.Add(PictureBox2)
        pnlMenu.Dock = DockStyle.Left
        pnlMenu.Location = New Point(0, 0)
        pnlMenu.Name = "pnlMenu"
        pnlMenu.Size = New Size(250, 1061)
        pnlMenu.TabIndex = 145
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(128))
        btnLogout.Font = New Font("Verdana", 14.25F)
        btnLogout.Location = New Point(1070, 70)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(168, 48)
        btnLogout.TabIndex = 116
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.MidnightBlue
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(70, 70)
        PictureBox1.Margin = New Padding(2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(105, 98)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 117
        PictureBox1.TabStop = False
        ' 
        ' btnInventory
        ' 
        btnInventory.Font = New Font("Verdana", 14.25F)
        btnInventory.Location = New Point(44, 434)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(168, 48)
        btnInventory.TabIndex = 124
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = True
        ' 
        ' btnDashboard
        ' 
        btnDashboard.Font = New Font("Verdana", 14.25F)
        btnDashboard.Location = New Point(44, 371)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(168, 48)
        btnDashboard.TabIndex = 120
        btnDashboard.Text = "DASBOARD"
        btnDashboard.UseVisualStyleBackColor = True
        ' 
        ' btnProfile
        ' 
        btnProfile.Font = New Font("Verdana", 14.25F)
        btnProfile.Location = New Point(44, 501)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(168, 48)
        btnProfile.TabIndex = 122
        btnProfile.Text = "PROFILE" & vbCrLf
        btnProfile.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.MidnightBlue
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(44, 191)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(168, 61)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 118
        PictureBox2.TabStop = False
        ' 
        ' Inventory
        ' 
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(64), CByte(64), CByte(64))
        ClientSize = New Size(1338, 1061)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Margin = New Padding(2)
        MaximizeBox = False
        Name = "Inventory"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Universal University Computers Management - INVENTORY PAGE"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        pnlMenu.ResumeLayout(False)
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
    End Sub
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox5 As TextBox
    Friend WithEvents TextBox4 As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents pnlMenu As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label2 As Label
End Class
