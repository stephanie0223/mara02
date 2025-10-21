Imports MySql.Data.MySqlClient
Imports Mysqlx.XDevAPI.Relational

Public Class Form1
    Dim conn As MySqlConnection
    Dim COMMAND As MySqlCommand

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        conn = New MySqlConnection()
        conn.ConnectionString = "server=127.0.0.1;userid=root;password='';database=test2"

        Try
            conn.Open()
            Dim Query As String = "INSERT INTO login (username, password) VALUES (@username, @password)"
            COMMAND = New MySqlCommand(Query, conn)
            COMMAND.Parameters.AddWithValue("@username", TextBox1.Text)
            COMMAND.Parameters.AddWithValue("@password", TextBox2.Text)
            Dim RowsAffected As Integer = COMMAND.ExecuteNonQuery

            If RowsAffected > 0 Then
                MessageBox.Show("Data Inserted Successfully")

                ' Open the login form
                Frmlogin.Show()

                ' Hide or close the current form
                Me.Hide()
            Else
                MessageBox.Show("Data Insertion Failed")
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
End Class
