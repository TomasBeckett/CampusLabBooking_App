Imports System.Drawing
Imports System.Windows.Forms

Public Class FormManajemenLab
    ' Controls
    Private dgvLab As DataGridView
    Private pnlForm As Panel
    Private txtIDLab As TextBox
    Private txtNamaLab As TextBox
    Private txtKapasitas As TextBox
    Private txtLokasi As TextBox
    Private txtKeterangan As TextBox

    Private WithEvents btnSimpan As Button
    Private WithEvents btnUbah As Button
    Private WithEvents btnHapus As Button
    Private WithEvents btnBatal As Button

    Private selectedIDLab As Integer = -1

    Public Sub New()
    End Sub

    Public Sub ShowInPanel(panel As Panel)
        panel.Controls.Clear()
        InitializeComponent(panel)
        LoadData()
    End Sub

    Private Sub InitializeComponent(panel As Panel)
        ' Title
        Dim lblTitle As New Label()
        lblTitle.Text = "Manajemen Laboratorium"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(30, 20)
        panel.Controls.Add(lblTitle)

        ' DataGridView
        dgvLab = New DataGridView()
        dgvLab.Size = New Size(500, 400)
        dgvLab.Location = New Point(30, 70)
        dgvLab.BackgroundColor = Color.White
        dgvLab.BorderStyle = BorderStyle.None
        dgvLab.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLab.RowHeadersVisible = False
        dgvLab.AllowUserToAddRows = False
        dgvLab.ReadOnly = True
        dgvLab.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLab.Font = New Font("Segoe UI", 9)
        dgvLab.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvLab.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 60, 114)
        dgvLab.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvLab.EnableHeadersVisualStyles = False
        dgvLab.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Bottom
        AddHandler dgvLab.CellClick, AddressOf DgvLab_CellClick
        panel.Controls.Add(dgvLab)

        ' Form Panel
        pnlForm = New Panel()
        pnlForm.Size = New Size(350, 450)
        pnlForm.Location = New Point(560, 70)
        pnlForm.BackColor = Color.White
        panel.Controls.Add(pnlForm)

        ' Form Title
        Dim lblFormTitle As New Label()
        lblFormTitle.Text = "Form Laboratorium"
        lblFormTitle.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblFormTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblFormTitle.AutoSize = True
        lblFormTitle.Location = New Point(20, 15)
        pnlForm.Controls.Add(lblFormTitle)

        Dim formY As Integer = 50

        ' ID Lab (hidden/readonly)
        txtIDLab = New TextBox()
        txtIDLab.Visible = False
        pnlForm.Controls.Add(txtIDLab)

        ' Nama Lab
        Dim lblNama As New Label()
        lblNama.Text = "Nama Laboratorium"
        lblNama.Font = New Font("Segoe UI", 9)
        lblNama.Location = New Point(20, formY)
        lblNama.AutoSize = True
        pnlForm.Controls.Add(lblNama)
        formY += 22

        txtNamaLab = New TextBox()
        txtNamaLab.Size = New Size(310, 30)
        txtNamaLab.Location = New Point(20, formY)
        txtNamaLab.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtNamaLab)
        formY += 45

        ' Kapasitas
        Dim lblKapasitas As New Label()
        lblKapasitas.Text = "Kapasitas (Jumlah Kursi)"
        lblKapasitas.Font = New Font("Segoe UI", 9)
        lblKapasitas.Location = New Point(20, formY)
        lblKapasitas.AutoSize = True
        pnlForm.Controls.Add(lblKapasitas)
        formY += 22

        txtKapasitas = New TextBox()
        txtKapasitas.Size = New Size(310, 30)
        txtKapasitas.Location = New Point(20, formY)
        txtKapasitas.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtKapasitas)
        formY += 45

        ' Lokasi
        Dim lblLokasi As New Label()
        lblLokasi.Text = "Lokasi"
        lblLokasi.Font = New Font("Segoe UI", 9)
        lblLokasi.Location = New Point(20, formY)
        lblLokasi.AutoSize = True
        pnlForm.Controls.Add(lblLokasi)
        formY += 22

        txtLokasi = New TextBox()
        txtLokasi.Size = New Size(310, 30)
        txtLokasi.Location = New Point(20, formY)
        txtLokasi.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtLokasi)
        formY += 45

        ' Keterangan
        Dim lblKeterangan As New Label()
        lblKeterangan.Text = "Keterangan"
        lblKeterangan.Font = New Font("Segoe UI", 9)
        lblKeterangan.Location = New Point(20, formY)
        lblKeterangan.AutoSize = True
        pnlForm.Controls.Add(lblKeterangan)
        formY += 22

        txtKeterangan = New TextBox()
        txtKeterangan.Size = New Size(310, 60)
        txtKeterangan.Location = New Point(20, formY)
        txtKeterangan.Font = New Font("Segoe UI", 10)
        txtKeterangan.Multiline = True
        pnlForm.Controls.Add(txtKeterangan)
        formY += 80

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

    Private Sub LoadData()
        Dim query As String = "SELECT IDLab, NamaLab, Kapasitas, Lokasi, Keterangan FROM lab ORDER BY IDLab"
        dgvLab.DataSource = GetData(query)

        ' Set column headers
        If dgvLab.Columns.Count > 0 Then
            dgvLab.Columns("IDLab").HeaderText = "ID"
            dgvLab.Columns("NamaLab").HeaderText = "Nama Lab"
            dgvLab.Columns("Kapasitas").HeaderText = "Kapasitas"
            dgvLab.Columns("Lokasi").HeaderText = "Lokasi"
            dgvLab.Columns("Keterangan").HeaderText = "Keterangan"

            dgvLab.Columns("IDLab").Width = 50
            dgvLab.Columns("Kapasitas").Width = 70
        End If
    End Sub

    Private Sub DgvLab_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvLab.Rows(e.RowIndex)
            selectedIDLab = Convert.ToInt32(row.Cells("IDLab").Value)
            txtIDLab.Text = selectedIDLab.ToString()
            txtNamaLab.Text = row.Cells("NamaLab").Value.ToString()
            txtKapasitas.Text = row.Cells("Kapasitas").Value.ToString()
            txtLokasi.Text = If(row.Cells("Lokasi").Value IsNot DBNull.Value, row.Cells("Lokasi").Value.ToString(), "")
            txtKeterangan.Text = If(row.Cells("Keterangan").Value IsNot DBNull.Value, row.Cells("Keterangan").Value.ToString(), "")

            btnUbah.Enabled = True
            btnHapus.Enabled = True
        End If
    End Sub

    Private Sub ClearForm()
        selectedIDLab = -1
        txtIDLab.Clear()
        txtNamaLab.Clear()
        txtKapasitas.Clear()
        txtLokasi.Clear()
        txtKeterangan.Clear()
        btnUbah.Enabled = False
        btnHapus.Enabled = False
        txtNamaLab.Focus()
    End Sub

    Private Function ValidateInput() As Boolean
        If String.IsNullOrEmpty(txtNamaLab.Text.Trim()) Then
            MessageBox.Show("Nama laboratorium harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaLab.Focus()
            Return False
        End If

        If String.IsNullOrEmpty(txtKapasitas.Text.Trim()) OrElse Not Integer.TryParse(txtKapasitas.Text, Nothing) Then
            MessageBox.Show("Kapasitas harus berupa angka!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKapasitas.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidateInput() Then Return

        Dim query As String = $"INSERT INTO lab (NamaLab, Kapasitas, Lokasi, Keterangan)
                                VALUES ('{txtNamaLab.Text.Trim()}', {txtKapasitas.Text.Trim()},
                                        '{txtLokasi.Text.Trim()}', '{txtKeterangan.Text.Trim()}')"

        If ExecuteQuery(query) Then
            MessageBox.Show("Data laboratorium berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If selectedIDLab = -1 Then
            MessageBox.Show("Pilih data yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateInput() Then Return

        Dim kapasitasBaru As Integer = Integer.Parse(txtKapasitas.Text.Trim())
        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")

        ' Warning: kapasitas baru lebih kecil dari nomor kursi tertinggi yang sudah dipesan (aktif)
        Dim qMaxKursi As String = $"SELECT IFNULL(MAX(NomorKursi),0) FROM reservasi
                                    WHERE IDLab = {selectedIDLab} AND Tanggal >= '{today}'"
        Dim maxKursiObj As Object = GetSingleValue(qMaxKursi)
        Dim maxKursi As Integer = If(maxKursiObj IsNot Nothing, Convert.ToInt32(maxKursiObj), 0)

        If maxKursi > kapasitasBaru Then
            MessageBox.Show(
                $"Kapasitas baru ({kapasitasBaru}) lebih kecil dari nomor kursi tertinggi yang sudah dipesan ({maxKursi})." & vbCrLf &
                "Tidak bisa mengurangi kapasitas. Batalkan reservasi terkait terlebih dahulu.",
                "Kapasitas Tidak Valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Warning: lab masih punya reservasi aktif (informasi saja, lanjut dengan konfirmasi)
        Dim qActive As String = $"SELECT COUNT(*) FROM reservasi
                                  WHERE IDLab = {selectedIDLab} AND Tanggal >= '{today}'"
        Dim activeCount As Integer = Convert.ToInt32(If(GetSingleValue(qActive), 0))
        If activeCount > 0 Then
            Dim konf As DialogResult = MessageBox.Show(
                $"PERHATIAN: Lab ini masih memiliki {activeCount} reservasi aktif (hari ini atau akan datang)." & vbCrLf &
                "Perubahan data lab tetap akan diterapkan pada reservasi tersebut." & vbCrLf & vbCrLf &
                "Lanjutkan perubahan?",
                "Warning Manajemen Lab", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If konf <> DialogResult.Yes Then Return
        End If

        Dim query As String = $"UPDATE lab SET NamaLab = '{txtNamaLab.Text.Trim()}',
                                Kapasitas = {kapasitasBaru},
                                Lokasi = '{txtLokasi.Text.Trim()}',
                                Keterangan = '{txtKeterangan.Text.Trim()}'
                                WHERE IDLab = {selectedIDLab}"

        If ExecuteQuery(query) Then
            MessageBox.Show("Data laboratorium berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If selectedIDLab = -1 Then
            MessageBox.Show("Pilih data yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
        Dim qActive As String = $"SELECT COUNT(*) FROM reservasi
                                  WHERE IDLab = {selectedIDLab} AND Tanggal >= '{today}'"
        Dim activeCount As Integer = Convert.ToInt32(If(GetSingleValue(qActive), 0))

        If activeCount > 0 Then
            MessageBox.Show(
                $"Lab {txtNamaLab.Text} tidak dapat dihapus." & vbCrLf &
                $"Masih ada {activeCount} reservasi aktif (hari ini atau akan datang)." & vbCrLf &
                "Batalkan semua reservasi aktif terlebih dahulu.",
                "Penghapusan Ditolak", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Cek total reservasi (termasuk historis) untuk warning tambahan
        Dim qAll As String = $"SELECT COUNT(*) FROM reservasi WHERE IDLab = {selectedIDLab}"
        Dim allCount As Integer = Convert.ToInt32(If(GetSingleValue(qAll), 0))

        Dim pesan As String = $"Apakah Anda yakin ingin menghapus {txtNamaLab.Text}?"
        If allCount > 0 Then
            pesan &= vbCrLf & vbCrLf &
                $"PERHATIAN: Lab ini memiliki {allCount} reservasi historis yang akan ikut terhapus (cascade)."
        End If

        If MessageBox.Show(pesan, "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = DialogResult.Yes Then
            Dim query As String = $"DELETE FROM lab WHERE IDLab = {selectedIDLab}"

            If ExecuteQuery(query) Then
                MessageBox.Show("Data laboratorium berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

End Class
