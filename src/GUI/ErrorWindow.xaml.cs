using System.Windows;

namespace Password_Manager.gui;

public partial class ErrorWindow : Window
{
    public ErrorWindow(string mess)
    {
        InitializeComponent();
        ReasonText.Text = mess;
    }

    private void OnOk(object sender, RoutedEventArgs e) => Close();
}
