# Booking Lab Agape 🖥️

A desktop application for managing and booking computer lab seats, built for **Lab Agape, Faculty of Information Technology, Universitas Kristen Duta Wacana (UKDW)**.

The app lets students reserve a lab seat by class session, allows student organizations to book an entire lab, and gives admins full control over labs, users, reservations, and usage reports — all from a single Windows Forms application connected to a MySQL database.

## Short Description

**Booking Lab Agape** is a desktop information system (VB.NET WinForms) that replaces manual lab-seat booking with a digital workflow. Bookings are made **per class session** (following UKDW's actual lecture schedule, not free-form hourly slots), with built-in business rules such as lab operating hours, a minimum lead time before booking, and a cancellation cutoff.

## Key Features

- 🔐 **Login & session management** — authentication with `admin`, `user`, and `organisasi` roles
- 🪑 **Seat booking (students)** — visual seat selection per class session, with schedule-conflict validation
- 🏢 **Lab booking (organizations)** — full-lab reservations for student organization activities
- 📋 **Reservation history** — users can view and cancel their own bookings
- 🛠️ **Admin dashboard** — quick stats (total labs, total users, total reservations, today's reservations)
- 🧑‍💼 **Lab & user management (admin)** — full CRUD for lab and user data
- 📅 **Reservation management (admin)** — view, edit, and delete any user's reservation
- 📊 **Usage reports & statistics** — filterable by date range and lab
- ⏱️ **Automatic booking rules**:
  - Operating hours: 07:00–21:00
  - Minimum lead time of 60 minutes before the booking start time
  - Cancellations allowed only up to 120 minutes before the session starts
  - Minimum booking duration of 30 minutes
  - Sessions follow UKDW's lecture schedule (Monday starts 08:30; Tuesday–Friday starts 07:30; lab closed on weekends)

## Tech Stack

| Component        | Technology                                    |
|-------------------|-----------------------------------------------|
| Language          | VB.NET (.NET 6.0)                              |
| UI Framework      | Windows Forms (`net6.0-windows`)               |
| Database          | MySQL                                          |
| DB Connector      | `MySql.Data` (MySql.Data.MySqlClient) v8.0.33  |

## Project Structure

```
CampusLabBooking_App-main/
├── Database/
│   └── database_setup.sql      # Database creation script + seed data
├── Forms/
│   ├── FormLogin.vb            # Login page
│   ├── FormDashboardUser.vb    # Student dashboard
│   ├── FormDashboardAdmin.vb   # Admin dashboard
│   ├── FormBookingLab.vb       # Seat booking (students)
│   ├── FormBookingOrganisasi.vb# Lab booking (organizations)
│   ├── FormRiwayatReservasi.vb # Reservation history & cancellation
│   ├── FormManajemenLab.vb     # Lab CRUD (admin)
│   ├── FormManajemenUser.vb    # User CRUD (admin)
│   ├── FormReservasi.vb        # Reservation management (admin)
│   └── FormLaporan.vb          # Reports & statistics
├── Modules/
│   ├── ModuleDatabase.vb       # MySQL connection & query helpers
│   ├── ModuleSession.vb        # User login session management
│   └── ModuleBookingRules.vb   # Business rules: operating hours & booking validation
├── Program.vb                  # Application entry point
├── App.config                  # Database connection string
└── BookingLabAgape.vbproj      # .NET project file
```

## Prerequisites

- [.NET SDK 6.0](https://dotnet.microsoft.com/download/dotnet/6.0) or Visual Studio 2022+ with the **.NET Desktop Development** workload
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) (local or remote)
- Windows OS (the app uses Windows Forms)

## Installation & Running the App

### 1. Clone the repository

```bash
git clone <this-repository-url>
cd CampusLabBooking_App-main
```

### 2. Set up the database

Run `Database/database_setup.sql` on your MySQL server to create the `booking_lab_agape` database along with its tables and seed data:

```bash
mysql -u root -p < Database/database_setup.sql
```

> The database and tables are also created automatically on first run (see `ModuleDatabase.InitializeDatabase`), but running the SQL script manually is recommended to ensure the seed data is complete.

### 3. Configure the database connection

The connection is configured in two places — update both to match your MySQL setup:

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

### 4. Build & run

```bash
dotnet restore
dotnet build
dotnet run
```

Or open `BookingLabAgape.sln` in Visual Studio and press **F5**.

## Default Accounts

Once the database is set up, the following test accounts are available:

| Role         | User ID      | Password  |
|--------------|--------------|-----------|
| Admin        | `admin`      | `admin123`|
| Student      | `71230973`   | `123456`  |
| Organization | `organisasi` | `org123`  |

> ⚠️ Change these default credentials before using the app in a production environment.

## Database Schema (Summary)

- **`user`** — account data (students, admins, organizations), primary key `IDUser` (student/staff ID)
- **`lab`** — lab data (name, capacity, location)
- **`reservasi`** — booking records, linked to `user` and `lab`, with indexes on `Tanggal` (date) and `(IDLab, NomorKursi, Tanggal)` to speed up conflict checks

## Development Notes

- Passwords are currently stored as **plain text** — hashing (e.g., BCrypt) is recommended before any production use.
- Some queries are still built via direct string concatenation; consider migrating to *parameterized queries* to prevent SQL injection in future development.

## License

Not yet specified. Add a `LICENSE` file (e.g., MIT) as needed if this project will be open source.
