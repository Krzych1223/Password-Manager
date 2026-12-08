
using System.Windows;
using Password_Manager.connect;

namespace Password_Manager.gui;

public partial class ChangeMasterPassword : Window
{

    private string CurrentPassword {get => CurrentPasswordInput.Password;}
    private string NewPassword {get => NewPasswordInput.Password; }
    private string ConfirmNewPassword {get => ConfirmPasswordInput.Password; }
    private VaultController _controller;

    public event Func<string, string, bool>? ChangedPassword; //in arguments are currentPass, NewPass in this order. Return bool to confirm the change was successful

    public ChangeMasterPassword(VaultController controller)
    {
        InitializeComponent();
        _controller = controller;
        _controller.SetMasterChange(this);
    }

    private void OnChangePassword(object sender, RoutedEventArgs e)
    {
        if (NewPassword != ConfirmNewPassword)
        {
            ErrorWindow.Show(this, "New passwords dont match");
            return;
        } //if passes don't match just show error and end
            

        bool? result = ChangedPassword?.Invoke(CurrentPassword, NewPassword);
        
        if (result != true)
        {
            ErrorWindow.Show(this, "Password failed to change");
            return;
        }

        Close();//if it went successfully just close
    }

}
