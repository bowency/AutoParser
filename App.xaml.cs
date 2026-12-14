using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Parser.Data;
using Parser.Models;
using Parser.Services;
using Parser.ViewModels;
using Parser.Views;

namespace Parser
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; }

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            Services = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddLogging(builder =>
            {
                //builder.AddDebug();
                builder.SetMinimumLevel(LogLevel.Information);
            });

            services.AddSingleton<IProxyManager, ProxyManager>();

            //Capmonster ключ
            string capMonsterKey = "721ec5b262e405f9df14cfe8126a82fe";
            services.AddSingleton<ICaptchaSolver>(sp =>
                new CapMonsterSolver(capMonsterKey, sp.GetRequiredService<ILogger<CapMonsterSolver>>()));

            var avitoConfig = new SiteConfiguration
            {
                Name = "Avito",
                BaseUrl = "https://www.avito.ru",
                SearchUrlTemplate = "https://www.avito.ru/rossiya/avtomobili?q={0}",
                ItemSelector = "[data-marker='item']",
                TitleSelector = "[data-marker='item-title']",
                PriceSelector = "[itemprop='price']",
                UrlSelector = "a[data-marker='item-title']",
                MileageSelector = "p"
            };

            var dromConfig = new SiteConfiguration
            {
                Name = "Drom.ru",
                BaseUrl = "https://auto.drom.ru",
                SearchUrlTemplate = "https://auto.drom.ru/all/?q={0}",
                ItemSelector = "div[data-ftid='bulls-list_bull'], div.bull-item, div.b-offers__item",
                TitleSelector = "a[data-ftid='bull_title'], a.b-offers__title, a.bull-item__link",
                PriceSelector = "span[data-ftid='bull_price'], span.b-offers__price, span.bull-item__price",
                UrlSelector = "a[data-ftid='bull_title'], a.b-offers__title, a.bull-item__link",
                MileageSelector = "span[data-ftid='bull_mileage'], span.b-offers__run, span.bull-item__mileage"
            };

            var autoRuConfig = new SiteConfiguration
            {
                Name = "Auto.ru",
                BaseUrl = "https://auto.ru",
                SearchUrlTemplate = "https://auto.ru/cars/all/?query={0}",
                ItemSelector = "div[class*='ListingItem-module__container'], div[data-bem*='ListingItem']",
                TitleSelector = "a[class*='ListingItemTitle-module__link'], h3 a, a[href*='/cars/used/']",
                PriceSelector = "span[class*='ListingItemPrice-module__content'], div[class*='Price'] span",
                UrlSelector = "a[class*='ListingItemTitle-module__link'], h3 a",
                MileageSelector = "span[class*='ListingItemMileage-module__'], span[class*='Mileage']"
            };

            services.AddTransient<ICarParser>(sp =>
                new AutoSiteParser(avitoConfig, sp.GetRequiredService<IProxyManager>(), sp.GetRequiredService<ICaptchaSolver>(), sp.GetRequiredService<ILogger<AutoSiteParser>>()));
            services.AddTransient<ICarParser>(sp =>
                new AutoSiteParser(dromConfig, sp.GetRequiredService<IProxyManager>(), sp.GetRequiredService<ICaptchaSolver>(), sp.GetRequiredService<ILogger<AutoSiteParser>>()));
            services.AddTransient<ICarParser>(sp =>
                new AutoSiteParser(autoRuConfig, sp.GetRequiredService<IProxyManager>(), sp.GetRequiredService<ICaptchaSolver>(), sp.GetRequiredService<ILogger<AutoSiteParser>>()));

            services.AddSingleton<MainViewModel>();
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}