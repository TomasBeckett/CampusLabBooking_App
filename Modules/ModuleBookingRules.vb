Imports System.Windows.Forms

Module ModuleBookingRules
    ' ============================================
    ' ATURAN OPERASIONAL BOOKING LAB
    ' Booking dilakukan PER SESI (mengikuti jadwal kuliah UKDW).
    ' Jeda antar-sesi (mis. 10:20 - 10:30) otomatis menjadi waktu pembersihan lab.
    ' ============================================

    ' Jam operasional UKDW (Lab Agape - Fakultas Teknologi Informasi)
    Public Const JAM_BUKA_UKDW As String = "07:00"
    Public Const JAM_TUTUP_UKDW As String = "21:00"

    ' Booking paling cepat: minimal 60 menit dari sekarang
    Public Const LEAD_TIME_MINUTES As Integer = 60

    ' Pembatalan paling mepet: minimal 120 menit (2 jam) sebelum jam mulai
    Public Const CANCEL_CUTOFF_MINUTES As Integer = 120

    ' Durasi booking minimum (menit)
    Public Const DURASI_MIN_MINUTES As Integer = 30

    ' ============================================
    ' Representasi satu sesi perkuliahan/booking.
    ' ToString dipakai langsung sebagai teks tampilan di ComboBox.
    ' ============================================
    Public Class SesiInfo
        Public Property Nomor As Integer
        Public Property JamMulai As String
        Public Property JamSelesai As String

        Public Sub New(nomor As Integer, jamMulai As String, jamSelesai As String)
            Me.Nomor = nomor
            Me.JamMulai = jamMulai
            Me.JamSelesai = jamSelesai
        End Sub

        Public Overrides Function ToString() As String
            Return $"Sesi {Nomor} ({JamMulai} - {JamSelesai})"
        End Function
    End Class

    ' ============================================
    ' Daftar sesi berdasarkan HARI dari tanggal yang dipilih.
    '   - Senin            : sesi mulai 08:30
    '   - Selasa s/d Jumat : sesi mulai 07:30
    '   - Sabtu & Minggu   : lab tutup (tidak ada sesi)
    ' ============================================
    Public Function GetSesiHari(tanggal As Date) As List(Of SesiInfo)
        Dim daftar As New List(Of SesiInfo)

        Select Case tanggal.DayOfWeek
            Case DayOfWeek.Monday
                daftar.Add(New SesiInfo(1, "08:30", "11:20"))
                daftar.Add(New SesiInfo(2, "11:30", "14:20"))
                daftar.Add(New SesiInfo(3, "14:30", "17:20"))
                daftar.Add(New SesiInfo(4, "17:30", "20:20"))

            Case DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday
                daftar.Add(New SesiInfo(1, "07:30", "10:20"))
                daftar.Add(New SesiInfo(2, "10:30", "13:20"))
                daftar.Add(New SesiInfo(3, "13:30", "16:20"))
                daftar.Add(New SesiInfo(4, "16:30", "19:20"))

            Case Else
                ' Sabtu / Minggu → lab tutup, daftar dibiarkan kosong
        End Select

        Return daftar
    End Function

    ' ============================================
    ' Daftar semua jam mulai sesi sepanjang minggu (terurut, tanpa duplikat).
    ' Dipakai laporan statistik agar label jam mengikuti format sesi saat ini
    ' (07:30, 08:30, 10:30, ...) dan bukan jam bulat.
    ' ============================================
    Public Function GetSemuaJamMulaiSesi() As List(Of String)
        Dim hasil As New List(Of String)
        ' 1 Jan 2024 = Senin (jadwal khusus), 2 Jan 2024 = Selasa (mewakili Selasa-Jumat)
        For Each h As Date In {New Date(2024, 1, 1), New Date(2024, 1, 2)}
            For Each s As SesiInfo In GetSesiHari(h)
                If Not hasil.Contains(s.JamMulai) Then hasil.Add(s.JamMulai)
            Next
        Next
        hasil.Sort()
        Return hasil
    End Function

    ' ============================================
    ' Isi ComboBox dengan sesi yang berlaku pada tanggal tertentu.
    ' Mengembalikan jumlah sesi yang tersedia (0 = lab tutup pada hari itu).
    ' ============================================
    Public Function IsiSesiComboBox(cbo As ComboBox, tanggal As Date) As Integer
        cbo.Items.Clear()
        Dim daftar As List(Of SesiInfo) = GetSesiHari(tanggal)
        For Each s As SesiInfo In daftar
            cbo.Items.Add(s)
        Next
        If cbo.Items.Count > 0 Then cbo.SelectedIndex = 0
        Return cbo.Items.Count
    End Function

    ' ============================================
    ' Parse "HH:mm" → TimeSpan, balikan TimeSpan.Zero jika gagal
    ' ============================================
    Public Function ParseJam(jam As String) As TimeSpan
        Dim ts As TimeSpan
        If TimeSpan.TryParse(jam, ts) Then
            Return ts
        End If
        Return TimeSpan.Zero
    End Function

    ' ============================================
    ' Validasi jam masuk & jam keluar (mis. dari sesi terpilih),
    ' termasuk batas jam UKDW dan durasi minimum.
    ' Mengembalikan True jika valid; jika tidak menampilkan pesan.
    ' ============================================
    Public Function ValidateJamRange(jamMasuk As String, jamKeluar As String) As Boolean
        Dim tsBuka As TimeSpan = ParseJam(JAM_BUKA_UKDW)
        Dim tsTutup As TimeSpan = ParseJam(JAM_TUTUP_UKDW)
        Dim tsMasuk As TimeSpan = ParseJam(jamMasuk)
        Dim tsKeluar As TimeSpan = ParseJam(jamKeluar)

        If tsMasuk < tsBuka OrElse tsKeluar > tsTutup Then
            MessageBox.Show(
                $"Jam booking di luar jam operasional UKDW ({JAM_BUKA_UKDW} - {JAM_TUTUP_UKDW}).",
                "Validasi Jam", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If tsKeluar <= tsMasuk Then
            MessageBox.Show("Jam keluar harus lebih besar dari jam masuk!",
                            "Validasi Jam", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim durasi As Double = (tsKeluar - tsMasuk).TotalMinutes
        If durasi < DURASI_MIN_MINUTES Then
            MessageBox.Show($"Durasi booking minimal {DURASI_MIN_MINUTES} menit.",
                            "Validasi Jam", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    ' ============================================
    ' Validasi lead time: booking paling cepat LEAD_TIME_MINUTES menit dari sekarang.
    ' tanggal: "yyyy-MM-dd", jamMasuk: "HH:mm"
    ' ============================================
    Public Function ValidateLeadTime(tanggal As String, jamMasuk As String) As Boolean
        Dim jadwal As DateTime
        If Not DateTime.TryParse($"{tanggal} {jamMasuk}", jadwal) Then
            MessageBox.Show("Format tanggal/jam tidak valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim batas As DateTime = DateTime.Now.AddMinutes(LEAD_TIME_MINUTES)
        If jadwal < batas Then
            MessageBox.Show(
                $"Booking paling cepat {LEAD_TIME_MINUTES} menit dari sekarang." & vbCrLf &
                $"Silakan pilih jam mulai minimal {batas:HH:mm} pada {batas:dd-MM-yyyy}.",
                "Validasi Lead Time", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Return True
    End Function

    ' ============================================
    ' Validasi pembatalan: paling mepet CANCEL_CUTOFF_MINUTES menit sebelum jam mulai.
    ' ============================================
    Public Function CanCancel(tanggal As String, jamMasuk As String) As Boolean
        Dim jadwal As DateTime
        If Not DateTime.TryParse($"{tanggal} {jamMasuk}", jadwal) Then Return False
        Return jadwal > DateTime.Now.AddMinutes(CANCEL_CUTOFF_MINUTES)
    End Function

    Public Function ValidateCancellation(tanggal As String, jamMasuk As String) As Boolean
        If Not CanCancel(tanggal, jamMasuk) Then
            MessageBox.Show(
                $"Pembatalan hanya bisa dilakukan paling lambat {CANCEL_CUTOFF_MINUTES} menit " &
                "sebelum jam mulai reservasi.",
                "Pembatalan Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

End Module
