# Pertemuan 11 — Integrasi Windows API (Win32 P/Invoke) & Global Hotkey

Proyek ini mendemonstrasikan integrasi tingkat lanjut antara aplikasi desktop **Windows Forms (VB.NET)** dengan subsistem inti sistem operasi Windows melalui **Windows API (Win32 API)** menggunakan mekanisme *Platform Invoke* (**P/Invoke**) pada pustaka `kernel32.dll` dan `user32.dll`.

Studi kasus praktikum ini adalah aplikasi **Asisten Presentasi / Presenter Timer (`DemoWindowsApi`)** yang mencakup:
- **Pengukuran Waktu Bebas Drift**: Menggunakan `GetTickCount64` (`kernel32.dll`) agar hitungan mundur tidak bergeser akibat antrean UI.
- **Global Hotkey Sistem**: Menggunakan `RegisterHotKey` & `UnregisterHotKey` (`user32.dll`) dan mencegat pesan sistem `WM_HOTKEY` melalui override `WndProc` sehingga pintasan `Ctrl+Alt+F9` (Mulai/Jeda) dan `Ctrl+Alt+F10` (Ulangi) tetap bekerja meskipun jendela tidak sedang fokus.
- **Z-Order Pinning (*Always on Top*)**: Menggunakan `SetWindowPos` (`user32.dll`) dengan handle `HWND_TOPMOST` / `HWND_NOTOPMOST`.
- **Notifikasi Audio Sistem**: Memutar nada bawaan Windows melalui `MessageBeep` (`user32.dll`) saat waktu presentasi habis.
- **Mode Ringkas (*Compact Mode*)**: Mengubah ukuran jendela secara dinamis agar nyaman melayang di atas slide presentasi.

---

