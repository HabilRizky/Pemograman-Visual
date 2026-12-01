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
