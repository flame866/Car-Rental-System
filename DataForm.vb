Imports MySql.Data.MySqlClient

Public Class DataForm

    Public checker As Boolean = True
    Public selectedId As Integer

    Private connectionString As String =
        "server=localhost; userid=root; password=marcus; database=car_rental;"

    Public Sub New(checker As Boolean, slctdId As Integer)
        InitializeComponent()
        Me.checker = checker
        Me.selectedId = slctdId
    End Sub

    Public Sub New()
        InitializeComponent()
        Me.checker = False
    End Sub

    Private Sub DataForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If checker AndAlso selectedId > 0 Then
            Try
                Dim query As String = "SELECT Car_Model FROM rented_cars WHERE Id=@id LIMIT 1;"
                Using conn As New MySqlConnection(connectionString)
                    conn.Open()
                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.Add("@id", MySqlDbType.Int32).Value = selectedId
                        Dim result = cmd.ExecuteScalar()
                        If result IsNot Nothing Then
                            Dim carModel As String = result.ToString()
                            If cbCarList.Items.Contains(carModel) Then
                                cbCarList.SelectedItem = carModel
                            Else
                                cbCarList.Text = carModel
                            End If
                        End If
                    End Using
                End Using
            Catch ex As Exception
                MsgBox(ex.Message)
            End Try
        End If
    End Sub

    Private Sub btnToRenterInfo_Click(sender As Object, e As EventArgs) Handles btnToRenterInfo.Click
        Try
            If cbCarList.SelectedItem Is Nothing AndAlso String.IsNullOrWhiteSpace(cbCarList.Text) Then
                MessageBox.Show("Please Choose a car")
                Exit Sub
            End If

            Dim car As String
            If cbCarList.SelectedItem IsNot Nothing Then
                car = cbCarList.SelectedItem.ToString()
            Else
                car = cbCarList.Text.Trim()
            End If

            If Me.checker Then
                Dim updateForm As New RentingDetails(car, Me.checker, Me.selectedId)
                Me.Close()
                updateForm.Show()
            Else
                Dim r As New RentingDetails(car)
                Me.Close()
                r.Show()
            End If

        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim f As New Form1
            Me.Close()
            f.Show()
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

End Class
