using System.Windows;

namespace Password_Manager.gui;

public partial class ErrorWindow : Window
{
    public ErrorWindow(string mess)
    {
        InitializeComponent();
        ReasonText.Text = mess;
    }

    public static void Show(Window owner, string mess){ //the same method is used across multiple windows
        ErrorWindow window = new ErrorWindow(mess);
        window.Owner = owner;
        window.ShowDialog();
    }

    private void OnOk(object sender, RoutedEventArgs e) => Close();
}
