using System.Windows;

namespace Password_Manager.gui;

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
