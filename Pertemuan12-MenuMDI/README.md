# Pertemuan 12 — MenuStrip, ToolStrip, StatusStrip, & Multiple Document Interface (MDI)

Proyek ini berfokus pada pembangunan arsitektur antarmuka aplikasi desktop berskala menengah hingga enterprise pada **Windows Forms (VB.NET)** menggunakan paradigma **Multiple Document Interface (MDI)** yang dipadukan dengan navigasi terpadu: **`MenuStrip`**, **`ToolStrip`**, dan **`StatusStrip`**.

Studi kasus praktikum ini adalah **Sistem Administrasi Mahasiswa Berbasis MDI (`AdministrasiMahasiswaMdi`)** dengan fitur utama:
- **MDI Parent Container (`FrmUtamaMdi`)**: Mengatur `IsMdiContainer = True` sebagai kanvas kerja terpusat bagi seluruh jendela anak.
- **Navigasi Terpadu**:
  - `MenuStrip` dengan menu bertingkat (*File*, *Master Data*, *Jendela*, *Bantuan*), *Access Keys* (`&`), dan *ShortcutKeys* (`Ctrl+M`, `Ctrl+N`).
  - `ToolStrip` untuk tombol akses cepat ke modul data mahasiswa, pendaftaran, serta penataan layout jendela.
  - `StatusStrip` dengan `Spring = True` untuk status aktif jendela dan jam real-time berbasis `Timer`.
- **Proteksi Anti-Duplikasi Form Anak (*Singleton Child Pattern*)**: Mencegah terbukanya jendela ganda bertipe sama dengan iterasi `Me.MdiChildren`.
- **Tata Letak Jendela Otomatis (`LayoutMdi`)**: Mendukung mode *Cascade*, *Tile Horizontal*, *Tile Vertical*, *Arrange Icons*, serta *Tutup Semua*.
- **Daftar Jendela Aktif Dinamis**: Menggunakan `msUtama.MdiWindowListItem = tsmiJendela`.
- **Sinkronisasi Data Antar-Form Anak**: Data yang ditambahkan dari `FrmPendaftaran` langsung tersinkronisasi dan tampil di `FrmDataMahasiswa` melalui `ModDataMahasiswa.TabelMahasiswa`.

---

## 📁 Lokasi Proyek & File Utama
- **Folder Proyek**: `Pertemuan12-MenuMDI/`
- **File Solusi**: `AdministrasiMahasiswaMdi.slnx`
- **File Proyek**: `AdministrasiMahasiswaMdi/AdministrasiMahasiswaMdi.vbproj`
- **Form Induk MDI**: [`FrmUtamaMdi.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/FrmUtamaMdi.vb)
- **Form Anak — Data Mahasiswa**: [`FrmDataMahasiswa.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/FrmDataMahasiswa.vb)
- **Form Anak — Pendaftaran Baru**: [`FrmPendaftaran.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/FrmPendaftaran.vb)
- **Modul Data Bersama**: [`ModDataMahasiswa.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/ModDataMahasiswa.vb)
- **Titik Masuk Aplikasi**: [`Program.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/Program.vb)

---

## 🧰 Kontrol Visual yang Digunakan (`FrmUtamaMdi`)

| Nama Kontrol | Tipe Kontrol | Properti Kunci | Fungsi / Peranan |
| :--- | :--- | :--- | :--- |
| `FrmUtamaMdi` | `Form` | `IsMdiContainer: True`, `WindowState: Maximized` | Jendela induk kontainer bagi seluruh form anak |
| `msUtama` | `MenuStrip` | `MdiWindowListItem: tsmiJendela` | Bilah menu hierarkis utama dan penampil daftar jendela aktif |
| `tsmiFile` | `ToolStripMenuItem` | `Text: "&File"` | Menu operasi aplikasi (*Keluar*) |
| `tsmiMaster` | `ToolStripMenuItem` | `Text: "&Master Data"` | Menu pembuka modul *Data Mahasiswa* (`Ctrl+M`) & *Pendaftaran Baru* (`Ctrl+N`) |
| `tsmiJendela` | `ToolStripMenuItem` | `Text: "&Jendela"` | Menu pengaturan layout (*Cascade*, *Tile Horizontal*, *Tile Vertical*, *Arrange Icons*, *Tutup Semua*) |
| `tsmiBantuan` | `ToolStripMenuItem` | `Text: "&Bantuan"` | Menu informasi *Tentang Aplikasi* |
| `tsAksesCepat` | `ToolStrip` | `Dock: Top` | Toolbar pintasan cepat di bawah bilah menu |
| `ssStatus` | `StatusStrip` | `Dock: Bottom` | Bilah informasi pada sisi bawah jendela |
| `tsslStatus` | `ToolStripStatusLabel` | `Spring: True`, `TextAlign: MiddleLeft` | Menampilkan status operasi & nama form anak yang sedang aktif |
| `tsslWaktu` | `ToolStripStatusLabel` | Format `dd MMMM yyyy \| HH:mm:ss` | Penampil tanggal dan jam sistem real-time |
| `tmrJam` | `Timer` | `Interval: 1000` | Memperbarui teks jam pada `tsslWaktu` setiap 1 detik |

---

## 💻 Seluruh Kode Program (Full Code) & Penjelasan Lengkap

### 1. Full Code Form Induk MDI ([`FrmUtamaMdi.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/FrmUtamaMdi.vb))

