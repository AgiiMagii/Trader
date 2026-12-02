using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Trader.Controls;
using Trader.Engine;
using Trader.Engine.Models;
using Trader.UI.Models;
using Trader.Business.Accountant;
using Trader.Business.Cities;
using Trader.Business.Events;
using Trader.Business.Game;
using Trader.Business.Pricing;
using Trader.Business.Products;
using Trader.Business.Statistics;

namespace Trader
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public ServiceProvider Services { get; private set; }

        public App()
        {
            var services = new ServiceCollection();

            // Business
            services.AddSingleton<Account>();
            services.AddSingleton<AccountService>();
            services.AddSingleton<PricingService>();
            services.AddSingleton<CityService>();
            var configLoader = new Trader.Infrastructure.ConfigLoader();
            services.AddSingleton(new Trader.Business.Randomization.RandomService());
            services.AddSingleton<IReadOnlyList<Trader.Business.Products.Models.ProductConfig>>(
                configLoader.Load<List<Trader.Business.Products.Models.ProductConfig>>("products.json"));
            services.AddSingleton(configLoader.Load<Trader.Business.Products.Models.ProductRandomProfiles>("productProfiles.json"));
            services.AddSingleton(configLoader.Load<Trader.Business.Travel.Models.TravelConfig>("cities.json"));
            services.AddSingleton<Trader.Business.Travel.TravelService>();
            services.AddSingleton<ProductFactory>();
            services.AddSingleton<ProductService>();
            services.AddSingleton<EventService>();
            services.AddSingleton<BestScoreService>();
            services.AddSingleton<GameService>();

            // Infrastructure

            // Engine
            services.AddSingleton<GameEngine>();

            // ViewModels
            services.AddTransient<GameViewModel>();

            // Views
            services.AddTransient<GameControl>();
            services.AddSingleton<MainWindow>();

            Services = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
