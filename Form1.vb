Imports System.Text.RegularExpressions
Imports MySql.Data.MySqlClient
Public Class Form1
    Dim conn As New MySqlConnection("server=localhost;userid=root;password=;database=OOP")
    Public recordId As Integer = 0
    Private ParentForm As DataForm

    Public Sub New(Optional id As Integer = 0, Optional parent As DataForm = Nothing)
        InitializeComponent()
        recordId = id
        ParentForm = parent
        If id <> 0 Then
            LoadRecord(id)
        End If
    End Sub

    Private Sub LoadRecord(recordId As Integer)
        Try
            conn.Open()
            Dim sql As String = "SELECT * FROM crud WHERE id=@id"
            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@id", recordId)
            Dim reader As MySqlDataReader = cmd.ExecuteReader()
            If reader.Read() Then
                txtLN.Text = reader("last_name").ToString()
                txtFN.Text = reader("first_name").ToString()
                txtMI.Text = reader("middle_initial").ToString()
                cboSUFFIX.Text = reader("suffix").ToString()
                If reader("gender").ToString() = "Male" Then rbMALE.Checked = True Else rbFEMALE.Checked = True
                txtPLACE.Text = reader("place_of_birth").ToString()
                txtAGE.Text = reader("age").ToString()
                cbboCIVIL.Text = reader("civil_status").ToString()
                txtNATIONALITY.Text = reader("nationality").ToString()
                txtEMAILADD.Text = reader("email").ToString()
                txtCONTACT.Text = reader("contact_number").ToString()
                txtTELEPHONE.Text = reader("telephone").ToString()
                rtbADDRESS.Text = reader("address").ToString()
            End If
        Catch ex As Exception
            MessageBox.Show("Error loading record: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Function validateInputs() As Boolean
        If cbCONDI1.Checked = False OrElse cbCONDI2.Checked = False Then
            MessageBox.Show("You must agree to the Terms and Conditions before submitting.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim namePattern As String = "^[A-Za-z\s]+$"
        Dim initialPattern As String = "^[A-Za-z]{1,2}$"
        Dim emailPattern As String = "^[A-Za-z0-9._%+-]+@[A-Za-z0-9.-]+\.[A-Za-z]{2,}$"
        Dim numberPattern As String = "^(?:(?:\+63|0)9\d{9}|(?:\(?\d{2,4}\)?[- ]?)?\d{7})$"
        Dim addressPattern As String = "^[A-Za-z0-9\s,.-]+$"
        Dim agePattern As String = "^[0-9]+$"

        If String.IsNullOrWhiteSpace(txtLN.Text) OrElse Not Regex.IsMatch(txtLN.Text, namePattern) Then
            MessageBox.Show("Last Name is required and must contain only letters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtLN.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtFN.Text) OrElse Not Regex.IsMatch(txtFN.Text, namePattern) Then
            MessageBox.Show("First Name is required and must contain only letters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtFN.Focus()
            Return False
        End If

        Dim middleInitialInputs = txtMI.Text.Trim()

        If middleInitialInputs <> "" Then
            If Not String.IsNullOrWhiteSpace(txtMI.Text) AndAlso Not Regex.IsMatch(txtMI.Text, initialPattern) Then
                MessageBox.Show("Middle Initial must be a 1 to 2 letters only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtMI.Focus()
                Return False
            End If
        End If

        If String.IsNullOrWhiteSpace(txtAGE.Text) OrElse Not Regex.IsMatch(txtAGE.Text, agePattern) Then
            MessageBox.Show("Age is required and must contain only numbers.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAGE.Focus()
            Return False
        End If

        Dim ageValue As Integer
        If Not Integer.TryParse(txtAGE.Text, ageValue) OrElse ageValue < 0 OrElse ageValue > 125 Then
            MessageBox.Show("Age must be between 0 and 125.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAGE.Focus()
            Return False
        End If

        Dim calculatedAge As Integer = CalculateAge(brtDATE.Value)
        If ageValue <> calculatedAge Then
            MessageBox.Show($"Age does not match the birthdate. Expected age: {calculatedAge}.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtAGE.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNATIONALITY.Text) OrElse Not Regex.IsMatch(txtNATIONALITY.Text, namePattern) Then
            MessageBox.Show("Nationality is required and must contain only letters.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNATIONALITY.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtEMAILADD.Text) AndAlso Not Regex.IsMatch(txtEMAILADD.Text, emailPattern) Then
            MessageBox.Show("Invalid Email format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtEMAILADD.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtCONTACT.Text) AndAlso Not Regex.IsMatch(txtCONTACT.Text, numberPattern) Then
            MessageBox.Show("Contact Number must start from +63 or 09 with 11 digits only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCONTACT.Focus()
            Return False
        End If

        If Not String.IsNullOrWhiteSpace(txtTELEPHONE.Text) AndAlso Not Regex.IsMatch(txtTELEPHONE.Text, numberPattern) Then
            MessageBox.Show("Telephone must be 2-4 digits for area code and 7 digits for subscriber number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtTELEPHONE.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(rtbADDRESS.Text) OrElse Not Regex.IsMatch(rtbADDRESS.Text, addressPattern) Then
            MessageBox.Show("Address is required and must contain valid characters only.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            rtbADDRESS.Focus()
            Return False
        End If


        Return True
    End Function

    Private Sub btnCLEAR_Click(sender As Object, e As EventArgs) Handles btnCLEAR.Click
        txtLN.Clear()
        txtFN.Clear()
        txtMI.Clear()
        cboSUFFIX.SelectedIndex = -1
        rbMALE.Checked = False
        rbFEMALE.Checked = False
        cbboCIVIL.SelectedIndex = -1
        txtPLACE.Clear()
        txtAGE.Clear()
        txtNATIONALITY.Clear()
        txtEMAILADD.Clear()
        txtCONTACT.Clear()
        txtTELEPHONE.Clear()
        rtbADDRESS.Clear()
    End Sub

    Private Sub btnSUBMIT_Click(sender As Object, e As EventArgs) Handles btnSUBMIT.Click
        Dim birthDate As Date = brtDATE.Value
        Dim today As Date = Date.Today

        If birthDate >= today Then
            MessageBox.Show("Birth Date cannot be today or a future date.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            brtDATE.Focus()
            Exit Sub
        End If

        If birthDate.Year < 1900 Then
            MessageBox.Show("Birth Date is too old to be valid.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            brtDATE.Focus()
            Exit Sub
        End If

        If Not validateInputs() Then
                Exit Sub
            End If

            If MessageBox.Show("Are you sure you want to submit this record?",
                       "Confirm Submission",
                       MessageBoxButtons.YesNo,
                       MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Try
            conn.Open()
            Dim sql As String
            If recordId = 0 Then
                sql = "INSERT INTO crud (last_name, first_name, middle_initial, suffix, gender, place_of_birth, birth_date, age, civil_status, nationality, email, contact_number, telephone, address) 
                       VALUES (@last_name, @first_name, @middle_initial, @suffix, @gender, @place_of_birth, @birth_date, @age, @civil_status, @nationality, @email, @contact_number, @telephone, @address)"
            Else
                sql = "UPDATE crud SET last_name=@last_name, first_name=@first_name, middle_initial=@middle_initial, suffix=@suffix, gender=@gender, place_of_birth=@place_of_birth, birth_date=@birth_date, age=@age, civil_status=@civil_status, nationality=@nationality, email=@email, contact_number=@contact_number, telephone=@telephone, address=@address WHERE id=@id"
            End If

            Dim cmd As New MySqlCommand(sql, conn)
            cmd.Parameters.AddWithValue("@last_name", txtLN.Text)
            cmd.Parameters.AddWithValue("@first_name", txtFN.Text)
            cmd.Parameters.AddWithValue("@middle_initial", txtMI.Text)
            cmd.Parameters.AddWithValue("@suffix", cboSUFFIX.Text)
            cmd.Parameters.AddWithValue("@gender", If(rbMALE.Checked, "Male", "Female"))
            cmd.Parameters.AddWithValue("@place_of_birth", txtPLACE.Text)
            cmd.Parameters.AddWithValue("@birth_date", brtDATE.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@age", txtAGE.Text)
            cmd.Parameters.AddWithValue("@civil_status", cbboCIVIL.Text)
            cmd.Parameters.AddWithValue("@nationality", txtNATIONALITY.Text)
            cmd.Parameters.AddWithValue("@email", txtEMAILADD.Text)
            cmd.Parameters.AddWithValue("@contact_number", txtCONTACT.Text)
            cmd.Parameters.AddWithValue("@telephone", txtTELEPHONE.Text)
            cmd.Parameters.AddWithValue("@address", rtbADDRESS.Text)

            If recordId <> 0 Then cmd.Parameters.AddWithValue("@id", recordId)
            cmd.ExecuteNonQuery()

            If recordId = 0 Then
                MessageBox.Show("Record added successfully!")
            Else
                MessageBox.Show("Record updated successfully!")
            End If
            Me.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        brtDATE.MaxDate = Date.Today.AddDays(-1)

        If recordId <> 0 Then
            btnSUBMIT.Enabled = True
            btnSUBMIT.BackColor = Color.Green
        Else
            btnSUBMIT.Enabled = False
            btnSUBMIT.BackColor = Color.Gray
        End If
    End Sub

    Private Sub CheckRequiredFields()
        If txtFN.Text.Trim() <> "" AndAlso txtLN.Text.Trim() <> "" AndAlso txtPLACE.Text.Trim() <> "" AndAlso
            txtAGE.Text.Trim() <> "" AndAlso cbboCIVIL.SelectedIndex <> -1 AndAlso
            txtNATIONALITY.Text.Trim() <> "" AndAlso txtEMAILADD.Text.Trim() <> "" AndAlso
            txtCONTACT.Text.Trim() <> "" AndAlso rtbADDRESS.Text.Trim() <> "" Then

            btnSUBMIT.Enabled = True
            btnSUBMIT.BackColor = Color.Green
        Else
            btnSUBMIT.Enabled = False
            btnSUBMIT.BackColor = Color.Gray
        End If
    End Sub

    Private Function CalculateAge(birthDate As Date) As Integer
        Dim today As Date = Date.Today
        Dim age As Integer = today.Year - birthDate.Year
        If (birthDate > today.AddYears(-age)) Then
            age -= 1
        End If
        Return age
    End Function

    Private Sub brtDATE_ValueChanged(sender As Object, e As EventArgs)
        txtAGE.Text = CalculateAge(brtDATE.Value).ToString()
    End Sub

    Private Sub viewBTN_Click(sender As Object, e As EventArgs) Handles viewBTN.Click
        If ParentForm IsNot Nothing Then
            Me.Close()
            ParentForm.Show()
        End If
    End Sub

    Private Sub txtLN_TextChanged(sender As Object, e As EventArgs) Handles txtLN.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub txtFN_TextChanged(sender As Object, e As EventArgs) Handles txtFN.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub txtPLACE_TextChanged(sender As Object, e As EventArgs) Handles txtPLACE.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub txtAGE_TextChanged(sender As Object, e As EventArgs) Handles txtAGE.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub cbboCIVIL_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbboCIVIL.SelectedIndexChanged
        CheckRequiredFields()
    End Sub

    Private Sub txtNATIONALITY_TextChanged(sender As Object, e As EventArgs) Handles txtNATIONALITY.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub txtEMAILADD_TextChanged(sender As Object, e As EventArgs) Handles txtEMAILADD.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub txtCONTACT_TextChanged(sender As Object, e As EventArgs) Handles txtCONTACT.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub rtbADDRESS_TextChanged(sender As Object, e As EventArgs) Handles rtbADDRESS.TextChanged
        CheckRequiredFields()
    End Sub

    Private Sub brtDATE_ValueChanged_1(sender As Object, e As EventArgs) Handles brtDATE.ValueChanged
        txtAGE.Text = CalculateAge(brtDATE.Value).ToString()
    End Sub
End Class
