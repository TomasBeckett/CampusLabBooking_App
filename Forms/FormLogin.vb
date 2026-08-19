Imports System.Drawing
Imports System.Windows.Forms

Public Class FormLogin
    Inherits Form

    ' Controls
    Private WithEvents btnLogin As Button
    Private WithEvents btnKeluar As Button
    Private txtUserID As TextBox
    Private txtPassword As TextBox
    Private lblTitle As Label
    Private lblSubtitle As Label
    Private lblUserID As Label
    Private lblPassword As Label
    Private pnlMain As Panel
    Private pnlHeader As Panel
    Private chkShowPassword As CheckBox

    Public Sub New()
        InitializeComponent()
        InitializeDatabase()
    End Sub

    Private Sub InitializeComponent()
        ' Form Settings
        Me.Text = "Booking Lab Agape - Login"
        Me.Size = New Size(450, 500)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.FormBorderStyle = FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.BackColor = Color.FromArgb(240, 240, 245)

        ' Header Panel
        pnlHeader = New Panel()
        pnlHeader.Size = New Size(450, 120)
        pnlHeader.Location = New Point(0, 0)
        pnlHeader.BackColor = Color.FromArgb(0, 102, 204)
        Me.Controls.Add(pnlHeader)

        ' Title Label
        lblTitle = New Label()
        lblTitle.Text = "BOOKING LAB AGAPE"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.White
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(85, 30)
        pnlHeader.Controls.Add(lblTitle)

        ' Subtitle Label
        lblSubtitle = New Label()
        lblSubtitle.Text = "Sistem Manajemen Reservasi Laboratorium"
        lblSubtitle.Font = New Font("Segoe UI", 9)
        lblSubtitle.ForeColor = Color.FromArgb(200, 220, 255)
        lblSubtitle.AutoSize = True
        lblSubtitle.Location = New Point(95, 70)
        pnlHeader.Controls.Add(lblSubtitle)

        ' Main Panel
        pnlMain = New Panel()
        pnlMain.Size = New Size(380, 280)
        pnlMain.Location = New Point(35, 150)
        pnlMain.BackColor = Color.White
        pnlMain.BorderStyle = BorderStyle.None
        Me.Controls.Add(pnlMain)

        ' Add shadow effect (simple border)
        AddHandler pnlMain.Paint, AddressOf PnlMain_Paint

        ' User ID Label
        lblUserID = New Label()
        lblUserID.Text = "NIM / NIP"
        lblUserID.Font = New Font("Segoe UI", 10)
        lblUserID.ForeColor = Color.FromArgb(60, 60, 60)
        lblUserID.Location = New Point(30, 30)
        lblUserID.AutoSize = True
        pnlMain.Controls.Add(lblUserID)

        ' User ID TextBox
        txtUserID = New TextBox()
        txtUserID.Size = New Size(320, 35)
        txtUserID.Location = New Point(30, 55)
        txtUserID.Font = New Font("Segoe UI", 11)
        txtUserID.BorderStyle = BorderStyle.FixedSingle
        pnlMain.Controls.Add(txtUserID)

        ' Password Label
        lblPassword = New Label()
        lblPassword.Text = "Kata Sandi"
        lblPassword.Font = New Font("Segoe UI", 10)
        lblPassword.ForeColor = Color.FromArgb(60, 60, 60)
        lblPassword.Location = New Point(30, 100)
        lblPassword.AutoSize = True
        pnlMain.Controls.Add(lblPassword)

        ' Password TextBox
        txtPassword = New TextBox()
        txtPassword.Size = New Size(320, 35)
        txtPassword.Location = New Point(30, 125)
        txtPassword.Font = New Font("Segoe UI", 11)
        txtPassword.BorderStyle = BorderStyle.FixedSingle
        txtPassword.PasswordChar = CChar("*")
        pnlMain.Controls.Add(txtPassword)

        ' Show Password CheckBox
        chkShowPassword = New CheckBox()
        chkShowPassword.Text = "Tampilkan kata sandi"
        chkShowPassword.Font = New Font("Segoe UI", 9)
        chkShowPassword.Location = New Point(30, 160)
        chkShowPassword.AutoSize = True
        AddHandler chkShowPassword.CheckedChanged, AddressOf ChkShowPassword_CheckedChanged
        pnlMain.Controls.Add(chkShowPassword)

        ' Login Button
        btnLogin = New Button()
        btnLogin.Text = "MASUK"
        btnLogin.Size = New Size(320, 40)
        btnLogin.Location = New Point(30, 195)
        btnLogin.Font = New Font("Segoe UI", 11, FontStyle.Bold)
        btnLogin.BackColor = Color.FromArgb(0, 102, 204)
        btnLogin.ForeColor = Color.White
        btnLogin.FlatStyle = FlatStyle.Flat
        btnLogin.FlatAppearance.BorderSize = 0
        btnLogin.Cursor = Cursors.Hand
        pnlMain.Controls.Add(btnLogin)

        ' Keluar Button
        btnKeluar = New Button()
        btnKeluar.Text = "KELUAR"
        btnKeluar.Size = New Size(320, 35)
        btnKeluar.Location = New Point(30, 240)
        btnKeluar.Font = New Font("Segoe UI", 10)
        btnKeluar.BackColor = Color.FromArgb(220, 220, 220)
        btnKeluar.ForeColor = Color.FromArgb(60, 60, 60)
        btnKeluar.FlatStyle = FlatStyle.Flat
        btnKeluar.FlatAppearance.BorderSize = 0
        btnKeluar.Cursor = Cursors.Hand
        pnlMain.Controls.Add(btnKeluar)

        ' Footer Label
        Dim lblFooter As New Label()
        lblFooter.Text = "Universitas Kristen Duta Wacana - 2026"
        lblFooter.Font = New Font("Segoe UI", 8)
        lblFooter.ForeColor = Color.Gray
        lblFooter.AutoSize = True
        lblFooter.Location = New Point(130, 445)
        Me.Controls.Add(lblFooter)

        ' Enter key to login
        Me.AcceptButton = btnLogin
    End Sub

    Private Sub PnlMain_Paint(sender As Object, e As PaintEventArgs)
        Dim rect As New Rectangle(0, 0, pnlMain.Width - 1, pnlMain.Height - 1)
        e.Graphics.DrawRectangle(New Pen(Color.FromArgb(200, 200, 200)), rect)
    End Sub

    Private Sub ChkShowPassword_CheckedChanged(sender As Object, e As EventArgs)
        If chkShowPassword.Checked Then
            txtPassword.PasswordChar = CChar(vbNullChar)
        Else
            txtPassword.PasswordChar = CChar("*")
        End If
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim userID As String = txtUserID.Text.Trim()
        Dim password As String = txtPassword.Text

        ' Validasi input
        If String.IsNullOrEmpty(userID) Then
            MessageBox.Show("Silakan masukkan NIM/NIP!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtUserID.Focus()
            Return
        End If

        If String.IsNullOrEmpty(password) Then
            MessageBox.Show("Silakan masukkan kata sandi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return
        End If

        ' Proses login
        If Login(userID, password) Then
            MessageBox.Show($"Selamat datang, {CurrentUserName}!", "Login Berhasil", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Arahkan ke dashboard sesuai role
            Me.Hide()
            If IsAdmin() Then
                Dim frmAdmin As New FormDashboardAdmin()
                frmAdmin.ShowDialog()
            Else
                Dim frmUser As New FormDashboardUser()
                frmUser.ShowDialog()
            End If

            ' Setelah logout, tampilkan kembali form login
            txtUserID.Clear()
            txtPassword.Clear()
            Me.Show()
        Else
            MessageBox.Show("NIM/NIP atau kata sandi salah!", "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtPassword.Clear()
            txtPassword.Focus()
        End If
    End Sub

    Private Sub btnKeluar_Click(sender As Object, e As EventArgs) Handles btnKeluar.Click
        If MessageBox.Show("Apakah Anda yakin ingin keluar?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

End Class
