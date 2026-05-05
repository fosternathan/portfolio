using ZXing.Net.Maui;

namespace PantryInventory.Lib.Abstractions.Services
{
    public interface IBarcodeScannerService
    {
        #region Methods

        /// <summary>
        /// Starts the scanning for the barcodes using the camera.
        /// </summary>
        /// <returns>Barcodes that were found when scanning.</returns>
        Task<BarcodeResult[]> ScanForBarcodes();

        #endregion
    }
}
