using CraciunDariusBogdanProiect2.Models;
using System.Collections.ObjectModel;

namespace CraciunDariusBogdanProiect2;

public partial class OrderPage : ContentPage
{
    private List<Restaurant> _restaurants = new();
    private ObservableCollection<OrderItem> _orderItems = new();
    private Restaurant _selectedRestaurant;

    public OrderPage()
    {
        InitializeComponent();
        orderItemsListView.ItemsSource = _orderItems;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadRestaurants();
    }

    private async Task LoadRestaurants()
    {
        try
        {
            _restaurants = await App.Database.GetRestaurantsAsync();
            restaurantPicker.ItemsSource = _restaurants;
            restaurantPicker.ItemDisplayBinding = new Binding("Name");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut incarca restaurantele: {ex.Message}", "OK");
        }
    }

    private async void OnRestaurantSelected(object sender, EventArgs e)
    {
        if (restaurantPicker.SelectedIndex < 0)
            return;

        _selectedRestaurant = _restaurants[restaurantPicker.SelectedIndex];
        _orderItems.Clear();
        await LoadMenuItems();
        UpdateTotalLabel();
    }

    private async Task LoadMenuItems()
    {
        try
        {
            if (_selectedRestaurant != null)
                menuListView.ItemsSource = await App.Database.GetMenuItemsByRestaurantAsync(_selectedRestaurant.Id);
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut incarca meniurile: {ex.Message}", "OK");
        }
    }

    private void OnAddToOrderClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.CommandParameter is not Models.MenuItem menuItem)
            return;
        // validare pret
        if (menuItem.Price < 0.01)
        {
            DisplayAlert("Eroare", "Produs invalid!", "OK");
            return;
        }


        var existing = _orderItems.FirstOrDefault(oi => oi.MenuItemId == menuItem.Id);

        if (existing != null)
            existing.Quantity++;
        else
            _orderItems.Add(new OrderItem
            {
                MenuItemId = menuItem.Id,
                MenuItem = menuItem,
                Quantity = 1,
                Price = menuItem.Price
            });

        UpdateTotalLabel();
    }

    private void OnQuantityChanged(object sender, ValueChangedEventArgs e)
    {
        if (sender is Stepper stepper && stepper.BindingContext is OrderItem item)
        {
            item.Quantity = (int)e.NewValue;
            UpdateTotalLabel();
        }
    }

    private void OnRemoveFromOrderClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is OrderItem item)
        {
            _orderItems.Remove(item);
            UpdateTotalLabel();
        }
    }

    private void UpdateTotalLabel() => 
        totalLabel.Text = $"{_orderItems.Sum(oi => oi.TotalPrice):F2} RON";

    private async void OnSaveOrderClicked(object sender, EventArgs e)
    {
        //validare comanda
        if (_selectedRestaurant == null || _orderItems.Count == 0)
        {
            await DisplayAlert("Eroare", 
                _selectedRestaurant == null ? "Selectati un restaurant!" : "Adaugati produse in comanda!", 
                "OK");
            return;
        }

        try
        {
            var order = new Order
            {
                RestaurantId = _selectedRestaurant.Id,
                OrderDate = DateTime.Now,
                
            };

            int orderId = await App.Database.SaveOrderAsync(order);

            if (orderId == 0)
            {
                await DisplayAlert("Eroare", "Nu s-a putut salva comanda!", "OK");
                return;
            }

            foreach (var item in _orderItems)
                await App.Database.SaveOrderItemAsync(new OrderItem
                {
                    OrderId = orderId,
                    MenuItemId = item.MenuItemId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });

            await DisplayAlert("Succes!", $"Comanda #{orderId} a fost salvata!", "OK");
            ResetForm();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Salvare esuata: {ex.Message}", "OK");
        }
    }

    private async void OnCancelOrderClicked(object sender, EventArgs e)
    {
        if (await DisplayAlert("Anulare", "Sigur doriti sa anulati comanda?", "Da", "Nu"))
            ResetForm();
    }

    private void ResetForm()
    {
        restaurantPicker.SelectedIndex = -1;
        _orderItems.Clear();
        menuListView.ItemsSource = null;
        _selectedRestaurant = null;
        UpdateTotalLabel();
    }
}