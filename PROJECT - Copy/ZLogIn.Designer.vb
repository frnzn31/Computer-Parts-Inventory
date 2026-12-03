<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ZLogIn
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    ''' Purpose: Cleans up form resources when the form closes. Windows Forms calls it automatically.
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    ''' Purpose: Builds the form's buttons, labels, boxes, and layout. Windows Forms calls it when the form is created.
    Private Sub InitializeComponent()
        txtusername = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        txtpassword = New TextBox()
        Button1 = New Button()
        PictureBox2 = New PictureBox()
        Cbshowpass = New CheckBox()
        Panel1 = New Panel()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtusername
        ' 
        txtusername.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtusername.Location = New Point(501, 249)
        txtusername.Margin = New Padding(2)
        txtusername.Multiline = True
        txtusername.Name = "txtusername"
        txtusername.Size = New Size(313, 41)
        txtusername.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Black
        Label1.Location = New Point(501, 212)
        Label1.Margin = New Padding(2, 0, 2, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(201, 35)
        Label1.TabIndex = 2
        Label1.Text = "Username:"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.Black
        Label2.Location = New Point(501, 291)
        Label2.Margin = New Padding(2, 0, 2, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(145, 35)
        Label2.TabIndex = 4
        Label2.Text = "Password: "
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtpassword
        ' 
        txtpassword.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpassword.Location = New Point(501, 328)
        txtpassword.Margin = New Padding(2)
        txtpassword.Multiline = True
        txtpassword.Name = "txtpassword"
        txtpassword.PasswordChar = "*"c
        txtpassword.Size = New Size(313, 41)
        txtpassword.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.BackColor = Color.MediumSpringGreen
        Button1.FlatStyle = FlatStyle.Flat
        Button1.Font = New Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        Button1.ForeColor = SystemColors.ActiveCaptionText
        Button1.Location = New Point(553, 450)
        Button1.Margin = New Padding(2)
        Button1.Name = "Button1"
        Button1.Size = New Size(206, 39)
        Button1.TabIndex = 5
        Button1.Text = "Log in"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(501, 67)
        PictureBox2.Margin = New Padding(2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(313, 120)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 6
        PictureBox2.TabStop = False
        ' 
        ' Cbshowpass
        ' 
        Cbshowpass.Font = New Font("Verdana", 12F)
        Cbshowpass.ForeColor = Color.WhiteSmoke
        Cbshowpass.Location = New Point(663, 373)
        Cbshowpass.Margin = New Padding(2)
        Cbshowpass.Name = "Cbshowpass"
        Cbshowpass.Size = New Size(160, 35)
        Cbshowpass.TabIndex = 7
        Cbshowpass.Text = "Show password"
        Cbshowpass.UseVisualStyleBackColor = True
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Panel1.BackgroundImage = My.Resources.Resources._1000008604
        Panel1.BackgroundImageLayout = ImageLayout.Stretch
        Panel1.Dock = DockStyle.Left
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(432, 546)
        Panel1.TabIndex = 8
        ' 
        ' ZLogIn
        ' 
        AutoScaleMode = AutoScaleMode.None
        AutoSizeMode = AutoSizeMode.GrowAndShrink
        BackColor = Color.Silver
        ClientSize = New Size(877, 546)
        MaximizeBox = False
        Controls.Add(Panel1)
        Controls.Add(Cbshowpass)
        Controls.Add(PictureBox2)
        Controls.Add(Button1)
        Controls.Add(Label2)
        Controls.Add(txtpassword)
        Controls.Add(Label1)
        Controls.Add(txtusername)
        ForeColor = SystemColors.InfoText
        FormBorderStyle = FormBorderStyle.Fixed3D
        Margin = New Padding(2)
        Name = "ZLogIn"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Universal University Computers Management - LOG IN"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtusername As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Cbshowpass As CheckBox
    Friend WithEvents Panel1 As Panel

End Class
