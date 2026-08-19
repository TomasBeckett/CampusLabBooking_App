Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormLaporan
    ' Controls
    Private pnlStats As Panel
    Private pnlChart As Panel
    Private dgvLaporan As DataGridView
    Private dtpDari As DateTimePicker
    Private dtpSampai As DateTimePicker
    Private cboLab As ComboBox

    Private WithEvents btnFilter As Button
    Private WithEvents btnExport As Button

    Public Sub New()
    End Sub

    Public Sub ShowInPanel(panel As Panel)
        panel.Controls.Clear()
        InitializeComponent(panel)
        LoadLabComboBox()
        LoadStatistics()
        LoadReservationData()
    End Sub

    Private Sub InitializeComponent(panel As Panel)
        ' Title
        Dim lblTitle As New Label()
        lblTitle.Text = "Laporan & Statistik"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(30, 20)
        panel.Controls.Add(lblTitle)

        ' Statistics Panel
        pnlStats = New Panel()
        pnlStats.Size = New Size(870, 130)
        pnlStats.Location = New Point(30, 60)
        pnlStats.BackColor = Color.Transparent
        panel.Controls.Add(pnlStats)

        ' Chart/Statistics Panel
        pnlChart = New Panel()
        pnlChart.Size = New Size(870, 180)
        pnlChart.Location = New Point(30, 200)
        pnlChart.BackColor = Color.White
        panel.Controls.Add(pnlChart)

        Dim lblChartTitle As New Label()
        lblChartTitle.Text = "Distribusi Penggunaan per Jam"
        lblChartTitle.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblChartTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblChartTitle.Location = New Point(15, 10)
        lblChartTitle.AutoSize = True
        pnlChart.Controls.Add(lblChartTitle)

        ' Filter Panel
        Dim pnlFilter As New Panel()
        pnlFilter.Size = New Size(870, 50)
        pnlFilter.Location = New Point(30, 390)
        pnlFilter.BackColor = Color.White
        panel.Controls.Add(pnlFilter)

        Dim lblFilter As New Label()
        lblFilter.Text = "Filter Data:"
        lblFilter.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        lblFilter.Location = New Point(15, 15)
        lblFilter.AutoSize = True
        pnlFilter.Controls.Add(lblFilter)

        Dim lblDari As New Label()
        lblDari.Text = "Dari:"
        lblDari.Font = New Font("Segoe UI", 9)
        lblDari.Location = New Point(100, 15)
        lblDari.AutoSize = True
        pnlFilter.Controls.Add(lblDari)

        dtpDari = New DateTimePicker()
        dtpDari.Size = New Size(120, 30)
        dtpDari.Location = New Point(135, 12)
        dtpDari.Font = New Font("Segoe UI", 9)
        dtpDari.Format = DateTimePickerFormat.Short
        dtpDari.Value = DateTime.Today.AddMonths(-1)
        pnlFilter.Controls.Add(dtpDari)

        Dim lblSampai As New Label()
        lblSampai.Text = "Sampai:"
        lblSampai.Font = New Font("Segoe UI", 9)
        lblSampai.Location = New Point(265, 15)
        lblSampai.AutoSize = True
        pnlFilter.Controls.Add(lblSampai)

        dtpSampai = New DateTimePicker()
        dtpSampai.Size = New Size(120, 30)
        dtpSampai.Location = New Point(320, 12)
        dtpSampai.Font = New Font("Segoe UI", 9)
        dtpSampai.Format = DateTimePickerFormat.Short
        pnlFilter.Controls.Add(dtpSampai)

        Dim lblLab As New Label()
        lblLab.Text = "Lab:"
        lblLab.Font = New Font("Segoe UI", 9)
        lblLab.Location = New Point(455, 15)
        lblLab.AutoSize = True
        pnlFilter.Controls.Add(lblLab)

        cboLab = New ComboBox()
        cboLab.Size = New Size(150, 30)
        cboLab.Location = New Point(485, 12)
        cboLab.Font = New Font("Segoe UI", 9)
        cboLab.DropDownStyle = ComboBoxStyle.DropDownList
        pnlFilter.Controls.Add(cboLab)

        btnFilter = New Button()
        btnFilter.Text = "Terapkan"
        btnFilter.Size = New Size(90, 30)
        btnFilter.Location = New Point(650, 10)
        btnFilter.Font = New Font("Segoe UI", 9)
        btnFilter.BackColor = Color.FromArgb(0, 123, 255)
        btnFilter.ForeColor = Color.White
        btnFilter.FlatStyle = FlatStyle.Flat
        btnFilter.FlatAppearance.BorderSize = 0
        pnlFilter.Controls.Add(btnFilter)

        btnExport = New Button()
        btnExport.Text = "Export CSV"
        btnExport.Size = New Size(90, 30)
        btnExport.Location = New Point(750, 10)
        btnExport.Font = New Font("Segoe UI", 9)
        btnExport.BackColor = Color.FromArgb(40, 167, 69)
        btnExport.ForeColor = Color.White
        btnExport.FlatStyle = FlatStyle.Flat
        btnExport.FlatAppearance.BorderSize = 0
        pnlFilter.Controls.Add(btnExport)

        ' DataGridView
        dgvLaporan = New DataGridView()
        dgvLaporan.Size = New Size(870, 150)
        dgvLaporan.Location = New Point(30, 450)
        dgvLaporan.BackgroundColor = Color.White
        dgvLaporan.BorderStyle = BorderStyle.None
        dgvLaporan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvLaporan.RowHeadersVisible = False
        dgvLaporan.AllowUserToAddRows = False
        dgvLaporan.ReadOnly = True
        dgvLaporan.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvLaporan.Font = New Font("Segoe UI", 9)
        dgvLaporan.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvLaporan.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 60, 114)
        dgvLaporan.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvLaporan.EnableHeadersVisualStyles = False
        dgvLaporan.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Bottom Or AnchorStyles.Right
        panel.Controls.Add(dgvLaporan)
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

    Private Sub LoadStatistics()
        pnlStats.Controls.Clear()

        ' Total Reservasi
        Dim totalReservasi As Object = GetSingleValue("SELECT COUNT(*) FROM reservasi")
        CreateStatCard("Total Reservasi", If(totalReservasi IsNot Nothing, totalReservasi.ToString(), "0"), Color.FromArgb(0, 123, 255), 0, 0)

        ' Reservasi Bulan Ini
        Dim bulanIni As String = DateTime.Now.ToString("yyyy-MM")
        Dim reservasiBulanIni As Object = GetSingleValue($"SELECT COUNT(*) FROM reservasi WHERE Tanggal LIKE '{bulanIni}%'")
        CreateStatCard("Bulan Ini", If(reservasiBulanIni IsNot Nothing, reservasiBulanIni.ToString(), "0"), Color.FromArgb(40, 167, 69), 220, 0)

        ' Reservasi Hari Ini
        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
        Dim reservasiHariIni As Object = GetSingleValue($"SELECT COUNT(*) FROM reservasi WHERE Tanggal = '{today}'")
        CreateStatCard("Hari Ini", If(reservasiHariIni IsNot Nothing, reservasiHariIni.ToString(), "0"), Color.FromArgb(255, 152, 0), 440, 0)

        ' Total Pengguna Aktif
        Dim penggunaAktif As Object = GetSingleValue("SELECT COUNT(DISTINCT IDUser) FROM reservasi")
        CreateStatCard("Pengguna Aktif", If(penggunaAktif IsNot Nothing, penggunaAktif.ToString(), "0"), Color.FromArgb(156, 39, 176), 660, 0)

        ' Load hourly distribution chart
        LoadHourlyChart()
    End Sub

    Private Sub CreateStatCard(title As String, value As String, color As Color, x As Integer, y As Integer)
        Dim pnlCard As New Panel()
        pnlCard.Size = New Size(200, 120)
        pnlCard.Location = New Point(x, y)
        pnlCard.BackColor = Color.White

        Dim pnlAccent As New Panel()
        pnlAccent.Size = New Size(5, 120)
        pnlAccent.Location = New Point(0, 0)
        pnlAccent.BackColor = color
        pnlCard.Controls.Add(pnlAccent)

        Dim lblValue As New Label()
        lblValue.Text = value
        lblValue.Font = New Font("Segoe UI", 28, FontStyle.Bold)
        lblValue.ForeColor = color
        lblValue.AutoSize = True
        lblValue.Location = New Point(20, 20)
        pnlCard.Controls.Add(lblValue)

        Dim lblTitle As New Label()
        lblTitle.Text = title
        lblTitle.Font = New Font("Segoe UI", 10)
        lblTitle.ForeColor = Color.Gray
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(20, 75)
        pnlCard.Controls.Add(lblTitle)

        pnlStats.Controls.Add(pnlCard)
    End Sub

    Private Sub LoadHourlyChart()
        ' Clear existing chart elements
        For i As Integer = pnlChart.Controls.Count - 1 To 1 Step -1
            pnlChart.Controls.RemoveAt(i)
        Next

        ' Ambil jumlah reservasi per jam mulai sesi (format HH:mm, mis. "07:30")
        Dim query As String = "SELECT JamMasuk, COUNT(*) as Total FROM reservasi GROUP BY JamMasuk"
        Dim dt As DataTable = GetData(query)

        ' Daftar jam mulai sesi mengikuti format jam saat ini (07:30, 08:30, 10:30, ...)
        Dim daftarJam As List(Of String) = GetSemuaJamMulaiSesi()

        ' Find max value
        Dim maxValue As Integer = 1
        For Each row As DataRow In dt.Rows
            Dim val As Integer = Convert.ToInt32(row("Total"))
            If val > maxValue Then maxValue = val
        Next

        ' Draw bars
        Dim barWidth As Integer = 55
        Dim barGap As Integer = 25
        Dim maxBarHeight As Integer = 100
        Dim startX As Integer = 30
        Dim startY As Integer = 140

        ' Satu bar per jam mulai sesi
        For idx As Integer = 0 To daftarJam.Count - 1
            Dim jam As String = daftarJam(idx)
            Dim x As Integer = startX + idx * (barWidth + barGap)

            ' Find count for this session start time
            Dim count As Integer = 0
            For Each row As DataRow In dt.Rows
                If row("JamMasuk").ToString() = jam Then
                    count = Convert.ToInt32(row("Total"))
                    Exit For
                End If
            Next

            ' Calculate bar height
            Dim barHeight As Integer = If(maxValue > 0, CInt((count / maxValue) * maxBarHeight), 0)
            If barHeight < 5 AndAlso count > 0 Then barHeight = 5

            ' Draw bar
            Dim pnlBar As New Panel()
            pnlBar.Size = New Size(barWidth, barHeight)
            pnlBar.Location = New Point(x, startY - barHeight)
            pnlBar.BackColor = Color.FromArgb(0, 123, 255)
            pnlChart.Controls.Add(pnlBar)

            ' Draw count label
            If count > 0 Then
                Dim lblCount As New Label()
                lblCount.Text = count.ToString()
                lblCount.Font = New Font("Segoe UI", 8)
                lblCount.ForeColor = Color.FromArgb(30, 60, 114)
                lblCount.AutoSize = True
                lblCount.Location = New Point(x + barWidth \ 2 - 8, startY - barHeight - 18)
                pnlChart.Controls.Add(lblCount)
            End If

            ' Draw hour label (format jam sesi, mis. "07:30")
            Dim lblHour As New Label()
            lblHour.Text = jam
            lblHour.Font = New Font("Segoe UI", 7)
            lblHour.ForeColor = Color.Gray
            lblHour.AutoSize = True
            lblHour.Location = New Point(x + barWidth \ 2 - 12, startY + 5)
            pnlChart.Controls.Add(lblHour)
        Next
    End Sub

    Private Sub LoadReservationData()
        Dim query As String = "SELECT r.IDReservasi, u.NamaUser as Pengguna, l.NamaLab, r.NomorKursi, r.NamaPeminjam, r.Tanggal, r.JamMasuk, r.JamKeluar
                               FROM reservasi r
                               INNER JOIN user u ON r.IDUser = u.IDUser
                               INNER JOIN lab l ON r.IDLab = l.IDLab"

        ' Apply date filter
        query &= $" WHERE r.Tanggal >= '{dtpDari.Value.ToString("yyyy-MM-dd")}'"
        query &= $" AND r.Tanggal <= '{dtpSampai.Value.ToString("yyyy-MM-dd")}'"

        ' Apply lab filter
        If cboLab.SelectedIndex > 0 Then
            query &= $" AND l.NamaLab = '{cboLab.SelectedItem.ToString()}'"
        End If

        query &= " ORDER BY r.Tanggal DESC, r.JamMasuk"

        dgvLaporan.DataSource = GetData(query)

        If dgvLaporan.Columns.Count > 0 Then
            dgvLaporan.Columns("IDReservasi").Visible = False
            dgvLaporan.Columns("Pengguna").HeaderText = "Pengguna"
            dgvLaporan.Columns("NamaLab").HeaderText = "Lab"
            dgvLaporan.Columns("NomorKursi").HeaderText = "Kursi"
            dgvLaporan.Columns("NamaPeminjam").HeaderText = "Peminjam"
            dgvLaporan.Columns("Tanggal").HeaderText = "Tanggal"
            dgvLaporan.Columns("JamMasuk").HeaderText = "Masuk"
            dgvLaporan.Columns("JamKeluar").HeaderText = "Keluar"

            dgvLaporan.Columns("NomorKursi").Width = 50
            dgvLaporan.Columns("JamMasuk").Width = 55
            dgvLaporan.Columns("JamKeluar").Width = 55
        End If
    End Sub

    Private Sub btnFilter_Click(sender As Object, e As EventArgs) Handles btnFilter.Click
        LoadStatistics()
        LoadReservationData()
    End Sub

    Private Sub btnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
        Try
            Dim sfd As New SaveFileDialog()
            sfd.Filter = "CSV Files (*.csv)|*.csv"
            sfd.FileName = $"Laporan_Reservasi_{DateTime.Now.ToString("yyyyMMdd_HHmmss")}.csv"

            If sfd.ShowDialog() = DialogResult.OK Then
                Dim csv As New System.Text.StringBuilder()

                ' Header
                Dim headers As New List(Of String)
                For Each col As DataGridViewColumn In dgvLaporan.Columns
                    If col.Visible Then
                        headers.Add(col.HeaderText)
                    End If
                Next
                csv.AppendLine(String.Join(",", headers))

                ' Data
                For Each row As DataGridViewRow In dgvLaporan.Rows
                    Dim values As New List(Of String)
                    For Each col As DataGridViewColumn In dgvLaporan.Columns
                        If col.Visible Then
                            Dim cellValue As String = If(row.Cells(col.Index).Value IsNot Nothing, row.Cells(col.Index).Value.ToString(), "")
                            ' Escape commas and quotes
                            If cellValue.Contains(",") OrElse cellValue.Contains("""") Then
                                cellValue = """" & cellValue.Replace("""", """""") & """"
                            End If
                            values.Add(cellValue)
                        End If
                    Next
                    csv.AppendLine(String.Join(",", values))
                Next

                System.IO.File.WriteAllText(sfd.FileName, csv.ToString(), System.Text.Encoding.UTF8)
                MessageBox.Show($"Data berhasil diekspor ke:{vbCrLf}{sfd.FileName}", "Export Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show($"Gagal mengekspor data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class
