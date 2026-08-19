-- ============================================
-- DATABASE SETUP SCRIPT
-- Aplikasi Booking Lab Agape
-- Universitas Kristen Duta Wacana
-- ============================================

-- Buat database
CREATE DATABASE IF NOT EXISTS `booking_lab_agape`;
USE `booking_lab_agape`;

-- ============================================
-- TABEL USER
-- Menyimpan data akun pengguna (Admin & User)
-- ============================================
CREATE TABLE IF NOT EXISTS `user` (
    `IDUser` VARCHAR(10) PRIMARY KEY COMMENT 'NIM/NIP sebagai Primary Key',
    `NamaUser` VARCHAR(50) NOT NULL COMMENT 'Nama lengkap pengguna',
    `TanggalLahir` VARCHAR(10) COMMENT 'Format: YYYY-MM-DD',
    `NoWA` VARCHAR(20) COMMENT 'Nomor WhatsApp aktif',
    `Departemen` VARCHAR(50) COMMENT 'Departemen atau unit kerja',
    `Role` VARCHAR(10) NOT NULL DEFAULT 'user' COMMENT 'Peran: admin atau user',
    `Password` VARCHAR(255) NOT NULL COMMENT 'Kata sandi akun'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Tabel data pengguna sistem';

-- ============================================
-- TABEL LAB
-- Menyimpan data laboratorium
-- ============================================
CREATE TABLE IF NOT EXISTS `lab` (
    `IDLab` INT AUTO_INCREMENT PRIMARY KEY COMMENT 'ID Lab auto increment',
    `NamaLab` VARCHAR(50) NOT NULL COMMENT 'Nama laboratorium',
    `Kapasitas` INT NOT NULL DEFAULT 30 COMMENT 'Jumlah kursi tersedia',
    `Lokasi` VARCHAR(100) COMMENT 'Lokasi atau gedung lab',
    `Keterangan` VARCHAR(200) COMMENT 'Deskripsi tambahan'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Tabel data laboratorium';

-- ============================================
-- TABEL RESERVASI
-- Menyimpan data pemesanan kursi
-- ============================================
CREATE TABLE IF NOT EXISTS `reservasi` (
    `IDReservasi` INT AUTO_INCREMENT PRIMARY KEY COMMENT 'ID Reservasi auto increment',
    `IDUser` VARCHAR(10) NOT NULL COMMENT 'Foreign Key ke tabel user',
    `IDLab` INT NOT NULL COMMENT 'Foreign Key ke tabel lab',
    `NomorKursi` INT NOT NULL COMMENT 'Nomor kursi yang dipesan',
    `NamaPeminjam` VARCHAR(50) NOT NULL COMMENT 'Nama peminjam saat reservasi',
    `Tanggal` VARCHAR(10) NOT NULL COMMENT 'Tanggal reservasi (YYYY-MM-DD)',
    `JamMasuk` VARCHAR(5) NOT NULL COMMENT 'Waktu mulai (HH:MM)',
    `JamKeluar` VARCHAR(5) NOT NULL COMMENT 'Waktu selesai (HH:MM)',
    `TanggalDibuat` DATETIME DEFAULT CURRENT_TIMESTAMP COMMENT 'Timestamp pembuatan',
    FOREIGN KEY (`IDUser`) REFERENCES `user`(`IDUser`) ON DELETE CASCADE,
    FOREIGN KEY (`IDLab`) REFERENCES `lab`(`IDLab`) ON DELETE CASCADE,
    INDEX `idx_tanggal` (`Tanggal`),
    INDEX `idx_lab_kursi` (`IDLab`, `NomorKursi`, `Tanggal`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COMMENT='Tabel data reservasi kursi';

-- ============================================
-- DATA AWAL
-- ============================================

-- Insert Admin Default (Password: admin123)
INSERT INTO `user` (`IDUser`, `NamaUser`, `TanggalLahir`, `NoWA`, `Departemen`, `Role`, `Password`)
VALUES ('admin', 'Administrator', '2000-01-01', '08123456789', 'IT', 'admin', 'admin123')
ON DUPLICATE KEY UPDATE `NamaUser` = `NamaUser`;

-- Insert Sample Users
INSERT INTO `user` (`IDUser`, `NamaUser`, `TanggalLahir`, `NoWA`, `Departemen`, `Role`, `Password`)
VALUES
    ('71230973', 'Efrant Emmanuel Gunawan', '2004-01-15', '081234567890', 'Teknologi Informasi', 'user', '123456'),
    ('71230985', 'Tomas Becket', '2004-03-20', '081234567891', 'Teknologi Informasi', 'user', '123456'),
    ('71230989', 'Yohanes Nevan Adventus W', '2004-05-10', '081234567892', 'Teknologi Informasi', 'user', '123456'),
    ('71230995', 'Alven Tendrawan', '2004-07-25', '081234567893', 'Teknologi Informasi', 'user', '123456')
ON DUPLICATE KEY UPDATE `NamaUser` = VALUES(`NamaUser`);

-- Insert Lab Agape
INSERT INTO `lab` (`NamaLab`, `Kapasitas`, `Lokasi`, `Keterangan`)
VALUES ('Lab Agape', 40, 'Gedung FTI Lantai 2', 'Laboratorium komputer utama Fakultas Teknologi Informasi')
ON DUPLICATE KEY UPDATE `NamaLab` = `NamaLab`;

-- Insert Sample Reservations
INSERT INTO `reservasi` (`IDUser`, `IDLab`, `NomorKursi`, `NamaPeminjam`, `Tanggal`, `JamMasuk`, `JamKeluar`)
VALUES
    ('71230973', 1, 5, 'Efrant Emmanuel Gunawan', CURDATE(), '08:00', '10:00'),
    ('71230985', 1, 10, 'Tomas Becket', CURDATE(), '10:00', '12:00'),
    ('71230989', 1, 15, 'Yohanes Nevan A W', CURDATE(), '13:00', '15:00'),
    ('71230995', 1, 20, 'Alven Tendrawan', CURDATE(), '15:00', '17:00');

-- ============================================
-- QUERY VERIFIKASI
-- ============================================
SELECT 'Tabel User:' as Info;
SELECT * FROM `user`;

SELECT 'Tabel Lab:' as Info;
SELECT * FROM `lab`;

SELECT 'Tabel Reservasi:' as Info;
SELECT * FROM `reservasi`;
