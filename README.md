# My Medical Database

A desktop app for Windows and Mac for keeping your family's medical records in one place, stored only on your own computer and encrypted.

**[⬇ Download for Windows](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-Setup.exe)** (installer, Windows 10/11, 64-bit) · [zip without installer](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-win-x64.zip)  
**[⬇ Download for Mac](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-Mac.zip)** (macOS 12 or later, Apple Silicon or Intel)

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

On a Mac, the key is kept in your Keychain instead, and your data is stored in `~/Library/Application Support/MyMedicalDatabase`. Make a backup key with **Back Up Key...** in the top bar.

## Installing on Windows

1. Download and run the installer: [My-Medical-Database-Setup.exe](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-Setup.exe). You don't need to install .NET.
2. Choose whether to install for everyone on the PC or only for you. "Only for me" doesn't need an administrator password.
3. Start **My Medical Database** from the Start menu. The first time, it creates an empty encrypted database and asks for the first person's details.

To remove it, use **Settings → Apps**. Uninstalling removes the program only, never your records. Running a newer installer upgrades it in place.

**Without the installer:** download [My-Medical-Database-win-x64.zip](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-win-x64.zip), unzip it anywhere, and run `My Medical Database.exe`. Keep it and `e_sqlite3.dll` (the encryption engine) together in the same folder.

Windows SmartScreen may warn that the installer or app is from an unknown publisher, because it isn't code-signed. Choose **More info → Run anyway**.

## Installing on a Mac

1. Download [My-Medical-Database-Mac.zip](https://github.com/willowbrown/My-Medical-Database/releases/latest/download/My-Medical-Database-Mac.zip) and unzip it.
2. Open Terminal, type `bash ` (with a space), drag `install-on-mac.sh` from the unzipped folder into the window, and press Return.

The script installs **My Medical Database** in Applications and starts it. It works on Apple Silicon and Intel Macs, and you don't need to install .NET. The app isn't signed by Apple, so the script signs it for your Mac only.

**Moving records from Windows to a Mac:**

1. On Windows, use **Profile → Export Backup Key...**.
2. Copy the files from `C:\Users\Public\Documents\mmd` to `~/Library/Application Support/MyMedicalDatabase` on the Mac. Leave out `database.key`.
3. Start the Mac app. It asks for the backup key file and its password.

The records are the same kind on both, so they can also move from Mac to Windows.

The Mac version is new. Please report problems as an [issue](https://github.com/willowbrown/My-Medical-Database/issues).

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

Build the Windows installer from that publish folder with [Inno Setup 6](https://jrsoftware.org/isinfo.php) (writes `My-Medical-Database-Setup.exe`):

```powershell
ISCC.exe /DSourceDir="C:\Publish" /DMyAppVersion=1.2.0 "Installer/MyMedicalDatabase.iss"
```

Build the Mac version on Windows (written to `C:\Publish\Mac\My-Medical-Database-Mac.zip`):

```powershell
powershell -ExecutionPolicy Bypass -File "My Medical Database.Mac/build-mac.ps1"
```

The Mac app shares its database, encryption and section code with the Windows app (`My Medical Database/Shared`). You can also run it on Windows for testing: `dotnet run --project "My Medical Database.Mac"`.

## Built with

- C# / Windows Forms on .NET 10 (Windows)
- C# / [Avalonia](https://avaloniaui.net/) on .NET 10 (Mac)
- [System.Data.SQLite](https://system.data.sqlite.org/)
- [SQLCipher](https://www.zetetic.net/sqlcipher/) native build from `SQLitePCLRawEx.lib.e_sqlcipher`

## Disclaimer

This app is for personal record-keeping. It doesn't give medical advice. Always follow your healthcare provider's guidance.
