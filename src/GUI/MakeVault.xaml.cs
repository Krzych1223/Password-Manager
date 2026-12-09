using System.Windows;
using Microsoft.Win32;
using Password_Manager.connect;

namespace Password_Manager.gui;

public partial class MakeVault : Window
{
    public MakeVault(VaultController vaultController)
    {
        InitializeComponent();
        _controller = vaultController; 
        _controller.SetMakeVault(this);
    }

    //these strings are for controler
    public string VaultName { get => VaultNameForm.Text.Trim(); }
    public string VaultPath { get => VaultInput.Text.Trim(); }
    public string KeyFilePath { get => KeyFileInput.Text.Trim(); }
    public string Password { get => PasswordInput.Password; }
    public string EncryptionAlgorithm { get => EncryptionAlgorithmInput.Text; }
    
    private VaultController _controller;

    public event Func<string, string, string, string, string, bool, bool>? CreateVaultClicked; //invoked when user chooses all the options and presses create. Data can be either retrived from the arguments passed in the event or from public getters above. Return value indicates whether creation of vault of successful or not

    private void OnBrowseVaultLocation(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog()
        {
            Title="Select location",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Multiselect = false,
            
        };
        if (dialog.ShowDialog() == true)
            VaultInput.Text = dialog.FolderName;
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

        if (string.IsNullOrEmpty(VaultName))
        {
            ShowValidationError("choose a vault name");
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

        bool demo = DemoCheckbox.IsChecked == true;

        //everything went right so CreateVaultClicked can be invoked.
        bool? result = CreateVaultClicked?.Invoke(
            VaultPath,
            VaultName,
            KeyFilePath,
            Password,
            EncryptionAlgorithm,
            demo
        );

        if (result != null && result != false){
            //Make the main window
            MainWindow newWindow = new MainWindow(_controller); //no data to start with
            Application.Current.MainWindow = newWindow; 

            newWindow.Show();
            this.Close(); 
        }
        else
        {
            ErrorWindow.Show(this, "Failed to make the vault"); //TODO: add a way for controller to add a reason, maybe
        }

        
        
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
