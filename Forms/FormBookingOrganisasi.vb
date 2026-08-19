Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormBookingOrganisasi
    Private idLab As Integer
    Private namaLab As String = ""
    Private kapasitasLab As Integer = 40

    ' Controls
    Private cboLab As ComboBox
    Private dtpTanggal As DateTimePicker
    Private cboSesi As ComboBox
    Private lblStatus As Label
    Private pnlStatus As Panel
    Private dgvRiwayat As DataGridView

    Private WithEvents btnCekKetersediaan As Button
    Private WithEvents btnBooking As Button
    Private WithEvents btnBatalkan As Button

    Private selectedIDReservasi As Integer = -1

    Public Sub New()
    End Sub

    Public Sub ShowInPanel(panel As Panel)
        panel.Controls.Clear()
        InitializeComponent(panel)
        LoadLabComboBox()
        CheckAvailability()
        LoadRiwayat()
    End Sub

    Private Sub InitializeComponent(panel As Panel)
        ' Title
        Dim lblTitle As New Label()
        lblTitle.Text = "Booking Lab Penuh (Organisasi)"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(42, 87, 141)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(30, 20)
        panel.Controls.Add(lblTitle)

        Dim lblInfo As New Label()
        lblInfo.Text = "Mode organisasi: booking 1 lab secara penuh. Tidak bisa booking jika ada user yang sudah memesan kursi di jam tersebut."
        lblInfo.Font = New Font("Segoe UI", 9)
        lblInfo.ForeColor = Color.FromArgb(255, 152, 0)
        lblInfo.Size = New Size(750, 18)
        lblInfo.Location = New Point(30, 55)
        panel.Controls.Add(lblInfo)

        ' === FILTER PANEL ===
        Dim pnlFilter As New Panel()
        pnlFilter.Size = New Size(830, 60)
        pnlFilter.Location = New Point(30, 80)
        pnlFilter.BackColor = Color.White
        panel.Controls.Add(pnlFilter)

        ' Lab
        Dim lblLab As New Label()
        lblLab.Text = "Lab:"
        lblLab.Font = New Font("Segoe UI", 9)
        lblLab.Location = New Point(15, 20)
        lblLab.AutoSize = True
        pnlFilter.Controls.Add(lblLab)

        cboLab = New ComboBox()
        cboLab.Size = New Size(180, 28)
        cboLab.Location = New Point(45, 17)
        cboLab.Font = New Font("Segoe UI", 9)
        cboLab.DropDownStyle = ComboBoxStyle.DropDownList
        AddHandler cboLab.SelectedIndexChanged, AddressOf FilterChanged
        pnlFilter.Controls.Add(cboLab)

        ' Tanggal
        Dim lblTanggal As New Label()
        lblTanggal.Text = "Tanggal:"
        lblTanggal.Font = New Font("Segoe UI", 9)
        lblTanggal.Location = New Point(240, 20)
        lblTanggal.AutoSize = True
        pnlFilter.Controls.Add(lblTanggal)

        dtpTanggal = New DateTimePicker()
        dtpTanggal.Size = New Size(130, 28)
        dtpTanggal.Location = New Point(295, 17)
        dtpTanggal.Font = New Font("Segoe UI", 9)
        dtpTanggal.Format = DateTimePickerFormat.Short
        dtpTanggal.MinDate = DateTime.Today
        AddHandler dtpTanggal.ValueChanged, AddressOf TanggalChanged
        pnlFilter.Controls.Add(dtpTanggal)

        ' Sesi (jam mengikuti hari dari tanggal yang dipilih)
        Dim lblMasuk As New Label()
        lblMasuk.Text = "Sesi:"
        lblMasuk.Font = New Font("Segoe UI", 9)
        lblMasuk.Location = New Point(440, 20)
        lblMasuk.AutoSize = True
        pnlFilter.Controls.Add(lblMasuk)

        cboSesi = New ComboBox()
        cboSesi.Size = New Size(203, 28)
        cboSesi.Location = New Point(478, 17)
        cboSesi.Font = New Font("Segoe UI", 9)
        cboSesi.DropDownStyle = ComboBoxStyle.DropDownList
        IsiSesiComboBox(cboSesi, dtpTanggal.Value)
        AddHandler cboSesi.SelectedIndexChanged, AddressOf FilterChanged
        pnlFilter.Controls.Add(cboSesi)

        btnCekKetersediaan = New Button()
        btnCekKetersediaan.Text = "Cek"
        btnCekKetersediaan.Size = New Size(55, 28)
        btnCekKetersediaan.Location = New Point(736, 17)
        btnCekKetersediaan.Font = New Font("Segoe UI", 9)
        btnCekKetersediaan.BackColor = Color.FromArgb(0, 123, 255)
        btnCekKetersediaan.ForeColor = Color.White
        btnCekKetersediaan.FlatStyle = FlatStyle.Flat
        btnCekKetersediaan.FlatAppearance.BorderSize = 0
        pnlFilter.Controls.Add(btnCekKetersediaan)

        ' === STATUS PANEL ===
        pnlStatus = New Panel()
        pnlStatus.Size = New Size(830, 90)
        pnlStatus.Location = New Point(30, 150)
        pnlStatus.BackColor = Color.White
        panel.Controls.Add(pnlStatus)

        Dim lblStatusTitle As New Label()
        lblStatusTitle.Text = "Status Ketersediaan Lab:"
        lblStatusTitle.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblStatusTitle.ForeColor = Color.FromArgb(42, 87, 141)
        lblStatusTitle.Location = New Point(15, 12)
        lblStatusTitle.AutoSize = True
        pnlStatus.Controls.Add(lblStatusTitle)

        lblStatus = New Label()
        lblStatus.Text = "Pilih lab, tanggal, dan jam terlebih dahulu."
        lblStatus.Font = New Font("Segoe UI", 10)
        lblStatus.ForeColor = Color.Gray
        lblStatus.Size = New Size(790, 50)
        lblStatus.Location = New Point(15, 38)
        pnlStatus.Controls.Add(lblStatus)

        ' === BOOKING BUTTON ===
        btnBooking = New Button()
        btnBooking.Text = "BOOKING FULL LAB SEKARANG"
        btnBooking.Size = New Size(280, 45)
        btnBooking.Location = New Point(30, 255)
        btnBooking.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnBooking.BackColor = Color.FromArgb(40, 167, 69)
        btnBooking.ForeColor = Color.White
        btnBooking.FlatStyle = FlatStyle.Flat
        btnBooking.FlatAppearance.BorderSize = 0
        btnBooking.Cursor = Cursors.Hand
        btnBooking.Enabled = False
        panel.Controls.Add(btnBooking)

        ' === RIWAYAT ===
        Dim lblRiwayat As New Label()
        lblRiwayat.Text = "Riwayat Booking Organisasi Saya"
        lblRiwayat.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblRiwayat.ForeColor = Color.FromArgb(42, 87, 141)
        lblRiwayat.AutoSize = True
        lblRiwayat.Location = New Point(30, 320)
        panel.Controls.Add(lblRiwayat)

        btnBatalkan = New Button()
        btnBatalkan.Text = "Batalkan Booking"
        btnBatalkan.Size = New Size(150, 30)
        btnBatalkan.Location = New Point(680, 318)
        btnBatalkan.Font = New Font("Segoe UI", 9)
        btnBatalkan.BackColor = Color.FromArgb(220, 53, 69)
        btnBatalkan.ForeColor = Color.White
        btnBatalkan.FlatStyle = FlatStyle.Flat
        btnBatalkan.FlatAppearance.BorderSize = 0
        btnBatalkan.Enabled = False
        panel.Controls.Add(btnBatalkan)

        dgvRiwayat = New DataGridView()
        dgvRiwayat.Size = New Size(830, 250)
        dgvRiwayat.Location = New Point(30, 360)
        dgvRiwayat.BackgroundColor = Color.White
        dgvRiwayat.BorderStyle = BorderStyle.None
        dgvRiwayat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRiwayat.RowHeadersVisible = False
        dgvRiwayat.AllowUserToAddRows = False
        dgvRiwayat.ReadOnly = True
        dgvRiwayat.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRiwayat.Font = New Font("Segoe UI", 9)
        dgvRiwayat.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvRiwayat.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(42, 87, 141)
        dgvRiwayat.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvRiwayat.EnableHeadersVisualStyles = False
        AddHandler dgvRiwayat.CellClick, AddressOf DgvRiwayat_CellClick
        panel.Controls.Add(dgvRiwayat)
    End Sub

    ' Sesi yang sedang dipilih (Nothing jika lab tutup pada hari itu)
    Private Function SesiTerpilih() As SesiInfo
        Return TryCast(cboSesi.SelectedItem, SesiInfo)
    End Function

    ' Tanggal berubah → isi ulang sesi sesuai hari, lalu cek ketersediaan
    Private Sub TanggalChanged(sender As Object, e As EventArgs)
        If cboSesi Is Nothing Then Return
        Dim prevNomor As Integer = -1
        Dim sel As SesiInfo = SesiTerpilih()
        If sel IsNot Nothing Then prevNomor = sel.Nomor

        IsiSesiComboBox(cboSesi, dtpTanggal.Value)

        If prevNomor > 0 Then
            For i As Integer = 0 To cboSesi.Items.Count - 1
                If CType(cboSesi.Items(i), SesiInfo).Nomor = prevNomor Then
                    cboSesi.SelectedIndex = i
                    Exit For
                End If
            Next
        End If

        CheckAvailability()
    End Sub

    Private Sub LoadLabComboBox()
        cboLab.DisplayMember = "NamaLab"
        cboLab.ValueMember = "IDLab"
        Dim dt As DataTable = GetData("SELECT IDLab, NamaLab, Kapasitas FROM lab ORDER BY NamaLab")
        cboLab.DataSource = dt
    End Sub

    Private Sub FilterChanged(sender As Object, e As EventArgs)
        CheckAvailability()
    End Sub

    Private Sub CheckAvailability()
        If cboLab.SelectedItem Is Nothing Then Return

        Dim selectedLab As DataRowView = DirectCast(cboLab.SelectedItem, DataRowView)
        idLab = Convert.ToInt32(selectedLab("IDLab"))
        namaLab = selectedLab("NamaLab").ToString()
        kapasitasLab = Convert.ToInt32(selectedLab("Kapasitas"))

        Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd")

        ' Hari tanpa sesi (Sabtu/Minggu) → lab tutup
        Dim sesi As SesiInfo = SesiTerpilih()
        If sesi Is Nothing Then
            lblStatus.Text = "Lab tutup pada hari ini (tidak ada sesi). Pilih hari Senin - Jumat."
            lblStatus.ForeColor = Color.FromArgb(220, 53, 69)
            pnlStatus.BackColor = Color.FromArgb(255, 240, 240)
            btnBooking.Enabled = False
            Return
        End If

        Dim jamMasuk As String = sesi.JamMulai
        Dim jamKeluar As String = sesi.JamSelesai

        Dim tsMasuk As TimeSpan = ParseJam(jamMasuk)
        Dim tsKeluar As TimeSpan = ParseJam(jamKeluar)
        Dim tsBuka As TimeSpan = ParseJam(JAM_BUKA_UKDW)
        Dim tsTutup As TimeSpan = ParseJam(JAM_TUTUP_UKDW)

        If tsMasuk < tsBuka OrElse tsKeluar > tsTutup Then
            lblStatus.Text = $"Jam di luar jam operasional UKDW ({JAM_BUKA_UKDW} - {JAM_TUTUP_UKDW})."
            lblStatus.ForeColor = Color.FromArgb(220, 53, 69)
            pnlStatus.BackColor = Color.FromArgb(255, 240, 240)
            btnBooking.Enabled = False
            Return
        End If

        If tsKeluar <= tsMasuk Then
            lblStatus.Text = "Jam keluar harus lebih besar dari jam masuk!"
            lblStatus.ForeColor = Color.FromArgb(220, 53, 69)
            pnlStatus.BackColor = Color.FromArgb(255, 240, 240)
            btnBooking.Enabled = False
            Return
        End If

        ' Cek lead time
        Dim jadwalDt As DateTime
        If DateTime.TryParse($"{tanggal} {jamMasuk}", jadwalDt) Then
            If jadwalDt < DateTime.Now.AddMinutes(LEAD_TIME_MINUTES) Then
                lblStatus.Text = $"Booking paling cepat {LEAD_TIME_MINUTES} menit dari sekarang."
                lblStatus.ForeColor = Color.FromArgb(220, 53, 69)
                pnlStatus.BackColor = Color.FromArgb(255, 240, 240)
                btnBooking.Enabled = False
                Return
            End If
        End If

        ' Cek apakah ada user yang sudah booking kursi di lab ini pada jam tersebut
        Dim queryUserBooking As String = $"SELECT COUNT(*), MAX(JamKeluar) FROM reservasi
                                          WHERE IDLab = {idLab}
                                          AND NomorKursi > 0
                                          AND Tanggal = '{tanggal}'
                                          AND (JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}')"
        Dim dtKonflik As DataTable = GetData(queryUserBooking)

        Dim jumlahKonflik As Integer = 0
        Dim jamSelesaiTerakhir As String = ""
        If dtKonflik.Rows.Count > 0 Then
            jumlahKonflik = If(dtKonflik.Rows(0)(0) IsNot DBNull.Value, Convert.ToInt32(dtKonflik.Rows(0)(0)), 0)
            jamSelesaiTerakhir = If(dtKonflik.Rows(0)(1) IsNot DBNull.Value, dtKonflik.Rows(0)(1).ToString(), "")
        End If

        If jumlahKonflik > 0 Then
            lblStatus.Text = $"TIDAK TERSEDIA — Ada {jumlahKonflik} kursi yang sudah dipesan oleh user." &
                             $" Tunggu hingga pukul {jamSelesaiTerakhir} sebelum bisa booking lab penuh."
            lblStatus.ForeColor = Color.FromArgb(220, 53, 69)
            pnlStatus.BackColor = Color.FromArgb(255, 240, 240)
            btnBooking.Enabled = False
            Return
        End If

        ' Cek apakah organisasi lain sudah booking lab penuh di jam tersebut
        Dim queryOrgBooking As String = $"SELECT COUNT(*) FROM reservasi
                                         WHERE IDLab = {idLab}
                                         AND NomorKursi = 0
                                         AND Tanggal = '{tanggal}'
                                         AND (JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}')"
        Dim orgCount As Object = GetSingleValue(queryOrgBooking)
        If orgCount IsNot Nothing AndAlso Convert.ToInt32(orgCount) > 0 Then
            lblStatus.Text = "TIDAK TERSEDIA — Lab ini sudah dibooking penuh oleh organisasi lain di waktu tersebut."
            lblStatus.ForeColor = Color.FromArgb(220, 53, 69)
            pnlStatus.BackColor = Color.FromArgb(255, 240, 240)
            btnBooking.Enabled = False
            Return
        End If

        ' Tersedia
        lblStatus.Text = $"TERSEDIA — {namaLab} bisa dibooking penuh ({kapasitasLab} kursi) pada {tanggal} pukul {jamMasuk} - {jamKeluar}."
        lblStatus.ForeColor = Color.FromArgb(40, 167, 69)
        pnlStatus.BackColor = Color.FromArgb(240, 255, 240)
        btnBooking.Enabled = True
    End Sub

    Private Sub LoadRiwayat()
        Dim query As String = $"SELECT r.IDReservasi, l.NamaLab, r.Tanggal, r.JamMasuk, r.JamKeluar,
                                       '1 Lab Penuh' AS Booking
                                FROM reservasi r
                                INNER JOIN lab l ON r.IDLab = l.IDLab
                                WHERE r.IDUser = '{CurrentUserID}' AND r.NomorKursi = 0
                                ORDER BY r.Tanggal DESC, r.JamMasuk DESC"
        Dim dt As DataTable = GetData(query)
        dgvRiwayat.DataSource = dt

        If dgvRiwayat.Columns.Count > 0 Then
            dgvRiwayat.Columns("IDReservasi").Visible = False
            dgvRiwayat.Columns("NamaLab").HeaderText = "Laboratorium"
            dgvRiwayat.Columns("Tanggal").HeaderText = "Tanggal"
            dgvRiwayat.Columns("JamMasuk").HeaderText = "Jam Masuk"
            dgvRiwayat.Columns("JamKeluar").HeaderText = "Jam Keluar"
            dgvRiwayat.Columns("Booking").HeaderText = "Tipe Booking"

            dgvRiwayat.Columns("JamMasuk").Width = 90
            dgvRiwayat.Columns("JamKeluar").Width = 90
            dgvRiwayat.Columns("Booking").Width = 110
        End If

        selectedIDReservasi = -1
        btnBatalkan.Enabled = False
    End Sub

    Private Sub DgvRiwayat_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvRiwayat.Rows(e.RowIndex)
            selectedIDReservasi = Convert.ToInt32(row.Cells("IDReservasi").Value)

            Dim tanggal As String = row.Cells("Tanggal").Value.ToString()
            Dim jamMasuk As String = row.Cells("JamMasuk").Value.ToString()
            btnBatalkan.Enabled = CanCancel(tanggal, jamMasuk)
        End If
    End Sub

    Private Sub btnCekKetersediaan_Click(sender As Object, e As EventArgs) Handles btnCekKetersediaan.Click
        CheckAvailability()
    End Sub

    Private Sub btnBooking_Click(sender As Object, e As EventArgs) Handles btnBooking.Click
        Dim sesi As SesiInfo = SesiTerpilih()
        If sesi Is Nothing Then
            MessageBox.Show("Tidak ada sesi tersedia pada tanggal tersebut (lab tutup di akhir pekan). Pilih hari Senin - Jumat.",
                            "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd")
        Dim jamMasuk As String = sesi.JamMulai
        Dim jamKeluar As String = sesi.JamSelesai

        If Not ValidateJamRange(jamMasuk, jamKeluar) Then Return
        If Not ValidateLeadTime(tanggal, jamMasuk) Then Return

        ' Double-check konflik user sebelum insert
        Dim queryKonflik As String = $"SELECT COUNT(*) FROM reservasi
                                      WHERE IDLab = {idLab}
                                      AND NomorKursi > 0
                                      AND Tanggal = '{tanggal}'
                                      AND (JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}')"
        Dim konflik As Object = GetSingleValue(queryKonflik)
        If konflik IsNot Nothing AndAlso Convert.ToInt32(konflik) > 0 Then
            MessageBox.Show("Gagal! Ada user yang masih punya booking di waktu tersebut. Silakan cek ulang ketersediaan.",
                            "Konflik Booking", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CheckAvailability()
            Return
        End If

        ' Konfirmasi
        Dim konfirmasi As DialogResult = MessageBox.Show(
            $"Konfirmasi booking lab penuh:{vbCrLf}{vbCrLf}" &
            $"Lab      : {namaLab}{vbCrLf}" &
            $"Tanggal : {tanggal}{vbCrLf}" &
            $"Waktu   : {jamMasuk} - {jamKeluar}{vbCrLf}" &
            $"Kapasitas: {kapasitasLab} kursi{vbCrLf}{vbCrLf}" &
            "Lanjutkan?",
            "Konfirmasi Booking", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If konfirmasi <> DialogResult.Yes Then Return

        ' NomorKursi = 0 → penanda booking full lab oleh organisasi
        Dim query As String = $"INSERT INTO reservasi (IDUser, IDLab, NomorKursi, NamaPeminjam, Tanggal, JamMasuk, JamKeluar)
                                VALUES ('{CurrentUserID}', {idLab}, 0,
                                        '{CurrentUserName}', '{tanggal}', '{jamMasuk}', '{jamKeluar}')"

        If ExecuteQuery(query) Then
            MessageBox.Show($"Booking berhasil!{vbCrLf}{vbCrLf}Lab: {namaLab} (FULL){vbCrLf}Tanggal: {tanggal}{vbCrLf}Waktu: {jamMasuk} - {jamKeluar}",
                            "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            CheckAvailability()
            LoadRiwayat()
        End If
    End Sub

    Private Sub btnBatalkan_Click(sender As Object, e As EventArgs) Handles btnBatalkan.Click
        If selectedIDReservasi = -1 Then
            MessageBox.Show("Pilih booking yang ingin dibatalkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim rowSel As DataGridViewRow = dgvRiwayat.SelectedRows(0)
        Dim tglSel As String = rowSel.Cells("Tanggal").Value.ToString()
        Dim jamSel As String = rowSel.Cells("JamMasuk").Value.ToString()
        If Not ValidateCancellation(tglSel, jamSel) Then Return

        If MessageBox.Show("Apakah Anda yakin ingin membatalkan booking lab penuh ini?",
                           "Konfirmasi Pembatalan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim query As String = $"DELETE FROM reservasi WHERE IDReservasi = {selectedIDReservasi} AND IDUser = '{CurrentUserID}'"
            If ExecuteQuery(query) Then
                MessageBox.Show("Booking berhasil dibatalkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadRiwayat()
                CheckAvailability()
            End If
        End If
    End Sub

End Class
