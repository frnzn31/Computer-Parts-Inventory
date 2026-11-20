<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        Button1 = New Button()
        Button2 = New Button()
        Label1 = New Label()
        txtpcid = New TextBox()
        Label2 = New Label()
        txtmotherboard = New TextBox()
        PictureBox2 = New PictureBox()
        PictureBox1 = New PictureBox()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        ComboBox1 = New ComboBox()
        ListBox1 = New ListBox()
        Button3 = New Button()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(692, 1159)
        Button1.Name = "Button1"
        Button1.Size = New Size(335, 63)
        Button1.TabIndex = 6
        Button1.Text = "CREATE"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(1144, 1159)
        Button2.Name = "Button2"
        Button2.Size = New Size(335, 63)
        Button2.TabIndex = 7
        Button2.Text = "BACK"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.WhiteSmoke
        Label1.Location = New Point(1159, 985)
        Label1.Name = "Label1"
        Label1.Size = New Size(215, 52)
        Label1.TabIndex = 9
        Label1.Text = "PC NUMBER"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtpcid
        ' 
        txtpcid.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpcid.Location = New Point(1159, 1040)
        txtpcid.Multiline = True
        txtpcid.Name = "txtpcid"
        txtpcid.Size = New Size(467, 63)
        txtpcid.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(1686, 985)
        Label2.Name = "Label2"
        Label2.Size = New Size(298, 52)
        Label2.TabIndex = 11
        Label2.Text = "MOTHER BOARD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtmotherboard
        ' 
        txtmotherboard.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtmotherboard.Location = New Point(1686, 1040)
        txtmotherboard.Multiline = True
        txtmotherboard.Name = "txtmotherboard"
        txtmotherboard.Size = New Size(467, 63)
        txtmotherboard.TabIndex = 10
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources._1000008605
        PictureBox2.Location = New Point(134, 12)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(450, 103)
        PictureBox2.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox2.TabIndex = 12
        PictureBox2.TabStop = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        PictureBox1.Image = My.Resources.Resources._1000008604
        PictureBox1.Location = New Point(12, 12)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(116, 103)
        PictureBox1.SizeMode = PictureBoxSizeMode.StretchImage
        PictureBox1.TabIndex = 13
        PictureBox1.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.WhiteSmoke
        Label3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.ForeColor = Color.Black
        Label3.Location = New Point(613, 531)
        Label3.Name = "Label3"
        Label3.Size = New Size(569, 54)
        Label3.TabIndex = 14
        Label3.Text = "MOTHER BOARD"
        Label3.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.WhiteSmoke
        Label4.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.Black
        Label4.Location = New Point(613, 595)
        Label4.Name = "Label4"
        Label4.Size = New Size(569, 54)
        Label4.TabIndex = 15
        Label4.Text = "CPU"
        Label4.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label5
        ' 
        Label5.BackColor = Color.WhiteSmoke
        Label5.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label5.ForeColor = Color.Black
        Label5.Location = New Point(613, 659)
        Label5.Name = "Label5"
        Label5.Size = New Size(569, 54)
        Label5.TabIndex = 16
        Label5.Text = "RAM"
        Label5.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label6
        ' 
        Label6.BackColor = Color.WhiteSmoke
        Label6.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label6.ForeColor = Color.Black
        Label6.Location = New Point(613, 723)
        Label6.Name = "Label6"
        Label6.Size = New Size(569, 54)
        Label6.TabIndex = 17
        Label6.Text = "GPU"
        Label6.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label7
        ' 
        Label7.BackColor = Color.WhiteSmoke
        Label7.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(613, 790)
        Label7.Name = "Label7"
        Label7.Size = New Size(569, 54)
        Label7.TabIndex = 18
        Label7.Text = "PSU"
        Label7.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label8
        ' 
        Label8.BackColor = Color.WhiteSmoke
        Label8.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(613, 858)
        Label8.Name = "Label8"
        Label8.Size = New Size(569, 54)
        Label8.TabIndex = 19
        Label8.Text = "STORAGE"
        Label8.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label9
        ' 
        Label9.BackColor = Color.WhiteSmoke
        Label9.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = Color.Black
        Label9.Location = New Point(1223, 531)
        Label9.Name = "Label9"
        Label9.Size = New Size(569, 54)
        Label9.TabIndex = 20
        Label9.Text = "MONITOR"
        Label9.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label10
        ' 
        Label10.BackColor = Color.WhiteSmoke
        Label10.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label10.ForeColor = Color.Black
        Label10.Location = New Point(1223, 595)
        Label10.Name = "Label10"
        Label10.Size = New Size(569, 54)
        Label10.TabIndex = 21
        Label10.Text = "KEYBOARD"
        Label10.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' Label11
        ' 
        Label11.BackColor = Color.WhiteSmoke
        Label11.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label11.ForeColor = Color.Black
        Label11.Location = New Point(1223, 659)
        Label11.Name = "Label11"
        Label11.Size = New Size(569, 54)
        Label11.TabIndex = 22
        Label11.Text = "MOUSE"
        Label11.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' ComboBox1
        ' 
        ComboBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ComboBox1.FormattingEnabled = True
        ComboBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ComboBox1.Location = New Point(1170, 146)
        ComboBox1.Name = "ComboBox1"
        ComboBox1.Size = New Size(259, 114)
        ComboBox1.TabIndex = 23
        ' 
        ' ListBox1
        ' 
        ListBox1.Font = New Font("Segoe UI", 40F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        ListBox1.FormattingEnabled = True
        ListBox1.Items.AddRange(New Object() {"PC 1", "PC 2", "PC 3", "PC 4", "PC 5 ", "PC 6", "PC 7", "PC 8", "PC 9", "PC 10 ", "PC 11", "PC 12", "PC 13", "PC 14", "PC 15 "})
        ListBox1.Location = New Point(883, 146)
        ListBox1.Name = "ListBox1"
        ListBox1.Size = New Size(259, 110)
        ListBox1.TabIndex = 24
        ' 
        ' Button3
        ' 
        Button3.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button3.Location = New Point(1547, 1187)
        Button3.Name = "Button3"
        Button3.Size = New Size(335, 63)
        Button3.TabIndex = 25
        Button3.Text = "BACK"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(2379, 1366)
        Controls.Add(Button3)
        Controls.Add(ListBox1)
        Controls.Add(ComboBox1)
        Controls.Add(Label11)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(PictureBox1)
        Controls.Add(PictureBox2)
        Controls.Add(Label2)
        Controls.Add(txtmotherboard)
        Controls.Add(Label1)
        Controls.Add(txtpcid)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtpcid As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmotherboard As TextBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents ListBox1 As ListBox
    Friend WithEvents Button3 As Button
End Class
