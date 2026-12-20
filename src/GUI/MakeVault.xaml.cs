using System.Windows;
using System.Windows.Input;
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

        LockoutCheckbox.IsChecked = false;
        LockoutCheckbox.Checked += OnLockoutCheckboxChanged;
        LockoutCheckbox.Unchecked += OnLockoutCheckboxChanged;

        UpdateLockoutFieldsState();
    }

    //these strings are for controler
    public string VaultName { get => VaultNameForm.Text.Trim(); }
    public string VaultPath { get => VaultInput.Text.Trim(); }
    public string KeyFilePath { get => KeyFileInput.Text.Trim(); }
    public string Password { get => PasswordInput.Password; }
    public string EncryptionAlgorithm { get => EncryptionAlgorithmInput.Text; }
    public bool IsLockoutEnabled { get => LockoutCheckbox.IsChecked == true; }
    
    private VaultController _controller;

    private const int MinAttempts = 5;
    private const int MaxAttempts = 255;
    private const int MinDelayMinutes = 1;
    private const int MaxDelayMinutes = 1440;

    public event Func<string, string, string, string, string, bool, bool, int, int, bool>? CreateVaultClicked; //invoked when user chooses all the options and presses create. Data can be either retrived from the arguments passed in the event or from public getters above. Return value indicates whether creation of vault of successful or not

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
        bool isLocked = IsLockoutEnabled;
        int lockLimit = MinAttempts;
        int lockTimeMinutes = 12 * 60;

        

        if (isLocked) //only if its supposed to be locked
        {
            int.TryParse(AttemptsInput.Text.Trim(), out lockLimit);
            if (lockLimit < MinAttempts || lockLimit > MaxAttempts)
            {
                ShowValidationError($"Attempts must be between {MinAttempts} and {MaxAttempts}.");
                return; //attempt failed just close
            }

            int.TryParse(LockoutDelayInput.Text.Trim(), out lockTimeMinutes);
            if (lockTimeMinutes < MinDelayMinutes || lockTimeMinutes > MaxDelayMinutes)
            {
                ShowValidationError($"Delay must be between {MinDelayMinutes} and {MaxDelayMinutes} minutes.");
                return;
            }
        }



        //everything went right so CreateVaultClicked can be invoked.
        bool? result = CreateVaultClicked?.Invoke(
            VaultPath,
            VaultName,
            KeyFilePath,
            Password,
            EncryptionAlgorithm,
            demo,
            isLocked,
            lockLimit,
            lockTimeMinutes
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

    private void OnLockoutCheckboxChanged(object sender, RoutedEventArgs e) //this runs when lockout checkbox changes
    {
        UpdateLockoutFieldsState();
    }

    private void UpdateLockoutFieldsState() //updates the box
    {
        bool enabled = LockoutCheckbox.IsChecked == true; //checks again if its true or no
        AttemptsInput.IsEnabled = enabled; //disables the inputs if checkbox
        LockoutDelayInput.IsEnabled = enabled;
    }

    private void ShowValidationError(string message) //error window
    {
        ErrorWindow error = new ErrorWindow(message);
        error.Owner = this;
        error.ShowDialog();
    }

}
