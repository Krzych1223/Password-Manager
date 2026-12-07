using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Password_Manager.gui;

public class EntryRow
{
    public string Catalog {get; set; }
    public string Label { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    public EntryRow(string label, string login, string password, string catalog)
    {
        Catalog = catalog;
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

    public event Func<bool>? ContentSaved; //notifies subs that content needs to be saved. I can make it a basic Action delegate if asking for a return value is too much


    public MainWindow()
    {
        InitializeComponent();
        EntriesList.ItemsSource = _entries; //adds Observable collection to EntryList which is a list in xaml
        UpdateEntriesCount();
    }

    private void UpdateEntriesCount() => EntriesCountText.Text = _entries.Count.ToString();

    //this method overwrites the entry list or inits it
    public void SetEntries(List<EntryRow> entries) //I could do Ienumerable 
    {
        _entries.Clear();
        foreach (EntryRow entry in entries) {
            _entries.Add(entry); //adds a record
            CategorySelector.Items.Add(entry.Catalog);//adds categories to dropdown menu. Its assumed SetEntries() is used only once
        }
        UpdateEntriesCount();
    }
    

    //delete current entries
    public void ClearEntries() => _entries.Clear(); //This is pointless

    public void AddPassword(String password) //controler should use this method to set the password after it was notified that one was needed.
    {
        PasswordInput.Password = password;
    }

    private void OnAddEntry(object sender, RoutedEventArgs e)
    {
        string catalog = CatalogInput.Text.Trim();
        string label = LabelInput.Text.Trim();
        string login = LoginInput.Text.Trim();
        string password = PasswordInput.Password;

        if (string.IsNullOrEmpty(label) && string.IsNullOrEmpty(login) && string.IsNullOrEmpty(password) && string.IsNullOrEmpty(catalog))
            return;

        EntryRow entry = new EntryRow(catalog, label, login, password);
        _entries.Add(entry); //adds new input to view
        UpdateEntriesCount();
        EntryAdded?.Invoke(entry); //notfies subscribers that a new entry was added

        //TODO: check if the catalog typed is unique, if no then CategoryAdded will be triggered. Controller should have this function

        //clears inputs
        CatalogInput.Clear();
        LabelInput.Clear();
        LoginInput.Clear();
        PasswordInput.Clear();
        LabelInput.Focus();
    }

    private void OnGeneratePassword(object sender, RoutedEventArgs e)
    {
        GeneratePassword?.Invoke();
    }

    private void OnSave(object sender, RoutedEventArgs e)
    {
        
        bool? result = ContentSaved?.Invoke();

        //TODO: display a success or failure notification.
    }

    private void CategorySelector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategorySelector.SelectedItem is string selectedItem)//compiler will freak out if i dont check it THIS EXACT way
        {
            CatalogInput.Text = selectedItem;
        }
        

    }

    private void CategoryAdded(String category) //handles new categories added. It will be either used by controller directly after checking or by OnAddEntry
    {
       CategorySelector.Items.Add(category);
    }
/// -----------------
    private void OnEntrySelected(object sender, SelectionChangedEventArgs e) //when one of the entries in list was selected
    {
        UpdateSelectedEntryDetails();
    }

    private void OnShowPasswordsChanged(object sender, RoutedEventArgs e)
    {
        bool show = ShowPasswordsToggle.IsChecked == true;
        if (ShowPasswordsToggle.IsChecked == true)
        {
            ShowPasswordsToggle.Content = "Hide";
        }
        else
        {
            ShowPasswordsToggle.Content = "Show";
        }

        UpdateSelectedEntryDetails();
    }

    private void UpdateSelectedEntryDetails()
    {
        if (EntriesList.SelectedItem is EntryRow selected)//checks if EntriesList is an EntryRow if its not then most likely nothing was selected
        {
            PlaceholderPanel.Visibility = Visibility.Collapsed;
            DetailsGrid.Visibility = Visibility.Visible;
            SelectedCategoryBox.Text = selected.Catalog;
            SelectedLabelBox.Text = selected.Label;
            SelectedLoginBox.Text = selected.Login;

            if (ShowPasswordsToggle.IsChecked == true)
            {
                SelectedPasswordBox.Text = selected.Password;
            }
            else
            {
                SelectedPasswordBox.Text = "*****";
            }
        }
        else
        {
            PlaceholderPanel.Visibility = Visibility.Visible; //swaps the placeholder with the actual record. It doesnt actually swap these it just makes it visible
            DetailsGrid.Visibility = Visibility.Collapsed;
        }
    }
    //these 3 will work only for the selected item regardless if you click on the record itself or on the preview at the bottom
    private void OnCopyPassword(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is EntryRow selected)
            Clipboard.SetText(selected.Password);
    }

    private void OnCopyLogin(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is EntryRow selected)
            Clipboard.SetText(selected.Login);
    }

    private void OnCopyLabel(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is EntryRow selected)
            Clipboard.SetText(selected.Label);
    }
}
