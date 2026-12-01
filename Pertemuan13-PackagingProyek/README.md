# Pertemuan 13 — Packaging Proyek WinForms, REST API Supabase, & Row Level Security (RLS)

Proyek ini membahas tahap akhir siklus pengembangan perangkat lunak desktop **Windows Forms (VB.NET)**, yaitu **pengemasan (*packaging*)**, **penerbitan mandiri (*self-contained publishing*)**, dan **arsitektur keamanan data terdistribusi** untuk aplikasi yang dibagikan ke pengguna akhir.

Dua pilar utama yang diimplementasikan pada studi kasus **Daftar Tugas (`DaftarTugas`)**:
1. **Keamanan Data via Supabase Auth, REST API, & Row Level Security (RLS)**:
   - Aplikasi klien tidak menyimpan *connection string* PostgreSQL maupun *secret/service_role key*.
   - Autentikasi dilakukan via HTTPS ke Supabase Auth (`/auth/v1/token?grant_type=password`) menggunakan *Publishable Key* (`sb_publishable_...`), menghasilkan *Bearer JWT Access Token*.
   - Isolasi data per pengguna ditegakkan langsung di level mesin PostgreSQL melalui **Row Level Security (RLS)** dengan prinsip *Least Privilege* (`revoke all`, `grant select`, `grant update (judul)`).
2. **Packaging & Self-Contained Deployment**:
   - Konfigurasi metadata rilis (`AssemblyName`, `Product`, `Version`, `FileVersion`, `ApplicationIcon`) di `DaftarTugas.vbproj`.
   - Penerbitan rilis mandiri (`dotnet publish -c Release -r win-x64 --self-contained`) sehingga executable dapat dijalankan langsung tanpa mewajibkan instalasi .NET Runtime di komputer pengguna.

---

## 📁 Lokasi Proyek & File Utama
- **Folder Proyek**: `Pertemuan13-PackagingProyek/`
- **Skrip SQL Database & RLS**: [`siapkan-database.sql`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/siapkan-database.sql)
- **File Solusi**: `DaftarTugas/DaftarTugas.slnx`
- **File Proyek & Metadata Packaging**: [`DaftarTugas.vbproj`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/DaftarTugas.vbproj)
- **Ikon Aplikasi**: `DaftarTugas/DaftarTugas.ico`
- **Form Utama & Entry Point**: [`FrmUtama.vb`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/FrmUtama.vb)
- **Klien REST API Supabase**: [`SupabaseApi.vb`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/SupabaseApi.vb)

---

## 🧰 Kontrol Visual yang Digunakan (`FrmUtama`)

| Nama Kontrol | Tipe Kontrol | Properti Kunci | Fungsi / Peranan |
| :--- | :--- | :--- | :--- |
| `FrmUtama` | `Form` | `Text: "Daftar Tugas"`, `Icon: ExtractAssociatedIcon` | Jendela utama dengan ikon executable tersemat |
| `txtEmail` | `TextBox` | `Dock: Fill` | Masukan alamat email akun Supabase |
| `txtPassword` | `TextBox` | `UseSystemPasswordChar: True` | Masukan kata sandi tersamar (langsung dibersihkan setelah login) |
| `btnMasuk` | `Button` | `AcceptButton` | Autentikasi ke Supabase Auth untuk memperoleh JWT token |
| `btnKeluar` | `Button` | `Text: "Keluar dari sesi"` | Menghapus token sesi dari memori dan mengunci kembali antarmuka |
| `btnMuat` | `Button` | `Text: "Muat ulang"` | Mengambil daftar tugas terbaru milik akun aktif |
| `lstTugas` | `ListBox` | `DisplayMember: "Judul"` | Menampilkan daftar tugas hasil query REST API terfilter RLS |
| `txtJudul` | `TextBox` | `MaxLength: 100` | Menyunting judul tugas yang sedang dipilih |
| `btnSimpan` | `Button` | `Text: "Simpan judul"` | Mengirim pembaruan judul via HTTP `PATCH` |
| `lblStatus` | `Label` | `Dock: Fill` | Menampilkan progres async, jumlah data, serta pesan error |

---

## 💻 Seluruh Kode Program (Full Code) & Penjelasan Lengkap

### 1. Full Code Skrip Database & RLS ([`siapkan-database.sql`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/siapkan-database.sql))

