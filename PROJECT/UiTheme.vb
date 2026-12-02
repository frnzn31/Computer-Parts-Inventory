Imports System.Drawing
Imports System.Windows.Forms

Public Module UiTheme
    Public ReadOnly NavyBackground As Color = Color.FromArgb(8, 13, 36)
    Public ReadOnly HeaderBackground As Color = Color.FromArgb(5, 10, 28)
    Public ReadOnly HeaderBorder As Color = Color.FromArgb(30, 42, 74)
    Public ReadOnly LogoFrameBorder As Color = Color.FromArgb(45, 94, 168)

    Public ReadOnly CardGray As Color = Color.FromArgb(190, 195, 200)
    Public ReadOnly CardBorder As Color = Color.FromArgb(145, 152, 160)
    Public ReadOnly SidebarBg As Color = Color.FromArgb(236, 241, 246)
    Public ReadOnly PcCardBg As Color = Color.FromArgb(204, 209, 214)
    Public ReadOnly PcCardBorder As Color = Color.FromArgb(158, 165, 173)

    Public ReadOnly NavActiveBlue As Color = Color.FromArgb(179, 221, 255)
    Public ReadOnly AccentBlue As Color = Color.FromArgb(24, 134, 240)

    Public ReadOnly GreenButtonBg As Color = Color.FromArgb(182, 246, 184)
    Public ReadOnly GreenButtonBorder As Color = Color.FromArgb(128, 196, 132)
    Public ReadOnly PinkButtonBg As Color = Color.FromArgb(249, 200, 200)
    Public ReadOnly PinkButtonBorder As Color = Color.FromArgb(212, 155, 155)
    Public ReadOnly NeutralButtonBorder As Color = Color.FromArgb(155, 160, 168)

    Public Sub StyleFlatButton(button As Button, backColor As Color, borderColor As Color, Optional fontSize As Single = 9.5F, Optional borderSize As Integer = 1)
        button.BackColor = backColor
        button.ForeColor = Color.Black
        button.FlatStyle = FlatStyle.Flat
        button.FlatAppearance.BorderColor = borderColor
        button.FlatAppearance.BorderSize = borderSize
        button.Font = New Font("Segoe UI", fontSize, FontStyle.Bold Or FontStyle.Italic)
        button.UseVisualStyleBackColor = False
        button.Cursor = Cursors.Hand
    End Sub

    Public Sub ApplyBorder(control As Control, borderColor As Color, Optional thickness As Single = 1.0F)
        AddHandler control.Paint,
            Sub(sender, e)
                Using pen As New Pen(borderColor, thickness)
                    e.Graphics.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1)
                End Using
            End Sub
    End Sub

    Public Sub StyleHeaderBar(headerPanel As Panel, logoIcon As PictureBox, logoText As PictureBox,
                              btnDashboard As Button, btnInventory As Button, btnProfile As Button,
                              btnLogout As Button, activeTab As String)
        headerPanel.BackColor = HeaderBackground
        headerPanel.Height = 56
        headerPanel.Dock = DockStyle.Top

        AddHandler headerPanel.Paint,
            Sub(sender, e)
                Using pen As New Pen(HeaderBorder, 1.0F)
                    e.Graphics.DrawLine(pen, 0, headerPanel.Height - 1, headerPanel.Width, headerPanel.Height - 1)
                End Using
            End Sub

        logoIcon.BackColor = HeaderBackground
        logoIcon.Location = New Point(12, 9)
        logoIcon.Size = New Size(38, 38)
        logoIcon.SizeMode = PictureBoxSizeMode.Zoom
        logoIcon.Padding = New Padding(3)
        ApplyBorder(logoIcon, LogoFrameBorder)

        logoText.BackColor = HeaderBackground
        logoText.Location = New Point(58, 11)
        logoText.Size = New Size(112, 34)
        logoText.SizeMode = PictureBoxSizeMode.Zoom

        Dim navButtons = New Tuple(Of Button, String)() {
            Tuple.Create(btnDashboard, "DASHBOARD"),
            Tuple.Create(btnInventory, "INVENTORY"),
            Tuple.Create(btnProfile, "PROFILE")
        }

        For i As Integer = 0 To navButtons.Length - 1
            Dim navBtn = navButtons(i).Item1
            Dim tabName = navButtons(i).Item2
            Dim isActive = String.Equals(tabName, activeTab, StringComparison.OrdinalIgnoreCase)
            StyleFlatButton(navBtn, If(isActive, NavActiveBlue, Color.White), HeaderBackground, 9.5F, 0)
            navBtn.Size = New Size(108, 32)
            navBtn.Anchor = AnchorStyles.Top
        Next

        StyleFlatButton(btnLogout, PinkButtonBg, HeaderBackground, 9.5F, 0)
        btnLogout.Size = New Size(98, 32)
        btnLogout.Anchor = AnchorStyles.Top Or AnchorStyles.Right

        Dim layoutHeader =
            Sub()
                Dim totalNavWidth = (108 * 3) + (8 * 2)
                Dim startX = Math.Max(190, (headerPanel.Width - totalNavWidth) \ 2)
                btnDashboard.Location = New Point(startX, 12)
                btnInventory.Location = New Point(startX + 116, 12)
                btnProfile.Location = New Point(startX + 232, 12)
                btnLogout.Location = New Point(headerPanel.Width - btnLogout.Width - 14, 12)
            End Sub

        layoutHeader()
        AddHandler headerPanel.Resize, Sub() layoutHeader()
    End Sub

    Public Function CreateHeaderBar(activeTab As String,
                                    onDashboard As EventHandler,
                                    onInventory As EventHandler,
                                    onProfile As EventHandler,
                                    onLogout As EventHandler) As Panel
        Dim header As New Panel With {.Name = "Panel1"}
        Dim picLogo As New PictureBox With {.Name = "PictureBox21", .Image = My.Resources.Resources._1000008604, .TabStop = False}
        Dim picTitle As New PictureBox With {.Name = "PictureBox22", .Image = My.Resources.Resources._1000008605, .TabStop = False}
        Dim btnDash As New Button With {.Name = "btnDashboard", .Text = "DASHBOARD"}
        Dim btnInv As New Button With {.Name = "btnInventory", .Text = "INVENTORY"}
        Dim btnProf As New Button With {.Name = "btnProfile", .Text = "PROFILE"}
        Dim btnOut As New Button With {.Name = "btnLogout", .Text = "LOG OUT"}

        AddHandler btnDash.Click, onDashboard
        AddHandler btnInv.Click, onInventory
        AddHandler btnProf.Click, onProfile
        AddHandler btnOut.Click, onLogout

        header.Controls.AddRange(New Control() {picLogo, picTitle, btnDash, btnInv, btnProf, btnOut})
        StyleHeaderBar(header, picLogo, picTitle, btnDash, btnInv, btnProf, btnOut, activeTab)
        Return header
    End Function

    Public Sub StyleSectionCard(card As Control)
        card.BackColor = CardGray
        ApplyBorder(card, CardBorder)
    End Sub

    Public Sub StyleAccentLabel(label As Label)
        label.BackColor = AccentBlue
        label.ForeColor = Color.White
        label.Font = New Font("Segoe UI", 8.5F, FontStyle.Bold Or FontStyle.Italic)
    End Sub

    Public Function FormatCapacityText(capacityGb As UInteger) As String
        If capacityGb >= 1024UI AndAlso capacityGb Mod 1024UI = 0 Then
            Return (capacityGb \ 1024UI).ToString() & " TB"
        End If
        Return capacityGb.ToString() & " GB"
    End Function

    Public Sub AttachModalHeader(form As Form, onNavigate As Action(Of String), onBack As Action)
        Dim header = CreateHeaderBar(
            "",
            Sub() onNavigate("DASHBOARD"),
            Sub() onBack(),
            Sub() onNavigate("PROFILE"),
            Sub() onNavigate("LOGOUT"))
        form.Controls.Add(header)
        header.SendToBack()
    End Sub

    Public Sub CenterPanelInContainer(container As Control, child As Control, Optional minX As Integer = 16, Optional minY As Integer = 12)
        Dim x = Math.Max(minX, (container.ClientSize.Width - child.Width) \ 2)
        Dim y = Math.Max(minY, (container.ClientSize.Height - child.Height) \ 2)
        child.Location = New Point(x, y)
    End Sub
End Module
