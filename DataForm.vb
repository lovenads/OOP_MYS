
Imports MySql.Data.MySqlClient

Public Class DataForm
    Dim conStr As String = "server=localhost;user id=root;password=;database=OOP;"
    Private Sub addBTN_Click(sender As Object, e As EventArgs) Handles addBTN.Click
        Dim f1 As New Form1(0, Me)
        Me.Hide()
        f1.ShowDialog()
        Me.Show()
        LoadData()
    End Sub

    Public Sub LoadData()
        Try
            Using conn As New MySqlConnection(conStr)
                conn.Open()
                Dim sql As String = "SELECT UPPER(id) AS ID,
                                     UPPER(first_name) AS FIRST_NAME,
                                     UPPER(last_name) AS LAST_NAME,
                                     UPPER(middle_initial) MIDDLE_INITIAL,
                                     UPPER(suffix) AS SUFFIX,
                                     UPPER(gender) AS GENDER,
                                     UPPER(place_of_birth) AS BIRTH_PLACE,
                                     UPPER(birth_date) AS BIRTH_DATE,
                                     UPPER(age) AS AGE,
                                     UPPER(civil_status) AS CIVIL_STATUS,
                                     UPPER(nationality) AS NATIONALITY,
                                     UPPER(email) AS EMAIL,
                                     UPPER(contact_number) AS CONTACT_NUMBER,
                                     UPPER(telephone) AS TELEPHONE,
                                     UPPER(address) AS ADDRESS
                                     FROM crud"
                Dim da As New MySqlDataAdapter(sql, conn)
                Dim dt As New DataTable
                da.Fill(dt)
                dgvRecords.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    Private Sub DataForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub updBTN_Click(sender As Object, e As EventArgs) Handles updBTN.Click
        If dgvRecords.CurrentRow Is Nothing OrElse dgvRecords.CurrentRow.IsNewRow Then
            MessageBox.Show("No record selected to update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If dgvRecords.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to update.")
            Exit Sub
        End If

        Dim id As Integer = dgvRecords.SelectedRows(0).Cells("id").Value
        Dim f1 As New Form1(id, Me)
        Me.Hide()
        f1.ShowDialog()
        Me.Show()
        LoadData()
    End Sub

    Private Sub deleteBTN_Click(sender As Object, e As EventArgs) Handles deleteBTN.Click
        If dgvRecords.CurrentRow Is Nothing OrElse dgvRecords.CurrentRow.IsNewRow Then
            MessageBox.Show("No record selected to delete.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If dgvRecords.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to delete.")
            Exit Sub
        End If

        Dim id As Integer = dgvRecords.SelectedRows(0).Cells("id").Value

        If MessageBox.Show("Are you sure you want to delete this record?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using conn As New MySqlConnection(conStr)
                    conn.Open()
                    Dim sql As String = "DELETE FROM crud WHERE id=@id"
                    Dim cmd As New MySqlCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@id", id)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record deleted successfully.")
                    LoadData()
                End Using
            Catch ex As Exception
                MessageBox.Show("Error deleting: " & ex.Message)
            End Try
        End If
    End Sub



End Class