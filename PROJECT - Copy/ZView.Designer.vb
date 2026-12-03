<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class ZView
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
        btnBack = New Button()
        btnEdit = New Button()
        Panel2 = New Panel()
        Label37 = New Label()
        pnlReviewContent = New Panel()
        lblComputerIdentifier = New Label()
        GroupBox1 = New GroupBox()
        txtReviewSystem = New TextBox()
        GroupBox2 = New GroupBox()
        txtReviewPeripherals = New TextBox()
        GroupBox3 = New GroupBox()
        txtReviewRamStorage = New TextBox()
        GroupBox4 = New GroupBox()
        txtReviewLifecycle = New TextBox()
        Panel2.SuspendLayout()
        pnlReviewContent.SuspendLayout()
        GroupBox1.SuspendLayout()
        GroupBox2.SuspendLayout()
        GroupBox3.SuspendLayout()
        GroupBox4.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(192))
        btnBack.Font = New Font("Verdana", 11.25F, FontStyle.Bold)
        btnBack.Location = New Point(1120, 724)
        btnBack.Margin = New Padding(2)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(170, 37)
        btnBack.TabIndex = 2
        btnBack.Text = "BACK"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnEdit
        ' 
        btnEdit.BackColor = Color.LightSkyBlue
        btnEdit.Font = New Font("Verdana", 11.25F, FontStyle.Bold)
        btnEdit.Location = New Point(1305, 724)
        btnEdit.Margin = New Padding(2)
        btnEdit.Name = "btnEdit"
        btnEdit.Size = New Size(170, 37)
        btnEdit.TabIndex = 3
        btnEdit.Text = "EDIT"
        btnEdit.UseVisualStyleBackColor = False
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel2.Controls.Add(pnlReviewContent)
        Panel2.Controls.Add(Label37)
        Panel2.Controls.Add(btnBack)
        Panel2.Controls.Add(btnEdit)
        Panel2.Dock = DockStyle.Fill
        Panel2.Location = New Point(0, 0)
        Panel2.Margin = New Padding(2)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1513, 784)
        Panel2.TabIndex = 3
        ' 
        ' Label37
        ' 
        Label37.BackColor = Color.Transparent
        Label37.Font = New Font("Segoe UI", 18F, FontStyle.Bold Or FontStyle.Italic)
        Label37.ForeColor = SystemColors.Window
        Label37.Location = New Point(35, 9)
        Label37.Margin = New Padding(2, 0, 2, 0)
        Label37.Name = "Label37"
        Label37.Size = New Size(600, 39)
        Label37.TabIndex = 46
        Label37.Text = "LABORATORY # / COMPUTER #"
        Label37.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' pnlReviewContent
        ' 
        pnlReviewContent.BackColor = Color.Silver
        pnlReviewContent.Controls.Add(GroupBox1)
        pnlReviewContent.Controls.Add(GroupBox2)
        pnlReviewContent.Controls.Add(GroupBox3)
        pnlReviewContent.Controls.Add(GroupBox4)
        pnlReviewContent.Controls.Add(lblComputerIdentifier)
        pnlReviewContent.Location = New Point(36, 88)
        pnlReviewContent.Name = "pnlReviewContent"
        pnlReviewContent.Size = New Size(1432, 610)
        pnlReviewContent.TabIndex = 50
        ' 
        ' lblComputerIdentifier
        ' 
        lblComputerIdentifier.BackColor = Color.White
        lblComputerIdentifier.Font = New Font("Segoe UI", 13F, FontStyle.Bold)
        lblComputerIdentifier.Location = New Point(20, 12)
        lblComputerIdentifier.Name = "lblComputerIdentifier"
        lblComputerIdentifier.Size = New Size(1360, 34)
        lblComputerIdentifier.TabIndex = 1
        lblComputerIdentifier.Text = "Laboratory #  ·  Computer #"
        lblComputerIdentifier.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' GroupBox1 - System Unit
        ' 
        GroupBox1.BackColor = Color.Silver
        GroupBox1.Controls.Add(txtReviewSystem)
        GroupBox1.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox1.Location = New Point(20, 70)
        GroupBox1.Name = "GroupBox1"
        GroupBox1.Size = New Size(660, 157)
        GroupBox1.TabIndex = 2
        GroupBox1.TabStop = False
        GroupBox1.Text = "SYSTEM UNIT"
        ' 
        ' txtReviewSystem
        ' 
        txtReviewSystem.BackColor = Color.White
        txtReviewSystem.BorderStyle = BorderStyle.FixedSingle
        txtReviewSystem.Font = New Font("Segoe UI", 11F)
        txtReviewSystem.Location = New Point(16, 30)
        txtReviewSystem.Multiline = True
        txtReviewSystem.Name = "txtReviewSystem"
        txtReviewSystem.ReadOnly = True
        txtReviewSystem.ScrollBars = ScrollBars.Vertical
        txtReviewSystem.Size = New Size(626, 112)
        txtReviewSystem.TabIndex = 0
        txtReviewSystem.TabStop = False
        ' 
        ' GroupBox2 - Peripherals
        ' 
        GroupBox2.BackColor = Color.Silver
        GroupBox2.Controls.Add(txtReviewPeripherals)
        GroupBox2.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox2.Location = New Point(700, 70)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(700, 157)
        GroupBox2.TabIndex = 3
        GroupBox2.TabStop = False
        GroupBox2.Text = "PERIPHERALS"
        ' 
        ' txtReviewPeripherals
        ' 
        txtReviewPeripherals.BackColor = Color.White
        txtReviewPeripherals.BorderStyle = BorderStyle.FixedSingle
        txtReviewPeripherals.Font = New Font("Segoe UI", 11F)
        txtReviewPeripherals.Location = New Point(16, 30)
        txtReviewPeripherals.Multiline = True
        txtReviewPeripherals.Name = "txtReviewPeripherals"
        txtReviewPeripherals.ReadOnly = True
        txtReviewPeripherals.ScrollBars = ScrollBars.Vertical
        txtReviewPeripherals.Size = New Size(666, 112)
        txtReviewPeripherals.TabIndex = 0
        txtReviewPeripherals.TabStop = False
        ' 
        ' GroupBox3 - RAM and Storage
        ' 
        GroupBox3.BackColor = Color.Silver
        GroupBox3.Controls.Add(txtReviewRamStorage)
        GroupBox3.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox3.Location = New Point(20, 257)
        GroupBox3.Name = "GroupBox3"
        GroupBox3.Size = New Size(820, 267)
        GroupBox3.TabIndex = 4
        GroupBox3.TabStop = False
        GroupBox3.Text = "RAM & STORAGE"
        ' 
        ' txtReviewRamStorage
        ' 
        txtReviewRamStorage.BackColor = Color.White
        txtReviewRamStorage.BorderStyle = BorderStyle.FixedSingle
        txtReviewRamStorage.Font = New Font("Segoe UI", 11F)
        txtReviewRamStorage.Location = New Point(16, 30)
        txtReviewRamStorage.Multiline = True
        txtReviewRamStorage.Name = "txtReviewRamStorage"
        txtReviewRamStorage.ReadOnly = True
        txtReviewRamStorage.ScrollBars = ScrollBars.Vertical
        txtReviewRamStorage.Size = New Size(786, 222)
        txtReviewRamStorage.TabIndex = 0
        txtReviewRamStorage.TabStop = False
        ' 
        ' GroupBox4 - Lifecycle Information
        ' 
        GroupBox4.BackColor = Color.Silver
        GroupBox4.Controls.Add(txtReviewLifecycle)
        GroupBox4.Font = New Font("Segoe UI", 14F, FontStyle.Bold Or FontStyle.Italic)
        GroupBox4.Location = New Point(860, 257)
        GroupBox4.Name = "GroupBox4"
        GroupBox4.Size = New Size(540, 267)
        GroupBox4.TabIndex = 5
        GroupBox4.TabStop = False
        GroupBox4.Text = "LIFECYCLE INFORMATION"
        ' 
        ' txtReviewLifecycle
        ' 
        txtReviewLifecycle.BackColor = Color.White
        txtReviewLifecycle.BorderStyle = BorderStyle.FixedSingle
        txtReviewLifecycle.Font = New Font("Segoe UI", 11F)
        txtReviewLifecycle.Location = New Point(16, 30)
        txtReviewLifecycle.Multiline = True
        txtReviewLifecycle.Name = "txtReviewLifecycle"
        txtReviewLifecycle.ReadOnly = True
        txtReviewLifecycle.ScrollBars = ScrollBars.Vertical
        txtReviewLifecycle.Size = New Size(506, 222)
        txtReviewLifecycle.TabIndex = 0
        txtReviewLifecycle.TabStop = False
        ' 
        ' ZView
        ' 
        AutoScaleDimensions = New SizeF(96F, 96F)
        AutoScaleMode = AutoScaleMode.Dpi
        ClientSize = New Size(1513, 784)
        MaximizeBox = False
        Controls.Add(Panel2)
        FormBorderStyle = FormBorderStyle.None
        Margin = New Padding(2)
        Name = "ZView"
        StartPosition = FormStartPosition.CenterScreen
        Text = "ZView"
        Panel2.ResumeLayout(False)
        pnlReviewContent.ResumeLayout(False)
        GroupBox1.ResumeLayout(False)
        GroupBox2.ResumeLayout(False)
        GroupBox3.ResumeLayout(False)
        GroupBox4.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents btnBack As Button
    Friend WithEvents btnEdit As Button
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label37 As Label
    Friend WithEvents pnlReviewContent As Panel
    Friend WithEvents lblComputerIdentifier As Label
    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents GroupBox3 As GroupBox
    Friend WithEvents GroupBox4 As GroupBox
    Friend WithEvents txtReviewSystem As TextBox
    Friend WithEvents txtReviewPeripherals As TextBox
    Friend WithEvents txtReviewRamStorage As TextBox
    Friend WithEvents txtReviewLifecycle As TextBox
End Class
