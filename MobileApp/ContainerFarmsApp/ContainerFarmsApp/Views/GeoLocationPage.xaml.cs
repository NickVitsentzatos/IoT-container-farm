using ContainerFarmsApp.ViewModels;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Maps;
using Xamarin.Forms.Xaml;

namespace ContainerFarmsApp.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class GeoLocationPage : ContentPage
    {
        private GeoLocationViewModel GeoLocationViewModel { get; set; }

        private const string GEOBUZZER_DESIRED_PROPERTY = "geoBuzzer";

        public GeoLocationPage()
        {
            InitializeComponent();
            GeoLocationViewModel = new GeoLocationViewModel(App.MainViewModel.SelectedContainer.GeoLocationSubsystem) { Navigation = App.MainViewModel.Navigation };
            BindingContext = GeoLocationViewModel;
            Title = App.MainViewModel.SelectedContainer.Name + "'s Geo-Location Subsystem";


            Position position = new Position(GeoLocationViewModel.Latitude, GeoLocationViewModel.Longitude);
            myMap.Pins.Add(new Pin() { Position = position, Type = PinType.Generic, Label = "Your container" });
            myMap.MoveToRegion(MapSpan.FromCenterAndRadius(position, Distance.FromMeters(100)));
        }

        private async void Switch_Toggled(object sender, ToggledEventArgs e)
        {
            Switch mySwitch = sender as Switch;            
            await App.MainViewModel.UpdateDeviceTwinDesiredProperty(GEOBUZZER_DESIRED_PROPERTY, mySwitch.IsToggled.ToString().ToLower());
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            Position position = new Position(GeoLocationViewModel.Latitude, GeoLocationViewModel.Longitude);
            myMap.Pins.Add(new Pin() { Position = position, Type = PinType.Generic, Label = "Your container" });
            myMap.MoveToRegion(MapSpan.FromCenterAndRadius(position, Distance.FromMeters(100)));
        }
    }
}