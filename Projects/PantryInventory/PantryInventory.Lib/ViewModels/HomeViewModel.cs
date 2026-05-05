using CommunityToolkit.Mvvm.ComponentModel;
using PantryInventory.Lib.Abstractions.Services;
using PantryInventory.Lib.Models;
using ZXing;
using ZXing.Net.Maui;

namespace PantryInventory.Lib.ViewModels
{
    public partial class HomeViewModel: ObservableObject
    {
        #region Private Member Variables

        private readonly IBarcodeScannerService _barcodeScannerService;
        private IPageService _pageService;

        [ObservableProperty]
        private IList<Barcode> _barcodes = [];

        #endregion

        #region Constructors

        public HomeViewModel(IPageService pageService, IBarcodeScannerService barcodeScannerService)
        {
            _pageService = pageService;
            _barcodeScannerService = barcodeScannerService;

            _pageService.PageTitle = "Pantry Inventory Keeper";
        }

        #endregion

        #region Public Methods

        public async Task BeginScanning()
        {
            BarcodeResult[] results = await _barcodeScannerService.ScanForBarcodes();

            if(results.Length > 0)
            {
                foreach(BarcodeResult result in results)
                {
                    Barcodes.Add(new Barcode(result.Format.ToString(), result.Value));
                }
            }
        }

        #endregion
    }
}
