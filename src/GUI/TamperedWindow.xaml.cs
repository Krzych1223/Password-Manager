using System.Windows;

namespace Password_Manager.gui;

public partial class TamperedWindow : Window
{
    public TamperedWindow()
    {
        InitializeComponent();
        ReasonText.Text = "The vault file was tampered with or corrupted";
    }

    private void OnOk(object sender, RoutedEventArgs e) => Close();
}