```sql
begin;

create table public.tugas_p13 (
    id uuid primary key default gen_random_uuid(),
    pemilik_id uuid not null references auth.users (id) on delete cascade,
    judul text not null check (char_length(btrim(judul)) between 1 and 100)
);

create index on public.tugas_p13 (pemilik_id);

alter table public.tugas_p13 enable row level security;

revoke all on public.tugas_p13 from public, anon, authenticated;
grant select on public.tugas_p13 to authenticated;
grant update (judul) on public.tugas_p13 to authenticated;

create policy "Baca tugas sendiri"
on public.tugas_p13 for select to authenticated
using ((select auth.uid()) = pemilik_id);

create policy "Ubah tugas sendiri"
on public.tugas_p13 for update to authenticated
using ((select auth.uid()) = pemilik_id)
with check ((select auth.uid()) = pemilik_id);

commit;
```

#### Penjelasan `siapkan-database.sql`:
- **Integritas Data**: Kolom `pemilik_id` merujuk ke `auth.users(id)` dan panjang `judul` dibatasi 1–100 karakter (`check`).
- **Least Privilege**: Seluruh izin awal dicabut (`revoke all`), lalu peran `authenticated` hanya diberi hak `select` serta `update (judul)` (tidak bisa mengubah kolom `id` maupun `pemilik_id`, serta tidak bisa `insert`/`delete` sembarangan).
- **Kebijakan RLS (`USING` vs `WITH CHECK`)**:
  - `USING ((select auth.uid()) = pemilik_id)` menyaring baris yang boleh dibaca/dipilih sebelum perubahan.
  - `WITH CHECK ((select auth.uid()) = pemilik_id)` memverifikasi data setelah diubah agar kepemilikan baris tetap milik pengguna yang login.

---

### 2. Full Code Metadata Proyek ([`DaftarTugas.vbproj`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/DaftarTugas.vbproj))

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <RootNamespace>DaftarTugas</RootNamespace>
    <OptionStrict>On</OptionStrict>
    <AssemblyName>DaftarTugas</AssemblyName>
    <Product>Daftar Tugas</Product>
    <Version>1.0.0</Version>
    <FileVersion>1.0.0.0</FileVersion>
    <IncludeSourceRevisionInInformationalVersion>false</IncludeSourceRevisionInInformationalVersion>
    <ApplicationIcon>DaftarTugas.ico</ApplicationIcon>
  </PropertyGroup>
</Project>
```

---

### 3. Full Code Klien Supabase REST API ([`SupabaseApi.vb`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/SupabaseApi.vb))

```vb
Imports System.Net
Imports System.Net.Http
Imports System.Net.Http.Headers
Imports System.Net.Http.Json
Imports System.Text.Json.Serialization

