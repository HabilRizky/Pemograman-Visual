Option Strict On
Imports System.Globalization

Public Class FrmPendaftaran
    Inherits Form

    Private ReadOnly txtNim As New TextBox()
    Private ReadOnly txtNama As New TextBox()
    Private ReadOnly cboJurusan As New ComboBox()
    Private ReadOnly txtAngkatan As New TextBox()
    Private ReadOnly txtIpk As New TextBox()
    Private ReadOnly btnSimpan As New Button()
    Private ReadOnly btnBersihkan As New Button()
    Private ReadOnly errInput As New ErrorProvider()

    Public Sub New()
        Text = "Pendaftaran Mahasiswa Baru"
        Font = New Font("Segoe UI", 9.5F)
        ClientSize = New Size(460, 310)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False

        Dim layout As New TableLayoutPanel With {
            .Dock = DockStyle.Fill,
            .ColumnCount = 2,
            .RowCount = 6,
            .Padding = New Padding(18)
        }
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 110))
        layout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))

        txtNim.Dock = DockStyle.Fill
        txtNim.MaxLength = 9
        txtNama.Dock = DockStyle.Fill
        cboJurusan.Dock = DockStyle.Fill
        cboJurusan.DropDownStyle = ComboBoxStyle.DropDownList
        cboJurusan.Items.AddRange(New Object() {
            "Teknik Informatika",
            "Sistem Informasi",
            "Teknik Komputer",
            "Manajemen Informatika"
        })
        txtAngkatan.Dock = DockStyle.Fill
        txtAngkatan.MaxLength = 4
        txtIpk.Dock = DockStyle.Fill

        layout.Controls.Add(New Label With {.Text = "NIM (9 digit)", .AutoSize = True, .Padding = New Padding(0, 6, 0, 0)}, 0, 0)
        layout.Controls.Add(txtNim, 1, 0)
        layout.Controls.Add(New Label With {.Text = "Nama", .AutoSize = True, .Padding = New Padding(0, 6, 0, 0)}, 0, 1)
        layout.Controls.Add(txtNama, 1, 1)
        layout.Controls.Add(New Label With {.Text = "Jurusan", .AutoSize = True, .Padding = New Padding(0, 6, 0, 0)}, 0, 2)
        layout.Controls.Add(cboJurusan, 1, 2)
        layout.Controls.Add(New Label With {.Text = "Angkatan", .AutoSize = True, .Padding = New Padding(0, 6, 0, 0)}, 0, 3)
        layout.Controls.Add(txtAngkatan, 1, 3)
        layout.Controls.Add(New Label With {.Text = "IPK", .AutoSize = True, .Padding = New Padding(0, 6, 0, 0)}, 0, 4)
        layout.Controls.Add(txtIpk, 1, 4)

        btnSimpan.Text = "&Simpan"
        btnSimpan.Width = 100
        btnBersihkan.Text = "&Bersihkan"
        btnBersihkan.Width = 100

        Dim pnlTombol As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(0, 8, 0, 0)}
        pnlTombol.Controls.Add(btnSimpan)
        pnlTombol.Controls.Add(btnBersihkan)
        layout.Controls.Add(pnlTombol, 1, 5)

        Controls.Add(layout)
        errInput.ContainerControl = Me

        AddHandler Activated, AddressOf FrmPendaftaran_Activated
        AddHandler btnSimpan.Click, AddressOf btnSimpan_Click
        AddHandler btnBersihkan.Click, AddressOf btnBersihkan_Click
    End Sub

    Private Sub FrmPendaftaran_Activated(sender As Object, e As EventArgs)
        If TypeOf Me.MdiParent Is FrmUtamaMdi Then
            Dim parent As FrmUtamaMdi = CType(Me.MdiParent, FrmUtamaMdi)
            parent.tsslStatus.Text = $"Jendela aktif: {Me.Text}"
        End If
    End Sub

    Private Function ValidasiInput(ByRef angkatan As Integer, ByRef ipk As Decimal) As Boolean
        errInput.Clear()
        Dim valid As Boolean = True
        Dim nim As String = txtNim.Text.Trim()

        If nim.Length <> 9 OrElse Not nim.All(AddressOf Char.IsDigit) Then
            errInput.SetError(txtNim, "NIM harus 9 digit angka.")
            valid = False
        ElseIf ModDataMahasiswa.NimSudahTerdaftar(nim) Then
            errInput.SetError(txtNim, "NIM sudah terdaftar.")
            valid = False
        End If

        If String.IsNullOrWhiteSpace(txtNama.Text) Then
            errInput.SetError(txtNama, "Nama wajib diisi.")
            valid = False
        End If

        If cboJurusan.SelectedIndex = -1 Then
            errInput.SetError(cboJurusan, "Pilih salah satu jurusan.")
            valid = False
        End If

        If Not Integer.TryParse(txtAngkatan.Text.Trim(), angkatan) OrElse angkatan < 2015 OrElse angkatan > Date.Today.Year Then
            errInput.SetError(txtAngkatan, "Angkatan harus angka 2015 s.d. tahun ini.")
            valid = False
        End If

        Dim teksIpk As String = txtIpk.Text.Trim().Replace(",", ".")
        If Not Decimal.TryParse(teksIpk, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, ipk) OrElse ipk < 0D OrElse ipk > 4D Then
            errInput.SetError(txtIpk, "IPK harus angka 0,00 s.d. 4,00.")
            valid = False
        End If

        Return valid
    End Function

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs)
        Dim angkatan As Integer
        Dim ipk As Decimal
        If Not ValidasiInput(angkatan, ipk) Then Return

        ModDataMahasiswa.TabelMahasiswa.Rows.Add(
            txtNim.Text.Trim(),
            txtNama.Text.Trim(),
            cboJurusan.Text,
            angkatan,
            ipk
        )

        If TypeOf Me.MdiParent Is FrmUtamaMdi Then
            Dim parent As FrmUtamaMdi = CType(Me.MdiParent, FrmUtamaMdi)
            parent.tsslStatus.Text = $"Mahasiswa {txtNama.Text.Trim()} berhasil ditambahkan."
        End If

        MessageBox.Show("Data mahasiswa berhasil disimpan ke daftar.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
        BersihkanForm()
    End Sub

    Private Sub btnBersihkan_Click(sender As Object, e As EventArgs)
        BersihkanForm()
    End Sub

    Private Sub BersihkanForm()
        txtNim.Clear()
        txtNama.Clear()
        cboJurusan.SelectedIndex = -1
        txtAngkatan.Clear()
        txtIpk.Clear()
        errInput.Clear()
        txtNim.Focus()
    End Sub
End Class
