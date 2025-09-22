Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions
Public Class Form1
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim da As MySqlDataAdapter
    Dim dt As DataTable
    Public Sub loadData(dgv As DataGridView)
        conn = New MySqlConnection
        conn.ConnectionString = "server=localhost;userid=root;password='';database=OOP"
        Try
            dt = New DataTable
            If conn.State = ConnectionState.Closed Then
                conn.Open()
            End If
            da = New MySqlDataAdapter("Select * FROM crud", conn)
            da.Fill(dt)
            dgv.DataSource = dt
            conn.Close()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        Finally
            If conn.State = ConnectionState.Open Then
                conn.Close()
            End If
        End Try
    End Sub

    Private Function validateInputs() As Boolean
        Dim letterOnlyPattern As String = "^[a-zA-Z]+$"
        Dim emailPattern As String = "^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$"
        Dim phonePattern As String = "^\d{10}$"

        Dim emailRegex As New Regex(emailPattern)
        If Not emailRegex.IsMatch(txtEMAILADD.Text) Then
            MessageBox.Show("Invalid email address format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

        Return True
    End Function

    Private Sub btnCLEAR_Click(sender As Object, e As EventArgs) Handles btnCLEAR.Click
        DataForm.Show()

        txtLN.Clear()
        txtFN.Clear()
        txtMI.Clear()
        cboSUFFIX.SelectedIndex = -1
        rbMALE.Checked = False
        rbFEMALE.Checked = False
        cbboCIVIL.SelectedIndex = -1
        txtPLACE.Clear()
        brtDATE.Value = Date.Now
        txtAGE.Clear()
        txtNATIONALITY.Clear()
        txtEMAILADD.Clear()
        txtCONTACT.Clear()
        txtTELEPHONE.Clear()
        rtbADDRESS.Clear()

    End Sub
End Class

Public Class DataForm
    Private Sub DataForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim f As New Form1()
        f.loadData(DataGridView1)
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        Dim f As New Form1
        f.loadData(DataGridView1)
    End Sub
End Class
