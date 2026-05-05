using PantryInventory.Lib.Abstractions.Services;
using PantryInventory.Lib.Razor;
using ZXing.Net.Maui;

namespace PantryInventory.Lib.Services
{
    public class BarcodeScannerService: IBarcodeScannerService
    {
        #region Public Methods

        /// <summary>
        /// Starts the scanning for the barcodes using the camera.
        /// </summary>
        /// <returns>Barcodes that were found when scanning.</returns>
        public async Task<BarcodeResult[]> ScanForBarcodes()
        {
            BarcodeResult[] scanResults = await GetScanResultsAsync();

            return scanResults;
        }

        #endregion

        #region Private Methods

        private static async Task<BarcodeResult[]> GetScanResultsAsync()
        {
            BarcodeResult[] barcodeResults = [];
            CameraView cameraView = new();

            if (Application.Current?.MainPage != null)
            {
                await Application.Current.MainPage.Navigation.PushModalAsync(cameraView);

                barcodeResults = await cameraView.WaitForResultAsync();
            }

            return barcodeResults;
        }

        #endregion
    }
}
