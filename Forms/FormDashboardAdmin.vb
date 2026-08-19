Imports System.Drawing
Imports System.Windows.Forms

Public Class FormDashboardAdmin
    Inherits Form

    ' Controls
    Private pnlSidebar As Panel
    Private pnlHeader As Panel
    Private pnlContent As Panel
    Private lblTitle As Label
    Private lblWelcome As Label
    Private lblUserInfo As Label

    ' Menu Buttons
    Private WithEvents btnDashboard As Button
    Private WithEvents btnManajemenLab As Button
    Private WithEvents btnReservasi As Button
    Private WithEvents btnDataPengguna As Button
    Private WithEvents btnLaporan As Button
    Private WithEvents btnLogout As Button

    ' Dashboard Stats
    Private lblTotalLab As Label
    Private lblTotalUser As Label
    Private lblTotalReservasi As Label
    Private lblReservasiHariIni As Label

    Public Sub New()
        InitializeComponent()
        LoadDashboardStats()
    End Sub

    Private Sub InitializeComponent()
        ' Form Settings
        Me.Text = "Dashboard Admin - Booking Lab Agape"
        Me.Size = New Size(1200, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(240, 240, 245)
        Me.MinimumSize = New Size(1000, 600)

        ' Sidebar Panel
        pnlSidebar = New Panel()
        pnlSidebar.Size = New Size(250, Me.ClientSize.Height)
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.BackColor = Color.FromArgb(30, 60, 114)
        pnlSidebar.Dock = DockStyle.Left
        Me.Controls.Add(pnlSidebar)

        ' App Title in Sidebar
        lblTitle = New Label()
        lblTitle.Text = "BOOKING LAB" & vbCrLf & "AGAPE"
        lblTitle.Font = New Font("Segoe UI", 16, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.Size = New Size(250, 70)
        lblTitle.Location = New Point(0, 20)
        lblTitle.TextAlign = ContentAlignment.MiddleCenter
        pnlSidebar.Controls.Add(lblTitle)

        ' Separator
        Dim separator As New Panel()
        separator.Size = New Size(200, 1)
        separator.Location = New Point(25, 100)
        separator.BackColor = Color.FromArgb(100, 130, 180)
        pnlSidebar.Controls.Add(separator)

        ' Menu Buttons
        Dim menuY As Integer = 120

        btnDashboard = CreateMenuButton("Dashboard", menuY)
        btnDashboard.BackColor = Color.FromArgb(0, 102, 204)
        pnlSidebar.Controls.Add(btnDashboard)
        menuY += 50

        btnManajemenLab = CreateMenuButton("Manajemen Lab", menuY)
        pnlSidebar.Controls.Add(btnManajemenLab)
        menuY += 50

        btnReservasi = CreateMenuButton("Daftar Reservasi", menuY)
        pnlSidebar.Controls.Add(btnReservasi)
        menuY += 50

        btnDataPengguna = CreateMenuButton("Data Pengguna", menuY)
        pnlSidebar.Controls.Add(btnDataPengguna)
        menuY += 50

        btnLaporan = CreateMenuButton("Laporan & Statistik", menuY)
        pnlSidebar.Controls.Add(btnLaporan)

        ' Logout Button at bottom
        btnLogout = New Button()
        btnLogout.Text = "Logout"
        btnLogout.Size = New Size(200, 40)
        btnLogout.Location = New Point(25, pnlSidebar.Height - 100)
        btnLogout.Font = New Font("Segoe UI", 10)
        btnLogout.ForeColor = Color.White
        btnLogout.BackColor = Color.FromArgb(180, 60, 60)
        btnLogout.FlatStyle = FlatStyle.Flat
        btnLogout.FlatAppearance.BorderSize = 0
        btnLogout.Cursor = Cursors.Hand
        btnLogout.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        pnlSidebar.Controls.Add(btnLogout)

        ' Header Panel
        pnlHeader = New Panel()
        pnlHeader.Size = New Size(Me.ClientSize.Width - 250, 70)
        pnlHeader.Location = New Point(250, 0)
        pnlHeader.BackColor = Color.White
        pnlHeader.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        Me.Controls.Add(pnlHeader)

        ' Welcome Label
        lblWelcome = New Label()
        lblWelcome.Text = "Selamat Datang, Admin"
        lblWelcome.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblWelcome.ForeColor = Color.FromArgb(30, 60, 114)
        lblWelcome.AutoSize = True
        lblWelcome.Location = New Point(30, 15)
        pnlHeader.Controls.Add(lblWelcome)

        ' User Info Label
        lblUserInfo = New Label()
        lblUserInfo.Text = $"{CurrentUserName} ({CurrentUserID})"
        lblUserInfo.Font = New Font("Segoe UI", 9)
        lblUserInfo.ForeColor = Color.Gray
        lblUserInfo.AutoSize = True
        lblUserInfo.Location = New Point(30, 42)
        pnlHeader.Controls.Add(lblUserInfo)

        ' Content Panel
        pnlContent = New Panel()
        pnlContent.Size = New Size(Me.ClientSize.Width - 250, Me.ClientSize.Height - 70)
        pnlContent.Location = New Point(250, 70)
        pnlContent.BackColor = Color.FromArgb(240, 240, 245)
        pnlContent.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        pnlContent.AutoScroll = True
        Me.Controls.Add(pnlContent)

        ' Load Dashboard Content
        LoadDashboardContent()
    End Sub

    Private Function CreateMenuButton(text As String, y As Integer) As Button
        Dim btn As New Button()
        btn.Text = "   " & text
        btn.Size = New Size(250, 45)
        btn.Location = New Point(0, y)
        btn.Font = New Font("Segoe UI", 10)
        btn.ForeColor = Color.White
        btn.BackColor = Color.FromArgb(30, 60, 114)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Cursor = Cursors.Hand

        AddHandler btn.MouseEnter, Sub(s, e)
                                       If btn.BackColor <> Color.FromArgb(0, 102, 204) Then
                                           btn.BackColor = Color.FromArgb(50, 80, 134)
                                       End If
                                   End Sub
        AddHandler btn.MouseLeave, Sub(s, e)
                                       If btn.BackColor <> Color.FromArgb(0, 102, 204) Then
                                           btn.BackColor = Color.FromArgb(30, 60, 114)
                                       End If
                                   End Sub
        Return btn
    End Function

    Private Sub ResetMenuButtons()
        btnDashboard.BackColor = Color.FromArgb(30, 60, 114)
        btnManajemenLab.BackColor = Color.FromArgb(30, 60, 114)
        btnReservasi.BackColor = Color.FromArgb(30, 60, 114)
        btnDataPengguna.BackColor = Color.FromArgb(30, 60, 114)
        btnLaporan.BackColor = Color.FromArgb(30, 60, 114)
    End Sub

    Private Sub LoadDashboardContent()
        pnlContent.Controls.Clear()

        ' Title
        Dim lblPageTitle As New Label()
        lblPageTitle.Text = "Dashboard Overview"
        lblPageTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblPageTitle.AutoSize = True
        lblPageTitle.Location = New Point(30, 20)
        pnlContent.Controls.Add(lblPageTitle)

        ' Stats Cards
        CreateStatCard("Total Laboratorium", GetLabCount().ToString(), Color.FromArgb(0, 102, 204), 30, 80)
        CreateStatCard("Total Pengguna", GetUserCount().ToString(), Color.FromArgb(40, 167, 69), 250, 80)
        CreateStatCard("Total Reservasi", GetReservasiCount().ToString(), Color.FromArgb(255, 152, 0), 470, 80)
        CreateStatCard("Reservasi Hari Ini", GetReservasiHariIni().ToString(), Color.FromArgb(220, 53, 69), 690, 80)

        ' Recent Reservations
        Dim lblRecent As New Label()
        lblRecent.Text = "Reservasi Terbaru"
        lblRecent.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblRecent.ForeColor = Color.FromArgb(30, 60, 114)
        lblRecent.AutoSize = True
        lblRecent.Location = New Point(30, 230)
        pnlContent.Controls.Add(lblRecent)

        ' DataGridView for recent reservations
        Dim dgvRecent As New DataGridView()
        dgvRecent.Size = New Size(870, 300)
        dgvRecent.Location = New Point(30, 270)
        dgvRecent.BackgroundColor = Color.White
        dgvRecent.BorderStyle = BorderStyle.None
        dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRecent.RowHeadersVisible = False
        dgvRecent.AllowUserToAddRows = False
        dgvRecent.ReadOnly = True
        dgvRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecent.Font = New Font("Segoe UI", 9)
        dgvRecent.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvRecent.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 60, 114)
        dgvRecent.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvRecent.EnableHeadersVisualStyles = False
        dgvRecent.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right

        ' Load recent reservations
        Dim query As String = "SELECT r.IDReservasi, r.NamaPeminjam, l.NamaLab, r.NomorKursi, r.Tanggal, r.JamMasuk, r.JamKeluar
                               FROM reservasi r
                               INNER JOIN lab l ON r.IDLab = l.IDLab
                               ORDER BY r.TanggalDibuat DESC LIMIT 10"
        dgvRecent.DataSource = GetData(query)
        pnlContent.Controls.Add(dgvRecent)
    End Sub

    Private Sub CreateStatCard(title As String, value As String, color As Color, x As Integer, y As Integer)
        Dim pnlCard As New Panel()
        pnlCard.Size = New Size(200, 120)
        pnlCard.Location = New Point(x, y)
        pnlCard.BackColor = Color.White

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

        Dim pnlAccent As New Panel()
        pnlAccent.Size = New Size(5, 120)
        pnlAccent.Location = New Point(0, 0)
        pnlAccent.BackColor = color
        pnlCard.Controls.Add(pnlAccent)

        pnlContent.Controls.Add(pnlCard)
    End Sub

    Private Sub LoadDashboardStats()
        lblWelcome.Text = $"Selamat Datang, {CurrentUserName}"
    End Sub

    Private Function GetLabCount() As Integer
        Dim result As Object = GetSingleValue("SELECT COUNT(*) FROM lab")
        Return If(result IsNot Nothing, Convert.ToInt32(result), 0)
    End Function

    Private Function GetUserCount() As Integer
        Dim result As Object = GetSingleValue("SELECT COUNT(*) FROM user")
        Return If(result IsNot Nothing, Convert.ToInt32(result), 0)
    End Function

    Private Function GetReservasiCount() As Integer
        Dim result As Object = GetSingleValue("SELECT COUNT(*) FROM reservasi")
        Return If(result IsNot Nothing, Convert.ToInt32(result), 0)
    End Function

    Private Function GetReservasiHariIni() As Integer
        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
        Dim result As Object = GetSingleValue($"SELECT COUNT(*) FROM reservasi WHERE Tanggal = '{today}'")
        Return If(result IsNot Nothing, Convert.ToInt32(result), 0)
    End Function

    ' Menu Click Handlers
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ResetMenuButtons()
        btnDashboard.BackColor = Color.FromArgb(0, 102, 204)
        LoadDashboardContent()
    End Sub

    Private Sub btnManajemenLab_Click(sender As Object, e As EventArgs) Handles btnManajemenLab.Click
        ResetMenuButtons()
        btnManajemenLab.BackColor = Color.FromArgb(0, 102, 204)
        Dim frmLab As New FormManajemenLab()
        frmLab.ShowInPanel(pnlContent)
    End Sub

    Private Sub btnReservasi_Click(sender As Object, e As EventArgs) Handles btnReservasi.Click
        ResetMenuButtons()
        btnReservasi.BackColor = Color.FromArgb(0, 102, 204)
        Dim frmReservasi As New FormReservasi()
        frmReservasi.ShowInPanel(pnlContent)
    End Sub

    Private Sub btnDataPengguna_Click(sender As Object, e As EventArgs) Handles btnDataPengguna.Click
        ResetMenuButtons()
        btnDataPengguna.BackColor = Color.FromArgb(0, 102, 204)
        Dim frmUser As New FormManajemenUser()
        frmUser.ShowInPanel(pnlContent)
    End Sub

    Private Sub btnLaporan_Click(sender As Object, e As EventArgs) Handles btnLaporan.Click
        ResetMenuButtons()
        btnLaporan.BackColor = Color.FromArgb(0, 102, 204)
        Dim frmLaporan As New FormLaporan()
        frmLaporan.ShowInPanel(pnlContent)
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Logout()
            Me.Close()
        End If
    End Sub

End Class
