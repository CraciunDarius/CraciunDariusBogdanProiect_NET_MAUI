using CraciunDariusBogdanProiect2.Data;

namespace CraciunDariusBogdanProiect2
{
    public partial class App : Application
    {
        private static RestaurantDatabase _database;

        public static RestaurantDatabase Database
        {
            get
            {
                _database ??= new RestaurantDatabase();
                return _database;
            }
        }

        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }

        protected override async void OnStart()
        {
            base.OnStart();
        }
    }
}
