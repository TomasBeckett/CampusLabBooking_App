Imports MySql.Data.MySqlClient
Imports System.Data
Imports System.Windows.Forms

Module ModuleDatabase
    ' ============================================
    ' KONFIGURASI DATABASE - SESUAIKAN DENGAN SETTING ANDA
    ' ============================================
    Private Const DB_SERVER As String = "localhost"
    Private Const DB_NAME As String = "booking_lab_agape"
    Private Const DB_USER As String = "root"
    Private Const DB_PASSWORD As String = ""
    Private Const DB_PORT As String = "3306"

    Private connectionString As String = $"Server={DB_SERVER};Port={DB_PORT};Database={DB_NAME};Uid={DB_USER};Pwd={DB_PASSWORD};"

    ' Koneksi database
    Public conn As MySqlConnection

    ' ============================================
    ' FUNGSI KONEKSI DATABASE
    ' ============================================
    Public Function OpenConnection() As Boolean
        Try
            conn = New MySqlConnection(connectionString)
            conn.Open()
            Return True
        Catch ex As Exception
            MessageBox.Show("Gagal terhubung ke database: " & ex.Message, "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        End Try
    End Function

    Public Sub CloseConnection()
        If conn IsNot Nothing AndAlso conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

    ' ============================================
    ' FUNGSI EXECUTE QUERY (INSERT, UPDATE, DELETE)
    ' ============================================
    Public Function ExecuteQuery(query As String) As Boolean
        Try
            If OpenConnection() Then
                Dim cmd As New MySqlCommand(query, conn)
                cmd.ExecuteNonQuery()
                CloseConnection()
                Return True
            End If
            Return False
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
            Return False
        End Try
    End Function

    ' ============================================
    ' FUNGSI GET DATA (SELECT)
    ' ============================================
    Public Function GetData(query As String) As DataTable
        Dim dt As New DataTable()
        Try
            If OpenConnection() Then
                Dim adapter As New MySqlDataAdapter(query, conn)
                adapter.Fill(dt)
                CloseConnection()
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
        End Try
        Return dt
    End Function

    ' ============================================
    ' FUNGSI GET SINGLE VALUE
    ' ============================================
    Public Function GetSingleValue(query As String) As Object
        Dim result As Object = Nothing
        Try
            If OpenConnection() Then
                Dim cmd As New MySqlCommand(query, conn)
                result = cmd.ExecuteScalar()
                CloseConnection()
            End If
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            CloseConnection()
        End Try
        Return result
    End Function

    ' ============================================
    ' INISIALISASI DATABASE - BUAT TABEL JIKA BELUM ADA
    ' ============================================
    Public Sub InitializeDatabase()
        Try
            ' Buat database jika belum ada
            Dim connCreate As New MySqlConnection($"Server={DB_SERVER};Port={DB_PORT};Uid={DB_USER};Pwd={DB_PASSWORD};")
            connCreate.Open()
            Dim cmdCreate As New MySqlCommand($"CREATE DATABASE IF NOT EXISTS `{DB_NAME}`;", connCreate)
            cmdCreate.ExecuteNonQuery()
            connCreate.Close()

            ' Buat tabel User
            Dim createUserTable As String = "
                CREATE TABLE IF NOT EXISTS `user` (
                    `IDUser` VARCHAR(10) PRIMARY KEY,
                    `NamaUser` VARCHAR(50) NOT NULL,
                    `TanggalLahir` VARCHAR(10),
                    `NoWA` VARCHAR(20),
                    `Departemen` VARCHAR(50),
                    `Role` VARCHAR(10) NOT NULL DEFAULT 'user',
                    `Password` VARCHAR(255) NOT NULL
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
            ExecuteQuery(createUserTable)

            ' Buat tabel Lab
            Dim createLabTable As String = "
                CREATE TABLE IF NOT EXISTS `lab` (
                    `IDLab` INT AUTO_INCREMENT PRIMARY KEY,
                    `NamaLab` VARCHAR(50) NOT NULL,
                    `Kapasitas` INT NOT NULL DEFAULT 30,
                    `Lokasi` VARCHAR(100),
                    `Keterangan` VARCHAR(200)
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
            ExecuteQuery(createLabTable)

            ' Buat tabel Reservasi
            Dim createReservasiTable As String = "
                CREATE TABLE IF NOT EXISTS `reservasi` (
                    `IDReservasi` INT AUTO_INCREMENT PRIMARY KEY,
                    `IDUser` VARCHAR(10) NOT NULL,
                    `IDLab` INT NOT NULL,
                    `NomorKursi` INT NOT NULL,
                    `NamaPeminjam` VARCHAR(50) NOT NULL,
                    `Tanggal` VARCHAR(10) NOT NULL,
                    `JamMasuk` VARCHAR(5) NOT NULL,
                    `JamKeluar` VARCHAR(5) NOT NULL,
                    `TanggalDibuat` DATETIME DEFAULT CURRENT_TIMESTAMP,
                    FOREIGN KEY (`IDUser`) REFERENCES `user`(`IDUser`) ON DELETE CASCADE,
                    FOREIGN KEY (`IDLab`) REFERENCES `lab`(`IDLab`) ON DELETE CASCADE
                ) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;"
            ExecuteQuery(createReservasiTable)

            ' Insert default admin jika belum ada
            Dim checkAdmin As String = "SELECT COUNT(*) FROM `user` WHERE `Role` = 'admin'"
            Dim adminCount As Object = GetSingleValue(checkAdmin)
            If adminCount IsNot Nothing AndAlso Convert.ToInt32(adminCount) = 0 Then
                Dim insertAdmin As String = "INSERT INTO `user` (`IDUser`, `NamaUser`, `TanggalLahir`, `NoWA`, `Departemen`, `Role`, `Password`)
                                             VALUES ('admin', 'Administrator', '2000-01-01', '08123456789', 'IT', 'admin', 'admin123')"
                ExecuteQuery(insertAdmin)
            End If

            ' Insert default users jika belum ada
            Dim defaultUsers As New List(Of String()) From {
                New String() {"71230973", "Mahasiswa 71230973", "2000-01-01", "", "FTI", "user", "user123"},
                New String() {"71230989", "Mahasiswa 71230989", "2000-01-01", "", "FTI", "user", "user123"},
                New String() {"71230995", "Mahasiswa 71230995", "2000-01-01", "", "FTI", "user", "user123"},
                New String() {"71230985", "Mahasiswa 71230985", "2000-01-01", "", "FTI", "user", "user123"},
                New String() {"organisasi", "Organisasi Kemahasiswaan", "2000-01-01", "", "BEM", "organisasi", "org123"}
            }
            For Each u In defaultUsers
                Dim checkUser As String = $"SELECT COUNT(*) FROM `user` WHERE `IDUser` = '{u(0)}'"
                Dim userCount As Object = GetSingleValue(checkUser)
                If userCount IsNot Nothing AndAlso Convert.ToInt32(userCount) = 0 Then
                    Dim insertUser As String = $"INSERT INTO `user` (`IDUser`, `NamaUser`, `TanggalLahir`, `NoWA`, `Departemen`, `Role`, `Password`)
                                                VALUES ('{u(0)}', '{u(1)}', '{u(2)}', '{u(3)}', '{u(4)}', '{u(5)}', '{u(6)}')"
                    ExecuteQuery(insertUser)
                End If
            Next

            ' Insert default Lab Agape jika belum ada
            Dim checkLab As String = "SELECT COUNT(*) FROM `lab`"
            Dim labCount As Object = GetSingleValue(checkLab)
            If labCount IsNot Nothing AndAlso Convert.ToInt32(labCount) = 0 Then
                Dim insertLab As String = "INSERT INTO `lab` (`NamaLab`, `Kapasitas`, `Lokasi`, `Keterangan`)
                                           VALUES ('Lab Agape', 40, 'Gedung FTI Lantai 2', 'Laboratorium komputer utama')"
                ExecuteQuery(insertLab)
            End If

        Catch ex As Exception
            MessageBox.Show("Error inisialisasi database: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Module
