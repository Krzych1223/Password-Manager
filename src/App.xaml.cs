using System.Windows;
using Password_Manager.connect;
using Password_Manager.gui;

namespace Password_Manager;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        VaultSelector window = new VaultSelector(out VaultController vaultController);
        window.Show();
    }

    public void App_Exit(object sender, ExitEventArgs e)
    {
        Current.Shutdown();
    }
}
