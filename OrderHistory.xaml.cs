using CraciunDariusBogdanProiect2.Models;
using System.Collections.ObjectModel;

namespace CraciunDariusBogdanProiect2;

public partial class OrderHistory : ContentPage
{
    private ObservableCollection<Order> _orders = new();

    public OrderHistory()
    {
        InitializeComponent();
        ordersListView.ItemsSource = _orders;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadOrders();
    }

    private async Task LoadOrders()
    {
        try
        {
            _orders.Clear();
            var orders = await App.Database.GetOrdersAsync();

            if (orders.Count == 0)
            {
                await DisplayAlert("Info", "Nu aveti comenzi salvate!", "OK");
                return;
            }

            foreach (var order in orders.OrderByDescending(o => o.OrderDate))
            {
                order.Restaurant = await App.Database.GetRestaurantAsync(order.RestaurantId);
                order.OrderItems = await App.Database.GetOrderItemsByOrderAsync(order.Id);
                _orders.Add(order);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Eroare", $"Nu s-au putut incarca comenzile: {ex.Message}", "OK");
        }
    }

    private async void OnDeleteOrderClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is Order order)
        {
            bool confirm = await DisplayAlert(
                "Confirmare Stergere",
                $"Sigur doriti sa stergeti comanda #{order.Id}?",
                "Da",
                "Nu");

            if (confirm)
            {
                try
                {
                    foreach (var item in order.OrderItems)
                        await App.Database.DeleteOrderItemAsync(item);

                    await App.Database.DeleteOrderAsync(order);
                    await LoadOrders();
                    await DisplayAlert("Succes", $"Comanda #{order.Id} a fost stearsa!", "OK");
                }
                catch (Exception ex)
                {
                    await DisplayAlert("Eroare", $"Nu s-a putut sterge comanda: {ex.Message}", "OK");
                }
            }
        }
    }
}