# Password-Manager
Encrypted, offline, open source password database manager

## Features
- Two layers of encryption protecting users passwords
- Support for AES-GCM-256 and ChaCha20-Poly1305 ciphers
- Argon2 Key-Deriving and SCrypt Cryptographic hashing functions
- Intuitive user interface
- Easy ability to add, edit and delete entries
- Confirmation before saving - All changes are in-memory until you click Save
- Secure copying of password and other data that clears clipboard after 15 and 30 seconds respectively
- File locks itself after enough failed unlocking attempts
- SHA256 Checksums for integrity protection

## Libraries
- BouncyCastle - Encryption, Key-Generation and Cryptographic Hashing
- QuestPDF - Generating PDF report files
- SQLite - Database interactions
- WPF - Graphic User Interface
## How to use?
- Open Password-Manager.exe
- Choose a vault file to open or click "Make Vault" button to create a new vault
- After creating or unlocking, the application will display main panel
- To add a new entry, insert the data into right panel and click "Add Entry"
- To copy data, right-click on a record to be prompted a menu with selection what to copy
- You can also press CTRL+C to copy password of selected entry
- To edit or delete record, click on one of them and use bottom panel
- To save changes, click "Save Changes" button in top-right corner, or press CTRL+S and accept operation
- To change main file password (Master password), click "Change Master Password" on the top panel, insert your old and new password (Key-File aren't supported here as of now)
- To view attempt logs, click "Export Logs to PDF", provide a location, and a full pdf report will be provided with all attempts since file creation
- To retrieve all raw, unencrypted data into csv, click "Export Vault to CSV", provide a location, and a csv file with all data from the Vault will be generated
## Future/Unfinished features
- Compression of unnecessary zeroes in db1 serialization
- db2 changelog - saving every change to the Vault
- ability to freely select lock time, now it's set to 5 attempts after which it locks for 12 hours
## GUI screenshots
### Main Application window
![Main application window](images/main-window.png)
---
### Vault Cration Dialog
![Vault Creation window](images/vault_creator.png)
---
### Error showing a message that file is locked after too many attempts
![Too Many Attempts dialog](images/locked.png)

## Podział pracy:
### Ja:
- Cały rdzeń programu, szyfrowanie, operacje na plikach itp.
- Walidacja i przesyłanie danych z GUI do rdzenia
- update, delete, export w GUI
### AI:
- Argon2
- SCrypt
- Export PDF
- Kopiowanie hasła z wyłączeniem zapisu do historii
### Kacper:
- Wygląd i działanie GUI
- Podstawy do łączenia i walidacji danych