```vb
Option Strict On

Public Class FrmUtamaMdi
    Inherits Form

    Private ReadOnly msUtama As New MenuStrip()
    Private ReadOnly tsAksesCepat As New ToolStrip()
    Private ReadOnly ssStatus As New StatusStrip()
    Public ReadOnly tsslStatus As New ToolStripStatusLabel()
    Private ReadOnly tsslWaktu As New ToolStripStatusLabel()
    Private ReadOnly tmrJam As New Timer()

    Private ReadOnly tsmiFile As New ToolStripMenuItem("&File")
    Private ReadOnly tsmiKeluar As New ToolStripMenuItem("&Keluar")
    Private ReadOnly tsmiMaster As New ToolStripMenuItem("&Master Data")
    Private ReadOnly tsmiDataMahasiswa As New ToolStripMenuItem("&Data Mahasiswa")
    Private ReadOnly tsmiPendaftaran As New ToolStripMenuItem("&Pendaftaran Baru")
    Private ReadOnly tsmiJendela As New ToolStripMenuItem("&Jendela")
    Private ReadOnly tsmiCascade As New ToolStripMenuItem("&Bertingkat (Cascade)")
    Private ReadOnly tsmiTileHorizontal As New ToolStripMenuItem("Ubin &Horizontal")
    Private ReadOnly tsmiTileVertical As New ToolStripMenuItem("Ubin &Vertikal")
    Private ReadOnly tsmiArrangeIcons As New ToolStripMenuItem("&Rapikan Ikon")
    Private ReadOnly tsmiTutupSemua As New ToolStripMenuItem("&Tutup Semua Jendela")
    Private ReadOnly tsmiBantuan As New ToolStripMenuItem("&Bantuan")
    Private ReadOnly tsmiTentang As New ToolStripMenuItem("&Tentang Aplikasi")

    Private ReadOnly tsbDataMahasiswa As New ToolStripButton("Data Mahasiswa")
    Private ReadOnly tsbPendaftaran As New ToolStripButton("Pendaftaran Baru")
    Private ReadOnly tsbCascade As New ToolStripButton("Cascade")
    Private ReadOnly tsbTileVertical As New ToolStripButton("Tile Vertikal")

    Public Sub New()
        Text = "Sistem Administrasi Mahasiswa (MDI) | Pertemuan 12"
        Font = New Font("Segoe UI", 9.5F)
        ClientSize = New Size(1024, 640)
        StartPosition = FormStartPosition.CenterScreen
        IsMdiContainer = True
        WindowState = FormWindowState.Maximized

        SiapkanMenuStrip()
        SiapkanToolStrip()
        SiapkanStatusStrip()

        Controls.Add(tsAksesCepat)
        Controls.Add(msUtama)
        Controls.Add(ssStatus)
        MainMenuStrip = msUtama

        tmrJam.Interval = 1000
        AddHandler tmrJam.Tick, AddressOf tmrJam_Tick
        AddHandler Load, AddressOf FrmUtamaMdi_Load
    End Sub

    Private Sub SiapkanMenuStrip()
        tsmiDataMahasiswa.ShortcutKeys = Keys.Control Or Keys.M
        tsmiPendaftaran.ShortcutKeys = Keys.Control Or Keys.N
        tsmiKeluar.ShortcutKeys = Keys.Alt Or Keys.F4

        tsmiFile.DropDownItems.Add(tsmiKeluar)
        tsmiMaster.DropDownItems.AddRange(New ToolStripItem() {
            tsmiDataMahasiswa,
            tsmiPendaftaran
        })
        tsmiJendela.DropDownItems.AddRange(New ToolStripItem() {
            tsmiCascade,
            tsmiTileHorizontal,
            tsmiTileVertical,
            tsmiArrangeIcons,
            New ToolStripSeparator(),
            tsmiTutupSemua
        })
        tsmiBantuan.DropDownItems.Add(tsmiTentang)

        msUtama.Items.AddRange(New ToolStripItem() {
            tsmiFile,
            tsmiMaster,
            tsmiJendela,
            tsmiBantuan
        })

        ' Menghubungkan menu "Jendela" agar otomatis mencantumkan daftar form anak yang terbuka
        msUtama.MdiWindowListItem = tsmiJendela

        AddHandler tsmiDataMahasiswa.Click, AddressOf tsmiDataMahasiswa_Click
        AddHandler tsmiPendaftaran.Click, AddressOf tsmiPendaftaran_Click
        AddHandler tsmiKeluar.Click, AddressOf tsmiKeluar_Click
        AddHandler tsmiCascade.Click, AddressOf tsmiCascade_Click
        AddHandler tsmiTileHorizontal.Click, AddressOf tsmiTileHorizontal_Click
        AddHandler tsmiTileVertical.Click, AddressOf tsmiTileVertical_Click
        AddHandler tsmiArrangeIcons.Click, AddressOf tsmiArrangeIcons_Click
        AddHandler tsmiTutupSemua.Click, AddressOf tsmiTutupSemua_Click
        AddHandler tsmiTentang.Click, AddressOf tsmiTentang_Click
    End Sub

    Private Sub SiapkanToolStrip()
        tsAksesCepat.Dock = DockStyle.Top
        tsAksesCepat.GripStyle = ToolStripGripStyle.Hidden
        tsAksesCepat.Items.AddRange(New ToolStripItem() {
            tsbDataMahasiswa,
            tsbPendaftaran,
            New ToolStripSeparator(),
            tsbCascade,
            tsbTileVertical
        })

        AddHandler tsbDataMahasiswa.Click, AddressOf tsmiDataMahasiswa_Click
        AddHandler tsbPendaftaran.Click, AddressOf tsmiPendaftaran_Click
        AddHandler tsbCascade.Click, AddressOf tsmiCascade_Click
        AddHandler tsbTileVertical.Click, AddressOf tsmiTileVertical_Click
    End Sub

    Private Sub SiapkanStatusStrip()
        ssStatus.Dock = DockStyle.Bottom
        tsslStatus.Spring = True
        tsslStatus.TextAlign = ContentAlignment.MiddleLeft
        tsslStatus.Text = "Sistem Administrasi Mahasiswa Siap Digunakan."
        tsslWaktu.Text = DateTime.Now.ToString("dd MMMM yyyy | HH:mm:ss")

        ssStatus.Items.AddRange(New ToolStripItem() {tsslStatus, tsslWaktu})
    End Sub

    Private Sub FrmUtamaMdi_Load(sender As Object, e As EventArgs)
        tmrJam.Start()
        tsslStatus.Text = "Sistem Administrasi Mahasiswa Siap Digunakan."
        tsslWaktu.Text = DateTime.Now.ToString("dd MMMM yyyy | HH:mm:ss")
    End Sub

    Private Sub tmrJam_Tick(sender As Object, e As EventArgs)
        tsslWaktu.Text = DateTime.Now.ToString("dd MMMM yyyy | HH:mm:ss")
    End Sub

    ' Membuka Form Anak dengan proteksi anti-duplikasi (Pola Singleton)
    Private Sub BukaFormAnak(Of T As {Form, New})()
        For Each child As Form In Me.MdiChildren
            If TypeOf child Is T Then
                If child.WindowState = FormWindowState.Minimized Then
                    child.WindowState = FormWindowState.Normal
                End If
                child.Activate()
                tsslStatus.Text = $"Mengaktifkan jendela: {child.Text}"
                Return
            End If
        Next

        Dim formBaru As New T()
        formBaru.MdiParent = Me
        formBaru.Show()
        tsslStatus.Text = $"Membuka jendela baru: {formBaru.Text}"
    End Sub

    Private Sub tsmiDataMahasiswa_Click(sender As Object, e As EventArgs)
        BukaFormAnak(Of FrmDataMahasiswa)()
    End Sub

    Private Sub tsmiPendaftaran_Click(sender As Object, e As EventArgs)
        BukaFormAnak(Of FrmPendaftaran)()
    End Sub

    Private Sub tsmiKeluar_Click(sender As Object, e As EventArgs)
        Dim konfirmasi As DialogResult = MessageBox.Show(
            "Apakah Anda yakin ingin menutup seluruh sistem?",
            "Konfirmasi Keluar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )

        If konfirmasi = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

    Private Sub tsmiCascade_Click(sender As Object, e As EventArgs)
        Me.LayoutMdi(MdiLayout.Cascade)
        tsslStatus.Text = "Tata letak jendela: Bertingkat (Cascade)"
    End Sub

    Private Sub tsmiTileHorizontal_Click(sender As Object, e As EventArgs)
        Me.LayoutMdi(MdiLayout.TileHorizontal)
        tsslStatus.Text = "Tata letak jendela: Ubin Horizontal"
    End Sub

    Private Sub tsmiTileVertical_Click(sender As Object, e As EventArgs)
        Me.LayoutMdi(MdiLayout.TileVertical)
        tsslStatus.Text = "Tata letak jendela: Ubin Vertikal"
    End Sub

    Private Sub tsmiArrangeIcons_Click(sender As Object, e As EventArgs)
        Me.LayoutMdi(MdiLayout.ArrangeIcons)
        tsslStatus.Text = "Tata letak jendela: Merapikan ikon"
    End Sub

    Private Sub tsmiTutupSemua_Click(sender As Object, e As EventArgs)
        For Each child As Form In Me.MdiChildren
            child.Close()
        Next
        tsslStatus.Text = "Seluruh jendela form anak telah ditutup."
    End Sub

    Private Sub tsmiTentang_Click(sender As Object, e As EventArgs)
        MessageBox.Show(
            "Sistem Administrasi Mahasiswa Berbasis MDI" & vbCrLf &
            "Praktikum Pemrograman Visual — Pertemuan 12" & vbCrLf &
            "Arsitektur: MenuStrip, ToolStrip, StatusStrip, & Multiple Document Interface.",
            "Tentang Aplikasi",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
        )
    End Sub
End Class
```

