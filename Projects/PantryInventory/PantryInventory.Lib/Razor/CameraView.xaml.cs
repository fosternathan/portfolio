using ZXing.Net.Maui;

namespace PantryInventory.Lib.Razor;

public partial class CameraView : ContentPage
{
    #region Constructors

    public CameraView()
	{
		InitializeComponent();

		cameraBarcodeReader.Options = new BarcodeReaderOptions
		{
			Formats = BarcodeFormats.OneDimensional,
			AutoRotate = true,
			Multiple = true
		};
	}

	#endregion

	#region Events

	private TaskCompletionSource<BarcodeResult[]> _scanTask = new();

    #endregion

    #region Event Handlers

    protected void BarcodesDetected(object sender, BarcodeDetectionEventArgs e)
	{
		Application.Current?.MainPage?.Navigation.PopModalAsync();

		_scanTask.TrySetResult(e.Results);
	}

    #endregion

    #region Public Methods

	public Task<BarcodeResult[]> WaitForResultAsync()
	{
		return _scanTask.Task;
	}

    #endregion
}