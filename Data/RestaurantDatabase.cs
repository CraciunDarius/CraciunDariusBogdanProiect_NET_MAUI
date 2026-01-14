using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using CraciunDariusBogdanProiect2.Models;
using MenuItem = CraciunDariusBogdanProiect2.Models.MenuItem;

namespace CraciunDariusBogdanProiect2.Data
{
    public class RestaurantDatabase
    {
        private SQLiteAsyncConnection _database;

        public RestaurantDatabase()
        {
        }

        private async Task Init()
        {
            if (_database != null)
                return;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "restaurants.db3");

            _database = new SQLiteAsyncConnection(databasePath);

            await _database.CreateTableAsync<Restaurant>();
            await _database.CreateTableAsync<MenuItem>();
            await _database.CreateTableAsync<Order>();
            await _database.CreateTableAsync<OrderItem>();
        }

        // restaurant
        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            await Init();
            return await _database.Table<Restaurant>().ToListAsync();
        }

        public async Task<Restaurant> GetRestaurantAsync(int id)
        {
            await Init();
            return await _database.Table<Restaurant>()
                .Where(r => r.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveRestaurantAsync(Restaurant restaurant)
        {
            await Init();
            if (restaurant.Id != 0)
                return await _database.UpdateAsync(restaurant);
            else
                return await _database.InsertAsync(restaurant);
        }

        public async Task<int> DeleteRestaurantAsync(Restaurant restaurant)
        {
            await Init();
            return await _database.DeleteAsync(restaurant);
        }

        // menuitem
        public async Task<List<MenuItem>> GetMenuItemsAsync()
        {
            await Init();
            return await _database.Table<MenuItem>().ToListAsync();
        }

        public async Task<List<MenuItem>> GetMenuItemsByRestaurantAsync(int restaurantId)
        {
            await Init();
            return await _database.Table<MenuItem>()
                .Where(m => m.RestaurantId == restaurantId)
                .ToListAsync();
        }

        public async Task<MenuItem> GetMenuItemAsync(int id)
        {
            await Init();
            return await _database.Table<MenuItem>()
                .Where(m => m.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveMenuItemAsync(MenuItem menuItem)
        {
            await Init();
            if (menuItem.Id != 0)
                return await _database.UpdateAsync(menuItem);
            else
                return await _database.InsertAsync(menuItem);
        }

        public async Task<int> DeleteMenuItemAsync(MenuItem menuItem)
        {
            await Init();
            return await _database.DeleteAsync(menuItem);
        }

        // order
        public async Task<List<Order>> GetOrdersAsync()
        {
            await Init();
            return await _database.Table<Order>().ToListAsync();
        }

        public async Task<List<Order>> GetOrdersByRestaurantAsync(int restaurantId)
        {
            await Init();
            return await _database.Table<Order>()
                .Where(o => o.RestaurantId == restaurantId)
                .ToListAsync();
        }

        public async Task<Order> GetOrderAsync(int id)
        {
            await Init();
            return await _database.Table<Order>()
                .Where(o => o.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveOrderAsync(Order order)
        {
            await Init();
            if (order.Id != 0)
                return await _database.UpdateAsync(order);
            else
                return await _database.InsertAsync(order);
        }

        public async Task<int> DeleteOrderAsync(Order order)
        {
            await Init();
            return await _database.DeleteAsync(order);
        }

        // orderitem
        public async Task<List<OrderItem>> GetOrderItemsAsync()
        {
            await Init();
            return await _database.Table<OrderItem>().ToListAsync();
        }

        public async Task<List<OrderItem>> GetOrderItemsByOrderAsync(int orderId)
        {
            await Init();
            return await _database.Table<OrderItem>()
                .Where(oi => oi.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<OrderItem> GetOrderItemAsync(int id)
        {
            await Init();
            return await _database.Table<OrderItem>()
                .Where(oi => oi.Id == id)
                .FirstOrDefaultAsync();
        }

        public async Task<int> SaveOrderItemAsync(OrderItem orderItem)
        {
            await Init();
            if (orderItem.Id != 0)
                return await _database.UpdateAsync(orderItem);
            else
                return await _database.InsertAsync(orderItem);
        }

        public async Task<int> DeleteOrderItemAsync(OrderItem orderItem)
        {
            await Init();
            return await _database.DeleteAsync(orderItem);
        }
    }
}
