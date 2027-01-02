using System.IO;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using Password_Manager.core.cryptography;
using Password_Manager.core.io;
using Password_Manager.core.sqlite;
using Password_Manager.gui;

namespace Password_Manager.connect;

public class VaultController
{
    private Vault? _v;
    private void SetVault(Vault vault) => _v = vault;
    
    private VaultSelector _vaultSelector;
    private MainWindow? _mainWindow;
    private MakeVault? _makeVault;
    private ChangeMasterPassword? _masterChange;

    private bool _isActive { get; set; }

    public VaultController(VaultSelector vaultSelector)
    {
        OpenVault(vaultSelector);
        _isActive = false;

        _vaultSelector = vaultSelector;
    }

    public void SetMainWindow(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
        _mainWindow.EntryAdded += AddEntry;
        _mainWindow.ContentSaved += SaveChanges;
        _mainWindow.GeneratePassword += GeneratePassword;
        _mainWindow.DeleteEntry += DeleteEntry;
        _mainWindow.UpdateEntryPassword += UpdateEntryPassword;
        _mainWindow.UpdateEntry += UpdateEntry;
        _mainWindow.SetEntries(ReadAllRecords());
        _mainWindow.SetCatalogs(ReadCategories());
        if (_v != null && _makeVault != null) _isActive = true;
    }

    public void SetMakeVault(MakeVault makeVault)
    {
        _makeVault = makeVault;
        _makeVault.CreateVaultClicked += CreateVault;

    }

    public void SetMasterChange(ChangeMasterPassword masterChange)
    {
        _masterChange = masterChange;
        _masterChange.ChangedPassword += ChangeMasterPassword;
    }


    public List<EntryRow> ReadAllRecords()
    {
        if (!_isActive) return new List<EntryRow>();
        
        List<EntryRow> entries = new List<EntryRow>();
        List<Vault.Entry> vaultEntries = _v.GetAllEntries();

        foreach (Vault.Entry entry in vaultEntries)
        {
            entries.Add(
                new EntryRow(entry.GetLabel(), entry.GetLogin(), Encoding.UTF8.GetString(_v.DecryptPassword(entry.GetPassword())), entry.GetCategory() ?? "", entry.GetId()));
        }
        return entries;
    }

    public bool SaveChanges() {
        if (!_isActive) return false;
        try
        {
            _v.Save();
            return true;
        }
        catch (Exception _)
        {
            return false;
        }
    }

    public string GeneratePassword(int length = 16)
    {
        string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz1234567890!@#$%^&*()_+-=[]{};:?";
        return RandomNumberGenerator.GetString(chars, length);
    }

    public List<string> ReadCategories()
    {
        if (!_isActive) return new List<string>();
        return _v.GetAllCategories();

    }

    private long AddEntry(EntryRow entry)
    {
        if (!_isActive) return -1;
        Vault.Entry vaultEntry = new Vault.Entry(entry.Label, entry.Login, Encoding.UTF8.GetBytes(entry.Password),
            false, _v.GetIdFromCategory(entry.Catalog), entry.Catalog);
        _mainWindow.SetCatalogs(ReadCategories());
        return _v.AddEntry(vaultEntry);
    }

    public async Task CopyLabel(long id)
    {
        if (!_isActive) return;
        Vault.Entry vaultEntry = _v.GetEntryById(id);
        if (vaultEntry == null) return;
        await _v.CopyEntryPlainData(vaultEntry, 1);
    }
    
    public async Task CopyLogin(long id)
    {
        if (!_isActive) return;
        Vault.Entry vaultEntry = _v.GetEntryById(id);
        if (vaultEntry == null) return;
        await _v.CopyEntryPlainData(vaultEntry, 2);
    }
    
    public async Task CopyCategory(long id)
    {
        if (!_isActive) return;
        Vault.Entry vaultEntry = _v.GetEntryById(id);
        if (vaultEntry == null) return;
        await _v.CopyEntryPlainData(vaultEntry, 3);
    }
    
