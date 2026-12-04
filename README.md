# My Medical Database

A Windows desktop app for keeping your family's medical records in one place, stored only on your own PC and encrypted.

**[⬇ Download the latest version](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-win-x64.zip)** (Windows 10/11, 64-bit)

![Medication list](docs/screenshots/medications.png)

## Screenshots

All screenshots use made-up sample data.

| Readings | Adding a reading |
| --- | --- |
| ![Readings list](docs/screenshots/readings.png) | ![Add a reading](docs/screenshots/add-reading.png) |

## What it keeps track of

Each person gets their own **profile**, with:

- **Medications**: dosage, frequency, prescriber, pharmacy, refill date and quantity on hand
- **Allergies**
- **Conditions**: type, severity and practitioner
- **Readings**: blood pressure, pulse, weight, oxygen and glucose, with date and time
- **Practitioners** and **Pharmacies**
- **Notes & Questions** for appointments
- **Insurance**: medical, dental, vision, prescription, Medicare and more
- **Documents & Images**: scans, test results and other files stored inside the database
- **Family History**
- **Contacts**

## Privacy and encryption

- Everything stays on your PC. The app has no account, cloud or internet connection.
- Every database is encrypted with **SQLCipher** (AES-256).
- The encryption key is created on first run and protected by Windows (DPAPI), so only the Windows account that created it can unlock it.
- **Back up your key.** If you move to a new PC or Windows is reset, you need a backup key to open your data. The app offers to make one on first run. You can also make one any time with **Profile → Export Backup Key...**. The backup is a password-protected `.mmdkey` file. Keep it and its password somewhere other than this PC.

Your data is stored in `C:\Users\Public\Documents\mmd` (the shared Public Documents folder). Back up that folder as well as your key.

## Installing

1. Download the zip from the [latest release](https://github.com/willowbrown/My-Medical-Database/releases/latest). Or download it directly: [My-Medical-Database-win-x64.zip](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-win-x64.zip).
2. Unzip it anywhere you like. You don't need to install .NET.
3. Run `My Medical Database.exe`. The first time, it creates an empty encrypted database and asks for the first person's details.

Keep `My Medical Database.exe` and `e_sqlite3.dll` together in the same folder. `e_sqlite3.dll` is the encryption engine.

Windows SmartScreen may warn that the app is from an unknown publisher, because it isn't code-signed. Choose **More info → Run anyway**.

## Building from source

Requirements:

- Windows 10 or 11
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (optional)

Build and run:

```powershell
dotnet run --project "My Medical Database/My Medical Database.csproj"
```

Publish a self-contained, single-file x64 build (written to `C:\Publish`):

```powershell
dotnet publish "My Medical Database/My Medical Database.csproj" -p:PublishProfile=FolderProfile
```

In Visual Studio, right-click the project, choose **Publish**, and use **FolderProfile**.

## Built with

- C# / Windows Forms on .NET 10
- [System.Data.SQLite](https://system.data.sqlite.org/)
- [SQLCipher](https://www.zetetic.net/sqlcipher/) native build from `SQLitePCLRawEx.lib.e_sqlcipher`

## Disclaimer

This app is for personal record-keeping. It doesn't give medical advice. Always follow your healthcare provider's guidance.
