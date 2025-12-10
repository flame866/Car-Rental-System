Imports MySql.Data.MySqlClient

Public Class ViewForm

    Dim checker As Boolean = True
    'kunwari may commit
    Private connectionString As String =
        "server=localhost; userid=root; password=marcus; database=car_rental;"

    Private Sub ViewForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        dbRentRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dbRentRecords.MultiSelect = False
        dbRentRecords.ReadOnly = True
        LoadRenterz()
    End Sub

    Private Sub LoadRenterz()
        Dim query As String = "SELECT DISTINCT TRIM(Renter_Name) AS Renter_Name FROM rented_cars ORDER BY Renter_Name;"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        cbNameRecords.Items.Clear()
                        While reader.Read()
                            cbNameRecords.Items.Add(reader("Renter_Name").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub cbNameRecords_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cbNameRecords.SelectedIndexChanged
        Dim query As String = "SELECT * FROM rented_cars WHERE TRIM(Renter_Name) = TRIM(@name);"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.Add("@name", MySqlDbType.VarChar).Value = cbNameRecords.Text.Trim()
                    Using reader = cmd.ExecuteReader()
                        Dim table As New DataTable()
                        table.Load(reader)
                        dbRentRecords.DataSource = table
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnRead_Click(sender As Object, e As EventArgs) Handles btnRead.Click
        Dim query As String = "SELECT * FROM rented_cars;"

        Try
            Using conn As New MySqlConnection(connectionString)
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    Using reader = cmd.ExecuteReader()
                        Dim table As New DataTable()
                        table.Load(reader)
                        dbRentRecords.DataSource = table
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        If dbRentRecords.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to cancel.")
            Exit Sub
        End If
        Dim status As String = dbRentRecords.SelectedRows(0).Cells("Status").Value.ToString()

        If status = "Cancelled" Then
            MessageBox.Show("This record is already cancelled.")
            Exit Sub
        End If
        Dim selectedIndex As Integer = dbRentRecords.SelectedRows(0).Index
        Dim selectedId As Integer = CInt(dbRentRecords.SelectedRows(0).Cells("Id").Value)

        If MessageBox.Show("Cancel this record?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Dim query As String = "UPDATE rented_cars SET Status = @status WHERE Id = @id"

        Try
            Using conn As New MySqlConnection(connectionString)
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.Add("@status", MySqlDbType.VarChar).Value = "Cancelled"
                    cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = selectedId
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            LoadTable()
            LoadRenterz()

            If selectedIndex >= 0 AndAlso selectedIndex < dbRentRecords.Rows.Count Then
                dbRentRecords.Rows(selectedIndex).Selected = True
            End If

        Catch ex As MySqlException
            MessageBox.Show("Cancel failed. Make sure the table has a Status column.")
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try


    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        If dbRentRecords.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a record to update.")
            Exit Sub
        End If

        If Not dbRentRecords.Columns.Contains("Id") Then
            MessageBox.Show("Cannot find Id column in records.")
            Exit Sub
        End If

        Dim selectedId As Integer = CInt(dbRentRecords.SelectedRows(0).Cells("Id").Value)

        If MessageBox.Show("Edit this record?", "Confirm",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Try
            Dim d As New DataForm(checker, selectedId)
            d.Show()
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub LoadTable()
        Dim query As String = "SELECT * FROM rented_cars"

        Try
            Using conn As New MySqlConnection(connectionString)
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                dbRentRecords.DataSource = table
                If dbRentRecords.Columns.Contains("Id") Then
                    dbRentRecords.Columns("Id").Visible = False
                End If
            End Using

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New Form1
        f.Show()
        Me.Close()
    End Sub

    Private Sub label69_Click(sender As Object, e As EventArgs) Handles label69.Click

    End Sub
End Class
