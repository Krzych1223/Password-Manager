using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Microsoft.Win32;
using Password_Manager.connect;

namespace Password_Manager.gui;

public class EntryRow
{
    
    public long Id { get; set;}
    public string Catalog {get; set; }
    public string Label { get; set; }
    public string Login { get; set; }
    public string Password { get; set; }

    public EntryRow(string label, string login, string password, string catalog, long id)
    {
        Id = id;
        Catalog = catalog;
        Label = label;
        Login = login;
        Password = password;
    }
}

public partial class MainWindow : Window
{
    private ObservableCollection<EntryRow> _entries = []; //list for records. Its an observableCollection because it will have an observer on it

    private ObservableCollection<string> Catalogs = [];
    private ObservableCollection<string> CatalogsFilters = [];

    /**
     * 0 - NONE
     * 1 - ASCENDING
     * 2 - DESCENDING
     */
    private int _sortingModeCatalogs;
    
    /**
     * 0 - NONE
     * 1 - ASCENDING
     * 2 - DESCENDING
     */
    private int _sortingModeLabels = 0;
    
    private readonly string[] SortingIcons = ["IconSort", "IconSortAsc", "IconSortDesc"];

    public event Func<EntryRow, long>? EntryAdded; //controler should subscribe to this. When invoked and the entry was valid, use either AddEntry to add to existing table or use SetEntries to override the table with new data. If the entry also added a new category use AddCategory
    public event Func<int, string> GeneratePassword; //notfities server password is needed. Controler should call AddPassowrd with new password
    public event Action<long>? DeleteEntry;
    public event Action<long, string?, string?, string?> UpdateEntry;
    public event Action<long, byte[]> UpdateEntryPassword;

    public event Func<bool>? ContentSaved; //notifies subs that content needs to be saved. I can make it a basic Action delegate if asking for a return value is too much

    private VaultController _controller;

