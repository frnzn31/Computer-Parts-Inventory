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
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button1.Location = New Point(613, 1016)
        Button1.Name = "Button1"
        Button1.Size = New Size(335, 63)
        Button1.TabIndex = 6
        Button1.Text = "CREATE"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Button2.Location = New Point(1065, 1016)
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
        Label1.Location = New Point(520, 624)
        Label1.Name = "Label1"
        Label1.Size = New Size(215, 52)
        Label1.TabIndex = 9
        Label1.Text = "PC NUMBER"
        Label1.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtpcid
        ' 
        txtpcid.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtpcid.Location = New Point(520, 679)
        txtpcid.Multiline = True
        txtpcid.Name = "txtpcid"
        txtpcid.Size = New Size(467, 63)
        txtpcid.TabIndex = 8
        ' 
        ' Label2
        ' 
        Label2.Font = New Font("Segoe UI", 16F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label2.ForeColor = Color.WhiteSmoke
        Label2.Location = New Point(1047, 624)
        Label2.Name = "Label2"
        Label2.Size = New Size(298, 52)
        Label2.TabIndex = 11
        Label2.Text = "MOTHER BOARD"
        Label2.TextAlign = ContentAlignment.BottomLeft
        ' 
        ' txtmotherboard
        ' 
        txtmotherboard.Font = New Font("Segoe UI", 20F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtmotherboard.Location = New Point(1047, 679)
        txtmotherboard.Multiline = True
        txtmotherboard.Name = "txtmotherboard"
        txtmotherboard.Size = New Size(467, 63)
        txtmotherboard.TabIndex = 10
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        ClientSize = New Size(2054, 1133)
        Controls.Add(Label2)
        Controls.Add(txtmotherboard)
        Controls.Add(Label1)
        Controls.Add(txtpcid)
        Controls.Add(Button2)
        Controls.Add(Button1)
        Name = "Form2"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents txtpcid As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents txtmotherboard As TextBox
End Class
