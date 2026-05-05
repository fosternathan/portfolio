namespace PantryInventory.Lib.Models
{
    public class Barcode(string format, string value)
    {
        #region Properties

        public string Format { get; private set; } = format;

        public string Value { get; private set; } = value;

        #endregion
    }
}
