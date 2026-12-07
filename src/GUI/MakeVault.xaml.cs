using System.Windows;
using Microsoft.Win32;

namespace Password_Manager.gui;

public partial class MakeVault : Window
{
    public MakeVault() => InitializeComponent();

    public string VaultPath { get => VaultInput.Text.Trim(); }
    public string KeyFilePath { get => KeyFileInput.Text.Trim(); }
    public string Password { get => PasswordInput.Password; }

    public string EncryptionAlgorithm { get => EncryptionAlgorithmInput.Text; }

    public event Action<string, string, string, string>? CreateVaultClicked; //this is forthe controller

    private void OnBrowseVault(object sender, RoutedEventArgs e)
    {
        var dialog = new SaveFileDialog
        {
            Filter = "Vault files (*.vlt)|*.vlt|All files (*.*)|*.*",
            DefaultExt = ".vlt",
            AddExtension = true
        };
        if (dialog.ShowDialog() == true)
            VaultInput.Text = dialog.FileName;
    }

    private void OnBrowseKeyFile(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Filter = "All files (*.*)|*.*"
        };
        if (dialog.ShowDialog() == true)
            KeyFileInput.Text = dialog.FileName;
    }

    private void OnCreate(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrEmpty(VaultPath)) //checks if TextBoxes are empty
        {
            ShowValidationError("choose a vault file location");
            return;
        }

        if (string.IsNullOrEmpty(Password))
        {
            ShowValidationError("enter a password");
            return;
        }

        if (Password != ConfirmPasswordInput.Password) //checks if both password are the same
        {
            ShowValidationError("passwords do not match.");
            ConfirmPasswordInput.Clear();
            return;
        }

        //everything went right so CreateVaultClicked can be invoked.
        CreateVaultClicked?.Invoke(
            VaultPath,
            KeyFilePath,
            Password,
            EncryptionAlgorithm
        );

        //Make the main window
        MainWindow newWindow = new MainWindow();
        Application.Current.MainWindow = newWindow; 

        newWindow.Show();
        this.Close(); 
    }

    private void OnCancel(object sender, RoutedEventArgs e)
    {
        this.Close(); 
    }

    private void ShowValidationError(string message) //error window
    {
        ErrorWindow error = new ErrorWindow(message);
        error.Owner = this;
        error.ShowDialog();
    }
}