Friend NotInheritable Class SupabaseApi
    Private Const ProjectUrl As String = "https://GANTI-REF.supabase.co"
    Private Const PublishableKey As String = "sb_publishable_GANTI"
    Private Shared ReadOnly Client As New HttpClient With {.Timeout = TimeSpan.FromSeconds(20)}

    Public Shared Async Function LoginAsync(email As String, password As String) As Task(Of String)
        Using request = CreateRequest(HttpMethod.Post, "/auth/v1/token?grant_type=password")
            request.Content = JsonContent.Create(New With {.email = email, .password = password})
            Using response = Await Client.SendAsync(request)
                If response.StatusCode = HttpStatusCode.BadRequest OrElse response.StatusCode = HttpStatusCode.Unauthorized Then
                    Throw New InvalidOperationException("Login gagal. Periksa email, kata sandi, dan status konfirmasi akun.")
                End If
                response.EnsureSuccessStatusCode()
                Dim session = Await response.Content.ReadFromJsonAsync(Of LoginResponse)()
                If String.IsNullOrEmpty(session?.AccessToken) Then
                    Throw New InvalidOperationException("Token login tidak diterima.")
                End If
                Return session.AccessToken
            End Using
        End Using
    End Function

    Public Shared Async Function ListAsync(token As String) As Task(Of List(Of Tugas))
        Using request = CreateRequest(HttpMethod.Get, "/rest/v1/tugas_p13?select=id,judul&order=judul", token)
            Using response = Await Client.SendAsync(request)
                EnsureDataSuccess(response)
                Return If(Await response.Content.ReadFromJsonAsync(Of List(Of Tugas))(), New List(Of Tugas))
            End Using
        End Using
    End Function

    Public Shared Async Function UpdateAsync(token As String, id As Guid, judul As String) As Task(Of Boolean)
        Using request = CreateRequest(HttpMethod.Patch, $"/rest/v1/tugas_p13?id=eq.{id:D}&select=id,judul", token)
            request.Headers.Add("Prefer", "return=representation")
            request.Content = JsonContent.Create(New With {.judul = judul})
            Using response = Await Client.SendAsync(request)
                EnsureDataSuccess(response)
                Dim rows = Await response.Content.ReadFromJsonAsync(Of List(Of Tugas))()
                Return rows IsNot Nothing AndAlso rows.Count = 1
            End Using
        End Using
    End Function

    Private Shared Sub EnsureDataSuccess(response As HttpResponseMessage)
        If response.StatusCode = HttpStatusCode.Unauthorized Then
            Throw New InvalidOperationException("Sesi sudah tidak berlaku. Keluar dari sesi, lalu masuk kembali.")
        End If
        response.EnsureSuccessStatusCode()
    End Sub

    Private Shared Function CreateRequest(method As HttpMethod, path As String,
                                          Optional token As String = Nothing) As HttpRequestMessage
        If ProjectUrl.Contains("GANTI-REF") OrElse PublishableKey = "sb_publishable_GANTI" Then
            Throw New InvalidOperationException("Isi ProjectUrl dan PublishableKey di SupabaseApi.vb.")
        End If
        If Not PublishableKey.StartsWith("sb_publishable_", StringComparison.Ordinal) Then
            Throw New InvalidOperationException("Gunakan API key yang berawalan sb_publishable_.")
        End If
        Dim uri = New Uri(ProjectUrl.TrimEnd("/"c) & path)
        If uri.Scheme <> Uri.UriSchemeHttps Then
            Throw New InvalidOperationException("Gunakan URL Supabase dengan HTTPS.")
        End If
        Dim request As New HttpRequestMessage(method, uri)
        request.Headers.Add("apikey", PublishableKey)
        If token IsNot Nothing Then
            request.Headers.Authorization = New AuthenticationHeaderValue("Bearer", token)
        End If
        Return request
    End Function

    Private Class LoginResponse
        <JsonPropertyName("access_token")>
        Public Property AccessToken As String
    End Class
End Class

Friend Class Tugas
    Public Property Id As Guid
    Public Property Judul As String
End Class
```

#### Penjelasan `SupabaseApi.vb`:
- **Validasi Keamanan di `CreateRequest`**: Memastikan URL memakai protokol **HTTPS** dan key berawalan **`sb_publishable_`** (menolak penggunaan key rahasia server seperti `service_role` di aplikasi klien).
- **Header Otorisasi**: Setiap request data menyertakan header `apikey` dan `Authorization: Bearer <JWT>`.
- **Operasi Asynchronous (`Async/Await`)**: Seluruh panggilan jaringan berjalan secara non-blocking agar antarmuka WinForms tidak membeku (*freeze*).

---

### 4. Full Code Form Utama & Entry Point ([`FrmUtama.vb`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/FrmUtama.vb))

```vb
Imports System.Drawing
Imports System.Net.Http
Imports System.Windows.Forms

Module Program
    <STAThread>
    Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New FrmUtama())
    End Sub
End Module

