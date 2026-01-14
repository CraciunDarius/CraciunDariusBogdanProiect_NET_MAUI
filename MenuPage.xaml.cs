using CraciunDariusBogdanProiect2.Models;

namespace CraciunDariusBogdanProiect2;

public partial class MenuPage : ContentPage
{
    private Models.Restaurant _restaurant;
    private Models.MenuItem _editingMenuItem = null;

    public MenuPage(Models.Restaurant restaurant)
    {
        InitializeComponent();
        _restaurant = restaurant;
        headerLabel.Text = $"Meniu - {_restaurant.Name}";
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadMenu();
    }

    async Task LoadMenu()
    {
        menuListView.ItemsSource = await App.Database.GetMenuItemsByRestaurantAsync(_restaurant.Id);
    }

    async void OnAddMenuItemClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(itemNameEntry.Text) || string.IsNullOrWhiteSpace(itemPriceEntry.Text))
        {
            await DisplayAlert("Eroare", "Completati toate campurile", "OK");
            return;
        }

        if (!double.TryParse(itemPriceEntry.Text, out double price) || price <= 0)
        {
            await DisplayAlert("Eroare", "Introduceți un pret valid", "OK");
            return;
        }

        if (_editingMenuItem == null)
        {
           
            var newItem = new Models.MenuItem
            {
                Name = itemNameEntry.Text,
                Price = price,
                RestaurantId = _restaurant.Id
            };
            await App.Database.SaveMenuItemAsync(newItem);
            await DisplayAlert("Succes", "Produs adăugat!", "OK");
        }
        else
        {
         
            _editingMenuItem.Name = itemNameEntry.Text;
            _editingMenuItem.Price = price;
            await App.Database.SaveMenuItemAsync(_editingMenuItem);
            await DisplayAlert("Succes", "Produs actualizat!", "OK");
            _editingMenuItem = null;
        }

        ClearMenuForm();
        await LoadMenu();
    }

    void OnEditMenuItemClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        _editingMenuItem = (Models.MenuItem)btn.CommandParameter;

        itemNameEntry.Text = _editingMenuItem.Name;
        itemPriceEntry.Text = _editingMenuItem.Price.ToString();

        addEditMenuBtn.Text = "Actualizează Produs";
        cancelMenuBtn.IsVisible = true;
    }

    void OnCancelMenuClicked(object sender, EventArgs e)
    {
        _editingMenuItem = null;
        ClearMenuForm();
    }

    async void OnDeleteMenuItemClicked(object sender, EventArgs e)
    {
        var btn = (Button)sender;
        var menuItem = (Models.MenuItem)btn.CommandParameter;

        bool confirm = await DisplayAlert("Confirmare", 
            $"Stergeti '{menuItem.Name}' din meniu?", "Da", "Nu");

        if (confirm)
        {
            await App.Database.DeleteMenuItemAsync(menuItem);
            await DisplayAlert("Succes", "Produs sters!", "OK");
            await LoadMenu();
        }
    }

    void ClearMenuForm()
    {
        itemNameEntry.Text = itemPriceEntry.Text = string.Empty;
        addEditMenuBtn.Text = "Adauga in Meniu";
        cancelMenuBtn.IsVisible = false;
    }
}