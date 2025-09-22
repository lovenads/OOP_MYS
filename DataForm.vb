
Imports MySql.Data.MySqlClient

Public Class DataForm
    Dim conStr As String = "server=localhost;user id=root;password=;database=OOP;"
    Dim conn As New MySqlConnection(conStr)
    Private Sub addBTN_Click(sender As Object, e As EventArgs) Handles addBTN.Click
        Form1.Show()
        If Form1.Visible Then
            Me.Hide()
        End If

        Dim first_name As String = Form1.txtFN.Text

        Try
            conn.Open()
            Dim query As String = "INSERT INTO crud (first_name, last_name, mi, suffix, gender, birth_place, birth_date, age, civil_status, nationality, email_address, contact_number, telephone, address)
                                VALUES (@first_name, @last_name, @mi, @suffix, @gender, @birth_place, @birth_date, @age, @civil_status, @nationality, @email_address, @contact_number, @telephone, @address)"
            Dim cmd As New MySqlCommand(query, conn)
            cmd.Parameters.AddWithValue("@first_name", Form1.txtFN.Text)
        Catch ex As Exception

        End Try
    End Sub
End Class