## 📁 Lokasi Proyek & File Utama
- **Folder Proyek**: `Pertemuan11-WindowsAPI/DemoWindowsApi/`
- **File Solusi**: `DemoWindowsApi.sln`
- **File Proyek**: `DemoWindowsApi.vbproj`
- **Modul Deklarasi Windows API**: [`ModWindowsApi.vb`](file:///v:/Pemograman-Visual/Pertemuan11-WindowsAPI/DemoWindowsApi/ModWindowsApi.vb)
- **Form Utama Presenter Timer**: [`FrmDemoApi.vb`](file:///v:/Pemograman-Visual/Pertemuan11-WindowsAPI/DemoWindowsApi/FrmDemoApi.vb)
- **Titik Masuk Aplikasi**: [`Program.vb`](file:///v:/Pemograman-Visual/Pertemuan11-WindowsAPI/DemoWindowsApi/Program.vb)

---

## 🧰 Kontrol Visual yang Digunakan (`FrmDemoApi`)

| Nama Kontrol | Tipe Kontrol | Fungsi / Peranan |
| :--- | :--- | :--- |
| `pnlTimer` | `Panel` | Kontainer utama penampil jam timer (`BackColor: #17324D`, berubah merah kecokelatan saat waktu habis) |
| `lblTahap` | `Label` | Menampilkan fase berjalan (*Timer presentasi*, *Presentasi berlangsung*, *Dijeda*, *Waktu habis*) |
| `lblSisa` | `Label` | Jam digital besar berformat `MM:SS` (`Segoe UI, 58pt, Bold`) |
| `lblKeterangan` | `Label` | Petunjuk singkat aksi yang sesuai dengan fase timer |
| `btnMulai` | `Button` | Kendali siklus timer (*Mulai presentasi*, *Jeda*, *Lanjutkan*, *Mulai lagi*) |
| `btnUlangi` | `Button` | Mereset timer ke durasi awal dan mengaktifkan kembali pengaturan durasi |
| `chkTeratas` | `CheckBox` | Mengaktifkan/menonaktifkan status *Always on Top* via `SetWindowPos` |
| `btnRingkas` | `Button` | Beralih antara Mode Ringkas (*floating widget*) dan Mode Pengaturan Lengkap |
| `pnlPengaturan` | `Panel` | Panel pengaturan durasi, opsi bunyi, dan informasi shortcut |
| `nudMenit` / `nudDetik` | `NumericUpDown` | Pengatur durasi presentasi (0–180 menit, 0–59 detik) |
| `chkBunyi` | `CheckBox` | Opsi memutar nada sistem via `MessageBeep` saat waktu habis |
| `lblShortcut` | `Label` | Menampilkan status registrasi global hotkey (`Ctrl+Alt+F9`, `Ctrl+Alt+F10`) |
| `lblStatus` | `Label` | Menampilkan status operasional serta kode error Windows (`Marshal.GetLastPInvokeError`) bila gagal |
| `tmrHitung` | `Timer` | Pemicu pembaruan tampilan sisa waktu secara berkala |

---

## 💻 Seluruh Kode Program (Full Code) & Penjelasan Lengkap

### 1. Full Code Modul Windows API ([`ModWindowsApi.vb`](file:///v:/Pemograman-Visual/Pertemuan11-WindowsAPI/DemoWindowsApi/ModWindowsApi.vb))

```vb
Option Strict On
Imports System.Runtime.InteropServices

Public Module ModWindowsApi
    Public Const MB_ICONINFORMATION As UInteger = &H40UI
    Public Const WM_HOTKEY As Integer = &H312
    Public Const ID_MULAI As Integer = 1
    Public Const ID_ULANGI As Integer = 2
    Public Const MOD_CONTROL As UInteger = &H2UI
    Public Const MOD_ALT As UInteger = &H1UI
    Public Const MOD_NOREPEAT As UInteger = &H4000UI
    Public Const VK_F9 As UInteger = &H78UI
    Public Const VK_F10 As UInteger = &H79UI
    Public Const SWP_NOSIZE As UInteger = &H1UI
    Public Const SWP_NOMOVE As UInteger = &H2UI
    Public Const SWP_NOACTIVATE As UInteger = &H10UI
    Public ReadOnly HWND_TOPMOST As New IntPtr(-1)
    Public ReadOnly HWND_NOTOPMOST As New IntPtr(-2)

    Public Declare Function GetTickCount64 Lib "kernel32.dll" () As ULong

    Public Declare Function MessageBeep Lib "user32.dll" (
        uType As UInteger) As Boolean

    <DllImport("user32.dll", ExactSpelling:=True, SetLastError:=True)>
    Public Function SetWindowPos(hWnd As IntPtr, hWndInsertAfter As IntPtr,
        x As Integer, y As Integer, cx As Integer, cy As Integer,
        uFlags As UInteger) As Boolean
    End Function

    <DllImport("user32.dll", ExactSpelling:=True, SetLastError:=True)>
    Public Function RegisterHotKey(hWnd As IntPtr, id As Integer,
        fsModifiers As UInteger, vk As UInteger) As Boolean
    End Function

    <DllImport("user32.dll", ExactSpelling:=True, SetLastError:=True)>
    Public Function UnregisterHotKey(hWnd As IntPtr, id As Integer) As Boolean
    End Function

    Public Function HitungSisa(durasi As ULong, terpakai As ULong) As ULong
        If terpakai >= durasi Then Return 0UL
        Return durasi - terpakai
    End Function

    Public Function FormatSisa(milidetik As ULong) As String
        Dim detik As ULong = milidetik \ 1000UL
        If milidetik Mod 1000UL > 0UL Then detik += 1UL
        Return $"{detik \ 60UL:00}:{detik Mod 60UL:00}"
    End Function
End Module
```

#### Penjelasan `ModWindowsApi.vb`:
- **Dua Gaya Deklarasi P/Invoke**:
  - Sintaks klasik VB (`Declare Function ... Lib "kernel32.dll"`) dipakai untuk `GetTickCount64` dan `MessageBeep`.
  - Atribut modern `<DllImport("user32.dll", ExactSpelling:=True, SetLastError:=True)>` dipakai untuk `SetWindowPos`, `RegisterHotKey`, dan `UnregisterHotKey`. Flag `SetLastError:=True` memungkinkan pembacaan kode error Win32 lewat `Marshal.GetLastPInvokeError()`.
- **Konstanta Win32 (`WinUser.h`)**:
  - `WM_HOTKEY = &H312`: Kode pesan Windows saat global hotkey ditekan.
  - `MOD_CONTROL`, `MOD_ALT`, `MOD_NOREPEAT`: Flag tombol kombinasi (`Ctrl + Alt`) tanpa pengulangan beruntun saat ditahan.
  - `VK_F9` (`&H78`) & `VK_F10` (`&H79`): Virtual-Key codes tombol fungsi F9 dan F10.
  - `HWND_TOPMOST (-1)` & `HWND_NOTOPMOST (-2)`: Target z-order jendela pada `SetWindowPos`.
- **Helper Waktu**: `HitungSisa` menghitung selisih aman tanpa underflow pada tipe `ULong`, sedangkan `FormatSisa` membulatkan milidetik ke atas ke format `MM:SS`.

---

### 2. Full Code Form Utama ([`FrmDemoApi.vb`](file:///v:/Pemograman-Visual/Pertemuan11-WindowsAPI/DemoWindowsApi/FrmDemoApi.vb))

```vb
Option Strict On
Imports System.Runtime.InteropServices

Partial Class FrmDemoApi
    Private durasi As ULong
    Private terpakai As ULong
    Private mulaiTick As ULong
    Private berjalan As Boolean
    Private selesai As Boolean
    Private ringkas As Boolean
    Private mengubahPin As Boolean
    Private handleShortcut As IntPtr
    Private shortcutMulai As Boolean
    Private shortcutUlangi As Boolean
    Private ukuranLengkap As Size

    Private Sub FrmDemoApi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ukuranLengkap = Me.ClientSize
        UlangiTimer()
    End Sub

    Private Sub FrmDemoApi_HandleCreated(sender As Object, e As EventArgs) Handles MyBase.HandleCreated
        handleShortcut = Me.Handle
        Dim modifier As UInteger = MOD_CONTROL Or MOD_ALT Or MOD_NOREPEAT
        shortcutMulai = RegisterHotKey(handleShortcut, ID_MULAI, modifier, VK_F9)
        shortcutUlangi = RegisterHotKey(handleShortcut, ID_ULANGI, modifier, VK_F10)
        Dim mulai As String = If(shortcutMulai, "Ctrl+Alt+F9: mulai/jeda", "Shortcut mulai tidak tersedia")
        Dim ulang As String = If(shortcutUlangi, "Ctrl+Alt+F10: ulangi", "Shortcut ulangi tidak tersedia")
        lblShortcut.Text = mulai & vbCrLf & ulang & ". Tombol tetap dapat digunakan."
        If chkTeratas.Checked Then chkTeratas_CheckedChanged(Me, EventArgs.Empty)
    End Sub

    Private Sub FrmDemoApi_HandleDestroyed(sender As Object, e As EventArgs) Handles MyBase.HandleDestroyed
        If shortcutMulai Then UnregisterHotKey(handleShortcut, ID_MULAI)
        If shortcutUlangi Then UnregisterHotKey(handleShortcut, ID_ULANGI)
        shortcutMulai = False
        shortcutUlangi = False
        handleShortcut = IntPtr.Zero
    End Sub

    Protected Overrides Sub WndProc(ByRef m As Message)
        If m.Msg = WM_HOTKEY Then
            If m.WParam.ToInt32() = ID_MULAI AndAlso shortcutMulai Then MulaiAtauJeda()
            If m.WParam.ToInt32() = ID_ULANGI AndAlso shortcutUlangi Then UlangiTimer()
        End If
        MyBase.WndProc(m)
    End Sub

    Private Sub btnMulai_Click(sender As Object, e As EventArgs) Handles btnMulai.Click
        MulaiAtauJeda()
    End Sub

    Private Sub btnUlangi_Click(sender As Object, e As EventArgs) Handles btnUlangi.Click
        UlangiTimer()
    End Sub

    Private Sub MulaiAtauJeda()
        If berjalan Then
            PerbaruiHitungan()
            If selesai Then Return
            terpakai += GetTickCount64() - mulaiTick
            berjalan = False
            tmrHitung.Stop()
            btnMulai.Text = "&Lanjutkan"
            lblTahap.Text = "Dijeda"
            lblKeterangan.Text = "Waktu berhenti sampai Anda melanjutkan."
            lblStatus.Text = "Timer dijeda. Durasi dapat diubah setelah memilih Ulangi."
            Return
        End If
        If selesai Then UlangiTimer()
        If durasi = 0UL Then
            lblStatus.Text = "Isi durasi lebih dari 0 detik sebelum mulai."
            nudDetik.Focus()
            Return
        End If
        mulaiTick = GetTickCount64()
        berjalan = True
        nudMenit.Enabled = False
        nudDetik.Enabled = False
        btnMulai.Text = "&Jeda"
        lblTahap.Text = "Presentasi berlangsung"
        lblKeterangan.Text = "Sisa waktu presentasi Anda"
        lblStatus.Text = "Timer berjalan. Anda dapat berpindah ke aplikasi slide."
        tmrHitung.Start()
    End Sub

    Private Sub UlangiTimer()
        tmrHitung.Stop()
        berjalan = False
        selesai = False
        terpakai = 0UL
        durasi = CULng(nudMenit.Value * 60D + nudDetik.Value) * 1000UL
        nudMenit.Enabled = True
        nudDetik.Enabled = True
        btnMulai.Text = "&Mulai presentasi"
        lblTahap.Text = "Timer presentasi"
        lblSisa.Text = FormatSisa(durasi)
        lblKeterangan.Text = "Atur durasi, lalu mulai ketika Anda siap."
        pnlTimer.BackColor = Color.FromArgb(23, 50, 77)
        lblStatus.Text = "Timer siap. Aktifkan Tetap di atas agar terlihat saat berganti aplikasi."
    End Sub

    Private Sub Durasi_ValueChanged(sender As Object, e As EventArgs) Handles nudMenit.ValueChanged, nudDetik.ValueChanged
        If Not berjalan AndAlso nudMenit.Enabled Then UlangiTimer()
    End Sub

    Private Sub tmrHitung_Tick(sender As Object, e As EventArgs) Handles tmrHitung.Tick
        PerbaruiHitungan()
    End Sub

    Private Sub PerbaruiHitungan()
        If Not berjalan Then Return
        Dim elapsed As ULong = terpakai + GetTickCount64() - mulaiTick
        Dim sisa As ULong = HitungSisa(durasi, elapsed)
        lblSisa.Text = FormatSisa(sisa)
        If sisa = 0UL Then WaktuHabis()
    End Sub

    Private Sub WaktuHabis()
        tmrHitung.Stop()
        berjalan = False
        selesai = True
        lblTahap.Text = "Waktu habis"
        lblKeterangan.Text = "Akhiri presentasi dan masuk ke tanya jawab."
        pnlTimer.BackColor = Color.FromArgb(133, 52, 21)
        btnMulai.Text = "&Mulai lagi"
        lblStatus.Text = "Durasi selesai. Pilih Ulangi untuk mengatur sesi berikutnya."
        If chkBunyi.Checked Then
            If Not MessageBeep(MB_ICONINFORMATION) Then
                lblStatus.Text = "Waktu habis. Bunyi tidak dapat diputar; penanda visual tetap aktif."
            End If
        End If
    End Sub

    Private Sub chkTeratas_CheckedChanged(sender As Object, e As EventArgs) Handles chkTeratas.CheckedChanged
        If mengubahPin Then Return
        Dim posisi As IntPtr = If(chkTeratas.Checked, HWND_TOPMOST, HWND_NOTOPMOST)
        Dim flags As UInteger = SWP_NOMOVE Or SWP_NOSIZE Or SWP_NOACTIVATE
        If SetWindowPos(Me.Handle, posisi, 0, 0, 0, 0, flags) Then
            lblStatus.Text = If(chkTeratas.Checked, "Timer tetap di atas jendela biasa. Gunakan Mode ringkas saat presentasi.", "Jendela kembali mengikuti urutan aplikasi biasa.")
        Else
            Dim kode As Integer = Marshal.GetLastPInvokeError()
            mengubahPin = True
            chkTeratas.Checked = Not chkTeratas.Checked
            mengubahPin = False
            lblStatus.Text = $"Posisi jendela tidak dapat diubah. Kode Windows: {kode}."
        End If
    End Sub

    Private Sub btnRingkas_Click(sender As Object, e As EventArgs) Handles btnRingkas.Click
        If Not ringkas Then ukuranLengkap = Me.ClientSize
        ringkas = Not ringkas
        pnlPengaturan.Visible = Not ringkas
        btnRingkas.Text = If(ringkas, "&Pengaturan", "Mode &ringkas")
        Dim bingkai As New Size(Me.Width - Me.ClientSize.Width, Me.Height - Me.ClientSize.Height)
        Dim tinggi As Integer = If(ringkas, pnlPengaturan.Top + lblStatus.Height + 24, ukuranLengkap.Height)
        Me.MinimumSize = New Size(ukuranLengkap.Width + bingkai.Width, tinggi + bingkai.Height)
        Me.ClientSize = New Size(ukuranLengkap.Width, tinggi)
    End Sub
End Class
```

#### Penjelasan Logika `FrmDemoApi.vb`:
1. **Siklus Hidup Handle (`HandleCreated` & `HandleDestroyed`)**:
   - Registrasi hotkey global wajib dilakukan setelah handle jendela (`Me.Handle`) tersedia di `HandleCreated`, lalu dibersihkan kembali melalui `UnregisterHotKey` pada `HandleDestroyed` agar resource OS tidak bocor.
2. **Intersepsi Pesan Windows (`WndProc`)**:
   - Meng-override `WndProc` untuk mendeteksi `m.Msg = WM_HOTKEY`. Parameter `m.WParam` diperiksa apakah cocok dengan `ID_MULAI` atau `ID_ULANGI`, lalu memanggil `MulaiAtauJeda()` atau `UlangiTimer()`.
3. **Perhitungan Waktu Bebas Drift (`PerbaruiHitungan`)**:
   - Durasi terpakai dihitung melalui rumus $\text{elapsed} = \text{terpakai} + (\text{GetTickCount64}() - \text{mulaiTick})$, sehingga akurasi tidak bergantung pada kestabilan interval tick UI `Timer`.
4. **Always on Top (`chkTeratas_CheckedChanged`)**:
   - Memanggil `SetWindowPos` dengan flag `SWP_NOMOVE Or SWP_NOSIZE Or SWP_NOACTIVATE` agar jendela tetap di atas tanpa memindahkan posisi, mengubah ukuran, atau mencuri fokus keyboard.
5. **Mode Ringkas (`btnRingkas_Click`)**:
   - Menyembunyikan `pnlPengaturan` dan memperkecil `ClientSize` & `MinimumSize` form secara dinamis.

---

### 3. Full Code Titik Masuk Program ([`Program.vb`](file:///v:/Pemograman-Visual/Pertemuan11-WindowsAPI/DemoWindowsApi/Program.vb))

```vb
Option Strict On

Friend Module Program
    <STAThread()>
    Friend Sub Main()
        Application.SetHighDpiMode(HighDpiMode.SystemAware)
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        Application.Run(New FrmDemoApi())
    End Sub
End Module
```

---

## 🔍 Ringkasan Fungsi Windows API yang Digunakan

| Fungsi Windows API | Library DLL | Nilai Balik | Fungsi & Kegunaan |
| :--- | :--- | :--- | :--- |
| **`GetTickCount64`** | `kernel32.dll` | `ULong` | Mengambil milidetik sejak Windows menyala untuk perhitungan durasi presisi tinggi bebas drift |
| **`SetWindowPos`** | `user32.dll` | `Boolean` | Mengatur posisi z-order jendela (*Always on Top* via `HWND_TOPMOST`) |
| **`RegisterHotKey`** | `user32.dll` | `Boolean` | Mendaftarkan kombinasi shortcut global tingkat sistem operasi (`Ctrl+Alt+F9` & `Ctrl+Alt+F10`) |
| **`UnregisterHotKey`** | `user32.dll` | `Boolean` | Melepaskan pendaftaran shortcut global saat jendela ditutup |
| **`MessageBeep`** | `user32.dll` | `Boolean` | Memainkan nada peringatan standar bawaan Windows |

---

## 🚀 Cara Menjalankan Proyek
1. Buka file solusi `Pertemuan11-WindowsAPI/DemoWindowsApi/DemoWindowsApi.sln` di **Visual Studio 2022** atau jalankan lewat terminal:
   ```bash
   dotnet run --project Pertemuan11-WindowsAPI/DemoWindowsApi/DemoWindowsApi.vbproj
   ```
2. Atur durasi menit dan detik presentasi, lalu klik **Mulai presentasi** (atau tekan `Ctrl+Alt+F9`).
3. Centang **Tetap di atas aplikasi lain** dan klik **Mode ringkas** untuk melihat jendela timer melayang di atas aplikasi lain.
4. Tekan `Ctrl+Alt+F10` dari jendela mana saja untuk mengulang timer.
