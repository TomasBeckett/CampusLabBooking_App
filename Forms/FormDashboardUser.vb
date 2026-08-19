Imports System.Data
Imports System.Drawing
Imports System.Windows.Forms

Public Class FormDashboardUser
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
    Private WithEvents btnBookingLab As Button
    Private WithEvents btnRiwayat As Button
    Private WithEvents btnLogout As Button

    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        ' Form Settings
        Me.Text = "Dashboard User - Booking Lab Agape"
        Me.Size = New Size(1200, 700)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.BackColor = Color.FromArgb(240, 240, 245)
        Me.MinimumSize = New Size(1000, 600)

        ' Sidebar Panel
        pnlSidebar = New Panel()
        pnlSidebar.Size = New Size(250, Me.ClientSize.Height)
        pnlSidebar.Location = New Point(0, 0)
        pnlSidebar.BackColor = Color.FromArgb(42, 87, 141)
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
        separator.BackColor = Color.FromArgb(100, 140, 190)
        pnlSidebar.Controls.Add(separator)

        ' Menu Buttons
        Dim menuY As Integer = 120

        btnDashboard = CreateMenuButton("Dashboard", menuY)
        btnDashboard.BackColor = Color.FromArgb(0, 122, 204)
        pnlSidebar.Controls.Add(btnDashboard)
        menuY += 50

        btnBookingLab = CreateMenuButton("Booking Lab", menuY)
        pnlSidebar.Controls.Add(btnBookingLab)
        menuY += 50

        btnRiwayat = CreateMenuButton("Riwayat Saya", menuY)
        pnlSidebar.Controls.Add(btnRiwayat)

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
        lblWelcome.Text = $"Selamat Datang, {CurrentUserName}"
        lblWelcome.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblWelcome.ForeColor = Color.FromArgb(42, 87, 141)
        lblWelcome.AutoSize = True
        lblWelcome.Location = New Point(30, 15)
        pnlHeader.Controls.Add(lblWelcome)

        ' User Info Label
        lblUserInfo = New Label()
        lblUserInfo.Text = $"{CurrentUserID} - {CurrentUserDepartemen}"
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
        btn.BackColor = Color.FromArgb(42, 87, 141)
        btn.FlatStyle = FlatStyle.Flat
        btn.FlatAppearance.BorderSize = 0
        btn.TextAlign = ContentAlignment.MiddleLeft
        btn.Cursor = Cursors.Hand

        AddHandler btn.MouseEnter, Sub(s, e)
                                       If btn.BackColor <> Color.FromArgb(0, 122, 204) Then
                                           btn.BackColor = Color.FromArgb(62, 107, 161)
                                       End If
                                   End Sub
        AddHandler btn.MouseLeave, Sub(s, e)
                                       If btn.BackColor <> Color.FromArgb(0, 122, 204) Then
                                           btn.BackColor = Color.FromArgb(42, 87, 141)
                                       End If
                                   End Sub
        Return btn
    End Function

    Private Sub ResetMenuButtons()
        btnDashboard.BackColor = Color.FromArgb(42, 87, 141)
        btnBookingLab.BackColor = Color.FromArgb(42, 87, 141)
        btnRiwayat.BackColor = Color.FromArgb(42, 87, 141)
    End Sub

    Private Sub LoadDashboardContent()
        pnlContent.Controls.Clear()

        ' Title
        Dim lblPageTitle As New Label()
        lblPageTitle.Text = "Dashboard"
        lblPageTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblPageTitle.ForeColor = Color.FromArgb(42, 87, 141)
        lblPageTitle.AutoSize = True
        lblPageTitle.Location = New Point(30, 20)
        pnlContent.Controls.Add(lblPageTitle)

        ' Stats Cards
        CreateStatCard("Reservasi Saya", GetMyReservasiCount().ToString(), Color.FromArgb(0, 122, 204), 30, 80)
        CreateStatCard("Reservasi Aktif", GetMyActiveReservasiCount().ToString(), Color.FromArgb(40, 167, 69), 250, 80)

        ' Lab List
        Dim lblLabList As New Label()
        lblLabList.Text = "Daftar Laboratorium"
        lblLabList.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblLabList.ForeColor = Color.FromArgb(42, 87, 141)
        lblLabList.AutoSize = True
        lblLabList.Location = New Point(30, 230)
        pnlContent.Controls.Add(lblLabList)

        ' Load Labs
        Dim query As String = "SELECT * FROM lab"
        Dim dt As DataTable = GetData(query)
        Dim labY As Integer = 270

        For Each row As DataRow In dt.Rows
            CreateLabCard(row("NamaLab").ToString(), row("Lokasi").ToString(), Convert.ToInt32(row("Kapasitas")), Convert.ToInt32(row("IDLab")), 30, labY)
            labY += 110
        Next

        ' My Recent Reservations
        Dim lblRecent As New Label()
        lblRecent.Text = "Reservasi Terbaru Saya"
        lblRecent.Font = New Font("Segoe UI", 14, FontStyle.Bold)
        lblRecent.ForeColor = Color.FromArgb(42, 87, 141)
        lblRecent.AutoSize = True
        lblRecent.Location = New Point(500, 230)
        pnlContent.Controls.Add(lblRecent)

        Dim dgvRecent As New DataGridView()
        dgvRecent.Size = New Size(400, 300)
        dgvRecent.Location = New Point(500, 270)
        dgvRecent.BackgroundColor = Color.White
        dgvRecent.BorderStyle = BorderStyle.None
        dgvRecent.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvRecent.RowHeadersVisible = False
        dgvRecent.AllowUserToAddRows = False
        dgvRecent.ReadOnly = True
        dgvRecent.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvRecent.Font = New Font("Segoe UI", 9)
        dgvRecent.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvRecent.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(42, 87, 141)
        dgvRecent.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvRecent.EnableHeadersVisualStyles = False

        Dim queryRecent As String = $"SELECT l.NamaLab, r.NomorKursi, r.Tanggal, r.JamMasuk, r.JamKeluar
                                      FROM reservasi r
                                      INNER JOIN lab l ON r.IDLab = l.IDLab
                                      WHERE r.IDUser = '{CurrentUserID}'
                                      ORDER BY r.TanggalDibuat DESC LIMIT 5"
        dgvRecent.DataSource = GetData(queryRecent)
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

    Private Sub CreateLabCard(namaLab As String, lokasi As String, kapasitas As Integer, idLab As Integer, x As Integer, y As Integer)
        Dim pnlCard As New Panel()
        pnlCard.Size = New Size(420, 90)
        pnlCard.Location = New Point(x, y)
        pnlCard.BackColor = Color.White
        pnlCard.Cursor = Cursors.Hand

        Dim lblNama As New Label()
        lblNama.Text = namaLab
        lblNama.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblNama.ForeColor = Color.FromArgb(42, 87, 141)
        lblNama.AutoSize = True
        lblNama.Location = New Point(20, 15)
        pnlCard.Controls.Add(lblNama)

        Dim lblLokasi As New Label()
        lblLokasi.Text = lokasi
        lblLokasi.Font = New Font("Segoe UI", 9)
        lblLokasi.ForeColor = Color.Gray
        lblLokasi.AutoSize = True
        lblLokasi.Location = New Point(20, 40)
        pnlCard.Controls.Add(lblLokasi)

        Dim lblKapasitas As New Label()
        lblKapasitas.Text = $"Kapasitas: {kapasitas} kursi"
        lblKapasitas.Font = New Font("Segoe UI", 9)
        lblKapasitas.ForeColor = Color.Gray
        lblKapasitas.AutoSize = True
        lblKapasitas.Location = New Point(20, 60)
        pnlCard.Controls.Add(lblKapasitas)

        Dim btnBook As New Button()
        btnBook.Text = "Booking"
        btnBook.Size = New Size(80, 30)
        btnBook.Location = New Point(320, 30)
        btnBook.Font = New Font("Segoe UI", 9)
        btnBook.BackColor = Color.FromArgb(0, 122, 204)
        btnBook.ForeColor = Color.White
        btnBook.FlatStyle = FlatStyle.Flat
        btnBook.FlatAppearance.BorderSize = 0
        btnBook.Tag = idLab
        AddHandler btnBook.Click, AddressOf BtnBook_Click
        pnlCard.Controls.Add(btnBook)

        pnlContent.Controls.Add(pnlCard)
    End Sub

    Private Sub BtnBook_Click(sender As Object, e As EventArgs)
        Dim btn As Button = DirectCast(sender, Button)
        Dim idLab As Integer = Convert.ToInt32(btn.Tag)

        ResetMenuButtons()
        btnBookingLab.BackColor = Color.FromArgb(0, 122, 204)

        If IsOrganisasi() Then
            Dim frmOrg As New FormBookingOrganisasi()
            frmOrg.ShowInPanel(pnlContent)
        Else
            Dim frmBooking As New FormBookingLab(idLab)
            frmBooking.ShowInPanel(pnlContent)
        End If
    End Sub

    Private Function GetMyReservasiCount() As Integer
        Dim result As Object = GetSingleValue($"SELECT COUNT(*) FROM reservasi WHERE IDUser = '{CurrentUserID}'")
        Return If(result IsNot Nothing, Convert.ToInt32(result), 0)
    End Function

    Private Function GetMyActiveReservasiCount() As Integer
        Dim today As String = DateTime.Now.ToString("yyyy-MM-dd")
        Dim result As Object = GetSingleValue($"SELECT COUNT(*) FROM reservasi WHERE IDUser = '{CurrentUserID}' AND Tanggal >= '{today}'")
        Return If(result IsNot Nothing, Convert.ToInt32(result), 0)
    End Function

    ' Menu Click Handlers
    Private Sub btnDashboard_Click(sender As Object, e As EventArgs) Handles btnDashboard.Click
        ResetMenuButtons()
        btnDashboard.BackColor = Color.FromArgb(0, 122, 204)
        LoadDashboardContent()
    End Sub

    Private Sub btnBookingLab_Click(sender As Object, e As EventArgs) Handles btnBookingLab.Click
        ResetMenuButtons()
        btnBookingLab.BackColor = Color.FromArgb(0, 122, 204)

        If IsOrganisasi() Then
            Dim frmOrg As New FormBookingOrganisasi()
            frmOrg.ShowInPanel(pnlContent)
        Else
            Dim idLab As Object = GetSingleValue("SELECT IDLab FROM lab LIMIT 1")
            If idLab IsNot Nothing Then
                Dim frmBooking As New FormBookingLab(Convert.ToInt32(idLab))
                frmBooking.ShowInPanel(pnlContent)
            Else
                MessageBox.Show("Belum ada laboratorium yang tersedia.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub btnRiwayat_Click(sender As Object, e As EventArgs) Handles btnRiwayat.Click
        ResetMenuButtons()
        btnRiwayat.BackColor = Color.FromArgb(0, 122, 204)
        Dim frmRiwayat As New FormRiwayatReservasi()
        frmRiwayat.ShowInPanel(pnlContent)
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        If MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Logout()
            Me.Close()
        End If
    End Sub

End Class
