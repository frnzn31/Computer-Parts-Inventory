<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZDashboard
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
        btnProfile = New Button()
        btnDashboard = New Button()
        btnInventory = New Button()
        PictureBox22 = New PictureBox()
        PictureBox21 = New PictureBox()
        btnLogout = New Button()
        Panel2 = New Panel()
        GroupBox2 = New Panel()
        Label13 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        ComboBox1 = New ComboBox()
        Label12 = New Label()
        Label11 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        GroupBox1 = New Panel()
        Label8 = New Label()
        Label10 = New Label()
        Label9 = New Label()
        Label7 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Panel1.SuspendLayout()
        CType(PictureBox22, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox21, ComponentModel.ISupportInitialize).BeginInit()
        Panel2.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox1.SuspendLayout()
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
        Panel1.Margin = New Padding(2)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1448, 56)
        Panel1.TabIndex = 3
        ' 
        ' btnProfile
        ' 
        btnProfile.BackColor = Color.White
        btnProfile.FlatStyle = FlatStyle.Flat
        btnProfile.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnProfile.Location = New Point(786, 12)
        btnProfile.Margin = New Padding(2)
        btnProfile.Name = "btnProfile"
        btnProfile.Size = New Size(108, 32)
        btnProfile.TabIndex = 9
        btnProfile.Text = "PROFILE"
        btnProfile.UseVisualStyleBackColor = False
        ' 
        ' btnDashboard
        ' 
        btnDashboard.BackColor = Color.FromArgb(179, 221, 255)
        btnDashboard.FlatStyle = FlatStyle.Flat
        btnDashboard.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnDashboard.Location = New Point(554, 12)
        btnDashboard.Margin = New Padding(2)
        btnDashboard.Name = "btnDashboard"
        btnDashboard.Size = New Size(108, 32)
        btnDashboard.TabIndex = 8
        btnDashboard.Text = "DASHBOARD"
        btnDashboard.UseVisualStyleBackColor = False
        ' 
        ' btnInventory
        ' 
        btnInventory.BackColor = Color.White
        btnInventory.FlatStyle = FlatStyle.Flat
        btnInventory.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnInventory.Location = New Point(670, 12)
        btnInventory.Margin = New Padding(2)
        btnInventory.Name = "btnInventory"
        btnInventory.Size = New Size(108, 32)
        btnInventory.TabIndex = 7
        btnInventory.Text = "INVENTORY"
        btnInventory.UseVisualStyleBackColor = False
        ' 
        ' PictureBox22
        ' 
        PictureBox22.Image = My.Resources.Resources._1000008605
        PictureBox22.Location = New Point(58, 11)
        PictureBox22.Margin = New Padding(2)
        PictureBox22.Name = "PictureBox22"
        PictureBox22.Size = New Size(112, 34)
        PictureBox22.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox22.TabIndex = 6
        PictureBox22.TabStop = False
        ' 
        ' PictureBox21
        ' 
        PictureBox21.Image = My.Resources.Resources._1000008604
        PictureBox21.Location = New Point(12, 9)
        PictureBox21.Margin = New Padding(2)
        PictureBox21.Name = "PictureBox21"
        PictureBox21.Size = New Size(38, 38)
        PictureBox21.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox21.TabIndex = 5
        PictureBox21.TabStop = False
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.FromArgb(249, 200, 200)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        btnLogout.Location = New Point(1336, 12)
        btnLogout.Margin = New Padding(2)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(98, 32)
        btnLogout.TabIndex = 2
        btnLogout.Text = "LOG OUT"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(8, 13, 36)
        Panel2.Controls.Add(GroupBox2)
        Panel2.Controls.Add(GroupBox1)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 56)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1448, 677)
        Panel2.TabIndex = 4
        ' 
        ' GroupBox2
        ' 
        GroupBox2.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox2.Controls.Add(Label13)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(ComboBox1)
        GroupBox2.Controls.Add(Label12)
        GroupBox2.Controls.Add(Label11)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Location = New Point(284, 240)
        GroupBox2.Margin = New Padding(2)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(880, 224)
        GroupBox2.TabIndex = 24
        ' 
        ' Label13
        ' 
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        Label13.Location = New Point(276, 168)
        Label13.Margin = New Padding(2, 0, 2, 0)
        Label13.Name = "Label13"
        Label13.Size = New Size(116, 28)
        Label13.TabIndex = 24
        Label13.Text = "LABORATORY"
        Label13.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label2.Location = New Point(652, 46)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(202, 92)
        Label2.TabIndex = 23
        Label2.Text = "0"
        Label2.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.White
        Label1.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label1.Location = New Point(228, 46)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(202, 92)
        Label1.TabIndex = 21
        Label1.Text = "0"
        Label1.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' ComboBox1
        ' 
        ComboBox1.BackColor = Color.White
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
        ComboBox1.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold)
        ComboBox1.FormattingEnabled = True
        ComboBox1.Location = New Point(400, 169)
        ComboBox1.Margin = New Padding(2)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(216, 26)
        ComboBox1.TabIndex = 9
        ' 
        ' Label12
        ' 
        Label12.BackColor = Color.White
        Label12.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label12.Location = New Point(448, 46)
        Label12.Margin = New Padding(2, 0, 2, 0)
        Label12.Name = "Label12"
        Label12.Size = New Size(202, 92)
        Label12.TabIndex = 22
        Label12.Text = "PC"
        Label12.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.White
        Label11.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label11.Location = New Point(24, 46)
        Label11.Margin = New Padding(2, 0, 2, 0)
        Label11.Name = "Label11"
        Label11.Size = New Size(202, 92)
        Label11.TabIndex = 20
        Label11.Text = "PC"
        Label11.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        Label4.Location = New Point(448, 18)
        Label4.Margin = New Padding(2, 0, 2, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(320, 22)
        Label4.TabIndex = 12
        Label4.Text = "COMPUTER SLOT AVAILABLE"
        Label4.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        Label3.Location = New Point(24, 18)
        Label3.Margin = New Padding(2, 0, 2, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(320, 22)
        Label3.TabIndex = 11
        Label3.Text = "COMPUTER DEPLOYED"
        Label3.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox1
        ' 
        GroupBox1.BackColor = Color.FromArgb(190, 195, 200)
        GroupBox1.Controls.Add(Label8)
        GroupBox1.Controls.Add(Label10)
        GroupBox1.Controls.Add(Label9)
        GroupBox1.Controls.Add(Label7)
        GroupBox1.Controls.Add(Label5)
        GroupBox1.Controls.Add(Label6)
        GroupBox1.Location = New Point(284, 52)
        GroupBox1.Margin = New Padding(2)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(880, 168)
        GroupBox1.TabIndex = 13
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.White
        Label8.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label8.Location = New Point(652, 46)
        Label8.Margin = New Padding(2, 0, 2, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(202, 92)
        Label8.TabIndex = 19
        Label8.Text = "0"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.White
        Label10.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label10.Location = New Point(448, 46)
        Label10.Margin = New Padding(2, 0, 2, 0)
        Label10.Name = "Label10"
        Label10.Size = New Size(202, 92)
        Label10.TabIndex = 18
        Label10.Text = "PC"
        Label10.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.White
        Label9.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label9.Location = New Point(228, 46)
        Label9.Margin = New Padding(2, 0, 2, 0)
        Label9.Name = "Label9"
        Label9.Size = New Size(202, 92)
        Label9.TabIndex = 17
        Label9.Text = "0"
        Label9.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        Label7.Location = New Point(448, 18)
        Label7.Margin = New Padding(2, 0, 2, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(320, 22)
        Label7.TabIndex = 16
        Label7.Text = "TOTAL COMPUTER SLOT"
        Label7.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.White
        Label5.Font = New Font("Segoe UI", 28F, FontStyle.Bold Or FontStyle.Italic)
        Label5.Location = New Point(24, 46)
        Label5.Margin = New Padding(2, 0, 2, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(202, 92)
        Label5.TabIndex = 13
        Label5.Text = "PC"
        Label5.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 9.5F, FontStyle.Bold Or FontStyle.Italic)
        Label6.Location = New Point(24, 18)
        Label6.Margin = New Padding(2, 0, 2, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(320, 22)
        Label6.TabIndex = 14
        Label6.Text = "TOTAL COMPUTER DEPLOYED"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' ZDashboard
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1448, 733)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        FormBorderStyle = FormBorderStyle.None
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
        GroupBox2.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox22 As PictureBox
    Friend WithEvents PictureBox21 As PictureBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents Label3 As Label
    Friend WithEvents GroupBox1 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents GroupBox2 As Panel
    Friend WithEvents Label13 As Label
    Friend WithEvents btnInventory As Button
    Friend WithEvents btnProfile As Button
    Friend WithEvents btnDashboard As Button
End Class
