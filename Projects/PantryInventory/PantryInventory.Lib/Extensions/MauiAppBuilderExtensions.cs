using PantryInventory.Lib.Abstractions.Services;
using PantryInventory.Lib.Services;
using PantryInventory.Lib.ViewModels;
using ZXing.Net.Maui.Controls;

namespace PantryInventory.Lib.Extensions
{
    public static class MauiAppBuilderExtensions
    {
        public static MauiAppBuilder AddPantryInventoryAppLib(this MauiAppBuilder builder)
        {
            builder.UseBarcodeReader();

            builder.Services.AddTransient<IBarcodeScannerService, BarcodeScannerService>();
            builder.Services.AddSingleton<IBarcodeService, BarcodeService>();

            builder.Services.AddSingleton<HomeViewModel>();
            builder.Services.AddSingleton<SettingsViewModel>();
            builder.Services.AddTransient<PantriesViewModel>();

            return builder;
        }
    }
}