Friend Class FrmUtama
    Inherits Form

    Private ReadOnly txtEmail As New TextBox With {.Dock = DockStyle.Fill}
    Private ReadOnly txtPassword As New TextBox With {.Dock = DockStyle.Fill, .UseSystemPasswordChar = True}
    Private ReadOnly txtJudul As New TextBox With {.Dock = DockStyle.Fill, .MaxLength = 100}
    Private ReadOnly lstTugas As New ListBox With {.Dock = DockStyle.Fill, .DisplayMember = NameOf(Tugas.Judul)}
    Private ReadOnly btnMasuk As New Button With {.Text = "Masuk", .AutoSize = True}
    Private ReadOnly btnKeluar As New Button With {.Text = "Keluar dari sesi", .AutoSize = True}
    Private ReadOnly btnMuat As New Button With {.Text = "Muat ulang", .AutoSize = True}
    Private ReadOnly btnSimpan As New Button With {.Text = "Simpan judul", .AutoSize = True}
    Private ReadOnly lblStatus As New Label With {.Dock = DockStyle.Fill, .TextAlign = ContentAlignment.MiddleLeft}
    Private token As String
    Private sibuk As Boolean

    Public Sub New()
        Text = "Daftar Tugas"
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
        Font = New Font("Segoe UI", 10)
        AutoScaleMode = AutoScaleMode.Font
        StartPosition = FormStartPosition.CenterScreen
        ClientSize = New Size(560, 400)
        MinimumSize = New Size(500, 410)

        Dim panel As New TableLayoutPanel With {
            .Dock = DockStyle.Fill, .ColumnCount = 2, .RowCount = 7,
            .Padding = New Padding(16)
        }
        panel.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
        panel.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        panel.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 34))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
        panel.RowStyles.Add(New RowStyle(SizeType.Absolute, 46))
        panel.Controls.Add(New Label With {.Text = "Email", .AutoSize = True}, 0, 0)
        panel.Controls.Add(txtEmail, 1, 0)
        panel.Controls.Add(New Label With {.Text = "Kata sandi", .AutoSize = True}, 0, 1)
        panel.Controls.Add(txtPassword, 1, 1)
        AddFullRow(panel, 2, Buttons(btnMasuk, btnKeluar, btnMuat))
        lstTugas.AccessibleName = "Daftar tugas"
        AddFullRow(panel, 3, lstTugas)
        panel.Controls.Add(New Label With {.Text = "Judul tugas", .AutoSize = True}, 0, 4)
        panel.Controls.Add(txtJudul, 1, 4)
        AddFullRow(panel, 5, Buttons(btnSimpan))
        AddFullRow(panel, 6, lblStatus)
        Controls.Add(panel)
        AcceptButton = btnMasuk

        AddHandler btnMasuk.Click, AddressOf Masuk
        AddHandler btnKeluar.Click, AddressOf Keluar
        AddHandler btnMuat.Click, AddressOf Muat
        AddHandler btnSimpan.Click, AddressOf Simpan
        AddHandler lstTugas.SelectedIndexChanged, AddressOf PilihTugas
        Keluar(Me, EventArgs.Empty)
    End Sub

    Private Shared Function Buttons(ParamArray controls As Button()) As FlowLayoutPanel
        Dim panel As New FlowLayoutPanel With {.Dock = DockStyle.Fill, .Margin = Padding.Empty}
        panel.Controls.AddRange(controls)
        Return panel
    End Function

    Private Shared Sub AddFullRow(panel As TableLayoutPanel, row As Integer, control As Control)
        panel.Controls.Add(control, 0, row)
        panel.SetColumnSpan(control, 2)
    End Sub

    Private Async Sub Masuk(sender As Object, e As EventArgs)
        If txtEmail.Text.Trim() = "" OrElse txtPassword.Text = "" Then
            lblStatus.Text = "Isi email dan kata sandi."
            Return
        End If
        Dim password = txtPassword.Text
        txtPassword.Clear()
        Await JalankanAsync(Async Function()
                                token = Await SupabaseApi.LoginAsync(txtEmail.Text.Trim(), password)
                                Await MuatDataAsync()
                            End Function)
    End Sub

    Private Sub Keluar(sender As Object, e As EventArgs)
        token = Nothing
        txtPassword.Clear()
        lstTugas.DataSource = Nothing
        txtJudul.Clear()
        lblStatus.Text = "Masuk untuk melihat tugas Anda."
        AturKontrol()
    End Sub

    Private Async Sub Muat(sender As Object, e As EventArgs)
        Await JalankanAsync(Function() MuatDataAsync())
    End Sub

    Private Async Function MuatDataAsync(Optional pilih As Guid = Nothing) As Task
        Dim rows = Await SupabaseApi.ListAsync(token)
        lstTugas.DataSource = rows
        Dim index = rows.FindIndex(Function(row) row.Id = pilih)
        If index >= 0 Then lstTugas.SelectedIndex = index
        lblStatus.Text = If(rows.Count = 0, "Akun ini belum memiliki tugas.", $"{rows.Count} tugas dimuat.")
    End Function

    Private Sub PilihTugas(sender As Object, e As EventArgs)
        Dim selected = TryCast(lstTugas.SelectedItem, Tugas)
        txtJudul.Text = If(selected?.Judul, "")
        AturKontrol()
    End Sub

    Private Async Sub Simpan(sender As Object, e As EventArgs)
        Dim selected = TryCast(lstTugas.SelectedItem, Tugas)
        Dim judul = txtJudul.Text.Trim()
        If selected Is Nothing OrElse judul = "" Then
            lblStatus.Text = "Pilih tugas dan isi judul baru."
            Return
        End If
        Await JalankanAsync(Async Function()
                                If Await SupabaseApi.UpdateAsync(token, selected.Id, judul) Then
                                    Await MuatDataAsync(selected.Id)
                                    lblStatus.Text = "Judul berhasil disimpan."
                                Else
                                    lblStatus.Text = "Tidak ada data yang diubah. Muat ulang daftar tugas."
                                End If
                            End Function)
    End Sub

    Private Async Function JalankanAsync(kegiatan As Func(Of Task)) As Task
        sibuk = True
        lblStatus.Text = "Memproses permintaan..."
        AturKontrol()
        Try
            Await kegiatan()
        Catch ex As InvalidOperationException
            lblStatus.Text = ex.Message
        Catch ex As HttpRequestException
            lblStatus.Text = If(ex.StatusCode.HasValue,
                                $"Permintaan ditolak (HTTP {CInt(ex.StatusCode.GetValueOrDefault())}).",
                                "Supabase tidak dapat dijangkau. Periksa koneksi internet.")
        Catch ex As OperationCanceledException
            lblStatus.Text = "Waktu permintaan habis. Coba lagi."
        Catch ex As System.Text.Json.JsonException
            lblStatus.Text = "Format respons server tidak sesuai."
        Finally
            sibuk = False
            AturKontrol()
        End Try
    End Function

    Private Sub AturKontrol()
        Dim masuk = token IsNot Nothing
        txtEmail.Enabled = Not sibuk AndAlso Not masuk
        txtPassword.Enabled = txtEmail.Enabled
        btnMasuk.Enabled = txtEmail.Enabled
        btnKeluar.Enabled = Not sibuk AndAlso masuk
        btnMuat.Enabled = btnKeluar.Enabled
        lstTugas.Enabled = btnKeluar.Enabled
        btnSimpan.Enabled = btnKeluar.Enabled AndAlso lstTugas.SelectedItem IsNot Nothing
        txtJudul.Enabled = btnSimpan.Enabled
    End Sub
