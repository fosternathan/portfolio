namespace PantryInventory.Lib.Models
{
    public class Pantry
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of this pantry location.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets the number of items currently in this pantry location.
        /// </summary>
        public int ItemCount
        {
            get
            {
                return Items.Count;
            }
        }

        /// <summary>
        /// Gets or sets the items that are in this pantry location.
        /// </summary>
        public IList<PantryItem> Items { get; set; } = [];

        #endregion
    }
}