    public async Task CopyPassword(long id)
    {
        if (!_isActive) return;
        Vault.Entry vaultEntry = _v.GetEntryById(id);
        if (vaultEntry == null) return;
        await _v.CopyEntryPassword(vaultEntry);
    }

    
    private void OpenVault(VaultSelector vaultSelector)
    {
        vaultSelector.OpenClicked += (sender, args) =>
        {
            string path = vaultSelector.VaultPath;
            if (string.IsNullOrEmpty(path) || !path.EndsWith(".vlt"))
            {
                vaultSelector.ShowError("Invalid vault path");
                return;
            }
            if (string.IsNullOrEmpty(path))
            {
                vaultSelector.ShowError("Vault name cannot be empty");
                return;
            }

            // if (path.EndsWith(".vlt"))
            // {
            //     path = path.Substring(0, path.Length - 4);
            // }
            
            string keyPath = vaultSelector.KeyFilePath;

            string passwordString = vaultSelector.Password;
            if (string.IsNullOrEmpty(keyPath) && string.IsNullOrEmpty(passwordString))
            {
                vaultSelector.ShowError("Invalid credentials!");
                return;
            }

            object activeMaster = passwordString;
            if (!string.IsNullOrEmpty(keyPath) && File.Exists(keyPath))
            {
                activeMaster = keyPath;
            }
            else
            {
                byte[] password = Encoding.UTF8.GetBytes(passwordString);
                activeMaster = password;
            }

            try
            {
                SetVault(Vault.Open(path, activeMaster));
                _isActive = true;
                _vaultSelector.OpenMainWindow(this);
            }
            catch (Exception ex)
            {
                vaultSelector.ShowError(ex.Message);
            }
        };
    }

    private bool CreateVault(string path, string name, string keyFile, string password, string algo, bool demo, bool isLockable, int attempts, int duration)
    {
        if (string.IsNullOrEmpty(name) )
        {
            return false;
        }
        if (string.IsNullOrEmpty(path))
        {
            return false;
        }

        // if (path.EndsWith(".vlt"))
        // {
        //     path = path.Substring(0, path.Length - 4);
        // }
        
        if (!string.IsNullOrEmpty(keyFile) && !string.IsNullOrEmpty(password))
        {
            return false;
        }

        object activeMaster = password;
        if (!string.IsNullOrEmpty(keyFile) && File.Exists(keyFile))
        {
            activeMaster = keyFile;
        }
        else
        {
            byte[] passwordEncoded = Encoding.UTF8.GetBytes(password);
            activeMaster = passwordEncoded;
        }

        //todo: add locking parameters
        SetVault(Vault.Create(path + "\\" + name, activeMaster, cipher: algo, demo: demo, isLocked: isLockable, lockLimit: attempts, lockTimeMinutes: duration));
        _isActive = true;
        return true;
    }
    
    private void DeleteEntry(long id)
    {
        if (!_isActive) return;
        _v.DeleteEntry(id);
    }

    private void UpdateEntry(long id, string? label = null, string? login = null, string? category = null)
    {
        if (!_isActive) return;
        _v.UpdatePlainData(id, label, login);
        _mainWindow.SetEntries(ReadAllRecords());
    }

    private void UpdateEntryPassword(long id, byte[] plainPassword)
    {
        if (!_isActive) return;
        _v.UpdatePassword(id, plainPassword);
        
        _mainWindow.SetEntries(ReadAllRecords());
    }

    private bool ChangeMasterPassword(string oldPassword, string newPassword)
    {
        if (!_isActive) return false;
        if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword)) return false;
        bool validation = _v.ValidatePassword(oldPassword);
        if (!validation) return false;
        byte[] newPasswordEncoded = Encoding.UTF8.GetBytes(newPassword);
        _v.ChangeMasterPassword(newPasswordEncoded);
        return true;
    }

    public void logsToPdf(string pathWithName)
    {
        if (!_isActive) return;

        SqliteDataReader reader = _v.GetLogsReader();
        byte[] pdf = PDFGenerator.GeneratePdf(reader);
        
        FileIO.WriteFile(pathWithName, pdf);
    }
    
    public void vaultToCsv(string pathWithName)
    {
        if (!_isActive) return;
        List<Vault.Entry> entries = _v.GetAllEntries();
        string builder = "Id, Label, Login, Password, Category_Id, Category\n";
        foreach (Vault.Entry entry in entries)
        {
            builder += entry.GetId() + ", " + entry.GetLabel() + ", " + entry.GetLogin() + ", " + Encoding.UTF8.GetString(_v.DecryptPassword(entry.GetPassword())) + ", " + entry.GetCategoryId() + ", " + entry.GetCategory() + "\n";
        }
        byte[] bytes = Encoding.UTF8.GetBytes(builder);
        FileIO.WriteFile(pathWithName, bytes);
    }
}