---

### 2. Full Code Form Anak — Data Mahasiswa ([`FrmDataMahasiswa.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/FrmDataMahasiswa.vb))

```vb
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
```

---

### 3. Full Code Form Anak — Pendaftaran Baru ([`FrmPendaftaran.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/FrmPendaftaran.vb))

```vb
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
```

---

### 4. Full Code Modul Data Bersama ([`ModDataMahasiswa.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/ModDataMahasiswa.vb))

```vb
Option Strict On

Public Module ModDataMahasiswa
    Private _tabel As DataTable

    Public ReadOnly Property TabelMahasiswa As DataTable
        Get
            If _tabel Is Nothing Then
                _tabel = BuatTabelAwal()
            End If
            Return _tabel
        End Get
    End Property

    Private Function BuatTabelAwal() As DataTable
        Dim dt As New DataTable("Mahasiswa")
        dt.Columns.Add("NIM", GetType(String))
        dt.Columns.Add("Nama", GetType(String))
        dt.Columns.Add("Jurusan", GetType(String))
        dt.Columns.Add("Angkatan", GetType(Integer))
        dt.Columns.Add("IPK", GetType(Decimal))

        dt.Rows.Add("241712030", "Habil Rizky Tazir", "Teknik Informatika", 2024, 3.85D)
        dt.Rows.Add("231712001", "Andi Pratama", "Teknik Informatika", 2023, 3.45D)
        dt.Rows.Add("231712002", "Sari Wulandari", "Sistem Informasi", 2023, 3.80D)
        dt.Rows.Add("221712015", "Budi Santoso", "Teknik Informatika", 2022, 3.12D)
        dt.Rows.Add("241712007", "Dimas Siregar", "Teknik Komputer", 2024, 2.95D)

        Return dt
    End Function

    Public Function NimSudahTerdaftar(nim As String) As Boolean
        For Each baris As DataRow In TabelMahasiswa.Rows
            If baris("NIM").ToString() = nim Then Return True
        Next
        Return False
    End Function
End Module
```