End Class
```

---

## 🔍 Perbandingan Metode Deployment (.NET Publish)

| Parameter | Framework-Dependent | Self-Contained Deployment (Rekomendasi) |
| :--- | :--- | :--- |
| **Ketergantungan Klien** | Memerlukan .NET Runtime terpasang di komputer pengguna | Mandiri (*Plug and Play*), tidak perlu instal .NET |
| **Ukuran Paket Rilis** | Kecil (hanya berkas aplikasi & pustaka lokal) | Lebih besar (~60–80 MB karena menyertakan .NET Runtime) |
| **Stabilitas Versi** | Bergantung pada versi runtime komputer klien | Konsisten & terisolasi pada runtime yang diuji |
| **Target Arsitektur** | Portabel lintas arsitektur | Spesifik arsitektur (contoh: `win-x64`) |

---

## 🚀 Cara Menjalankan & Mem-publish Proyek
1. Jalankan skrip [`siapkan-database.sql`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/siapkan-database.sql) pada **SQL Editor** Supabase Anda dan buat akun uji di menu **Authentication → Users**.
2. Isi `ProjectUrl` dan `PublishableKey` (`sb_publishable_...`) di [`SupabaseApi.vb`](file:///v:/Pemograman-Visual/Pertemuan13-PackagingProyek/DaftarTugas/SupabaseApi.vb).
3. Jalankan aplikasi secara lokal:
   ```bash
   dotnet run --project Pertemuan13-PackagingProyek/DaftarTugas/DaftarTugas.vbproj
   ```
4. Untuk menerbitkan paket rilis mandiri (*Self-Contained `win-x64`*):
   ```bash
   dotnet publish Pertemuan13-PackagingProyek/DaftarTugas/DaftarTugas.vbproj -c Release -r win-x64 --self-contained true
   ```
5. Sebelum mendistribusikan folder hasil publish (`.zip`), pastikan tidak ada file `appsettings.json` berisi kredensial PostgreSQL maupun kunci `service_role` yang ikut terbawa.
