Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormBookingLab
    Private idLab As Integer
    Private selectedKursi As Integer = -1
    Private kapasitasLab As Integer = 40
    Private namaLab As String = ""

    ' Controls
    Private pnlSeatMap As Panel
    Private pnlForm As Panel
    Private pnlPrediksi As Panel
    Private lblLabName As Label
    Private dtpTanggal As DateTimePicker
    Private cboSesi As ComboBox
    Private txtNamaPeminjam As TextBox
    Private lblSelectedKursi As Label
    Private dgvRiwayat As DataGridView

    Private WithEvents btnRefresh As Button
    Private WithEvents btnBooking As Button

    Private seatButtons As New List(Of Button)

    Public Sub New(labID As Integer)
        idLab = labID
        LoadLabInfo()
    End Sub

    Private Sub LoadLabInfo()
        Dim query As String = $"SELECT NamaLab, Kapasitas FROM lab WHERE IDLab = {idLab}"
        Dim dt As DataTable = GetData(query)
        If dt.Rows.Count > 0 Then
            namaLab = dt.Rows(0)("NamaLab").ToString()
            kapasitasLab = Convert.ToInt32(dt.Rows(0)("Kapasitas"))
        End If
    End Sub

    Public Sub ShowInPanel(panel As Panel)
        panel.Controls.Clear()
        InitializeComponent(panel)
        RefreshSeatMap()
        LoadRiwayat()
        LoadPrediksi()
    End Sub

    Private Sub InitializeComponent(panel As Panel)
        ' Title
        lblLabName = New Label()
        lblLabName.Text = $"Booking {namaLab}"
        lblLabName.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblLabName.ForeColor = Color.FromArgb(42, 87, 141)
        lblLabName.AutoSize = True
        lblLabName.Location = New Point(30, 20)
        panel.Controls.Add(lblLabName)

        ' Date and Time Selection
        Dim lblTanggal As New Label()
        lblTanggal.Text = "Pilih Tanggal & Waktu:"
        lblTanggal.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblTanggal.Location = New Point(30, 60)
        lblTanggal.AutoSize = True
        panel.Controls.Add(lblTanggal)

        dtpTanggal = New DateTimePicker()
        dtpTanggal.Size = New Size(150, 30)
        dtpTanggal.Location = New Point(30, 85)
        dtpTanggal.Font = New Font("Segoe UI", 10)
        dtpTanggal.Format = DateTimePickerFormat.Short
        dtpTanggal.MinDate = DateTime.Today
        AddHandler dtpTanggal.ValueChanged, AddressOf TanggalChanged
        panel.Controls.Add(dtpTanggal)

        cboSesi = New ComboBox()
        cboSesi.Size = New Size(185, 30)
        cboSesi.Location = New Point(190, 85)
        cboSesi.Font = New Font("Segoe UI", 10)
        cboSesi.DropDownStyle = ComboBoxStyle.DropDownList
        IsiSesiComboBox(cboSesi, dtpTanggal.Value)
        AddHandler cboSesi.SelectedIndexChanged, AddressOf DateTimeChanged
        panel.Controls.Add(cboSesi)

        btnRefresh = New Button()
        btnRefresh.Text = "Refresh"
        btnRefresh.Size = New Size(80, 30)
        btnRefresh.Location = New Point(385, 85)
        btnRefresh.Font = New Font("Segoe UI", 9)
        btnRefresh.BackColor = Color.FromArgb(0, 123, 255)
        btnRefresh.ForeColor = Color.White
        btnRefresh.FlatStyle = FlatStyle.Flat
        btnRefresh.FlatAppearance.BorderSize = 0
        panel.Controls.Add(btnRefresh)

        ' Legend
        Dim pnlLegend As New Panel()
        pnlLegend.Size = New Size(430, 30)
        pnlLegend.Location = New Point(30, 125)
        panel.Controls.Add(pnlLegend)

        CreateLegendItem(pnlLegend, Color.FromArgb(40, 167, 69), "Tersedia", 0)
        CreateLegendItem(pnlLegend, Color.FromArgb(220, 53, 69), "Terpakai", 120)
        CreateLegendItem(pnlLegend, Color.FromArgb(0, 123, 255), "Dipilih", 240)

        ' Seat Map Panel
        pnlSeatMap = New Panel()
        pnlSeatMap.Size = New Size(430, 250)
        pnlSeatMap.Location = New Point(30, 160)
        pnlSeatMap.BackColor = Color.White
        pnlSeatMap.AutoScroll = True
        pnlSeatMap.BorderStyle = BorderStyle.FixedSingle
        panel.Controls.Add(pnlSeatMap)

        ' Booking Form Panel
        pnlForm = New Panel()
        pnlForm.Size = New Size(430, 130)
        pnlForm.Location = New Point(30, 420)
        pnlForm.BackColor = Color.White
        panel.Controls.Add(pnlForm)

        Dim lblFormTitle As New Label()
        lblFormTitle.Text = "Form Booking"
        lblFormTitle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblFormTitle.ForeColor = Color.FromArgb(42, 87, 141)
        lblFormTitle.Location = New Point(15, 10)
        lblFormTitle.AutoSize = True
        pnlForm.Controls.Add(lblFormTitle)

        lblSelectedKursi = New Label()
        lblSelectedKursi.Text = "Kursi: Belum dipilih"
        lblSelectedKursi.Font = New Font("Segoe UI", 10)
        lblSelectedKursi.ForeColor = Color.Gray
        lblSelectedKursi.Location = New Point(15, 35)
        lblSelectedKursi.AutoSize = True
        pnlForm.Controls.Add(lblSelectedKursi)

        Dim lblNama As New Label()
        lblNama.Text = "Nama:"
        lblNama.Font = New Font("Segoe UI", 9)
        lblNama.Location = New Point(15, 65)
        lblNama.AutoSize = True
        pnlForm.Controls.Add(lblNama)

        txtNamaPeminjam = New TextBox()
        txtNamaPeminjam.Size = New Size(200, 30)
        txtNamaPeminjam.Location = New Point(70, 62)
        txtNamaPeminjam.Font = New Font("Segoe UI", 10)
        txtNamaPeminjam.Text = CurrentUserName
        pnlForm.Controls.Add(txtNamaPeminjam)

        btnBooking = New Button()
        btnBooking.Text = "BOOKING SEKARANG"
        btnBooking.Size = New Size(140, 35)
        btnBooking.Location = New Point(280, 55)
        btnBooking.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnBooking.BackColor = Color.FromArgb(40, 167, 69)
        btnBooking.ForeColor = Color.White
        btnBooking.FlatStyle = FlatStyle.Flat
        btnBooking.FlatAppearance.BorderSize = 0
        btnBooking.Cursor = Cursors.Hand
        pnlForm.Controls.Add(btnBooking)

        ' Prediksi Panel (Right side)
        pnlPrediksi = New Panel()
        pnlPrediksi.Size = New Size(250, 200)
        pnlPrediksi.Location = New Point(490, 60)
        pnlPrediksi.BackColor = Color.White
        panel.Controls.Add(pnlPrediksi)

        Dim lblPrediksiTitle As New Label()
        lblPrediksiTitle.Text = "Statistik Penggunaan"
        lblPrediksiTitle.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblPrediksiTitle.ForeColor = Color.FromArgb(42, 87, 141)
        lblPrediksiTitle.Location = New Point(15, 15)
        lblPrediksiTitle.AutoSize = True
        pnlPrediksi.Controls.Add(lblPrediksiTitle)

        ' Riwayat DataGridView
        Dim lblRiwayat As New Label()
        lblRiwayat.Text = "Riwayat Reservasi Saya"
        lblRiwayat.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        lblRiwayat.ForeColor = Color.FromArgb(42, 87, 141)
        lblRiwayat.Location = New Point(490, 270)
        lblRiwayat.AutoSize = True
        panel.Controls.Add(lblRiwayat)

        dgvRiwayat = New DataGridView()
        dgvRiwayat.Size = New Size(400, 280)
        dgvRiwayat.Location = New Point(490, 300)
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
        panel.Controls.Add(dgvRiwayat)
    End Sub

    Private Sub CreateLegendItem(parent As Panel, color As Color, text As String, x As Integer)
        Dim pnlColor As New Panel()
        pnlColor.Size = New Size(20, 20)
        pnlColor.Location = New Point(x, 5)
        pnlColor.BackColor = color
        parent.Controls.Add(pnlColor)

        Dim lbl As New Label()
        lbl.Text = text
        lbl.Font = New Font("Segoe UI", 9)
        lbl.Location = New Point(x + 25, 7)
        lbl.AutoSize = True
        parent.Controls.Add(lbl)
    End Sub

    ' Sesi yang sedang dipilih (Nothing jika lab tutup pada hari itu)
    Private Function SesiTerpilih() As SesiInfo
        Return TryCast(cboSesi.SelectedItem, SesiInfo)
    End Function

    ' Tanggal berubah → isi ulang sesi sesuai hari, lalu refresh peta kursi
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

        RefreshSeatMap()
        LoadPrediksi()
    End Sub

    Private Sub DateTimeChanged(sender As Object, e As EventArgs)
        RefreshSeatMap()
        LoadPrediksi()
    End Sub

    Private Sub RefreshSeatMap()
        pnlSeatMap.Controls.Clear()
        seatButtons.Clear()
        selectedKursi = -1
        lblSelectedKursi.Text = "Kursi: Belum dipilih"

        Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd")

        ' Jika hari itu tidak ada sesi (Sabtu/Minggu), lab tutup → tidak ada kursi
        Dim sesi As SesiInfo = SesiTerpilih()
        If sesi Is Nothing Then
            Dim lblTutup As New Label()
            lblTutup.Text = "Lab tutup pada hari ini (tidak ada sesi). Pilih hari Senin - Jumat."
            lblTutup.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            lblTutup.ForeColor = Color.FromArgb(220, 53, 69)
            lblTutup.AutoSize = True
            lblTutup.Location = New Point(10, 10)
            pnlSeatMap.Controls.Add(lblTutup)
            Return
        End If

        Dim jamMasuk As String = sesi.JamMulai
        Dim jamKeluar As String = sesi.JamSelesai

        ' Cek apakah ada booking full lab oleh organisasi
        Dim queryOrg As String = $"SELECT COUNT(*) FROM reservasi
                                   WHERE IDLab = {idLab}
                                   AND NomorKursi = 0
                                   AND Tanggal = '{tanggal}'
                                   AND (JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}')"
        Dim orgCount As Object = GetSingleValue(queryOrg)
        Dim isOrgBooking As Boolean = (orgCount IsNot Nothing AndAlso Convert.ToInt32(orgCount) > 0)

        ' Get booked seats
        Dim bookedSeats As New List(Of Integer)

        If isOrgBooking Then
            ' Organisasi booking full lab → semua kursi terisi
            For i As Integer = 1 To kapasitasLab
                bookedSeats.Add(i)
            Next
            Dim lblOrgMsg As New Label()
            lblOrgMsg.Text = "Lab ini sedang dibooking penuh oleh Organisasi."
            lblOrgMsg.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            lblOrgMsg.ForeColor = Color.FromArgb(220, 53, 69)
            lblOrgMsg.AutoSize = True
            lblOrgMsg.Location = New Point(10, 10)
            pnlSeatMap.Controls.Add(lblOrgMsg)
        Else
            Dim query As String = $"SELECT NomorKursi FROM reservasi
                                    WHERE IDLab = {idLab}
                                    AND NomorKursi > 0
                                    AND Tanggal = '{tanggal}'
                                    AND ((JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}'))"
            Dim dt As DataTable = GetData(query)
            For Each row As DataRow In dt.Rows
                bookedSeats.Add(Convert.ToInt32(row("NomorKursi")))
            Next
        End If

        ' Create seat buttons
        Dim cols As Integer = 8
        Dim rows As Integer = CInt(Math.Ceiling(kapasitasLab / cols))
        Dim btnSize As Integer = 45
        Dim margin As Integer = 5
        Dim startX As Integer = 10
        Dim startY As Integer = 10

        For i As Integer = 1 To kapasitasLab
            Dim row As Integer = (i - 1) \ cols
            Dim col As Integer = (i - 1) Mod cols

            Dim btn As New Button()
            btn.Text = i.ToString()
            btn.Size = New Size(btnSize, btnSize)
            btn.Location = New Point(startX + col * (btnSize + margin), startY + row * (btnSize + margin))
            btn.Font = New Font("Segoe UI", 9, FontStyle.Bold)
            btn.FlatStyle = FlatStyle.Flat
            btn.FlatAppearance.BorderSize = 1
            btn.Tag = i
            btn.Cursor = Cursors.Hand

            If bookedSeats.Contains(i) Then
                btn.BackColor = Color.FromArgb(220, 53, 69)
                btn.ForeColor = Color.White
                btn.Enabled = False
            Else
                btn.BackColor = Color.FromArgb(40, 167, 69)
                btn.ForeColor = Color.White
                AddHandler btn.Click, AddressOf SeatButton_Click
            End If

            seatButtons.Add(btn)
            pnlSeatMap.Controls.Add(btn)
        Next
    End Sub

    Private Sub SeatButton_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim kursiNo As Integer = Convert.ToInt32(btn.Tag)

        ' Reset previous selection
        For Each seatBtn In seatButtons
            If seatBtn.Enabled Then
                seatBtn.BackColor = Color.FromArgb(40, 167, 69)
            End If
        Next

        ' Set new selection
        btn.BackColor = Color.FromArgb(0, 123, 255)
        selectedKursi = kursiNo
        lblSelectedKursi.Text = $"Kursi: {selectedKursi}"
        lblSelectedKursi.ForeColor = Color.FromArgb(0, 123, 255)
    End Sub

    Private Sub LoadRiwayat()
        Dim query As String = $"SELECT r.NomorKursi AS Kursi, r.Tanggal, r.JamMasuk AS Masuk, r.JamKeluar AS Keluar
                                FROM reservasi r
                                WHERE r.IDUser = '{CurrentUserID}' AND r.IDLab = {idLab}
                                ORDER BY r.Tanggal DESC, r.JamMasuk LIMIT 10"
        dgvRiwayat.DataSource = GetData(query)
    End Sub

    Private Sub LoadPrediksi()
        ' Clear existing labels
        For i As Integer = pnlPrediksi.Controls.Count - 1 To 1 Step -1
            pnlPrediksi.Controls.RemoveAt(i)
        Next

        Dim y As Integer = 45

        ' Most popular seat
        Dim queryKursi As String = $"SELECT NomorKursi, COUNT(*) as Total FROM reservasi WHERE IDLab = {idLab} GROUP BY NomorKursi ORDER BY Total DESC LIMIT 1"
        Dim dtKursi As DataTable = GetData(queryKursi)
        Dim kursiTersibuk As String = If(dtKursi.Rows.Count > 0, $"Kursi {dtKursi.Rows(0)("NomorKursi")}", "-")

        AddPrediksiItem("Kursi Tersibuk:", kursiTersibuk, y)
        y += 30

        ' Most popular hour
        Dim queryJam As String = $"SELECT JamMasuk, COUNT(*) as Total FROM reservasi WHERE IDLab = {idLab} GROUP BY JamMasuk ORDER BY Total DESC LIMIT 1"
        Dim dtJam As DataTable = GetData(queryJam)
        Dim jamTersibuk As String = If(dtJam.Rows.Count > 0, dtJam.Rows(0)("JamMasuk").ToString(), "-")

        AddPrediksiItem("Jam Tersibuk:", jamTersibuk, y)
        y += 30

        ' Total reservations this month
        Dim bulanIni As String = DateTime.Now.ToString("yyyy-MM")
        Dim queryTotal As String = $"SELECT COUNT(*) FROM reservasi WHERE IDLab = {idLab} AND Tanggal LIKE '{bulanIni}%'"
        Dim total As Object = GetSingleValue(queryTotal)
        Dim totalBulanIni As String = If(total IsNot Nothing, total.ToString(), "0")

        AddPrediksiItem("Reservasi Bulan Ini:", totalBulanIni, y)
        y += 30

        ' Available seats untuk tanggal & sesi yang sedang dipilih
        Dim sesi As SesiInfo = SesiTerpilih()
        Dim tersediaText As String
        If sesi Is Nothing Then
            ' Lab tutup (akhir pekan) → tidak ada sesi
            tersediaText = "Lab tutup"
        Else
            Dim tgl As String = dtpTanggal.Value.ToString("yyyy-MM-dd")
            Dim jm As String = sesi.JamMulai
            Dim jk As String = sesi.JamSelesai

            ' Booking penuh oleh organisasi (NomorKursi = 0) → semua kursi terpakai
            Dim queryOrg As String = $"SELECT COUNT(*) FROM reservasi WHERE IDLab = {idLab} AND NomorKursi = 0 AND Tanggal = '{tgl}' AND (JamMasuk < '{jk}' AND JamKeluar > '{jm}')"
            Dim org As Object = GetSingleValue(queryOrg)
            If org IsNot Nothing AndAlso Convert.ToInt32(org) > 0 Then
                tersediaText = $"0/{kapasitasLab}"
            Else
                Dim queryBooked As String = $"SELECT COUNT(DISTINCT NomorKursi) FROM reservasi WHERE IDLab = {idLab} AND NomorKursi > 0 AND Tanggal = '{tgl}' AND (JamMasuk < '{jk}' AND JamKeluar > '{jm}')"
                Dim booked As Object = GetSingleValue(queryBooked)
                Dim bookedCount As Integer = If(booked IsNot Nothing, Convert.ToInt32(booked), 0)
                tersediaText = $"{kapasitasLab - bookedCount}/{kapasitasLab}"
            End If
        End If

        AddPrediksiItem("Kursi Tersedia Sesi Ini:", tersediaText, y)
    End Sub

    Private Sub AddPrediksiItem(label As String, value As String, y As Integer)
        Dim lblLabel As New Label()
        lblLabel.Text = label
        lblLabel.Font = New Font("Segoe UI", 9)
        lblLabel.ForeColor = Color.Gray
        lblLabel.Location = New Point(15, y)
        lblLabel.AutoSize = True
        pnlPrediksi.Controls.Add(lblLabel)

        Dim lblValue As New Label()
        lblValue.Text = value
        lblValue.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        lblValue.ForeColor = Color.FromArgb(42, 87, 141)
        lblValue.Location = New Point(140, y)
        lblValue.AutoSize = True
        pnlPrediksi.Controls.Add(lblValue)
    End Sub

    Private Sub btnRefresh_Click(sender As Object, e As EventArgs) Handles btnRefresh.Click
        RefreshSeatMap()
        LoadPrediksi()
    End Sub

    Private Sub btnBooking_Click(sender As Object, e As EventArgs) Handles btnBooking.Click
        ' Validate
        If selectedKursi = -1 Then
            MessageBox.Show("Silakan pilih kursi terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If String.IsNullOrEmpty(txtNamaPeminjam.Text.Trim()) Then
            MessageBox.Show("Nama peminjam harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaPeminjam.Focus()
            Return
        End If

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

        ' Double check for conflicts
        Dim checkQuery As String = $"SELECT COUNT(*) FROM reservasi
                                     WHERE IDLab = {idLab}
                                     AND NomorKursi = {selectedKursi}
                                     AND Tanggal = '{tanggal}'
                                     AND ((JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}'))"

        Dim count As Object = GetSingleValue(checkQuery)
        If count IsNot Nothing AndAlso Convert.ToInt32(count) > 0 Then
            MessageBox.Show("Kursi sudah dipesan pada waktu tersebut! Silakan refresh dan pilih ulang.", "Konflik Jadwal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            RefreshSeatMap()
            Return
        End If

        ' Insert reservation
        Dim query As String = $"INSERT INTO reservasi (IDUser, IDLab, NomorKursi, NamaPeminjam, Tanggal, JamMasuk, JamKeluar)
                                VALUES ('{CurrentUserID}', {idLab}, {selectedKursi},
                                        '{txtNamaPeminjam.Text.Trim()}', '{tanggal}', '{jamMasuk}', '{jamKeluar}')"

        If ExecuteQuery(query) Then
            MessageBox.Show($"Booking berhasil!{vbCrLf}{vbCrLf}Kursi: {selectedKursi}{vbCrLf}Tanggal: {tanggal}{vbCrLf}Waktu: {jamMasuk} - {jamKeluar}", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            RefreshSeatMap()
            LoadRiwayat()
            LoadPrediksi()
        End If
    End Sub

End Class
