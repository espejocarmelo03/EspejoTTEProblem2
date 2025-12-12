Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand


    Private Sub btnTrack_Click(sender As Object, e As EventArgs) Handles btnTrack.Click
        conn = New MySqlConnection
        Dim query As String = "INSERT INTO tracks_tbl (title, artist, duration, genre, is_deleted) 
                       VALUES (@title, @artist, @duration, @genre, 0);"


        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTrack.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))
                    cmd.ExecuteNonQuery()
                End Using
            End Using
            MessageBox.Show("Track added successfully!")
        Catch ex As MySqlException
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnUpdateTrack_Click(sender As Object, e As EventArgs) Handles btnUpdateTrack.Click
        Dim query As String = "UPDATE tracks_tbl 
                       SET title = @title, 
                           artist = @artist, 
                           genre = @genre,
                           duration = @duration
                       WHERE id = @id;"


        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@title", txtTrack.Text)
                    cmd.Parameters.AddWithValue("@artist", txtArtist.Text)
                    cmd.Parameters.AddWithValue("@genre", cmbGenre.Text)
                    cmd.Parameters.AddWithValue("@duration", CInt(txtDuration.Text))
                    cmd.Parameters.AddWithValue("@id", CInt(txtID.Text))

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Track updated successfully!")
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


    Private Sub btnLoadTrack_Click(sender As Object, e As EventArgs) Handles btnLoadTrack.Click
        Dim query As String = "SELECT * FROM tracks_tbl WHERE is_deleted = 0;"


        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvTracks.DataSource = table
                dgvTracks.Columns("id").Visible = False
                dgvTracks.Columns("is_deleted").Visible = False
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub bntDeleteTrack_Click(sender As Object, e As EventArgs) Handles btnDeleteTrack.Click
        Dim query As String = "DELETE FROM tracks_tbl WHERE id = @id;"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=musicstudio_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@id", txtID.Text)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Track deleted successfully!")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub dgvTracks_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvTracks.CellContentClick
        If e.RowIndex >= 0 Then
            Dim selectedRow As DataGridViewRow = dgvTracks.Rows(e.RowIndex)

            txtArtist.Text = selectedRow.Cells("artist").Value.ToString()
            txtDuration.Text = selectedRow.Cells("duration").Value.ToString()
            txtTrack.Text = selectedRow.Cells("title").Value.ToString()
            txtID.Text = selectedRow.Cells("id").Value.ToString()
        End If
    End Sub

    Private Sub txtDuration_TextChanged(sender As Object, e As EventArgs) Handles txtDuration.TextChanged

    End Sub
End Class
