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
