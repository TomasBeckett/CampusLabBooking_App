Imports System.Drawing
Imports System.Windows.Forms

Public Class FormManajemenUser
    ' Controls
    Private dgvUser As DataGridView
    Private pnlForm As Panel
    Private txtIDUser As TextBox
    Private txtNamaUser As TextBox
    Private dtpTanggalLahir As DateTimePicker
    Private txtNoWA As TextBox
    Private txtDepartemen As TextBox
    Private cboRole As ComboBox
    Private txtPassword As TextBox
    Private chkShowPassword As CheckBox

    Private WithEvents btnSimpan As Button
    Private WithEvents btnUbah As Button
    Private WithEvents btnHapus As Button
    Private WithEvents btnResetPassword As Button
    Private WithEvents btnBatal As Button

    Private selectedIDUser As String = ""
    Private isEditMode As Boolean = False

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
        lblTitle.Text = "Data Pengguna"
        lblTitle.Font = New Font("Segoe UI", 18, FontStyle.Bold)
        lblTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblTitle.AutoSize = True
        lblTitle.Location = New Point(30, 20)
        panel.Controls.Add(lblTitle)

        ' DataGridView
        dgvUser = New DataGridView()
        dgvUser.Size = New Size(520, 400)
        dgvUser.Location = New Point(30, 70)
        dgvUser.BackgroundColor = Color.White
        dgvUser.BorderStyle = BorderStyle.None
        dgvUser.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvUser.RowHeadersVisible = False
        dgvUser.AllowUserToAddRows = False
        dgvUser.ReadOnly = True
        dgvUser.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvUser.Font = New Font("Segoe UI", 9)
        dgvUser.ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        dgvUser.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 60, 114)
        dgvUser.ColumnHeadersDefaultCellStyle.ForeColor = Color.White
        dgvUser.EnableHeadersVisualStyles = False
        dgvUser.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Bottom
        AddHandler dgvUser.CellClick, AddressOf DgvUser_CellClick
        panel.Controls.Add(dgvUser)

        ' Form Panel
        pnlForm = New Panel()
        pnlForm.Size = New Size(350, 530)
        pnlForm.Location = New Point(580, 70)
        pnlForm.BackColor = Color.White
        panel.Controls.Add(pnlForm)

        ' Form Title
        Dim lblFormTitle As New Label()
        lblFormTitle.Text = "Form Pengguna"
        lblFormTitle.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblFormTitle.ForeColor = Color.FromArgb(30, 60, 114)
        lblFormTitle.AutoSize = True
        lblFormTitle.Location = New Point(20, 15)
        pnlForm.Controls.Add(lblFormTitle)

        Dim formY As Integer = 50

        ' ID User (NIM/NIP)
        Dim lblID As New Label()
        lblID.Text = "NIM / NIP"
        lblID.Font = New Font("Segoe UI", 9)
        lblID.Location = New Point(20, formY)
        lblID.AutoSize = True
        pnlForm.Controls.Add(lblID)
        formY += 22

        txtIDUser = New TextBox()
        txtIDUser.Size = New Size(310, 30)
        txtIDUser.Location = New Point(20, formY)
        txtIDUser.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtIDUser)
        formY += 40

        ' Nama User
        Dim lblNama As New Label()
        lblNama.Text = "Nama Lengkap"
        lblNama.Font = New Font("Segoe UI", 9)
        lblNama.Location = New Point(20, formY)
        lblNama.AutoSize = True
        pnlForm.Controls.Add(lblNama)
        formY += 22

        txtNamaUser = New TextBox()
        txtNamaUser.Size = New Size(310, 30)
        txtNamaUser.Location = New Point(20, formY)
        txtNamaUser.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtNamaUser)
        formY += 40

        ' Tanggal Lahir
        Dim lblTanggal As New Label()
        lblTanggal.Text = "Tanggal Lahir"
        lblTanggal.Font = New Font("Segoe UI", 9)
        lblTanggal.Location = New Point(20, formY)
        lblTanggal.AutoSize = True
        pnlForm.Controls.Add(lblTanggal)
        formY += 22

        dtpTanggalLahir = New DateTimePicker()
        dtpTanggalLahir.Size = New Size(310, 30)
        dtpTanggalLahir.Location = New Point(20, formY)
        dtpTanggalLahir.Font = New Font("Segoe UI", 10)
        dtpTanggalLahir.Format = DateTimePickerFormat.Short
        pnlForm.Controls.Add(dtpTanggalLahir)
        formY += 40

        ' No WA
        Dim lblWA As New Label()
        lblWA.Text = "No. WhatsApp"
        lblWA.Font = New Font("Segoe UI", 9)
        lblWA.Location = New Point(20, formY)
        lblWA.AutoSize = True
        pnlForm.Controls.Add(lblWA)
        formY += 22

        txtNoWA = New TextBox()
        txtNoWA.Size = New Size(310, 30)
        txtNoWA.Location = New Point(20, formY)
        txtNoWA.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtNoWA)
        formY += 40

        ' Departemen
        Dim lblDept As New Label()
        lblDept.Text = "Departemen"
        lblDept.Font = New Font("Segoe UI", 9)
        lblDept.Location = New Point(20, formY)
        lblDept.AutoSize = True
        pnlForm.Controls.Add(lblDept)
        formY += 22

        txtDepartemen = New TextBox()
        txtDepartemen.Size = New Size(310, 30)
        txtDepartemen.Location = New Point(20, formY)
        txtDepartemen.Font = New Font("Segoe UI", 10)
        pnlForm.Controls.Add(txtDepartemen)
        formY += 40

        ' Role
        Dim lblRole As New Label()
        lblRole.Text = "Role"
        lblRole.Font = New Font("Segoe UI", 9)
        lblRole.Location = New Point(20, formY)
        lblRole.AutoSize = True
        pnlForm.Controls.Add(lblRole)
        formY += 22

        cboRole = New ComboBox()
        cboRole.Size = New Size(310, 30)
        cboRole.Location = New Point(20, formY)
        cboRole.Font = New Font("Segoe UI", 10)
        cboRole.DropDownStyle = ComboBoxStyle.DropDownList
        cboRole.Items.AddRange({"user", "admin", "organisasi/dosen/asdos"})
        cboRole.SelectedIndex = 0
        pnlForm.Controls.Add(cboRole)
        formY += 40

        ' Password
        Dim lblPassword As New Label()
        lblPassword.Text = "Password (kosongkan jika tidak diubah)"
        lblPassword.Font = New Font("Segoe UI", 9)
        lblPassword.Location = New Point(20, formY)
        lblPassword.AutoSize = True
        pnlForm.Controls.Add(lblPassword)
        formY += 22

        txtPassword = New TextBox()
        txtPassword.Size = New Size(310, 30)
        txtPassword.Location = New Point(20, formY)
        txtPassword.Font = New Font("Segoe UI", 10)
        txtPassword.PasswordChar = CChar("*")
        pnlForm.Controls.Add(txtPassword)
        formY += 30

        chkShowPassword = New CheckBox()
        chkShowPassword.Text = "Tampilkan password"
        chkShowPassword.Font = New Font("Segoe UI", 8)
        chkShowPassword.Location = New Point(20, formY)
        chkShowPassword.AutoSize = True
        AddHandler chkShowPassword.CheckedChanged, AddressOf ChkShowPassword_Changed
        pnlForm.Controls.Add(chkShowPassword)
        formY += 35

        ' Buttons
        btnSimpan = New Button()
        btnSimpan.Text = "Simpan"
        btnSimpan.Size = New Size(150, 35)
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
        btnUbah.Size = New Size(150, 35)
        btnUbah.Location = New Point(180, formY)
        btnUbah.Font = New Font("Segoe UI", 9)
        btnUbah.BackColor = Color.FromArgb(0, 123, 255)
        btnUbah.ForeColor = Color.White
        btnUbah.FlatStyle = FlatStyle.Flat
        btnUbah.FlatAppearance.BorderSize = 0
        btnUbah.Cursor = Cursors.Hand
        btnUbah.Enabled = False
        pnlForm.Controls.Add(btnUbah)

        formY += 45

        btnHapus = New Button()
        btnHapus.Text = "Hapus"
        btnHapus.Size = New Size(150, 35)
        btnHapus.Location = New Point(20, formY)
        btnHapus.Font = New Font("Segoe UI", 9)
        btnHapus.BackColor = Color.FromArgb(220, 53, 69)
        btnHapus.ForeColor = Color.White
        btnHapus.FlatStyle = FlatStyle.Flat
        btnHapus.FlatAppearance.BorderSize = 0
        btnHapus.Cursor = Cursors.Hand
        btnHapus.Enabled = False
        pnlForm.Controls.Add(btnHapus)

        btnResetPassword = New Button()
        btnResetPassword.Text = "Reset Password"
        btnResetPassword.Size = New Size(150, 35)
        btnResetPassword.Location = New Point(180, formY)
        btnResetPassword.Font = New Font("Segoe UI", 9)
        btnResetPassword.BackColor = Color.FromArgb(255, 152, 0)
        btnResetPassword.ForeColor = Color.White
        btnResetPassword.FlatStyle = FlatStyle.Flat
        btnResetPassword.FlatAppearance.BorderSize = 0
        btnResetPassword.Cursor = Cursors.Hand
        btnResetPassword.Enabled = False
        pnlForm.Controls.Add(btnResetPassword)

        formY += 45

        btnBatal = New Button()
        btnBatal.Text = "Batal / Reset Form"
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

    Private Sub ChkShowPassword_Changed(sender As Object, e As EventArgs)
        If chkShowPassword.Checked Then
            txtPassword.PasswordChar = CChar(vbNullChar)
        Else
            txtPassword.PasswordChar = CChar("*")
        End If
    End Sub

    Private Sub LoadData()
        Dim query As String = "SELECT IDUser, NamaUser, TanggalLahir, NoWA, Departemen, Role FROM user ORDER BY IDUser"
        dgvUser.DataSource = GetData(query)

        If dgvUser.Columns.Count > 0 Then
            dgvUser.Columns("IDUser").HeaderText = "NIM/NIP"
            dgvUser.Columns("NamaUser").HeaderText = "Nama"
            dgvUser.Columns("TanggalLahir").HeaderText = "Tgl Lahir"
            dgvUser.Columns("NoWA").HeaderText = "No. WA"
            dgvUser.Columns("Departemen").HeaderText = "Departemen"
            dgvUser.Columns("Role").HeaderText = "Role"

            dgvUser.Columns("IDUser").Width = 80
            dgvUser.Columns("TanggalLahir").Width = 80
            dgvUser.Columns("Role").Width = 60
        End If
    End Sub

    Private Sub DgvUser_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvUser.Rows(e.RowIndex)
            selectedIDUser = row.Cells("IDUser").Value.ToString()
            txtIDUser.Text = selectedIDUser
            txtIDUser.ReadOnly = True
            txtNamaUser.Text = row.Cells("NamaUser").Value.ToString()

            Dim tglLahir As String = If(row.Cells("TanggalLahir").Value IsNot DBNull.Value, row.Cells("TanggalLahir").Value.ToString(), "")
            If Not String.IsNullOrEmpty(tglLahir) Then
                Try
                    dtpTanggalLahir.Value = DateTime.Parse(tglLahir)
                Catch
                    dtpTanggalLahir.Value = DateTime.Now
                End Try
            End If

            txtNoWA.Text = If(row.Cells("NoWA").Value IsNot DBNull.Value, row.Cells("NoWA").Value.ToString(), "")
            txtDepartemen.Text = If(row.Cells("Departemen").Value IsNot DBNull.Value, row.Cells("Departemen").Value.ToString(), "")

            Dim role As String = row.Cells("Role").Value.ToString().ToLower()
            Select Case role
                Case "admin"
                    cboRole.SelectedIndex = 1
                Case "organisasi"
                    cboRole.SelectedIndex = 2
                Case Else
                    cboRole.SelectedIndex = 0
            End Select

            txtPassword.Clear()
            isEditMode = True
            btnUbah.Enabled = True
            btnHapus.Enabled = True
            btnResetPassword.Enabled = True
        End If
    End Sub

    Private Sub ClearForm()
        selectedIDUser = ""
        isEditMode = False
        txtIDUser.Clear()
        txtIDUser.ReadOnly = False
        txtNamaUser.Clear()
        dtpTanggalLahir.Value = DateTime.Now
        txtNoWA.Clear()
        txtDepartemen.Clear()
        cboRole.SelectedIndex = 0
        txtPassword.Clear()
        btnUbah.Enabled = False
        btnHapus.Enabled = False
        btnResetPassword.Enabled = False
        txtIDUser.Focus()
    End Sub

    Private Function GetRoleValue() As String
        Select Case cboRole.SelectedIndex
            Case 1 : Return "admin"
            Case 2 : Return "organisasi"
            Case Else : Return "user"
        End Select
    End Function

    Private Function ValidateInput() As Boolean
        If String.IsNullOrEmpty(txtIDUser.Text.Trim()) Then
            MessageBox.Show("NIM/NIP harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtIDUser.Focus()
            Return False
        End If

        If String.IsNullOrEmpty(txtNamaUser.Text.Trim()) Then
            MessageBox.Show("Nama lengkap harus diisi!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaUser.Focus()
            Return False
        End If

        If Not isEditMode AndAlso String.IsNullOrEmpty(txtPassword.Text) Then
            MessageBox.Show("Password harus diisi untuk pengguna baru!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPassword.Focus()
            Return False
        End If

        Return True
    End Function

    Private Sub btnSimpan_Click(sender As Object, e As EventArgs) Handles btnSimpan.Click
        If Not ValidateInput() Then Return

        ' Check if ID already exists
        Dim checkQuery As String = $"SELECT COUNT(*) FROM user WHERE IDUser = '{txtIDUser.Text.Trim()}'"
        Dim count As Object = GetSingleValue(checkQuery)
        If count IsNot Nothing AndAlso Convert.ToInt32(count) > 0 Then
            MessageBox.Show("NIM/NIP sudah terdaftar!", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim query As String = $"INSERT INTO user (IDUser, NamaUser, TanggalLahir, NoWA, Departemen, Role, Password)
                                VALUES ('{txtIDUser.Text.Trim()}', '{txtNamaUser.Text.Trim()}',
                                        '{dtpTanggalLahir.Value.ToString("yyyy-MM-dd")}', '{txtNoWA.Text.Trim()}',
                                        '{txtDepartemen.Text.Trim()}', '{GetRoleValue()}',
                                        '{txtPassword.Text}')"

        If ExecuteQuery(query) Then
            MessageBox.Show("Data pengguna berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnUbah_Click(sender As Object, e As EventArgs) Handles btnUbah.Click
        If String.IsNullOrEmpty(selectedIDUser) Then
            MessageBox.Show("Pilih data yang ingin diubah!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not ValidateInput() Then Return

        Dim query As String
        If String.IsNullOrEmpty(txtPassword.Text) Then
            query = $"UPDATE user SET NamaUser = '{txtNamaUser.Text.Trim()}',
                        TanggalLahir = '{dtpTanggalLahir.Value.ToString("yyyy-MM-dd")}',
                        NoWA = '{txtNoWA.Text.Trim()}',
                        Departemen = '{txtDepartemen.Text.Trim()}',
                        Role = '{GetRoleValue()}'
                        WHERE IDUser = '{selectedIDUser}'"
        Else
            query = $"UPDATE user SET NamaUser = '{txtNamaUser.Text.Trim()}',
                        TanggalLahir = '{dtpTanggalLahir.Value.ToString("yyyy-MM-dd")}',
                        NoWA = '{txtNoWA.Text.Trim()}',
                        Departemen = '{txtDepartemen.Text.Trim()}',
                        Role = '{GetRoleValue()}',
                        Password = '{txtPassword.Text}'
                        WHERE IDUser = '{selectedIDUser}'"
        End If

        If ExecuteQuery(query) Then
            MessageBox.Show("Data pengguna berhasil diubah!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            LoadData()
            ClearForm()
        End If
    End Sub

    Private Sub btnHapus_Click(sender As Object, e As EventArgs) Handles btnHapus.Click
        If String.IsNullOrEmpty(selectedIDUser) Then
            MessageBox.Show("Pilih data yang ingin dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Prevent deleting own account
        If selectedIDUser = CurrentUserID Then
            MessageBox.Show("Anda tidak dapat menghapus akun Anda sendiri!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Apakah Anda yakin ingin menghapus pengguna {txtNamaUser.Text}?", "Konfirmasi Hapus", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim query As String = $"DELETE FROM user WHERE IDUser = '{selectedIDUser}'"

            If ExecuteQuery(query) Then
                MessageBox.Show("Data pengguna berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LoadData()
                ClearForm()
            End If
        End If
    End Sub

    Private Sub btnResetPassword_Click(sender As Object, e As EventArgs) Handles btnResetPassword.Click
        If String.IsNullOrEmpty(selectedIDUser) Then
            MessageBox.Show("Pilih pengguna yang ingin direset passwordnya!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show($"Reset password untuk {txtNamaUser.Text} menjadi '123456'?", "Konfirmasi Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.Yes Then
            Dim query As String = $"UPDATE user SET Password = '123456' WHERE IDUser = '{selectedIDUser}'"

            If ExecuteQuery(query) Then
                MessageBox.Show("Password berhasil direset menjadi '123456'!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        End If
    End Sub

    Private Sub btnBatal_Click(sender As Object, e As EventArgs) Handles btnBatal.Click
        ClearForm()
    End Sub

End Class