    public MainWindow(VaultController controller, List<EntryRow>? entries = null) 
    {
        InitializeComponent();
        if (entries != null) //there are 2 ways of innitializing the list in MainWindow. First one is by giving the list in argument of the OpenMainWindow in VaultSelector or by calling SetEntries immediately after making that window
            SetEntries(entries);
        EntriesList.ItemsSource = _entries; //adds Observable collection to EntryList which is a list in xaml
        CategorySelector.ItemsSource = Catalogs;
        CatalogFilterComboBox.ItemsSource = CatalogsFilters;
        CatalogFilterComboBox.SelectedIndex = 0;
        UpdateEntriesCount();
        _controller = controller;
        _controller.SetMainWindow(this);
        
        //keyboard shortcuts
        //CTRL+S
        InputBindings.Add(new KeyBinding(
            ApplicationCommands.Save,
            Key.S,
            ModifierKeys.Control
        ));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Save, OnSave));

        InputBindings.Add(new KeyBinding(
            ApplicationCommands.Copy,
            Key.C,
            ModifierKeys.Control
        ));
        CommandBindings.Add(new CommandBinding(ApplicationCommands.Copy, OnCopyPassword));
    }

    //delete current entries
    public void ClearEntries() => _entries.Clear(); 

    //this method overwrites the entry list. It can be used for innitialization if entries werent passed as an argument in OpenMainWindow
    public void SetEntries(List<EntryRow> entries) //I could do Ienumerable 
    {
        ClearEntries();
        foreach (EntryRow entry in entries) {
            _entries.Add(entry); //adds a record
        }
        UpdateEntriesCount();
    }

    public void SetCatalogs(List<string> catalogs)
    {
        
        Catalogs.Clear();
        CatalogsFilters.Clear();
        CatalogsFilters.Add("ALL CATEGORIES");
        foreach (string catalog in catalogs)
        {
            Catalogs.Add(catalog);
            CatalogsFilters.Add(catalog);
        }
        CatalogFilterComboBox.SelectedIndex = 0;
        Catalogs.Add("NEW");
    }
    
    public void AddPassword(String password) //controler should use this method to set the password after it was notified that one was needed.
    {
        PasswordInput.Password = password;
    }

    public void AddEntry(string catalog, string label, string login, string password) //public method for the controler. View shouldnt add to list of records on its own it should only notifiy the controler a new record was made and expose a method to add a new record
    {
        EntryRow entry = new EntryRow(catalog, label, login, password, -1);
        _entries.Add(entry); //adds new input to view
        UpdateEntriesCount();
    }

    public void AddCategory(String category) //handles new categories added. Its used by the controler when a new category was added.
    {
       CategorySelector.Items.Add(category);
    }

    private void UpdateEntriesCount() => EntriesCountText.Text = _entries.Count.ToString();

    //invoked when add entry is clicked
    private void OnAddEntry(object sender, RoutedEventArgs e)
    {
        string catalog = CatalogInput.Text.Trim();
        string label = LabelInput.Text.Trim();
        string login = LoginInput.Text.Trim();
        string password = PasswordInput.Password;
        
        if (string.IsNullOrEmpty(catalog))
        {
            catalog = "General"; //default catalog option 
        }

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(catalog))
            return;

        
        EntryRow entry = new EntryRow(label, login, password, catalog, -1);
        long? id = EntryAdded?.Invoke(entry); //notfies subscribers that a new entry was added

        //clears inputs
        CatalogInput.Clear();
        LabelInput.Clear();
        LoginInput.Clear();
        PasswordInput.Clear();
        LabelInput.Focus();
        
        entry.Id = id ?? -1;
        _entries.Add(entry);
    }

    
    //called by generate password button
    private void OnGeneratePassword(object sender, RoutedEventArgs e)
    {
        string? result = GeneratePassword?.Invoke(16);
        PasswordInput.Password = result ?? string.Empty;
    }

    private async void OnSave(object sender, RoutedEventArgs e)//the function is async because ShowMessage returns an async task
    {
        MessageBoxResult messageBoxResult = MessageBox.Show("Are you sure? This will alter the vault file and cannot be undone!","Saving Changes to file", MessageBoxButton.YesNo);
        if (messageBoxResult == MessageBoxResult.No)
        {
            return;
        }
        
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

    private void DeletePath_Click(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is EntryRow selected)
        {
            long id = selected.Id;
            DeleteEntry?.Invoke(id);
            _entries.Remove(selected);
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

    private void TextBox_SelectionChanged(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox textBox && textBox.SelectionLength > 0)
        {
            textBox.SelectionLength = 0;
        }
    }

    private void UpdateSelectedEntryDetails()
    {
        if (EntriesList.SelectedItem is EntryRow selected)//checks if EntriesList is an EntryRow if its not then most likely nothing was selected
        {
            PlaceholderPanel.Visibility = Visibility.Collapsed;
            DetailsGrid.Visibility = Visibility.Visible;
            ControlsPanel.Visibility = Visibility.Visible;
            SelectedCategoryBox.Text = selected.Catalog;
            SelectedLabelBox.Text = selected.Label;
            SelectedLoginBox.Text = selected.Login;

            if (ShowPasswordsToggle.IsChecked == true)
            {
                SelectedPasswordBox.Text = selected.Password;
            }
            else
            {
                SelectedPasswordBox.Text = "***********";
            }
        }
        else
        {
            PlaceholderPanel.Visibility = Visibility.Visible; //swaps the placeholder with the actual record. It doesnt actually swap these it just makes it visible
            DetailsGrid.Visibility = Visibility.Collapsed;
            ControlsPanel.Visibility = Visibility.Collapsed;
        }
    }
    //these 3 will work only for the selected item regardless if you click on the record itself or on the preview at the bottom
    private async void OnCopyPassword(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is not EntryRow selected) return;
        long id = selected.Id;
        await _controller.CopyPassword(id);
    }

    private async void OnCopyLogin(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is not EntryRow selected) return;
        long id = selected.Id;
        await _controller.CopyLogin(id);
    }

    private async void OnCopyLabel(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is not EntryRow selected) return;
        long id = selected.Id;
        await _controller.CopyLabel(id);
    }

    private void UpdatePath_Click(object sender, MouseButtonEventArgs e)
    {
        ShowPasswordsToggle.IsChecked = true;
        UpdateSelectedEntryDetails();
        
        SelectedLabelBox.IsReadOnly = false;
        SelectedLoginBox.IsReadOnly = false;
        SelectedPasswordBox.IsReadOnly = false;
        SelectedPasswordBox.SelectionChanged -= TextBox_SelectionChanged;
        ShowPasswordsToggle.Visibility = Visibility.Collapsed;

        SubmitChangesButton.Visibility = Visibility.Visible;
    }
    
    private void OnMasterPasswordChange(object sender, RoutedEventArgs e)
    {
        ChangeMasterPassword window = new ChangeMasterPassword(_controller);
        window.Owner = this;
        window.ShowDialog();
    }

    private void OnUpdateEntry(object sender, RoutedEventArgs e)
    {
        if (EntriesList.SelectedItem is not EntryRow selected) return;
        long id = selected.Id;
        string oldLabel = selected.Label;
        string oldLogin = selected.Login;
        string oldPassword = selected.Password;
            
        string newLabel = SelectedLabelBox.Text;
        string newLogin = SelectedLoginBox.Text;
        string newPassword = SelectedPasswordBox.Text;
            
        bool isLabelChanged = !string.Equals(oldLabel, newLabel);
        bool isLoginChanged = !string.Equals(oldLogin, newLogin);
        bool isPasswordChanged = !string.Equals(oldPassword, newPassword);
        if (isLabelChanged || isLoginChanged)
        {
            UpdateEntry?.Invoke(id,
                isLabelChanged ? newLabel : null,
                isLoginChanged ? newLogin : null,
                null);
        }
        if (isPasswordChanged)
        {
            UpdateEntryPassword?.Invoke(id, Encoding.UTF8.GetBytes(newPassword));
        }
            
        SelectedLabelBox.IsReadOnly = true;
        SelectedLoginBox.IsReadOnly = true;
        SelectedPasswordBox.IsReadOnly = true;
        SelectedPasswordBox.SelectionChanged += TextBox_SelectionChanged;
        ShowPasswordsToggle.IsChecked = false;
        UpdateSelectedEntryDetails();
        
        ShowPasswordsToggle.Visibility = Visibility.Visible;
        SubmitChangesButton.Visibility = Visibility.Hidden;
    }

    private void CatalogSortPath_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _sortingModeLabels = 0;
        LabelSortPath.Data = (Geometry) this.FindResource(SortingIcons[0]);
        
        _sortingModeCatalogs = (_sortingModeCatalogs + 1) % 3;
        //changes the icon
        CatalogSortPath.Data = (Geometry) this.FindResource(SortingIcons[_sortingModeCatalogs]);
        var list = _entries.ToList();
        switch (_sortingModeCatalogs)
        {
            //nothing / return to normal
            case 0:
            {
                list.Sort((x, y) => x.Id.CompareTo(y.Id));
                break;
            }
            //Sort ascending in respect to catalogs
            case 1:
            {
                
                list.Sort((x, y) => string.Compare(x.Catalog, y.Catalog, StringComparison.Ordinal));
                break;
            }
            //Sort descending in respect to catalogs
            case 2:
            {
                list.Sort((x, y) => string.Compare(y.Catalog, x.Catalog, StringComparison.Ordinal));
                
                break;
            }
        }

        ClearEntries();
        SetEntries(list);
    }

    private void LabelSortPath_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        _sortingModeCatalogs = 0;
        CatalogSortPath.Data = (Geometry) this.FindResource(SortingIcons[0]);
        
        _sortingModeLabels = (_sortingModeLabels + 1) % 3;
        //changes the icon
        LabelSortPath.Data = (Geometry) this.FindResource(SortingIcons[_sortingModeLabels]);
        var list = _entries.ToList();
        switch (_sortingModeLabels)
        {
            //nothing / return to normal
            case 0:
            {
                list.Sort((x, y) => x.Id.CompareTo(y.Id));
                break;
            }
            //Sort ascending in respect to catalogs
            case 1:
            {
                
                list.Sort((x, y) => string.Compare(x.Label, y.Label, StringComparison.Ordinal));
                break;
            }
            //Sort descending in respect to catalogs
            case 2:
            {
                list.Sort((x, y) => string.Compare(y.Label, x.Label, StringComparison.Ordinal));
                
                break;
            }
        }

        SetEntries(list);
    }

    private void FilterEntriesByCatalog(string catalog)
    {
        var list = _controller.ReadAllRecords();     //restore all records back from db
        if (catalog != "ALL CATEGORIES")
        {
            list = list.Where(x => x.Catalog == catalog).ToList();
        }
        
        SetEntries(list);
    }

    private void MainWindow_OnClosing(object? sender, CancelEventArgs e)
    {
        MessageBoxResult messageBoxResult = MessageBox.Show("Save Changes? Unsaved changes will be dropped!","Saving Changes to file", MessageBoxButton.YesNo);
        if (messageBoxResult == MessageBoxResult.No)
        {
            return;
        }
        
        ContentSaved?.Invoke();
        
        Application.Current.Shutdown();
    }

    private void CatalogFilterComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CatalogFilterComboBox.SelectedItem is not string catalog) return;
        if (!string.IsNullOrEmpty(catalog))
        {
            FilterEntriesByCatalog(catalog);
        }
    }

    private void ExportVaultButton_OnClick(object sender, RoutedEventArgs e)
    {
        const string name = "vault_export.csv";
        var dialog = new OpenFolderDialog
        {
            Title="Select location",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Multiselect = false,
            
        };
        if (dialog.ShowDialog() == true)
        {
            string path = dialog.FolderName + "\\" + name;
            _controller.vaultToCsv(path);
        }
    }

    private void ExportLogsButton_OnClick(object sender, RoutedEventArgs e)
    {
        const string name = "logs_export.pdf";
        var dialog = new OpenFolderDialog
        {
            Title="Select location",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            Multiselect = false,
            
        };
        if (dialog.ShowDialog() == true)
        {
            string path = dialog.FolderName + "\\" + name;
            _controller.logsToPdf(path);
        }
    }
}
