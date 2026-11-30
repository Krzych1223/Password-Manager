using System.Collections.ObjectModel;
using System.Windows;

namespace Password_Manager.gui;

public class EntryRow
{
    public string Label { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    public EntryRow(string label, string login, string password)
    {
        Label = label;
        Login = login;
        Password = password;
    }
}

public partial class MainWindow : Window
{

    private ObservableCollection<EntryRow> _entries = []; //list for records. Its an observableCollection because it will have an observer on it

    public event Action<EntryRow>? EntryAdded; //controler should subscribe to this and await new entries or just save all entries on vault exit. It is assumed contr
    public event Action? GeneratePassword; //notfities server password is needed


    public MainWindow()
    {
        InitializeComponent();
        EntriesList.ItemsSource = _entries; //adds Observable collection to EntryList which is a list in xaml
    }

    //this method overwrites the entry list or inits it
    public void SetEntries(List<EntryRow> entries) //I could do Ienumerable 
    {
        _entries.Clear();
        foreach (EntryRow entry in entries)
            _entries.Add(entry);
    }
    

    //delete current entries
    public void ClearEntries() => _entries.Clear();

    public void AddPassword(String password) //controler should use this method to set the password after it was notified that one was needed.
    {
        PasswordInput.Password = password;
    }

    private void OnAddEntry(object sender, RoutedEventArgs e)
    {
        string label = LabelInput.Text.Trim();
        string login = LoginInput.Text.Trim();
        string password = PasswordInput.Password;

        if (string.IsNullOrEmpty(label) && string.IsNullOrEmpty(login) && string.IsNullOrEmpty(password))
            return;

        EntryRow entry = new EntryRow(label, login, password);
        _entries.Add(entry); //adds new input to view
        EntryAdded?.Invoke(entry); //notfies subscribers that a new entry was added

        //clears inputs
        LabelInput.Clear();
        LoginInput.Clear();
        PasswordInput.Clear();
        LabelInput.Focus();
    }

    private void OnGeneratePassword(object sender, RoutedEventArgs e)
    {
        GeneratePassword?.Invoke();
    }
}
