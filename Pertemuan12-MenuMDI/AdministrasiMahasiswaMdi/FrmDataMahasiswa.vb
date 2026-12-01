Option Strict On

Public Class FrmDataMahasiswa
    Inherits Form

    Private ReadOnly txtCari As New TextBox()
    Private ReadOnly dgvMahasiswa As New DataGridView()
    Private ReadOnly lblJumlah As New Label()
    Private ReadOnly bsMahasiswa As New BindingSource()

    Public Sub New()
        Text = "Data Induk Mahasiswa"
        Font = New Font("Segoe UI", 9.5F)
        ClientSize = New Size(680, 420)
        StartPosition = FormStartPosition.Manual

        Dim pnlAtas As New Panel With {.Dock = DockStyle.Top, .Height = 46, .Padding = New Padding(10)}
        Dim lblCari As New Label With {.Text = "Cari Nama / NIM:", .AutoSize = True, .Location = New Point(12, 13)}
        txtCari.Location = New Point(130, 10)
        txtCari.Width = 260
        pnlAtas.Controls.Add(lblCari)
        pnlAtas.Controls.Add(txtCari)

        dgvMahasiswa.Dock = DockStyle.Fill
        dgvMahasiswa.ReadOnly = True
        dgvMahasiswa.AllowUserToAddRows = False
        dgvMahasiswa.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvMahasiswa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

        lblJumlah.Dock = DockStyle.Bottom
        lblJumlah.Height = 28
        lblJumlah.Padding = New Padding(10, 4, 10, 4)

        Controls.Add(dgvMahasiswa)
        Controls.Add(pnlAtas)
        Controls.Add(lblJumlah)

        AddHandler Load, AddressOf FrmDataMahasiswa_Load
        AddHandler Activated, AddressOf FrmDataMahasiswa_Activated
        AddHandler txtCari.TextChanged, AddressOf txtCari_TextChanged
    End Sub

    Private Sub FrmDataMahasiswa_Load(sender As Object, e As EventArgs)
        bsMahasiswa.DataSource = ModDataMahasiswa.TabelMahasiswa
        dgvMahasiswa.DataSource = bsMahasiswa
        If dgvMahasiswa.Columns.Contains("IPK") Then
            dgvMahasiswa.Columns("IPK").DefaultCellStyle.Format = "N2"
            dgvMahasiswa.Columns("IPK").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End If
        If dgvMahasiswa.Columns.Contains("Angkatan") Then
            dgvMahasiswa.Columns("Angkatan").DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        End If
        PerbaruiJumlah()
    End Sub

    Private Sub FrmDataMahasiswa_Activated(sender As Object, e As EventArgs)
        PerbaruiJumlah()
        If TypeOf Me.MdiParent Is FrmUtamaMdi Then
            Dim parent As FrmUtamaMdi = CType(Me.MdiParent, FrmUtamaMdi)
            parent.tsslStatus.Text = $"Jendela aktif: {Me.Text} ({bsMahasiswa.Count} data)"
        End If
    End Sub

    Private Sub txtCari_TextChanged(sender As Object, e As EventArgs)
        Dim kata As String = txtCari.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]")
        If kata = "" Then
            bsMahasiswa.RemoveFilter()
        Else
            bsMahasiswa.Filter = $"Nama LIKE '%{kata}%' OR NIM LIKE '%{kata}%'"
        End If
        PerbaruiJumlah()
    End Sub

    Private Sub PerbaruiJumlah()
        lblJumlah.Text = $"Menampilkan {bsMahasiswa.Count} dari {ModDataMahasiswa.TabelMahasiswa.Rows.Count} mahasiswa"
    End Sub
End Class
