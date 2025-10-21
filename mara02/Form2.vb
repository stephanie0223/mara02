
Imports MySql.Data.MySqlClient

    Public Class Form2
        ' Connection String (update "root" and password as needed)
        Dim connectionString As String = "server=localhost;userid=root;password=;database=test2"

        ' Load event → populate ComboBoxes
        Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            ' Add Gender options
            cmbGender.Items.Clear()
            cmbGender.Items.Add("Male")
            cmbGender.Items.Add("Female")

            ' Add Civil Status options
            cmbCivilStatus.Items.Clear()
            cmbCivilStatus.Items.Add("Single")
            cmbCivilStatus.Items.Add("Married")
            cmbCivilStatus.Items.Add("Widowed")
            cmbCivilStatus.Items.Add("Separated")
        End Sub

        Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
            ' Collect form data
            Dim fname As String = txtFirstName.Text.Trim()
            Dim lname As String = txtLastName.Text.Trim()
            Dim mname As String = txtMiddleName.Text.Trim()
            Dim course As String = txtCourse.Text.Trim()
            Dim year As String = txtYear.Text.Trim()
            Dim address As String = txtAddress.Text.Trim()
            Dim gender As String = ""
            Dim civilstatus As String = ""
            Dim age As Integer

            ' Validate Gender selection
            If cmbGender.SelectedIndex = -1 Then
                MessageBox.Show("Please select a Gender.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else
                gender = cmbGender.SelectedItem.ToString()
            End If

            ' Validate Civil Status selection
            If cmbCivilStatus.SelectedIndex = -1 Then
                MessageBox.Show("Please select a Civil Status.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            Else
                civilstatus = cmbCivilStatus.SelectedItem.ToString()
            End If

            ' Validate Age input
            If Not Integer.TryParse(txtAge.Text, age) Then
                MessageBox.Show("Please enter a valid number for Age.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' SQL Query
            Dim query As String = "INSERT INTO person (firstname, lastname, middlename, course, year, address, gender, civilstatus, age) 
                               VALUES (@fname, @lname, @mname, @course, @year, @address, @gender, @civilstatus, @age)"

            ' Try to insert into database
            Try
                Using conn As New MySqlConnection(connectionString)
                    Using cmd As New MySqlCommand(query, conn)
                        ' Parameters to prevent SQL Injection
                        cmd.Parameters.AddWithValue("@fname", fname)
                        cmd.Parameters.AddWithValue("@lname", lname)
                        cmd.Parameters.AddWithValue("@mname", mname)
                        cmd.Parameters.AddWithValue("@course", course)
                        cmd.Parameters.AddWithValue("@year", year)
                        cmd.Parameters.AddWithValue("@address", address)
                        cmd.Parameters.AddWithValue("@gender", gender)
                        cmd.Parameters.AddWithValue("@civilstatus", civilstatus)
                        cmd.Parameters.AddWithValue("@age", age)

                        ' Open connection and execute
                        conn.Open()
                        cmd.ExecuteNonQuery()
                        conn.Close()

                        MessageBox.Show("Record has been saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' Clear fields after save
                        ClearForm()
                    End Using
                End Using
            Catch ex As Exception
                MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Sub

    ' Function to clear fields
    Private Sub ClearForm()
        txtFirstName.Clear()
        txtLastName.Clear()
        txtMiddleName.Clear()
        txtCourse.Clear()
        txtYear.Clear()
        txtAddress.Clear()
        txtAge.Clear()
        cmbGender.SelectedIndex = -1
        cmbCivilStatus.SelectedIndex = -1
    End Sub
End Class