---

### 5. Full Code Titik Masuk Program ([`Program.vb`](file:///v:/Pemograman-Visual/Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/Program.vb))

```vb
Option Strict On

Friend Module Program
    <STAThread()>
    Friend Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New FrmUtamaMdi())
    End Sub
End Module
```

---

## 🔍 Konsep Teknis Utama & Perbandingan SDI vs MDI

### 1. Properti & Metode Inti MDI
- **`IsMdiContainer = True`**: Mengubah `FrmUtamaMdi` menjadi kontainer induk.
- **`formBaru.MdiParent = Me`**: Mengikat form anak agar selalu berada di dalam ruang klien form induk.
- **`Me.MdiChildren`**: Koleksi seluruh form anak aktif yang digunakan pada fungsi generik `BukaFormAnak(Of T As {Form, New})` untuk mencegah pembukaan jendela ganda (*Singleton Pattern*).
- **`msUtama.MdiWindowListItem = tsmiJendela`**: Secara otomatis menampilkan daftar form anak terbuka pada menu **Jendela** lengkap dengan tanda centang jendela aktif.
- **`Me.LayoutMdi(...)`**: Menata form anak secara instan (*Cascade*, *TileHorizontal*, *TileVertical*, *ArrangeIcons*).

### 2. Perbandingan SDI vs MDI

