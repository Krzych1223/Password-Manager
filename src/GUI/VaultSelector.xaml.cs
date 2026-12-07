using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Password_Manager.gui;

public partial class VaultSelector : Window
{
    public VaultSelector() => InitializeComponent();

    public string VaultPath { get => VaultInput.Text; set => VaultInput.Text = value; }
    public string KeyFilePath { get => KeyFileInput.Text; set => KeyFileInput.Text = value; }
    public string Password => PasswordInput.Password;

    public event RoutedEventHandler? OpenClicked //invoked when user tries to open a vault. Controler should either launch an error window with a proper message or OpenMainWindow
    {
        add => OpenBtn.Click += value; 
        remove => OpenBtn.Click -= value;
    } 

    public void ShowError(string mess){ //public method for controler
        PasswordInput.Clear();
        ErrorWindow.Show(this, mess); //wrapper
    }

    public void OpenMainWindow(List<EntryRow> entries) { 
        MainWindow newWindow = new MainWindow(entries);

        Application.Current.MainWindow = newWindow; 

        newWindow.Show();
        this.Close(); 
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
        MakeVault dialog = new MakeVault();
        dialog.Owner = this;
        if (dialog.ShowDialog() == true)
        {
            VaultInput.Text = dialog.VaultPath;
            KeyFileInput.Text = dialog.KeyFilePath;
            PasswordInput.Password = dialog.Password;
        }
    }

}

