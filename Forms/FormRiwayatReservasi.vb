Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormRiwayatReservasi
    ' Controls
    Private dgvRiwayat As DataGridView
    Private dtpDari As DateTimePicker
    Private dtpSampai As DateTimePicker
    Private cboLab As ComboBox
    Private lblTotal As Label

    Private WithEvents btnCari As Button
    Private WithEvents btnReset As Button
    Private WithEvents btnHapus As Button

    Private selectedIDReservasi As Integer = -1

    Public Sub New()
    End Sub

    Public Sub ShowInPanel(panel As Panel)
        panel.Controls.Clear()
        InitializeComponent(panel)
        LoadLabComboBox()
        LoadData()
    End Sub

    Private Sub InitializeComponent(panel As Panel)
        ' Title
        Dim lblTitle As New Label()
        lblTitle.Text = "Riwayat Reservasi Saya"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(42, 87, 141)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(30, 20)
        panel.Controls.Add(lblTitle)

        ' Filter Panel
        Dim pnlFilter As New Panel()
        pnlFilter.Size = New Size(850, 50)
        pnlFilter.Location = New Point(30, 60)
        pnlFilter.BackColor = Color.White
        panel.Controls.Add(pnlFilter)

        Dim lblDari As New Label()
        lblDari.Text = "Dari:"
        lblDari.Font = New Font("Segoe UI", 9)
        lblDari.Location = New Point(15, 15)
        lblDari.AutoSize = True
        pnlFilter.Controls.Add(lblDari)

        dtpDari = New DateTimePicker()
        dtpDari.Size = New Size(120, 30)
        dtpDari.Location = New Point(55, 12)
        dtpDari.Font = New Font("Segoe UI", 9)
        dtpDari.Format = DateTimePickerFormat.Short
        dtpDari.Value = DateTime.Today.AddMonths(-1)
        pnlFilter.Controls.Add(dtpDari)

        Dim lblSampai As New Label()
        lblSampai.Text = "Sampai:"
        lblSampai.Font = New Font("Segoe UI", 9)
        lblSampai.Location = New Point(185, 15)
        lblSampai.AutoSize = True
        pnlFilter.Controls.Add(lblSampai)

        dtpSampai = New DateTimePicker()
        dtpSampai.Size = New Size(120, 30)
        dtpSampai.Location = New Point(240, 12)
        dtpSampai.Font = New Font("Segoe UI", 9)
        dtpSampai.Format = DateTimePickerFormat.Short
        pnlFilter.Controls.Add(dtpSampai)

        Dim lblLab As New Label()
        lblLab.Text = "Lab:"
        lblLab.Font = New Font("Segoe UI", 9)
        lblLab.Location = New Point(375, 15)
        lblLab.AutoSize = True
        pnlFilter.Controls.Add(lblLab)

        cboLab = New ComboBox()
        cboLab.Size = New Size(150, 30)
        cboLab.Location = New Point(405, 12)
        cboLab.Font = New Font("Segoe UI", 9)
        cboLab.DropDownStyle = ComboBoxStyle.DropDownList
        pnlFilter.Controls.Add(cboLab)

        btnCari = New Button()
        btnCari.Text = "Cari"
        btnCari.Size = New Size(70, 30)
        btnCari.Location = New Point(570, 10)
        btnCari.Font = New Font("Segoe UI", 9)
        btnCari.BackColor = Color.FromArgb(0, 123, 255)
        btnCari.ForeColor = Color.White
        btnCari.FlatStyle = FlatStyle.Flat
        btnCari.FlatAppearance.BorderSize = 0
        pnlFilter.Controls.Add(btnCari)

        btnReset = New Button()
        btnReset.Text = "Reset"
        btnReset.Size = New Size(70, 30)
        btnReset.Location = New Point(645, 10)
        btnReset.Font = New Font("Segoe UI", 9)
        btnReset.BackColor = Color.FromArgb(108, 117, 125)
        btnReset.ForeColor = Color.White
        btnReset.FlatStyle = FlatStyle.Flat
        btnReset.FlatAppearance.BorderSize = 0
        pnlFilter.Controls.Add(btnReset)

        ' DataGridView
        dgvRiwayat = New DataGridView()
        dgvRiwayat.Size = New Size(850, 380)
        dgvRiwayat.Location = New Point(30, 120)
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
        dgvRiwayat.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Bottom Or AnchorStyles.Right
        AddHandler dgvRiwayat.CellClick, AddressOf DgvRiwayat_CellClick
        panel.Controls.Add(dgvRiwayat)

        ' Bottom Panel
        Dim pnlBottom As New Panel()
        pnlBottom.Size = New Size(850, 50)
        pnlBottom.Location = New Point(30, 510)
        pnlBottom.BackColor = Color.White
        pnlBottom.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        panel.Controls.Add(pnlBottom)

        lblTotal = New Label()
        lblTotal.Text = "Total: 0 reservasi"
        lblTotal.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblTotal.ForeColor = Color.FromArgb(42, 87, 141)
        lblTotal.Location = New Point(15, 15)
        lblTotal.AutoSize = True
        pnlBottom.Controls.Add(lblTotal)

        btnHapus = New Button()
        btnHapus.Text = "Batalkan Reservasi"
        btnHapus.Size = New Size(150, 35)
        btnHapus.Location = New Point(680, 8)
        btnHapus.Font = New Font("Segoe UI", 9)
        btnHapus.BackColor = Color.FromArgb(220, 53, 69)
        btnHapus.ForeColor = Color.White
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.Enabled = False
        pnlBottom.Controls.Add(btnHapus)
    End Sub

    Private Sub LoadLabComboBox()
        cboLab.Items.Clear()
        cboLab.Items.Add("Semua Lab")

        Dim dt As DataTable = GetData("SELECT NamaLab FROM lab ORDER BY NamaLab")
        For Each row As DataRow In dt.Rows
            cboLab.Items.Add(row("NamaLab").ToString())
        Next

        cboLab.SelectedIndex = 0
    End Sub

    Private Sub LoadData()
        Dim query As String = $"SELECT r.IDReservasi, l.NamaLab, r.NomorKursi, r.Tanggal, r.JamMasuk, r.JamKeluar, r.NamaPeminjam
                                FROM reservasi r
                                INNER JOIN lab l ON r.IDLab = l.IDLab
                                WHERE r.IDUser = '{CurrentUserID}'"

        ' Apply date filter
        query &= $" AND r.Tanggal >= '{dtpDari.Value.ToString("yyyy-MM-dd")}'"
        query &= $" AND r.Tanggal <= '{dtpSampai.Value.ToString("yyyy-MM-dd")}'"

        ' Apply lab filter
        If cboLab.SelectedIndex > 0 Then
            query &= $" AND l.NamaLab = '{cboLab.SelectedItem.ToString()}'"
        End If

        query &= " ORDER BY r.Tanggal DESC, r.JamMasuk"

        Dim dt As DataTable = GetData(query)
        dgvRiwayat.DataSource = dt

        If dgvRiwayat.Columns.Count > 0 Then
            dgvRiwayat.Columns("IDReservasi").Visible = False
            dgvRiwayat.Columns("NamaLab").HeaderText = "Laboratorium"
            dgvRiwayat.Columns("NomorKursi").HeaderText = "Kursi"
            dgvRiwayat.Columns("Tanggal").HeaderText = "Tanggal"
            dgvRiwayat.Columns("JamMasuk").HeaderText = "Jam Masuk"
            dgvRiwayat.Columns("JamKeluar").HeaderText = "Jam Keluar"
            dgvRiwayat.Columns("NamaPeminjam").HeaderText = "Nama Peminjam"

            dgvRiwayat.Columns("NomorKursi").Width = 60
            dgvRiwayat.Columns("JamMasuk").Width = 80
            dgvRiwayat.Columns("JamKeluar").Width = 80
        End If

        lblTotal.Text = $"Total: {dt.Rows.Count} reservasi"
        selectedIDReservasi = -1
        btnHapus.Enabled = False
    End Sub

    Private Sub DgvRiwayat_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvRiwayat.Rows(e.RowIndex)
            selectedIDReservasi = Convert.ToInt32(row.Cells("IDReservasi").Value)

            ' Tombol selalu bisa diklik saat ada baris dipilih.
            ' Validasi batas H-2 jam dilakukan di btnHapus_Click (memunculkan pop up bila sudah lewat).
            btnHapus.Enabled = True
        End If
    End Sub

    Private Sub btnCari_Click(sender As Object, e As EventArgs) Handles btnCari.Click
        LoadData()
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        dtpDari.Value = DateTime.Today.AddMonths(-1)
        dtpSampai.Value = DateTime.Today
        cboLab.SelectedIndex = 0
        LoadData()
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedIDReservasi = -1 Then
            MessageBox.Show("Pilih reservasi yang ingin dibatalkan!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Re-validasi cutoff pembatalan saat tombol ditekan (mencegah race condition / waktu sudah lewat)
        Dim rowSel As DataGridViewRow = dgvRiwayat.SelectedRows(0)
        Dim tglSel As String = rowSel.Cells("Tanggal").Value.ToString()
        Dim jamSel As String = rowSel.Cells("JamMasuk").Value.ToString()
        If Not ValidateCancellation(tglSel, jamSel) Then Return

        If MessageBox.Show("Apakah Anda yakin ingin membatalkan reservasi ini?", "Konfirmasi Pembatalan", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim query As String = $"DELETE FROM reservasi WHERE IDReservasi = {selectedIDReservasi} AND IDUser = '{CurrentUserID}'"

            If ExecuteQuery(query) Then
                MessageBox.Show("Reservasi berhasil dibatalkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
            End If
        End If
    End Sub

End Class
