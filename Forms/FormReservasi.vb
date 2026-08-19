Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormReservasi
    ' Controls
    Private dgvReservasi As DataGridView
    Private pnlForm As Panel
    Private cboLab As ComboBox
    Private txtNamaPeminjam As TextBox
    Private txtNomorKursi As TextBox
    Private WithEvents dtpTanggal As DateTimePicker
    Private WithEvents cboSesi As ComboBox
    Private txtCariUser As TextBox

    Private WithEvents btnSimpan As Button
    Private WithEvents btnUbah As Button
    Private WithEvents btnHapus As Button
    Private WithEvents btnBatal As Button
    Private WithEvents btnCari As Button

    Private selectedIDReservasi As Integer = -1

    Public Sub New()
    End Sub

    Public Sub ShowInPanel(panel As Panel)
        panel.Controls.Clear()
        InitializeComponent(panel)
        LoadData()
        LoadLabComboBox()
    End Sub

    Private Sub InitializeComponent(panel As Panel)
        ' Title
        Dim lblTitle As New Label()
        lblTitle.Text = "Daftar Reservasi"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(30, 20)
        panel.Controls.Add(lblTitle)

        ' Search Box
        txtCariUser = New TextBox()
        txtCariUser.Size = New Size(200, 30)
        txtCariUser.Location = New Point(30, 60)
        txtCariUser.Font = New Font("Segoe UI", 10)
        txtCariUser.PlaceholderText = "Cari nama peminjam..."
        panel.Controls.Add(txtCariUser)

        btnCari = New Button()
        btnCari.Text = "Cari"
        btnCari.Size = New Size(70, 30)
        btnCari.Location = New Point(235, 60)
        btnCari.Font = New Font("Segoe UI", 9)
        btnCari.BackColor = Color.FromArgb(0, 123, 255)
        btnCari.ForeColor = Color.White
        btnCari.FlatStyle = FlatStyle.Flat
        btnCari.FlatAppearance.BorderSize = 0
        panel.Controls.Add(btnCari)

        ' DataGridView
        dgvReservasi = New DataGridView()
        dgvReservasi.Size = New Size(520, 380)
        dgvReservasi.Location = New Point(30, 100)
        dgvReservasi.BackgroundColor = Color.White
        dgvReservasi.BorderStyle = BorderStyle.None
        dgvReservasi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvReservasi.RowHeadersVisible = False
        dgvReservasi.AllowUserToAddRows = False
        dgvReservasi.ReadOnly = True
        dgvReservasi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvReservasi.Font = New Font("Segoe UI", 9)
        dgvReservasi.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvReservasi.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 60, 114)
        dgvReservasi.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvReservasi.EnableHeadersVisualStyles = False
        dgvReservasi.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Bottom
        AddHandler dgvReservasi.CellClick, AddressOf DgvReservasi_CellClick
        panel.Controls.Add(dgvReservasi)

        ' Form Panel
        pnlForm = New Panel()
        pnlForm.Size = New Size(350, 480)
        pnlForm.Location = New Point(580, 60)
        pnlForm.BackColor = Color.White
        panel.Controls.Add(pnlForm)

        ' Form Title
        Dim lblFormTitle As New Label()
        lblFormTitle.Text = "Form Reservasi"
        lblFormTitle.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblFormTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblFormTitle.AutoSize = True
        lblFormTitle.Location = New Point(20, 15)
        pnlForm.Controls.Add(lblFormTitle)

        Dim formY As Integer = 50

        ' Laboratorium
        Dim lblLab As New Label()
        lblLab.Text = "Laboratorium"
        lblLab.Font = New Font("Segoe UI", 9)
        lblLab.Location = New Point(20, formY)
        lblLab.AutoSize = True
        pnlForm.Controls.Add(lblLab)
        formY += 22

        cboLab = New ComboBox()
        cboLab.Size = New Size(310, 30)
        cboLab.Location = New Point(20, formY)
        cboLab.Font = New Font("Segoe UI", 10)
        cboLab.DropDownStyle = ComboBoxStyle.DropDownList
        pnlForm.Controls.Add(cboLab)
        formY += 40

        ' Nama Peminjam
        Dim lblNama As New Label()
        lblNama.Text = "Nama Peminjam"
        lblNama.Font = New Font("Segoe UI", 9)
        lblNama.Location = New Point(20, formY)
        lblNama.AutoSize = True
        pnlForm.Controls.Add(lblNama)
        formY += 22

        txtNamaPeminjam = New TextBox()
        txtNamaPeminjam.Size = New Size(310, 30)
        txtNamaPeminjam.Location = New Point(20, formY)
        txtNamaPeminjam.Font = New Font("Segoe UI", 10)
        txtNamaPeminjam.Text = CurrentUserName
        pnlForm.Controls.Add(txtNamaPeminjam)
        formY += 40

        ' Nomor Kursi
        Dim lblKursi As New Label()
        lblKursi.Text = "Nomor Kursi"
        lblKursi.Font = New Font("Segoe UI", 9)
        lblKursi.Location = New Point(20, formY)
        lblKursi.AutoSize = True
        pnlForm.Controls.Add(lblKursi)
        formY += 22

        txtNomorKursi = New TextBox()
        txtNomorKursi.Size = New Size(310, 30)
        txtNomorKursi.Location = New Point(20, formY)
        txtNomorKursi.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtNomorKursi)
        formY += 40

        ' Tanggal
        Dim lblTanggal As New Label()
        lblTanggal.Text = "Tanggal"
        lblTanggal.Font = New Font("Segoe UI", 9)
        lblTanggal.Location = New Point(20, formY)
        lblTanggal.AutoSize = True
        pnlForm.Controls.Add(lblTanggal)
        formY += 22

        dtpTanggal = New DateTimePicker()
        dtpTanggal.Size = New Size(310, 30)
        dtpTanggal.Location = New Point(20, formY)
        dtpTanggal.Font = New Font("Segoe UI", 10)
        dtpTanggal.Format = DateTimePickerFormat.Short
        dtpTanggal.MinDate = DateTime.Today
        pnlForm.Controls.Add(dtpTanggal)
        formY += 40

        ' Sesi (jam mengikuti hari dari tanggal yang dipilih)
        Dim lblSesi As New Label()
        lblSesi.Text = "Sesi"
        lblSesi.Font = New Font("Segoe UI", 9)
        lblSesi.Location = New Point(20, formY)
        lblSesi.AutoSize = True
        pnlForm.Controls.Add(lblSesi)
        formY += 22

        cboSesi = New ComboBox()
        cboSesi.Size = New Size(310, 30)
        cboSesi.Location = New Point(20, formY)
        cboSesi.Font = New Font("Segoe UI", 10)
        cboSesi.DropDownStyle = ComboBoxStyle.DropDownList
        IsiSesiComboBox(cboSesi, dtpTanggal.Value)
        pnlForm.Controls.Add(cboSesi)
        formY += 50

        ' Buttons
        btnSimpan = New Button()
        btnSimpan.Text = "Simpan"
        btnSimpan.Size = New Size(100, 35)
        btnSimpan.Location = New Point(20, formY)
        btnSimpan.Font = New Font("Segoe UI", 9)
        btnSimpan.BackColor = Color.FromArgb(40, 167, 69)
        btnSimpan.ForeColor = Color.White
        btnSimpan.FlatStyle = FlatStyle.Flat
        btnSimpan.FlatAppearance.BorderSize = 0
        btnSimpan.Cursor = Cursors.Hand
        pnlForm.Controls.Add(btnSimpan)

        btnUbah = New Button()
        btnUbah.Text = "Ubah"
        btnUbah.Size = New Size(100, 35)
        btnUbah.Location = New Point(125, formY)
        btnUbah.Font = New Font("Segoe UI", 9)
        btnUbah.BackColor = Color.FromArgb(0, 123, 255)
        btnUbah.ForeColor = Color.White
        btnUbah.FlatStyle = FlatStyle.Flat
        btnUbah.FlatAppearance.BorderSize = 0
        btnUbah.Cursor = Cursors.Hand
        btnUbah.Enabled = False
        pnlForm.Controls.Add(btnUbah)

        btnHapus = New Button()
        btnHapus.Text = "Hapus"
        btnHapus.Size = New Size(100, 35)
        btnHapus.Location = New Point(230, formY)
        btnHapus.Font = New Font("Segoe UI", 9)
        btnHapus.BackColor = Color.FromArgb(220, 53, 69)
        btnHapus.ForeColor = Color.White
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.Cursor = Cursors.Hand
        btnHapus.Enabled = False
        pnlForm.Controls.Add(btnHapus)

        formY += 45

        btnBatal = New Button()
        btnBatal.Text = "Batal / Reset"
        btnBatal.Size = New Size(310, 35)
        btnBatal.Location = New Point(20, formY)
        btnBatal.Font = New Font("Segoe UI", 9)
        btnBatal.BackColor = Color.FromArgb(108, 117, 125)
        btnBatal.ForeColor = Color.White
        btnBatal.FlatStyle = FlatStyle.Flat
        btnBatal.FlatAppearance.BorderSize = 0
        btnBatal.Cursor = Cursors.Hand
        pnlForm.Controls.Add(btnBatal)
    End Sub

    ' Isi ulang daftar sesi mengikuti hari dari tanggal, pertahankan nomor sesi bila masih ada
    Private Sub RefreshSesi()
        Dim prevNomor As Integer = -1
        Dim sel As SesiInfo = TryCast(cboSesi.SelectedItem, SesiInfo)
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
    End Sub

    ' Pilih sesi yang jam mulainya cocok (dipakai saat memuat data lama)
    Private Sub PilihSesiByJam(jamMasuk As String)
        For i As Integer = 0 To cboSesi.Items.Count - 1
            If CType(cboSesi.Items(i), SesiInfo).JamMulai = jamMasuk Then
                cboSesi.SelectedIndex = i
                Return
            End If
        Next
    End Sub

    Private Sub dtpTanggal_ValueChanged(sender As Object, e As EventArgs) Handles dtpTanggal.ValueChanged
        If cboSesi Is Nothing Then Return
        RefreshSesi()
    End Sub

    Private Sub LoadLabComboBox()
        cboLab.Items.Clear()
        cboLab.DisplayMember = "NamaLab"
        cboLab.ValueMember = "IDLab"
        Dim dt As DataTable = GetData("SELECT IDLab, NamaLab FROM lab ORDER BY NamaLab")
        cboLab.DataSource = dt
    End Sub

    Private Sub LoadData(Optional searchText As String = "")
        Dim query As String = "SELECT r.IDReservasi, l.NamaLab, r.NamaPeminjam, r.NomorKursi, r.Tanggal, r.JamMasuk, r.JamKeluar
                               FROM reservasi r
                               INNER JOIN lab l ON r.IDLab = l.IDLab"

        If Not String.IsNullOrEmpty(searchText) Then
            query &= $" WHERE r.NamaPeminjam LIKE '%{searchText}%'"
        End If

        query &= " ORDER BY r.Tanggal DESC, r.JamMasuk"

        dgvReservasi.DataSource = GetData(query)

        If dgvReservasi.Columns.Count > 0 Then
            dgvReservasi.Columns("IDReservasi").HeaderText = "ID"
            dgvReservasi.Columns("NamaLab").HeaderText = "Lab"
            dgvReservasi.Columns("NamaPeminjam").HeaderText = "Peminjam"
            dgvReservasi.Columns("NomorKursi").HeaderText = "Kursi"
            dgvReservasi.Columns("Tanggal").HeaderText = "Tanggal"
            dgvReservasi.Columns("JamMasuk").HeaderText = "Masuk"
            dgvReservasi.Columns("JamKeluar").HeaderText = "Keluar"

            dgvReservasi.Columns("IDReservasi").Width = 40
            dgvReservasi.Columns("NomorKursi").Width = 50
            dgvReservasi.Columns("JamMasuk").Width = 55
            dgvReservasi.Columns("JamKeluar").Width = 55
        End If
    End Sub

    Private Sub DgvReservasi_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvReservasi.Rows(e.RowIndex)
            selectedIDReservasi = Convert.ToInt32(row.Cells("IDReservasi").Value)

            ' Find lab in combobox
            Dim namaLab As String = row.Cells("NamaLab").Value.ToString()
            For i As Integer = 0 To cboLab.Items.Count - 1
                Dim dr As DataRowView = DirectCast(cboLab.Items(i), DataRowView)
                If dr("NamaLab").ToString() = namaLab Then
                    cboLab.SelectedIndex = i
                    Exit For
                End If
            Next

            txtNamaPeminjam.Text = row.Cells("NamaPeminjam").Value.ToString()
            txtNomorKursi.Text = row.Cells("NomorKursi").Value.ToString()

            Try
                dtpTanggal.Value = DateTime.Parse(row.Cells("Tanggal").Value.ToString())
            Catch
            End Try

            ' dtpTanggal.Value memicu RefreshSesi; lalu pilih sesi sesuai jam masuk tersimpan
            PilihSesiByJam(row.Cells("JamMasuk").Value.ToString())

            btnUbah.Enabled = True
            btnHapus.Enabled = True
        End If
    End Sub

    Private Sub ClearForm()
        selectedIDReservasi = -1
        If cboLab.Items.Count > 0 Then cboLab.SelectedIndex = 0
        txtNamaPeminjam.Text = CurrentUserName
        txtNomorKursi.Clear()
        dtpTanggal.Value = DateTime.Today
        RefreshSesi()
        btnUbah.Enabled = False
        btnHapus.Enabled = False
    End Sub

    ' Sesi yang sedang dipilih (Nothing jika lab tutup / belum dipilih)
    Private Function SesiTerpilih() As SesiInfo
        Return TryCast(cboSesi.SelectedItem, SesiInfo)
    End Function

    Private Function ValidateInput() As Boolean
        If cboLab.SelectedIndex = -1 Then
            MessageBox.Show("Pilih laboratorium!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If String.IsNullOrEmpty(txtNamaPeminjam.Text.Trim()) Then
            MessageBox.Show("Nama peminjam harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaPeminjam.Focus()
            Return False
        End If

        If String.IsNullOrEmpty(txtNomorKursi.Text.Trim()) OrElse Not Integer.TryParse(txtNomorKursi.Text, Nothing) Then
            MessageBox.Show("Nomor kursi harus berupa angka!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNomorKursi.Focus()
            Return False
        End If

        Dim sesi As SesiInfo = SesiTerpilih()
        If sesi Is Nothing Then
            MessageBox.Show("Tidak ada sesi tersedia pada tanggal tersebut (lab tutup di akhir pekan). Pilih hari Senin - Jumat.",
                            "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        If Not ValidateJamRange(sesi.JamMulai, sesi.JamSelesai) Then Return False

        ' Lead time hanya berlaku saat membuat reservasi baru (Simpan), bukan saat Ubah
        If selectedIDReservasi = -1 Then
            Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd")
            If Not ValidateLeadTime(tanggal, sesi.JamMulai) Then Return False
        End If

        Return True
    End Function

    Private Function CheckKonflik(idLab As Integer, nomorKursi As Integer, tanggal As String, jamMasuk As String, jamKeluar As String, Optional excludeID As Integer = -1) As Boolean
        Dim query As String = $"SELECT COUNT(*) FROM reservasi
                                WHERE IDLab = {idLab}
                                AND NomorKursi = {nomorKursi}
                                AND Tanggal = '{tanggal}'
                                AND ((JamMasuk < '{jamKeluar}' AND JamKeluar > '{jamMasuk}'))"

        If excludeID > 0 Then
            query &= $" AND IDReservasi <> {excludeID}"
        End If

        Dim count As Object = GetSingleValue(query)
        Return count IsNot Nothing AndAlso Convert.ToInt32(count) > 0
    End Function

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        LoadData(txtCariUser.Text.Trim())
    End Sub

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidateInput() Then Return

        Dim idLab As Integer = Convert.ToInt32(DirectCast(cboLab.SelectedItem, DataRowView)("IDLab"))
        Dim nomorKursi As Integer = Integer.Parse(txtNomorKursi.Text)
        Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd")
        Dim sesi As SesiInfo = SesiTerpilih()
        Dim jamMasuk As String = sesi.JamMulai
        Dim jamKeluar As String = sesi.JamSelesai

        ' Check for conflicts
        If CheckKonflik(idLab, nomorKursi, tanggal, jamMasuk, jamKeluar) Then
            MessageBox.Show("Kursi sudah dipesan pada waktu tersebut! Silakan pilih waktu atau kursi lain.", "Konflik Jadwal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = $"INSERT INTO reservasi (IDUser, IDLab, NomorKursi, NamaPeminjam, Tanggal, JamMasuk, JamKeluar)
                                VALUES ('{CurrentUserID}', {idLab}, {nomorKursi},
                                        '{txtNamaPeminjam.Text.Trim()}', '{tanggal}', '{jamMasuk}', '{jamKeluar}')"

        If ExecuteQuery(query) Then
            MessageBox.Show("Reservasi berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If selectedIDReservasi = -1 Then
            MessageBox.Show("Pilih data yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateInput() Then Return

        Dim idLab As Integer = Convert.ToInt32(DirectCast(cboLab.SelectedItem, DataRowView)("IDLab"))
        Dim nomorKursi As Integer = Integer.Parse(txtNomorKursi.Text)
        Dim tanggal As String = dtpTanggal.Value.ToString("yyyy-MM-dd")
        Dim sesi As SesiInfo = SesiTerpilih()
        Dim jamMasuk As String = sesi.JamMulai
        Dim jamKeluar As String = sesi.JamSelesai

        ' Check for conflicts (excluding current reservation)
        If CheckKonflik(idLab, nomorKursi, tanggal, jamMasuk, jamKeluar, selectedIDReservasi) Then
            MessageBox.Show("Kursi sudah dipesan pada waktu tersebut! Silakan pilih waktu atau kursi lain.", "Konflik Jadwal", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = $"UPDATE reservasi SET IDLab = {idLab}, NomorKursi = {nomorKursi},
                                NamaPeminjam = '{txtNamaPeminjam.Text.Trim()}', Tanggal = '{tanggal}',
                                JamMasuk = '{jamMasuk}', JamKeluar = '{jamKeluar}'
                                WHERE IDReservasi = {selectedIDReservasi}"

        If ExecuteQuery(query) Then
            MessageBox.Show("Reservasi berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedIDReservasi = -1 Then
            MessageBox.Show("Pilih data yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Apakah Anda yakin ingin menghapus reservasi ini?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim query As String = $"DELETE FROM reservasi WHERE IDReservasi = {selectedIDReservasi}"

            If ExecuteQuery(query) Then
                MessageBox.Show("Reservasi berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

End Class