| Aspek | Single Document Interface (SDI) | Multiple Document Interface (MDI) |
| :--- | :--- | :--- |
| **Model Jendela** | Setiap form berdiri sendiri di desktop | Form anak terkurung rapi di dalam form induk |
| **Navigasi Menu** | Menu bar terpisah per jendela | Satu menu bar & toolbar terpusat mengontrol semua modul |
| **Peralihan Dokumen** | Melalui taskbar Windows / `Alt+Tab` | Melalui menu `Jendela` (`MdiWindowListItem`) atau `Ctrl+Tab` |
| **Kasus Penggunaan** | Kalkulator, dialog konfigurasi, utilitas sederhana | Sistem Informasi Akademik, ERP, Akuntansi, Administrasi |

---

## 🚀 Cara Menjalankan Proyek
1. Buka file solusi `Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi.slnx` di **Visual Studio 2022** atau jalankan lewat terminal:
   ```bash
   dotnet run --project Pertemuan12-MenuMDI/AdministrasiMahasiswaMdi/AdministrasiMahasiswaMdi.vbproj
   ```
2. Buka **Master Data → Data Mahasiswa** (`Ctrl+M`) dan **Master Data → Pendaftaran Baru** (`Ctrl+N`).
3. Uji menu **Jendela → Ubin Vertikal / Ubin Horizontal / Bertingkat (Cascade)** untuk melihat dua form berdampingan.
4. Tambahkan mahasiswa baru di form pendaftaran dan lihat data langsung muncul pada grid di form **Data Induk Mahasiswa**.
