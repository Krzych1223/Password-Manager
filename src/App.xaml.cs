using System.Windows;
using Password_Manager.gui;

namespace Password_Manager;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        VaultSelector window = new VaultSelector();
        window.Show();
    }

    //TODO: App_exist

    private void App_Exit(object sender, ExitEventArgs e)
    {
        //TODO: handle the exit
    }
}
