<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LogIn
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    Private Sub InitializeComponent()
        PictureBox1 = New PictureBox()
        txtusername = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        txtpassword = New TextBox()
        Button1 = New Button()
        PictureBox2 = New PictureBox()
        cbshowpass = New CheckBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(-254, -66)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(964, 922)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 0
        PictureBox1.TabStop = False
        ' 
        ' txtusername
        ' 
        txtusername.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtusername.Location = New Point(783, 290)
        txtusername.Multiline = True
        txtusername.Name = "txtusername"
        txtusername.Size = New Size(467, 63)
        txtusername.TabIndex = 1
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(783, 235)
        Label1.Name = "Label1"
        Label1.Size = New Size(199, 52)
        Label1.TabIndex = 2
        Label1.Text = "USERNAME"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(783, 366)
        Label2.Name = "Label2"
        Label2.Size = New Size(199, 52)
        Label2.TabIndex = 4
        Label2.Text = "PASSWORD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtpassword
        ' 
        txtpassword.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpassword.Location = New Point(783, 421)
        txtpassword.Multiline = True
        txtpassword.Name = "txtpassword"
        txtpassword.PasswordChar = "*"c
        txtpassword.Size = New Size(467, 63)
        txtpassword.TabIndex = 3
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(854, 538)
        Button1.Name = "Button1"
        Button1.Size = New Size(335, 63)
        Button1.TabIndex = 5
        Button1.Text = "LOG IN"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(783, 82)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(467, 135)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 6
        PictureBox2.TabStop = False
        ' 
        ' cbshowpass
        ' 
        cbshowpass.AutoSize = True
        cbshowpass.ForeColor = Color.WhiteSmoke
        cbshowpass.Location = New Point(1158, 490)
        cbshowpass.Name = "cbshowpass"
        cbshowpass.Size = New Size(92, 29)
        cbshowpass.TabIndex = 7
        cbshowpass.Text = "SHOW"
        cbshowpass.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(1311, 819)
        Controls.Add(cbshowpass)
        Controls.Add(PictureBox2)
        Controls.Add(Button1)
        Controls.Add(Label2)
        Controls.Add(txtpassword)
        Controls.Add(Label1)
        Controls.Add(txtusername)
        Controls.Add(PictureBox1)
        FormBorderStyle = FormBorderStyle.Fixed3D
        Name = "Form1"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Universal University Computers Management - LOG IN"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents txtusername As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtpassword As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents cbshowpass As CheckBox

End Class
