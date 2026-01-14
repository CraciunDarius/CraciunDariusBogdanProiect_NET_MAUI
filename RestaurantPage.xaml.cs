using CraciunDariusBogdanProiect2.Models;

namespace CraciunDariusBogdanProiect2;

public partial class RestaurantPage : ContentPage
{
    private Restaurant _editingRestaurant;

    public RestaurantPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshRestaurants();
    }

    private async Task RefreshRestaurants()
    {
        try
        {
            restaurantListView.ItemsSource = await App.Database.GetRestaurantsAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut încărca restaurantele: {ex.Message}", "OK");
        }
    }

    private async void OnAddRestaurantClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await DisplayAlert("Eroare", "Introduceți numele restaurantului", "OK");
            return;
        }

        try
        {
            if (_editingRestaurant == null)
            {
                var restaurant = new Restaurant { Name = nameEntry.Text, Address = addressEntry.Text };
                await App.Database.SaveRestaurantAsync(restaurant);
            }
            else
            {
                _editingRestaurant.Name = nameEntry.Text;
                _editingRestaurant.Address = addressEntry.Text;
                await App.Database.SaveRestaurantAsync(_editingRestaurant);
                _editingRestaurant = null;
            }

            await DisplayAlert("Succes", "Restaurantul a fost salvat!", "OK");
            ClearForm();
            await RefreshRestaurants();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu s-a putut salva: {ex.Message}", "OK");
        }
    }

    private void OnEditRestaurantClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Restaurant restaurant)
        {
            _editingRestaurant = restaurant;
            nameEntry.Text = restaurant.Name;
            addressEntry.Text = restaurant.Address;
            addEditBtn.Text = "Actualizeaza";
            cancelBtn.IsVisible = true;
        }
    }

    private void OnCancelClicked(object sender, EventArgs e)
    {
        _editingRestaurant = null;
        ClearForm();
    }

    private async void OnDeleteRestaurantClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Restaurant restaurant)
        {
            bool confirm = await DisplayAlert("Confirmare", $"Stergeti '{restaurant.Name}'?", "Da", "Nu");
            
            if (confirm)
            {
                try
                {
                    await App.Database.DeleteRestaurantAsync(restaurant);
                    await RefreshRestaurants();
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Eroare", $"Nu s-a putut sterge: {ex.Message}", "OK");
                }
            }
        }
    }

    private async void OnRestaurantSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Restaurant restaurant)
        {
            await Navigation.PushAsync(new MenuPage(restaurant));
            restaurantListView.SelectedItem = null;
        }
    }

    private void ClearForm()
    {
        nameEntry.Text = string.Empty;
        addressEntry.Text = string.Empty;
        addEditBtn.Text = "Adauga Restaurant";
        cancelBtn.IsVisible = false;
    }
}