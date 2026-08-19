# Booking Lab Agape 🖥️

Aplikasi desktop untuk manajemen dan reservasi kursi laboratorium komputer, dibangun untuk **Laboratorium Agape, Fakultas Teknologi Informasi, Universitas Kristen Duta Wacana (UKDW)**.

Aplikasi ini memungkinkan mahasiswa memesan kursi lab berdasarkan sesi perkuliahan, organisasi kemahasiswaan melakukan booking lab secara penuh, serta admin mengelola data lab, pengguna, reservasi, dan laporan penggunaan — semua dari satu aplikasi Windows Forms yang terhubung ke database MySQL.

## Deskripsi Singkat

**Booking Lab Agape** adalah sistem informasi berbasis desktop (VB.NET WinForms) yang menggantikan proses pemesanan kursi lab manual dengan sistem digital. Booking dilakukan **per sesi**, mengikuti jadwal kuliah UKDW (bukan per jam bebas), lengkap dengan aturan operasional seperti jam buka-tutup lab, batas waktu minimal pemesanan (*lead time*), dan batas waktu pembatalan.

## Fitur Utama

- 🔐 **Login & manajemen sesi** — otentikasi pengguna dengan role `admin`, `user`, dan `organisasi`
- 🪑 **Booking kursi lab (mahasiswa)** — pemilihan kursi visual per sesi kuliah, lengkap validasi bentrok jadwal
- 🏢 **Booking lab oleh organisasi** — reservasi lab secara penuh untuk kegiatan organisasi kemahasiswaan
- 📋 **Riwayat reservasi** — pengguna dapat melihat dan membatalkan reservasinya sendiri
- 🛠️ **Dashboard Admin** — ringkasan statistik (total lab, total user, total reservasi, reservasi hari ini)
- 🧑‍💼 **Manajemen data Lab & User (admin)** — CRUD lengkap untuk data laboratorium dan pengguna
- 📅 **Manajemen reservasi (admin)** — melihat, mengubah, dan menghapus reservasi milik siapa pun
- 📊 **Laporan & statistik penggunaan lab** — filter berdasarkan rentang tanggal dan lab
- ⏱️ **Aturan booking otomatis**:
  - Jam operasional: 07:00–21:00
  - Booking minimal 60 menit dari waktu sekarang (*lead time*)
  - Pembatalan hanya bisa dilakukan minimal 120 menit sebelum jam mulai
  - Durasi booking minimum 30 menit
  - Sesi mengikuti jadwal kuliah UKDW (Senin mulai 08:30; Selasa–Jumat mulai 07:30; Sabtu & Minggu lab tutup)

## Teknologi yang Digunakan

| Komponen       | Teknologi                                   |
|----------------|----------------------------------------------|
| Bahasa         | VB.NET (.NET 6.0)                            |
| UI Framework   | Windows Forms (`net6.0-windows`)             |
| Database       | MySQL                                        |
| Konektor DB    | `MySql.Data` (MySql.Data.MySqlClient) v8.0.33 |

## Struktur Proyek

```
CampusLabBooking_App-main/
├── Database/
│   └── database_setup.sql      # Skrip pembuatan database & data awal (seed)
├── Forms/
│   ├── FormLogin.vb            # Halaman login
│   ├── FormDashboardUser.vb    # Dashboard mahasiswa
│   ├── FormDashboardAdmin.vb   # Dashboard admin
│   ├── FormBookingLab.vb       # Booking kursi lab (mahasiswa)
│   ├── FormBookingOrganisasi.vb# Booking lab (organisasi)
│   ├── FormRiwayatReservasi.vb # Riwayat & pembatalan reservasi
│   ├── FormManajemenLab.vb     # CRUD data lab (admin)
│   ├── FormManajemenUser.vb    # CRUD data pengguna (admin)
│   ├── FormReservasi.vb        # Manajemen reservasi (admin)
│   └── FormLaporan.vb          # Laporan & statistik
├── Modules/
│   ├── ModuleDatabase.vb       # Koneksi & helper query MySQL
│   ├── ModuleSession.vb        # Manajemen sesi login pengguna
│   └── ModuleBookingRules.vb   # Aturan bisnis jam operasional & validasi booking
├── Program.vb                  # Entry point aplikasi
├── App.config                  # Connection string database
└── BookingLabAgape.vbproj      # File proyek .NET
```

## Prasyarat

- [.NET SDK 6.0](https://dotnet.microsoft.com/download/dotnet/6.0) atau Visual Studio 2022+ dengan workload **.NET Desktop Development**
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) (lokal atau remote)
- Sistem operasi Windows (aplikasi menggunakan Windows Forms)

## Instalasi & Menjalankan Aplikasi

### 1. Clone repository

```bash
git clone <url-repository-ini>
cd CampusLabBooking_App-main
```

### 2. Siapkan database

Jalankan skrip `Database/database_setup.sql` pada MySQL Server untuk membuat database `booking_lab_agape` beserta tabel dan data awal:

```bash
mysql -u root -p < Database/database_setup.sql
```

> Database & tabel juga akan otomatis dibuat saat aplikasi pertama kali dijalankan (lihat `ModuleDatabase.InitializeDatabase`), namun menjalankan skrip SQL secara manual lebih disarankan untuk memastikan data awal lengkap.

### 3. Sesuaikan koneksi database

Koneksi database diatur di dua tempat — sesuaikan keduanya dengan konfigurasi MySQL Anda:

**`App.config`**
```xml
<add name="MySqlConnection"
     connectionString="Server=localhost;Port=3306;Database=booking_lab_agape;Uid=root;Pwd=;"
     providerName="MySql.Data.MySqlClient" />
```

**`Modules/ModuleDatabase.vb`**
```vb
Private Const DB_SERVER As String = "localhost"
Private Const DB_NAME As String = "booking_lab_agape"
Private Const DB_USER As String = "root"
Private Const DB_PASSWORD As String = ""
Private Const DB_PORT As String = "3306"
```

### 4. Build & jalankan

```bash
dotnet restore
dotnet build
dotnet run
```

Atau buka `BookingLabAgape.sln` di Visual Studio, lalu tekan **F5**.

## Akun Default

Setelah database di-setup, akun berikut tersedia untuk uji coba:

| Role         | ID User      | Password  |
|--------------|--------------|-----------|
| Admin        | `admin`      | `admin123`|
| Mahasiswa    | `71230973`   | `123456`  |
| Organisasi   | `organisasi` | `org123`  |

> ⚠️ Ganti password default ini sebelum digunakan di lingkungan produksi.

## Skema Database (Ringkas)

- **`user`** — data akun (mahasiswa, admin, organisasi), primary key `IDUser` (NIM/NIP)
- **`lab`** — data laboratorium (nama, kapasitas, lokasi)
- **`reservasi`** — data pemesanan kursi, relasi ke `user` dan `lab`, dengan index pada `Tanggal` dan `(IDLab, NomorKursi, Tanggal)` untuk mempercepat pengecekan bentrok jadwal

## Catatan Pengembangan

- Password saat ini disimpan sebagai **plain text** — untuk penggunaan produksi, disarankan menambahkan hashing (mis. BCrypt).
- Beberapa query masih dibangun via string concatenation langsung; pertimbangkan migrasi ke *parameterized query* untuk mencegah SQL injection saat pengembangan lebih lanjut.

## Lisensi

Belum ditentukan. Tambahkan berkas `LICENSE` sesuai kebutuhan (mis. MIT) jika proyek ini akan bersifat open source.
