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

    public MainWindow()
    {
        InitializeComponent();
        EntriesList.ItemsSource = _entries; //adds Observable collection to EntryList which is a list in xaml
    }

    //this method overwrites the entry list
    public void SetEntries(List<EntryRow> entries) //I could do Ienumerable 
    {
        _entries.Clear();
        foreach (EntryRow entry in entries)
            _entries.Add(entry);
    }

    //this public method is for adding record to existing entry list
    public void AddEntry(string label, string login, string password) =>
        _entries.Add(new EntryRow(label, login, password));

    //delete current entries
    public void ClearEntries() => _entries.Clear();
}
