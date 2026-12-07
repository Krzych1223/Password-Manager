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

    public event Action<EntryRow>? EntryAdded; //controler should subscribe to this. When invoked and the entry was valid, use either AddEntry to add to existing table or use SetEntries to override the table with new data. If the entry also added a new category use AddCategory
    public event Action? GeneratePassword; //notfities server password is needed. Controler should call AddPassowrd with new password

    public event Func<bool>? ContentSaved; //notifies subs that content needs to be saved. I can make it a basic Action delegate if asking for a return value is too much


    public MainWindow(List<EntryRow>? entries = null) 
    {
        InitializeComponent();
        if (entries != null) //there are 2 ways of innitializing the list in MainWindow. First one is by giving the list in argument of the OpenMainWindow in VaultSelector or by calling SetEntries immediately after making that window
            SetEntries(entries);
        EntriesList.ItemsSource = _entries; //adds Observable collection to EntryList which is a list in xaml
        UpdateEntriesCount();
    }

    //delete current entries
    public void ClearEntries() => _entries.Clear(); 

    //this method overwrites the entry list. It can be used for innitialization if entries werent passed as an argument in OpenMainWindow
    public void SetEntries(List<EntryRow> entries) //I could do Ienumerable 
    {
        CategorySelector.Items.Clear();
        _entries.Clear();
        foreach (EntryRow entry in entries) {
            _entries.Add(entry); //adds a record
            CategorySelector.Items.Add(entry.Catalog);//adds categories to dropdown menu. Make sure they are unique
        }
        UpdateEntriesCount();
    }
    
    public void AddPassword(String password) //controler should use this method to set the password after it was notified that one was needed.
    {
        PasswordInput.Password = password;
    }

    public void AddEntry(string catalog, string label, string login, string password) //public method for the controler. View shouldnt add to list of records on its own it should only notifiy the controler a new record was made and expose a method to add a new record
    {
        EntryRow entry = new EntryRow(catalog, label, login, password);
        _entries.Add(entry); //adds new input to view
        UpdateEntriesCount();
    }

    public void AddCategory(String category) //handles new categories added. Its used by the controler when a new category was added.
    {
       CategorySelector.Items.Add(category);
    }

    private void OnMasterPasswordChange(object sender, RoutedEventArgs e)
    {
        ChangeMasterPassword window = new ChangeMasterPassword();
        window.Owner = this;
        window.ShowDialog();
    }

    private void UpdateEntriesCount() => EntriesCountText.Text = _entries.Count.ToString();


    //invoked when add entry is clicked
    private void OnAddEntry(object sender, RoutedEventArgs e)
    {
        string catalog = CatalogInput.Text.Trim();
        string label = LabelInput.Text.Trim();
        string login = LoginInput.Text.Trim();
        string password = PasswordInput.Password;

        if (catalog == null)
        {
            catalog = "General"; //default catalog option 
        }

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(catalog))
            return;

        
        EntryRow entry = new EntryRow(catalog, label, login, password);
        EntryAdded?.Invoke(entry); //notfies subscribers that a new entry was added

        //clears inputs
        CatalogInput.Clear();
        LabelInput.Clear();
        LoginInput.Clear();
        PasswordInput.Clear();
        LabelInput.Focus();
    }

    
    //called by generate password button
    private void OnGeneratePassword(object sender, RoutedEventArgs e)
    {
        GeneratePassword?.Invoke();
    }

    private async void OnSave(object sender, RoutedEventArgs e)//the function is async because ShowMessage returns an async task
    {
        
        bool? result = ContentSaved?.Invoke();

        if (result != null || result != false)
        {
            await ShowMessage();
        }
        else
        {
            ErrorWindow.Show(this, "Failed to save changes");
        }
    }

    private async Task ShowMessage() //async function
    {
        SaveStatusText.Text = "success";
        await Task.Delay(TimeSpan.FromSeconds(5));
        SaveStatusText.Text = string.Empty;
    }

    private void CategorySelector_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategorySelector.SelectedItem is string selectedItem)//compiler will freak out if i dont check it THIS EXACT way
        {
            CatalogInput.Text = selectedItem;
        }
        

    }

    //used by listview when one of the records is clicked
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
