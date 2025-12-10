Imports MySql.Data.MySqlClient

Public Class RentingDetails

    Public car As String
    Public checker As Boolean = False
    Dim slctId As Integer

    Private connectionString As String =
        "server=localhost; userid=root; password=marcus; database=car_rental;"

    Public Sub New(car1 As String, updateCheck As Boolean, selectedId As Integer)
        InitializeComponent()
        Me.car = car1
        Me.slctId = selectedId
        Me.checker = updateCheck
    End Sub
    ';
    Public Sub New(car1 As String)
        InitializeComponent()
        Me.car = car1
        Me.checker = False
    End Sub

    Private Sub RentingDetails_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If checker AndAlso slctId > 0 Then
            Try
                Dim query As String = "SELECT Car_Model, Renter_Name, Start_Date, End_Date FROM rented_cars WHERE Id=@id LIMIT 1;"
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = slctId
                        Using reader = cmd.ExecuteReader()
                            If reader.Read() Then
                                If reader("Car_Model") IsNot DBNull.Value Then
                                    car = reader("Car_Model").ToString()
                                End If
                                If reader("Renter_Name") IsNot DBNull.Value Then
                                    txtName.Text = reader("Renter_Name").ToString()
                                End If
                                If reader("Start_Date") IsNot DBNull.Value Then
                                    dtStart.Value = Convert.ToDateTime(reader("Start_Date"))
                                End If
                                If reader("End_Date") IsNot DBNull.Value Then
                                    dtEnd.Value = Convert.ToDateTime(reader("End_Date"))
                                End If
                            End If
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnConfirm_Click(sender As Object, e As EventArgs) Handles btnConfirm.Click
        If String.IsNullOrWhiteSpace(txtName.Text) Then
            MessageBox.Show("Please Input Your Name")
            Exit Sub
        End If

        Dim name As String = txtName.Text.Trim()

        If name.Length > 100 Then
            MessageBox.Show("Name is too long.")
            Exit Sub
        End If

        Dim rentDate As DateTime = dtStart.Value
        Dim rentEnd As DateTime = dtEnd.Value

        If rentEnd <= rentDate Then
            MessageBox.Show("End date must be after start date.")
            Exit Sub
        End If

        If checker Then
            Dim query As String =
                "UPDATE `car_rental`.`rented_cars` " &
                "SET `Car_Model`=@cars, `Renter_Name`=@name, `Start_Date`=@startDate, `End_Date`=@endDate " &
                "WHERE `Id`=@id;"

            Try
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.Add("@cars", MySqlDbType.VarChar).Value = car
                        cmd.Parameters.Add("@name", MySqlDbType.VarChar).Value = name
                        cmd.Parameters.Add("@startDate", MySqlDbType.DateTime).Value = rentDate
                        cmd.Parameters.Add("@endDate", MySqlDbType.DateTime).Value = rentEnd
                        cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = slctId
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show("Record updated!")
                Dim f As New Form1()
                f.Show()
                Me.Close()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try

        Else
            Dim insertQuery As String =
                "INSERT INTO `car_rental`.`rented_cars` (`Car_Model`,`Renter_Name`, `Start_Date`, `End_Date`) " &
                "VALUES (@cars, @name, @startDate, @endDate);"

            Try
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Using cmd As New MySqlCommand(insertQuery, conn)
                        cmd.Parameters.Add("@cars", MySqlDbType.VarChar).Value = car
                        cmd.Parameters.Add("@name", MySqlDbType.VarChar).Value = name
                        cmd.Parameters.Add("@startDate", MySqlDbType.DateTime).Value = rentDate
                        cmd.Parameters.Add("@endDate", MySqlDbType.DateTime).Value = rentEnd
                        cmd.ExecuteNonQuery()
                    End Using
                End Using

                MessageBox.Show(
                    $"Hello {name} thank you for renting!{vbCrLf}" &
                    $"Please return our {car} by {vbCrLf}{rentEnd}"
                )

                txtName.Clear()
                Dim f As New Form1
                f.Show()
                Me.Close()

            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim d As New DataForm(checker, slctId)
            d.Show()
            Me.Close()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Class
