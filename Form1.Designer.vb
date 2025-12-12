<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.ComboBox1 = New System.Windows.Forms.ComboBox()
        Me.TextBox3 = New System.Windows.Forms.TextBox()
        Me.btnTrack = New System.Windows.Forms.Button()
        Me.btnUpdateTrack = New System.Windows.Forms.Button()
        Me.btnLoadTrack = New System.Windows.Forms.Button()
        Me.btnDeleteTrack = New System.Windows.Forms.Button()
        Me.txtTrack = New System.Windows.Forms.Label()
        Me.txtArtist = New System.Windows.Forms.Label()
        Me.txtDuration = New System.Windows.Forms.Label()
        Me.cmbGenre = New System.Windows.Forms.Label()
        Me.dgvTracks = New System.Windows.Forms.DataGridView()
        Me.txtID = New System.Windows.Forms.TextBox()
        CType(Me.dgvTracks, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(14, 36)
        Me.TextBox1.Multiline = True
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(163, 42)
        Me.TextBox1.TabIndex = 0
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(222, 36)
        Me.TextBox2.Multiline = True
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(168, 42)
        Me.TextBox2.TabIndex = 1
        '
        'ComboBox1
        '
        Me.ComboBox1.FormattingEnabled = True
        Me.ComboBox1.Items.AddRange(New Object() {"pop", "rock", "jazz", "hip hop", "classical"})
        Me.ComboBox1.Location = New System.Drawing.Point(222, 141)
        Me.ComboBox1.Name = "ComboBox1"
        Me.ComboBox1.Size = New System.Drawing.Size(121, 21)
        Me.ComboBox1.TabIndex = 2
        '
        'TextBox3
        '
        Me.TextBox3.Location = New System.Drawing.Point(14, 122)
        Me.TextBox3.Multiline = True
        Me.TextBox3.Name = "TextBox3"
        Me.TextBox3.Size = New System.Drawing.Size(163, 40)
        Me.TextBox3.TabIndex = 3
        '
        'btnTrack
        '
        Me.btnTrack.Location = New System.Drawing.Point(44, 228)
        Me.btnTrack.Name = "btnTrack"
        Me.btnTrack.Size = New System.Drawing.Size(97, 23)
        Me.btnTrack.TabIndex = 4
        Me.btnTrack.Text = "ADD TRACK"
        Me.btnTrack.UseVisualStyleBackColor = True
        '
        'btnUpdateTrack
        '
        Me.btnUpdateTrack.Location = New System.Drawing.Point(222, 228)
        Me.btnUpdateTrack.Name = "btnUpdateTrack"
        Me.btnUpdateTrack.Size = New System.Drawing.Size(103, 23)
        Me.btnUpdateTrack.TabIndex = 5
        Me.btnUpdateTrack.Text = "UPDATE TRACK"
        Me.btnUpdateTrack.UseVisualStyleBackColor = True
        '
        'btnLoadTrack
        '
        Me.btnLoadTrack.Location = New System.Drawing.Point(44, 281)
        Me.btnLoadTrack.Name = "btnLoadTrack"
        Me.btnLoadTrack.Size = New System.Drawing.Size(97, 23)
        Me.btnLoadTrack.TabIndex = 6
        Me.btnLoadTrack.Text = "LOAD TRACK"
        Me.btnLoadTrack.UseVisualStyleBackColor = True
        '
        'btnDeleteTrack
        '
        Me.btnDeleteTrack.Location = New System.Drawing.Point(222, 281)
        Me.btnDeleteTrack.Name = "btnDeleteTrack"
        Me.btnDeleteTrack.Size = New System.Drawing.Size(103, 23)
        Me.btnDeleteTrack.TabIndex = 7
        Me.btnDeleteTrack.Text = "DELETE TRACK"
        Me.btnDeleteTrack.UseVisualStyleBackColor = True
        '
        'txtTrack
        '
        Me.txtTrack.AutoSize = True
        Me.txtTrack.Location = New System.Drawing.Point(12, 9)
        Me.txtTrack.Name = "txtTrack"
        Me.txtTrack.Size = New System.Drawing.Size(76, 13)
        Me.txtTrack.TabIndex = 8
        Me.txtTrack.Text = "TRACK TITLE"
        '
        'txtArtist
        '
        Me.txtArtist.AutoSize = True
        Me.txtArtist.Location = New System.Drawing.Point(229, 9)
        Me.txtArtist.Name = "txtArtist"
        Me.txtArtist.Size = New System.Drawing.Size(46, 13)
        Me.txtArtist.TabIndex = 9
        Me.txtArtist.Text = "ARTIST"
        '
        'txtDuration
        '
        Me.txtDuration.AutoSize = True
        Me.txtDuration.Location = New System.Drawing.Point(15, 103)
        Me.txtDuration.Name = "txtDuration"
        Me.txtDuration.Size = New System.Drawing.Size(64, 13)
        Me.txtDuration.TabIndex = 10
        Me.txtDuration.Text = "DURATION"
        '
        'cmbGenre
        '
        Me.cmbGenre.AutoSize = True
        Me.cmbGenre.Location = New System.Drawing.Point(219, 103)
        Me.cmbGenre.Name = "cmbGenre"
        Me.cmbGenre.Size = New System.Drawing.Size(45, 13)
        Me.cmbGenre.TabIndex = 11
        Me.cmbGenre.Text = "GENRE"
        '
        'dgvTracks
        '
        Me.dgvTracks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTracks.Location = New System.Drawing.Point(53, 366)
        Me.dgvTracks.Name = "dgvTracks"
        Me.dgvTracks.Size = New System.Drawing.Size(240, 150)
        Me.dgvTracks.TabIndex = 12
        '
        'txtID
        '
        Me.txtID.Location = New System.Drawing.Point(15, 168)
        Me.txtID.Multiline = True
        Me.txtID.Name = "txtID"
        Me.txtID.Size = New System.Drawing.Size(163, 40)
        Me.txtID.TabIndex = 13
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(392, 557)
        Me.Controls.Add(Me.txtID)
        Me.Controls.Add(Me.dgvTracks)
        Me.Controls.Add(Me.cmbGenre)
        Me.Controls.Add(Me.txtDuration)
        Me.Controls.Add(Me.txtArtist)
        Me.Controls.Add(Me.txtTrack)
        Me.Controls.Add(Me.btnDeleteTrack)
        Me.Controls.Add(Me.btnLoadTrack)
        Me.Controls.Add(Me.btnUpdateTrack)
        Me.Controls.Add(Me.btnTrack)
        Me.Controls.Add(Me.TextBox3)
        Me.Controls.Add(Me.ComboBox1)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvTracks, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents ComboBox1 As ComboBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents btnTrack As Button
    Friend WithEvents btnUpdateTrack As Button
    Friend WithEvents btnLoadTrack As Button
    Friend WithEvents btnDeleteTrack As Button
    Friend WithEvents txtTrack As Label
    Friend WithEvents txtArtist As Label
    Friend WithEvents txtDuration As Label
    Friend WithEvents cmbGenre As Label
    Friend WithEvents dgvTracks As DataGridView
    Friend WithEvents txtID As TextBox
End Class
