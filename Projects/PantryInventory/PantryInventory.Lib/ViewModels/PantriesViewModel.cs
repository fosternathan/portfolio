using System.Collections.ObjectModel;
using Microsoft.AspNetCore.Components;
using PantryInventory.Lib.Abstractions.Services;
using PantryInventory.Lib.Models;

namespace PantryInventory.Lib.ViewModels
{
    public class PantriesViewModel
    {
        #region Private Member Variables

        private readonly NavigationManager _navigationManager;

        #endregion

        #region Constructors

        public PantriesViewModel(NavigationManager navigationManager)
        {
            _navigationManager = navigationManager;
        }

        #endregion

        #region Events

        [Parameter]
        public EventCallback<string> NewPantryLocationNameChanged { get; set; }

        #endregion

        #region Parameters

        [Parameter]
        public string NewPantryLocationName { get; set; } = string.Empty;

        #endregion

        #region Properties

        public ObservableCollection<Pantry> PantryLocations { get; set; } = [];

        #endregion

        #region Public Methods

        public void AddPantryLocation()
        {
            if (string.IsNullOrWhiteSpace(NewPantryLocationName))
                return;

            PantryLocations.Add(new Pantry { Name = NewPantryLocationName});
            NewPantryLocationName = string.Empty;
        }

        public void ShowPantry(Radzen.DataGridRowMouseEventArgs<Pantry> e)
        {
            _navigationManager.NavigateTo("/settings");
        }

        #endregion
    }
}
