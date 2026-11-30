Public Class ZInventory

    Public Shared CurrentComputer As Integer

    Public Shared Motherboard(5) As String
    Public Shared CPU(5) As String
    Public Shared GPU(5) As String

    Private Sub ZInventory_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        PictureBox1.Visible = False
        PictureBox2.Visible = False
        PictureBox3.Visible = False
        PictureBox4.Visible = False
        PictureBox5.Visible = False

        btnView1.Visible = False
        btnEdit1.Visible = False
        btnDelete1.Visible = False

        btnView2.Visible = False
        btnEdit2.Visible = False
        btnDelete2.Visible = False

        btnView3.Visible = False
        btnEdit3.Visible = False
        btnDelete3.Visible = False

        btnView4.Visible = False
        btnEdit4.Visible = False
        btnDelete4.Visible = False

        btnView5.Visible = False
        btnEdit5.Visible = False
        btnDelete5.Visible = False

    End Sub

    Private Sub btnADD_Click(sender As Object, e As EventArgs) Handles btnADD.Click

        CurrentComputer = 0

        For i As Integer = 1 To 5

            If Motherboard(i) = "" Then
                CurrentComputer = i
                Exit For
            End If

        Next

        If CurrentComputer = 0 Then
            MessageBox.Show("Maximum of 5 computers reached!")
            Exit Sub
        End If

        ZAdding.ShowDialog()

    End Sub

    Private Sub btnView1_Click(sender As Object, e As EventArgs) Handles btnView1.Click
        CurrentComputer = 1
        ZView.ShowDialog()
    End Sub

    Private Sub btnView2_Click(sender As Object, e As EventArgs) Handles btnView2.Click
        CurrentComputer = 2
        ZView.ShowDialog()
    End Sub

    Private Sub btnView3_Click(sender As Object, e As EventArgs) Handles btnView3.Click
        CurrentComputer = 3
        ZView.ShowDialog()
    End Sub

    Private Sub btnView4_Click(sender As Object, e As EventArgs) Handles btnView4.Click
        CurrentComputer = 4
        ZView.ShowDialog()
    End Sub

    Private Sub btnView5_Click(sender As Object, e As EventArgs) Handles btnView5.Click
        CurrentComputer = 5
        ZView.ShowDialog()
    End Sub


    Private Sub btnEdit1_Click(sender As Object, e As EventArgs) Handles btnEdit1.Click
        CurrentComputer = 1
        ZEdit.ShowDialog()
    End Sub

    Private Sub btnEdit2_Click(sender As Object, e As EventArgs) Handles btnEdit2.Click
        CurrentComputer = 2
        ZEdit.ShowDialog()
    End Sub

    Private Sub btnEdit3_Click(sender As Object, e As EventArgs) Handles btnEdit3.Click
        CurrentComputer = 3
        ZEdit.ShowDialog()
    End Sub

    Private Sub btnEdit4_Click(sender As Object, e As EventArgs) Handles btnEdit4.Click
        CurrentComputer = 4
        ZEdit.ShowDialog()
    End Sub

    Private Sub btnEdit5_Click(sender As Object, e As EventArgs) Handles btnEdit5.Click
        CurrentComputer = 5
        ZEdit.ShowDialog()
    End Sub



    Private Sub btnDelete1_Click(sender As Object, e As EventArgs) Handles btnDelete1.Click

        Dim result As DialogResult

        result = MessageBox.Show(
        "Are you sure you want to delete Computer 1?",
        "Delete Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Motherboard(1) = ""
            CPU(1) = ""
            GPU(1) = ""

            PictureBox1.Visible = False
            btnView1.Visible = False
            btnEdit1.Visible = False
            btnDelete1.Visible = False

            MessageBox.Show("Computer 1 deleted successfully!")

        End If

    End Sub

    Private Sub btnDelete2_Click(sender As Object, e As EventArgs) Handles btnDelete2.Click

        Dim result As DialogResult

        result = MessageBox.Show(
        "Are you sure you want to delete Computer 2?",
        "Delete Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Motherboard(2) = ""
            CPU(2) = ""
            GPU(2) = ""

            PictureBox2.Visible = False
            btnView2.Visible = False
            btnEdit2.Visible = False
            btnDelete2.Visible = False

            MessageBox.Show("Computer 2 deleted successfully!")

        End If

    End Sub

    Private Sub btnDelete3_Click(sender As Object, e As EventArgs) Handles btnDelete3.Click

        Dim result As DialogResult

        result = MessageBox.Show(
        "Are you sure you want to delete Computer 3?",
        "Delete Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Motherboard(3) = ""
            CPU(3) = ""
            GPU(3) = ""

            PictureBox3.Visible = False
            btnView3.Visible = False
            btnEdit3.Visible = False
            btnDelete3.Visible = False

            MessageBox.Show("Computer 3 deleted successfully!")

        End If

    End Sub

    Private Sub btnDelete4_Click(sender As Object, e As EventArgs) Handles btnDelete4.Click

        Dim result As DialogResult

        result = MessageBox.Show(
        "Are you sure you want to delete Computer 4?",
        "Delete Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Motherboard(4) = ""
            CPU(4) = ""
            GPU(4) = ""

            PictureBox4.Visible = False
            btnView4.Visible = False
            btnEdit4.Visible = False
            btnDelete4.Visible = False

            MessageBox.Show("Computer 4 deleted successfully!")

        End If

    End Sub

    Private Sub btnDelete5_Click(sender As Object, e As EventArgs) Handles btnDelete5.Click

        Dim result As DialogResult

        result = MessageBox.Show(
        "Are you sure you want to delete Computer 5?",
        "Delete Confirmation",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            Motherboard(5) = ""
            CPU(5) = ""
            GPU(5) = ""

            PictureBox5.Visible = False
            btnView5.Visible = False
            btnEdit5.Visible = False
            btnDelete5.Visible = False

            MessageBox.Show("Computer 5 deleted successfully!")

        End If

    End Sub























    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        ZLogIn.Show()
        Me.Hide()

    End Sub

    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ZDashboard.Show()
        Me.Hide()

    End Sub

    Private Sub btnProfile_Click(sender As Object, e As EventArgs) Handles btnProfile.Click
        ZProfile.Show()
        Me.Hide()

    End Sub

    Private Sub btnAddlaboratory_Click(sender As Object, e As EventArgs) Handles btnAddlaboratory.Click
        If cbLaboratory.Text = "" Then
            MessageBox.Show("Please enter a course.")
            Exit Sub
        End If

        If Not cbLaboratory.Items.Contains(cbLaboratory.Text) Then
            cbLaboratory.Items.Add(cbLaboratory.Text)
            MessageBox.Show("Laboratory added successfully.")
        Else
            MessageBox.Show("Laboratory already exists.")
        End If
    End Sub

    Private Sub btnDeleteLaboratory_Click(sender As Object, e As EventArgs) Handles btnDeleteLaboratory.Click
        Dim result As DialogResult

        If cbLaboratory.SelectedIndex = -1 Then
            MessageBox.Show("Please select a Laboratory first.")
            Exit Sub
        End If

        result = MessageBox.Show(
            "Are you sure you want to delete '" & cbLaboratory.Text & "'?",
            "Delete Confirmation",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question)

        If result = DialogResult.Yes Then

            cbLaboratory.Items.RemoveAt(cbLaboratory.SelectedIndex)

            MessageBox.Show("Laboratory deleted successfully!")

        End If
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub
End Class