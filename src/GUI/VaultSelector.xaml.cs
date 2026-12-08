using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Password_Manager.connect;

namespace Password_Manager.gui;

public partial class VaultSelector : Window
{
    public VaultSelector(out VaultController vaultController)
    {
        InitializeComponent();
        vaultController = new VaultController(this);
        _controller =  vaultController;
    }

    private VaultController _controller;

    public string VaultPath { get => VaultInput.Text; set => VaultInput.Text = value; }
    public string KeyFilePath { get => KeyFileInput.Text; set => KeyFileInput.Text = value; }
    public string Password => PasswordInput.Password;
    private bool _isProgrammaticClose;
    public void ForceClose()
    {
        _isProgrammaticClose = true;
        Close();
    }

    public event RoutedEventHandler? OpenClicked //invoked when user tries to open a vault. Controler should either launch an error window with a proper message or OpenMainWindow
    {
        add => OpenBtn.Click += value; 
        remove => OpenBtn.Click -= value;
    } 

    public void ShowError(string mess){ //public method for controler
        PasswordInput.Clear();
        ErrorWindow.Show(this, mess); //wrapper
    }

    public void OpenMainWindow(VaultController vaultController)
    {
        MainWindow newWindow = new MainWindow(vaultController);

        Application.Current.MainWindow = newWindow; 

        newWindow.Show();
        ForceClose();
    }

    private void OnBrowseVault(object sender, RoutedEventArgs e) =>
        BrowseFile(VaultInput, "Vault files (*.vlt)|*.vlt|All files (*.*)|*.*");

    private void OnBrowseKeyFile(object sender, RoutedEventArgs e) =>
        BrowseFile(KeyFileInput, "All files (*.*)|*.*"); //idk if key-files have to be any specific extension

    private static void BrowseFile(TextBox target, string filter)
    {
        var dialog = new OpenFileDialog { Filter = filter };
        if (dialog.ShowDialog() == true)
            target.Text = dialog.FileName;
    }

    private void OnFileDragOver(object sender, DragEventArgs e)
    {
        if (e.Data.GetDataPresent(DataFormats.FileDrop))
        {
            e.Effects = DragDropEffects.Copy;
        }
        else
        {
            e.Effects = DragDropEffects.None;
        }
        e.Handled = true;
    }

    private void OnFileDrop(object sender, DragEventArgs e)
    {   //TODO disable multidrop?
        if (sender is TextBox box && e.Data.GetData(DataFormats.FileDrop) is string[] files && files.Length > 0 && File.Exists(files[0]))
            box.Text = files[0];
        e.Handled = true;
    }

    

    /*public event RoutedEventHandler? MakeVaultClicked //Controler and model will handle creation of new vault 
    {
        add => MakeVaultBtn.Click += value;
        remove => MakeVaultBtn.Click -= value;
    }*/

    private void OnMakeVault(object sender, RoutedEventArgs e)
    {
        MakeVault dialog = new MakeVault(_controller);
        dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            VaultInput.Text = dialog.VaultPath;
            KeyFileInput.Text = dialog.KeyFilePath;
            PasswordInput.Password = dialog.Password;
        }
    }

    private void VaultSelector_OnClosing(object? sender, CancelEventArgs e)
    {
        if (_isProgrammaticClose)
        {
            return;
        }
        Application.Current.Shutdown();
    }
}

