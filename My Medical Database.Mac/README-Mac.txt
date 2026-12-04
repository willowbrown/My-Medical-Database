My Medical Database for Mac
===========================

INSTALL
1. Unzip My-Medical-Database-Mac.zip (double-click it in Finder).
2. Open Terminal (Applications > Utilities > Terminal).
3. Type  bash   and a space, drag the file install-on-mac.sh from the unzipped folder
   into the Terminal window, and press Return.
   It installs "My Medical Database" in Applications and starts it.
Works on Apple Silicon and Intel Macs (macOS 12 or later). Nothing else needs installing.

YOUR RECORDS
Everything is kept on this Mac, in:
   ~/Library/Application Support/MyMedicalDatabase
Every file there is encrypted (AES-256). The key that opens them is kept in your Mac's
Keychain (as "MyMedicalDatabase"), so only your Mac account can open them.
Reinstalling or updating the app never touches your records.

BACK UP YOUR KEY
The first time the app starts it offers to save a password-protected backup of the key
(a .mmdkey file). You can also do it any time with Back Up Key... in the top bar.
Keep that file and its password somewhere safe, not only on this Mac. Without the key,
nobody - including you - can open the records on another computer.

MOVING RECORDS FROM WINDOWS (or to a new Mac)
1. On Windows, use Profile > Export Backup Key... to save a .mmdkey file.
2. Copy all the files from the Windows data folder
      C:\Users\Public\Documents\mmd
   (except database.key) into
      ~/Library/Application Support/MyMedicalDatabase
   on the Mac. (In Finder: Go > Go to Folder..., paste the path.)
3. Start the app. It asks for the backup key file and its password, then opens the records.
The records are the same kind on both, so they can move either way. Each computer keeps
its own copy: a change on one doesn't appear on the other until the files are copied.

USING IT
- Pick the person at the top. Add Person / Edit Person / Delete Person manage people.
- Pick a section on the left (Medications, Readings, Documents & Images, ...).
- Add, Edit and Delete work on the list. Double-click a row to edit it.
- Documents & Images: Add attaches a file; Open File (or double-click) opens it.
