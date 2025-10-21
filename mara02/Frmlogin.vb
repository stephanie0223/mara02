Imports MySql.Data.MySqlClient

Public Class Frmlogin
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand
    Dim dr As MySqlDataReader

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        conn = New MySqlConnection("server=127.0.0.1;userid=root;password=;database=test2")

        Try
            conn.Open()
            Dim sql As String = "SELECT * FROM login WHERE username = @username AND password = @password"
            COMMAND = New MySqlCommand(sql, conn)
            COMMAND.Parameters.AddWithValue("@username", TextBox1.Text.Trim())
            COMMAND.Parameters.AddWithValue("@password", TextBox2.Text.Trim())

            dr = COMMAND.ExecuteReader()

            If dr.HasRows Then
                MessageBox.Show("✅ Login Successful!", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Open the next form
                Dim dashboard As New Form2() ' <-- change Form2 to your actual form name
                dashboard.Show()

                ' Hide the login form
                Me.Hide()
            Else
                MessageBox.Show("❌ Invalid Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As MySqlException
            MessageBox.Show("Database Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Application.Exit()
    End Sub
End Class